using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;

namespace RouteKeeper.Saves;

public enum SaveKind { Playthrough, Recovery, PersistentEncounter, PermanentHistory, Configuration }
public sealed record SaveEntry(string Name, SaveKind Kind, long Bytes, string Sha256);
public sealed record LineSave(IReadOnlyList<string> Lines, string Newline, bool TrailingNewline);

/// <summary>Read-only inventory. Deliberately exposes no API for writing game saves.</summary>
public static class SaveInventory
{
    private const int MaximumBytes = 1024 * 1024;
    private const decimal MaximumSaveReal = 9_007_199_254_740_992m;
    private const int FirstFlagIndex = 30;
    private const int LastFlagIndex = FirstFlagIndex + 511;
    private const int FirstRegionalKillIndex = FirstFlagIndex + 202;
    private const int LastRegionalKillIndex = FirstFlagIndex + 205;
    private static readonly Encoding Utf8 = new UTF8Encoding(encoderShouldEmitUTF8Identifier: true, throwOnInvalidBytes: true);
    private static readonly Encoding[] BomEncodings =
    [
        Utf8,
        // A UTF-32 LE preamble starts with the UTF-16 LE preamble.
        new UTF32Encoding(bigEndian: false, byteOrderMark: true, throwOnInvalidCharacters: true),
        new UTF32Encoding(bigEndian: true, byteOrderMark: true, throwOnInvalidCharacters: true),
        new UnicodeEncoding(bigEndian: false, byteOrderMark: true, throwOnInvalidBytes: true),
        new UnicodeEncoding(bigEndian: true, byteOrderMark: true, throwOnInvalidBytes: true)
    ];
    private static readonly Regex SaveReal = new(@"\A[+-]?[0-9]+(?:\.[0-9]+)?\z", RegexOptions.NonBacktracking);

    private static readonly Dictionary<string, SaveKind> Known = new(StringComparer.OrdinalIgnoreCase)
    {
        ["file0"] = SaveKind.Playthrough, ["file8"] = SaveKind.PersistentEncounter,
        ["file9"] = SaveKind.Recovery, ["undertale.ini"] = SaveKind.Configuration,
        ["system_information_962"] = SaveKind.PermanentHistory,
        ["system_information_963"] = SaveKind.PermanentHistory
    };

    public static IReadOnlyList<SaveEntry> Inspect(string directory)
    {
        var results = new List<SaveEntry>();
        foreach (var file in Directory.EnumerateFiles(directory).Order(StringComparer.Ordinal))
        {
            var name = Path.GetFileName(file);
            var kind = Known.GetValueOrDefault(name);
            if (!Known.ContainsKey(name))
            {
                if (!name.StartsWith("system_information_", StringComparison.OrdinalIgnoreCase)) continue;
                kind = SaveKind.PermanentHistory; // Unknown history files are protected too.
            }
            if ((File.GetAttributes(file) & FileAttributes.ReparsePoint) != 0)
                throw new IOException("Refusing symbolic save file.");
            using var stream = File.OpenRead(file);
            results.Add(new(name, kind, stream.Length, Convert.ToHexStringLower(SHA256.HashData(stream))));
        }
        return results;
    }

    public static LineSave ReadLines(string path)
    {
        using var input = File.OpenRead(path);
        string name = Path.GetFileName(path);
        try
        {
            var save = ReadLines(input);
            if (name.Equals("file0", StringComparison.OrdinalIgnoreCase))
                ValidatePlaythrough(save.Lines);
            return save;
        }
        catch (InvalidDataException error)
        {
            throw new InvalidDataException($"Save '{name}': {error.Message}", error);
        }
    }

