using System.Text.Json;
using System.Text.RegularExpressions;

namespace RouteKeeper.Core;

// Shared by the embedded-resource loader and synthetic fixtures.
internal sealed class LocaleDictionaries
{
    private static readonly Regex Placeholder = new(@"\{([a-z_]+)\}", RegexOptions.CultureInvariant);
    private readonly IReadOnlyDictionary<string, IReadOnlyDictionary<string, string>> dictionaries;

    internal LocaleDictionaries(IEnumerable<string> tags, Func<string, string> read)
    {
        var orderedTags = tags.Distinct(StringComparer.Ordinal).OrderBy(x => x, StringComparer.Ordinal).ToArray();
        var english = Parse("en", read("en"));
        var context = ParseContext(read("context"), english);
        var result = new Dictionary<string, IReadOnlyDictionary<string, string>>(StringComparer.Ordinal) { ["en"] = english };
        foreach (var tag in orderedTags.Where(x => x != "en"))
        {
            var entries = Parse(tag, read(tag));
            foreach (var (key, value) in entries.OrderBy(x => x.Key, StringComparer.Ordinal))
            {
                if (!english.TryGetValue(key, out var canonical))
                    throw Error(tag, key, "unknown key");
                if (string.IsNullOrWhiteSpace(value)) continue;
                var expected = Names(canonical);
                var actual = Names(value);
                var optional = context.TryGetValue(key, out var names) ? names : new HashSet<string>(StringComparer.Ordinal);
                if (actual.Except(expected).Any() || expected.Except(optional).Except(actual).Any() || HasInvalidBraces(value))
                    throw Error(tag, key, "placeholder mismatch");
            }
            result.Add(tag, entries);
        }
        dictionaries = result;
    }

    internal IEnumerable<string> Keys => dictionaries["en"].Keys.OrderBy(x => x, StringComparer.Ordinal);
    internal string Get(string id, string? tag)
    {
        if (!dictionaries["en"].TryGetValue(id, out var english)) throw new KeyNotFoundException("Unknown text ID " + id);
        return tag is not null && dictionaries.TryGetValue(tag, out var entries) && entries.TryGetValue(id, out var value) && !string.IsNullOrWhiteSpace(value) ? value : english;
    }

    private static HashSet<string> Names(string value) => Placeholder.Matches(value).Select(m => m.Groups[1].Value).ToHashSet(StringComparer.Ordinal);
    private static bool HasInvalidBraces(string value) => Placeholder.Replace(value, "").IndexOfAny(['{', '}']) >= 0;
    private static InvalidDataException Error(string tag, string key, string reason) => new($"{tag}.json: key '{key}': {reason}");
    private static JsonDocument Document(string tag, string json)
    {
        try { return JsonDocument.Parse(json); }
        catch (JsonException) { throw tag == "context" ? ContextError("invalid JSON") : Error(tag, "<root>", "invalid JSON"); }
    }
    private static IReadOnlyDictionary<string, string> Parse(string tag, string json)
    {
        using var doc = Document(tag, json);
        if (doc.RootElement.ValueKind != JsonValueKind.Object) throw Error(tag, "<root>", "expected object");
        var result = new Dictionary<string, string>(StringComparer.Ordinal);
        foreach (var item in doc.RootElement.EnumerateObject().OrderBy(x => x.Name, StringComparer.Ordinal))
        {
            if (item.Value.ValueKind != JsonValueKind.String) throw Error(tag, item.Name, "expected string");
            var value = item.Value.GetString()!;
            if (tag == "en" && (string.IsNullOrWhiteSpace(value) || HasInvalidBraces(value))) throw Error(tag, item.Name, "invalid canonical text");
            if (!result.TryAdd(item.Name, value)) throw Error(tag, item.Name, "duplicate key");
        }
        return result;
    }
    private static InvalidDataException ContextError(string reason) => new($"context.json: {reason}");

    private static void RejectDuplicateProperties(JsonElement element)
    {
        if (element.ValueKind == JsonValueKind.Object)
        {
            var names = new HashSet<string>(StringComparer.Ordinal);
            foreach (var property in element.EnumerateObject())
                if (!names.Add(property.Name)) throw ContextError("duplicate property");
            foreach (var property in element.EnumerateObject().OrderBy(x => x.Name, StringComparer.Ordinal))
                RejectDuplicateProperties(property.Value);
        }
        else if (element.ValueKind == JsonValueKind.Array)
            foreach (var child in element.EnumerateArray()) RejectDuplicateProperties(child);
    }

    private static Dictionary<string, HashSet<string>> ParseContext(string json, IReadOnlyDictionary<string, string> english)
    {
        using var doc = Document("context", json);
        if (doc.RootElement.ValueKind != JsonValueKind.Object) throw ContextError("expected object at root");
        RejectDuplicateProperties(doc.RootElement);
        var result = new Dictionary<string, HashSet<string>>(StringComparer.Ordinal);
        foreach (var item in doc.RootElement.EnumerateObject().OrderBy(x => x.Name, StringComparer.Ordinal))
        {
            if (!english.ContainsKey(item.Name)) throw ContextError("unknown text key");
            if (item.Value.ValueKind != JsonValueKind.Object) throw ContextError("expected metadata object");
            foreach (var field in item.Value.EnumerateObject().OrderBy(x => x.Name, StringComparer.Ordinal))
            {
                switch (field.Name)
                {
                    case "optionalPlaceholders":
                    case "placeholders":
                        if (field.Value.ValueKind != JsonValueKind.Array ||
                            field.Value.EnumerateArray().Any(x => x.ValueKind != JsonValueKind.String))
                            throw ContextError(field.Name + " must be an array of strings");
                        if (field.Name == "optionalPlaceholders")
                            result.Add(item.Name, field.Value.EnumerateArray().Select(x => x.GetString()!).ToHashSet(StringComparer.Ordinal));
                        break;
                    case "context":
                    case "layout":
                    case "spoilers":
                        if (field.Value.ValueKind != JsonValueKind.String) throw ContextError(field.Name + " must be a string");
                        break;
                    default:
                        throw ContextError("unknown metadata key");
                }
            }
        }
        return result;
    }
}
