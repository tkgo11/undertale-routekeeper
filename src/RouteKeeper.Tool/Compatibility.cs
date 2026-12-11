using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace RouteKeeper.Tool;

public sealed record ChunkSignature(string Name, long Offset, uint Length, string Sha256);
public sealed record BuildIdentity(string FileName, long Size, string Sha256, string Md5, byte BytecodeVersion, IReadOnlyList<ChunkSignature> Chunks);
public sealed record CompatibilityProfile(string Id, string Status, string Platform, string Architecture,
    long OriginalSize, string OriginalSha256, string OriginalMd5, byte BytecodeVersion,
    string StructuralSha256, string? PatchedSha256, string? SteamBuildId = null, string? SteamDepotId = null, string? GameDataRelativePath = null, string? ExecutableRelativePath = null, string? ExecutableSha256 = null, string? SteamDepotManifestId = null);

/// <summary>Read-only FORM inspection; recognition alone never authorizes patching.</summary>
public static class BuildInspector
{
    // Diagnostic resource bound, not a claim to support every future GM schema.
    private const int MaximumChunks = 1024;
    public static BuildIdentity Inspect(string path)
    {
        using var stream = File.OpenRead(path);
        if (stream.Length < 8) throw new InvalidDataException("Truncated FORM header.");
        using var reader = new BinaryReader(stream, Encoding.ASCII, leaveOpen: true);
        if (Encoding.ASCII.GetString(reader.ReadBytes(4)) != "FORM") throw new InvalidDataException("Not GameMaker FORM data.");
        if (reader.ReadUInt32() != stream.Length - 8) throw new InvalidDataException("FORM length mismatch.");
        List<ChunkSignature> chunks = [];
        HashSet<string> names = new(StringComparer.Ordinal);
        byte[] buffer = new byte[65536];
        byte? bytecode = null;
        while (stream.Position < stream.Length)
        {
            if(chunks.Count>=MaximumChunks) throw new InvalidDataException("FORM chunk count exceeds the diagnostic safety limit.");
            if (stream.Length - stream.Position < 8) throw new InvalidDataException("Truncated chunk header.");
            string name = Encoding.ASCII.GetString(reader.ReadBytes(4));
            if (name.Any(c => !(c >= 'A' && c <= 'Z') && !(c >= '0' && c <= '9'))) throw new InvalidDataException("Invalid chunk identifier.");
            if(!names.Add(name)) throw new InvalidDataException("Duplicate FORM chunk identifier.");
            uint length = reader.ReadUInt32();
            long offset = stream.Position;
            if (length > stream.Length - offset) throw new InvalidDataException("Chunk exceeds FORM bounds.");
            if (name == "GEN8")
            {
                if (length < 2) throw new InvalidDataException("Invalid GEN8 chunk.");
                reader.ReadByte(); // UndertaleGeneralInfo.IsDebuggerDisabled
                bytecode = reader.ReadByte();
                stream.Position = offset;
            }
            using var hash = IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
            long remaining = length;
            while (remaining > 0)
            {
                int read = stream.Read(buffer, 0, (int)Math.Min(buffer.Length, remaining));
                if (read == 0) throw new EndOfStreamException();
                hash.AppendData(buffer, 0, read);
                remaining -= read;
            }
            chunks.Add(new(name, offset, length, Convert.ToHexString(hash.GetHashAndReset()).ToLowerInvariant()));
        }
        if (!bytecode.HasValue) throw new InvalidDataException("Missing GEN8 chunk.");
        stream.Position = 0;
        string sha = Convert.ToHexString(SHA256.HashData(stream)).ToLowerInvariant();
        stream.Position = 0;
        string md5 = Convert.ToHexString(MD5.HashData(stream)).ToLowerInvariant();
        return new(Path.GetFileName(path), stream.Length, sha, md5, bytecode.Value, chunks);
    }

    public static string StructuralHash(BuildIdentity identity) => Convert.ToHexString(SHA256.HashData(
        Encoding.UTF8.GetBytes(string.Join("\n", identity.Chunks.Select(c => $"{c.Name}:{c.Offset}:{c.Length}:{c.Sha256}"))))).ToLowerInvariant();

    public static IReadOnlyList<string> Diff(BuildIdentity before, BuildIdentity after)
    {
        List<string> changes = [];
        int count = Math.Max(before.Chunks.Count, after.Chunks.Count);
        for (int i = 0; i < count; i++)
        {
            var a = i < before.Chunks.Count ? before.Chunks[i] : null;
            var b = i < after.Chunks.Count ? after.Chunks[i] : null;
            if (a != b) changes.Add($"chunk[{i}]: {a?.Name ?? "absent"} -> {b?.Name ?? "absent"}; content/layout differs");
        }
        return changes;
    }
}

public static class CompatibilityRegistry
{
    public static readonly JsonSerializerOptions JsonOptions = new() { WriteIndented = true, PropertyNameCaseInsensitive = true };

