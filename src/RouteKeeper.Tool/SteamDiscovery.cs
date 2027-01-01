using System.Text;

namespace RouteKeeper.Tool;

public sealed record SteamCandidate(string Directory, string DataPath, string? BuildId, string Status = "UnverifiedCandidate");

/// <summary>Read-only hints from conventional locations. Metadata is not compatibility evidence.</summary>
public static class SteamDiscovery
{
    // Parse only quoted key/value pairs, objects and line comments. Reject malformed
    // documents rather than extracting plausible metadata from a partial file.
    private sealed record Entry(string Key, string? Value, List<Entry>? Children);

    private static List<Entry>? Parse(string text)
    {
        int pos = 0;
        void Skip()
        {
            while (pos < text.Length)
            {
                if (char.IsWhiteSpace(text[pos])) { pos++; continue; }
                if (text[pos] == '/' && pos + 1 < text.Length && text[pos + 1] == '/')
                { pos += 2; while (pos < text.Length && text[pos] != '\n') pos++; continue; }
                break;
            }
        }
        string? Quoted()
        {
            Skip();
            if (pos >= text.Length || text[pos++] != '"') return null;
            var value = new StringBuilder();
            while (pos < text.Length)
            {
                char c = text[pos++];
                if (c == '"') return value.ToString();
                if (c == '\\' && pos < text.Length && (text[pos] == '\\' || text[pos] == '"')) c = text[pos++];
                value.Append(c);
            }
            return null;
        }
        List<Entry>? Object(bool nested, int depth)
        {
            if (depth > 32) return null;
            List<Entry> entries = [];
            while (true)
            {
                Skip();
                if (pos == text.Length) return nested ? null : entries;
                if (text[pos] == '}') { pos++; return nested ? entries : null; }
                string? key = Quoted();
                if (key is null) return null;
                Skip();
                if (pos < text.Length && text[pos] == '{')
                {
                    pos++;
                    var children = Object(true, depth + 1);
                    if (children is null) return null;
                    entries.Add(new(key, null, children));
                }
                else
                {
                    string? value = Quoted();
                    if (value is null) return null;
                    entries.Add(new(key, value, null));
                }
            }
        }
        return Object(false, 0);
    }

    private static IEnumerable<string> LibraryPaths(string text)
    {
        var document = Parse(text);
        var folders = document?.Where(e => e.Key.Equals("libraryfolders", StringComparison.OrdinalIgnoreCase) && e.Children is not null).ToList();
        if (folders?.Count != 1) yield break;
        foreach (var entry in folders[0].Children!)
        {
            if (!entry.Key.All(char.IsAsciiDigit) || entry.Key.Length == 0 || entry.Children is null) continue;
            var paths = entry.Children.Where(e => e.Key.Equals("path", StringComparison.OrdinalIgnoreCase) && e.Value is not null).ToList();
            if (paths.Count == 1 && !string.IsNullOrWhiteSpace(paths[0].Value)) yield return paths[0].Value!;
        }
    }

    private static string? BuildId(string text)
    {
        var states = Parse(text)?.Where(e => e.Key.Equals("AppState", StringComparison.OrdinalIgnoreCase) && e.Children is not null).ToList();
        if (states?.Count != 1) return null;
        var builds = states[0].Children!.Where(e => e.Key.Equals("buildid", StringComparison.OrdinalIgnoreCase)).ToList();
        string? value = builds.Count == 1 ? builds[0].Value : null;
        return !string.IsNullOrEmpty(value) && value.All(char.IsAsciiDigit) ? value : null;
    }

    public static IReadOnlyList<SteamCandidate> Discover(IEnumerable<string>? steamRoots = null)
    {
        string userHome = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
        steamRoots ??= new[]
        {
            Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFilesX86), "Steam"),
            Path.Combine(userHome, "Library", "Application Support", "Steam"),
            Path.Combine(userHome, ".local", "share", "Steam"),
            Path.Combine(userHome, ".steam", "steam"),
            Path.Combine(userHome, ".var", "app", "com.valvesoftware.Steam", ".local", "share", "Steam")
        };
        var libraries = new HashSet<string>(OperatingSystem.IsWindows() ? StringComparer.OrdinalIgnoreCase : StringComparer.Ordinal);
        foreach (string root in steamRoots)
        {
            libraries.Add(Path.GetFullPath(root));
            string config = Path.Combine(root, "steamapps", "libraryfolders.vdf");
            if (!File.Exists(config)) continue;
            foreach (string path in LibraryPaths(File.ReadAllText(config)))
            {
                try { if (Path.IsPathFullyQualified(path)) libraries.Add(Path.GetFullPath(path)); }
                catch (ArgumentException) { } // Ignore invalid metadata paths.
                catch (NotSupportedException) { }
            }
        }
        List<SteamCandidate> candidates = [];
        foreach (string library in libraries.OrderBy(path => path, StringComparer.Ordinal))
        {
            string app = Path.Combine(library, "steamapps");
            string manifest = Path.Combine(app, "appmanifest_391540.acf");
            string? build = File.Exists(manifest) ? BuildId(File.ReadAllText(manifest)) : null;
            string game = Path.Combine(app, "common", "Undertale");
            foreach (string relative in new[] { "data.win", "game.unx", "game.ios", Path.Combine("UNDERTALE.app", "Contents", "Resources", "game.ios") })
            {
                string data = Path.Combine(game, relative);
                if (File.Exists(data)) candidates.Add(new(game, data, string.IsNullOrEmpty(build) ? null : build));
            }
        }
        return candidates;
    }
}