    // Bound bytes actually consumed, rather than trusting a pre-read file length
    // that a concurrent writer can invalidate. The caller retains stream ownership.
    internal static LineSave ReadLines(Stream input)
    {
        var bytes = new byte[MaximumBytes + 1];
        int count = 0, read;
        while (count < bytes.Length && (read = input.Read(bytes, count, bytes.Length - count)) != 0)
            count += read;
        if (count > MaximumBytes)
            throw new InvalidDataException("exceeds the 1 MiB read-only parser limit.");

        var text = Decode(bytes.AsSpan(0, count));
        string? newline = null;
        int line = 1;
        for (int index = 0; index < text.Length; index++)
        {
            char character = text[index];
            if (character == '\r' && (index + 1 == text.Length || text[index + 1] != '\n'))
                throw new InvalidDataException($"bare carriage return at line {line}; expected LF or CRLF.");
            if (character == '\n')
            {
                string ending = index > 0 && text[index - 1] == '\r' ? "\r\n" : "\n";
                if (newline is not null && newline != ending)
                    throw new InvalidDataException($"mixed line endings at line {line}; use LF or CRLF consistently.");
                newline = ending;
                line++;
            }
            else if (character is not ('\r' or '\t') && char.IsControl(character))
            {
                throw new InvalidDataException($"unexpected control character at line {line}.");
            }
        }
        if (string.IsNullOrWhiteSpace(text))
            throw new InvalidDataException("empty line save.");

        var normalized = text.Replace("\r\n", "\n", StringComparison.Ordinal);
        var trailing = normalized.EndsWith('\n');
        var lines = normalized.Split('\n').ToList();
        if (trailing) lines.RemoveAt(lines.Count - 1);
        return new(lines.AsReadOnly(), newline ?? "\n", trailing);
    }

    private static string Decode(ReadOnlySpan<byte> data)
    {
        var encoding = Utf8;
        foreach (var candidate in BomEncodings)
        {
            if (!data.StartsWith(candidate.Preamble)) continue;
            encoding = candidate;
            data = data[candidate.Preamble.Length..];
            break;
        }

        try { return encoding.GetString(data); }
        catch (DecoderFallbackException)
        {
            throw new InvalidDataException($"invalid {encoding.WebName.ToUpperInvariant()} text encoding.");
        }
    }

    // file0's layout is documented by the independent save observer. file8
    // and file9 keep text validation because their positions have no pinned map.
    private static void ValidatePlaythrough(IReadOnlyList<string> lines)
    {
        const int playthroughLines = 549;
        if (lines.Count != playthroughLines)
            throw new InvalidDataException($"expected {playthroughLines} lines for the supported file0 layout; found {lines.Count}.");
        if (string.IsNullOrWhiteSpace(lines[0]) || lines[0].Length > 64)
            throw new InvalidDataException("line 1 (name): expected a nonblank name of at most 64 characters.");

        for (int index = 1; index < lines.Count; index++)
        {
            var value = lines[index].Trim();
            // Limit the precision so decimal parsing cannot silently round a field.
            if (value.Length > 30 || !SaveReal.IsMatch(value) || value.Count(char.IsAsciiDigit) > 28 ||
                !decimal.TryParse(value, NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint,
                    CultureInfo.InvariantCulture, out var number) || Math.Abs(number) > MaximumSaveReal)
                throw InvalidField(index, "expected a bounded invariant decimal with at most 28 digits");

            bool integral = number == decimal.Truncate(number);
            var domainError = index switch
            {
                1 when !integral || number is < 1 or > 20 => "expected an integer from 1 to 20",
                2 when number <= 0 => "expected a positive maximum HP",
                9 or 11 or 547 or (>= FirstRegionalKillIndex and <= LastRegionalKillIndex)
                    when !integral || number is < 0 or > int.MaxValue
                    => "expected a non-negative 32-bit integer",
                548 when number < 0 => "expected a non-negative save time",
                _ => null
            };
            if (domainError is not null) throw InvalidField(index, domainError);
        }
    }

    private static InvalidDataException InvalidField(int index, string expectation)
    {
        var label = index switch
        {
            1 => " (level)",
            2 => " (maximum HP)",
            9 => " (experience)",
            11 => " (kill count)",
            >= FirstFlagIndex and <= LastFlagIndex => $" (flag {index - FirstFlagIndex})",
            542 => " (plot)",
            547 => " (room)",
            548 => " (saved time)",
            _ => ""
        };
        return new InvalidDataException($"line {index + 1}{label}: {expectation}.");
    }

    public static bool PermanentHistoryUnchanged(IEnumerable<SaveEntry> before, IEnumerable<SaveEntry> after)
    {
        static string[] History(IEnumerable<SaveEntry> entries) => entries
            .Where(x => x.Kind == SaveKind.PermanentHistory)
            .Select(x => $"{x.Name}:{x.Bytes}:{x.Sha256}").Order(StringComparer.Ordinal).ToArray();
        return History(before).SequenceEqual(History(after));
    }
}