    public static CompatibilityProfile[] Load(string path)
    {
        using var document = ProfileFields.Read(path);
        if (document.RootElement.ValueKind != JsonValueKind.Array) throw ProfileFields.Error(path, "$", "expected an array of compatibility profiles");
        var profiles = new List<CompatibilityProfile>();
        var ids = new HashSet<string>(StringComparer.Ordinal);
        foreach (var value in document.RootElement.EnumerateArray())
        {
            var row = new ProfileFields(path, $"$[{profiles.Count}]", value, StringComparer.OrdinalIgnoreCase,
                "Id", "Status", "Platform", "Architecture", "OriginalSize", "OriginalSha256", "OriginalMd5", "BytecodeVersion", "StructuralSha256",
                "PatchedSha256", "SteamBuildId", "SteamDepotId", "GameDataRelativePath", "ExecutableRelativePath", "ExecutableSha256", "SteamDepotManifestId");
            var profile = ReadProfile(row);
            if (!ids.Add(profile.Id)) throw row.Error("Id", $"duplicate profile id '{profile.Id}'");
            profiles.Add(profile);
        }
        return profiles.ToArray();
    }

    private static CompatibilityProfile ReadProfile(ProfileFields row)
    {
        const string sha = @"\A[0-9a-fA-F]{64}\z";
        const string shaDescription = "expected 64 hexadecimal digits";
        string? Optional(string name, string pattern, string description)
        {
            string? value = row.OptionalString(name);
            if (value is not null && !Regex.IsMatch(value, pattern, RegexOptions.CultureInvariant)) throw row.Error(name, description);
            return value;
        }
        string? RelativePath(string name)
        {
            string? value = row.OptionalString(name);
            if (value is not null && (value.Contains(':') || value.Any(char.IsControl) || value.Split('/', '\\').Any(part => part is "" or "." or "..")))
                throw row.Error(name, "expected a relative path with no empty, current or parent directory segments");
            return value;
        }
        string? SteamId(string name) => Optional(name, @"\A[1-9][0-9]*\z", "expected a positive decimal Steam identifier");

        string id = row.String("Id");
        string status = row.String("Status");
        if (status is not ("InspectedOnly" or "VerifiedPatch")) throw row.Error("Status", "expected InspectedOnly or VerifiedPatch");
        string platform = row.String("Platform");
        string architecture = row.String("Architecture");
        string? patched = Optional("PatchedSha256", sha, shaDescription);
        if (status == "VerifiedPatch" && patched is null) throw row.Error("PatchedSha256", "required for VerifiedPatch");
        string? executablePath = RelativePath("ExecutableRelativePath");
        string? executableHash = Optional("ExecutableSha256", sha, shaDescription);
        bool verifiedNative = status == "VerifiedPatch" && platform is "Windows" or "macOS" or "Linux";
        if (executableHash is null && (executablePath is not null || verifiedNative)) throw row.Error("ExecutableSha256", "required for an exact runner identity");
        if (executablePath is null && executableHash is not null) throw row.Error("ExecutableRelativePath", "required when ExecutableSha256 is specified");

        return new(id, status, platform, architecture, row.Integer("OriginalSize", 18, long.MaxValue),
            row.Pattern("OriginalSha256", sha, shaDescription), row.Pattern("OriginalMd5", @"\A[0-9a-fA-F]{32}\z", "expected 32 hexadecimal digits"),
            (byte)row.Integer("BytecodeVersion", 1, byte.MaxValue), row.Pattern("StructuralSha256", sha, shaDescription),
            patched, SteamId("SteamBuildId"), SteamId("SteamDepotId"), RelativePath("GameDataRelativePath"),
            executablePath, executableHash, SteamId("SteamDepotManifestId"));
    }

    public static CompatibilityProfile RequireVerified(BuildIdentity identity, IEnumerable<CompatibilityProfile> profiles, string platform, string architecture)
    {
        var matches = profiles.Where(p => p.Status == "VerifiedPatch" && p.Platform == platform && p.Architecture == architecture &&
            p.OriginalSize == identity.Size && Equal(p.OriginalSha256, identity.Sha256) && Equal(p.OriginalMd5, identity.Md5) &&
            p.BytecodeVersion == identity.BytecodeVersion && Equal(p.StructuralSha256, BuildInspector.StructuralHash(identity)) &&
            p.PatchedSha256?.Length == 64 &&
            (p.Platform is not ("Windows" or "macOS" or "Linux") || (p.ExecutableSha256?.Length == 64 && !string.IsNullOrWhiteSpace(p.ExecutableRelativePath)))).ToArray();
        return matches.Length == 1 ? matches[0] : throw new InvalidOperationException("Unknown, ambiguous, or unverified build; patching refused.");
    }
    public static bool Equal(string? a, string? b) => string.Equals(a, b, StringComparison.OrdinalIgnoreCase);
}
