#nullable enable
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Text.RegularExpressions;

internal sealed class ProfileFields
{
    private readonly Dictionary<string, JsonElement> fields;
    private readonly string file;
    private readonly string location;

    internal ProfileFields(string file, string location, JsonElement value, StringComparer comparer, params string[] allowed)
    {
        this.file = file;
        this.location = location;
        if (value.ValueKind != JsonValueKind.Object) throw Error("", "expected an object");
        fields = new Dictionary<string, JsonElement>(comparer);
        foreach (var property in value.EnumerateObject())
        {
            if (!allowed.Contains(property.Name, comparer)) throw Error(property.Name, "unknown field");
            if (!fields.TryAdd(property.Name, property.Value)) throw Error(property.Name, "duplicate field");
        }
    }

    internal static JsonDocument Read(string file)
    {
        try
        {
            using var input = File.OpenRead(file);
            return JsonDocument.Parse(input);
        }
        catch (JsonException ex)
        {
            throw new InvalidDataException($"Invalid profile '{file}': malformed JSON at line {ex.LineNumber + 1}, byte {ex.BytePositionInLine + 1}.", ex);
        }
    }

    internal InvalidDataException Error(string name, string reason) => Error(file, name.Length == 0 ? location : location + "." + name, reason);

    internal static InvalidDataException Error(string file, string location, string reason) =>
        new InvalidDataException($"Invalid profile '{file}' at {location}: {reason}.");

    internal JsonElement Required(string name) => fields.TryGetValue(name, out var value) ? value : throw Error(name, "missing required field");

    internal string String(string name) => ReadString(name, Required(name));

    internal string? OptionalString(string name) => fields.TryGetValue(name, out var value) && value.ValueKind != JsonValueKind.Null
        ? ReadString(name, value) : null;

    private string ReadString(string name, JsonElement value) =>
        value.ValueKind == JsonValueKind.String && value.GetString() is string text && !string.IsNullOrWhiteSpace(text)
            ? text : throw Error(name, "expected a non-empty string");

    internal long Integer(string name, long min, long max)
    {
        var value = Required(name);
        if (value.ValueKind != JsonValueKind.Number || !value.TryGetInt64(out long number) || number < min || number > max)
            throw Error(name, $"expected an integer from {min} through {max}");
        return number;
    }

    internal string Pattern(string name, string pattern, string description)
    {
        string value = String(name);
        if (!Regex.IsMatch(value, pattern, RegexOptions.CultureInvariant)) throw Error(name, description);
        return value;
    }

    internal JsonElement.ArrayEnumerator Array(string name, bool nonempty = true)
    {
        var value = Required(name);
        if (value.ValueKind != JsonValueKind.Array || (nonempty && value.GetArrayLength() == 0))
            throw Error(name, nonempty ? "expected a non-empty array" : "expected an array");
        return value.EnumerateArray();
    }
}

// Shared by the source builder and direct UndertaleModCli patch scripts.
internal static class RouteBindingProfile
{
    private const string Hash = @"\A[0-9a-f]{64}\z";
    private const string Identifier = @"\A[A-Za-z_][A-Za-z0-9_]*\z";
    private static readonly string[] RequiredFacts =
    {
        "experience", "level", "kills_total", "plot10", "toriel_alive", "papyrus_alive", "undyne_alive", "mettaton_alive",
        "toriel_resolved", "papyrus_resolved", "undyne_resolved", "mettaton_resolved", "water_opportunity_missed",
        "papyrus_friendship", "undyne_friendship", "alphys_friendship", "true_lab_completed", "barrier_broken", "kills_ruins",
        "kills_snowdin", "kills_waterfall", "kills_hotland_core", "genocide_stage", "genocide_aborted", "sans_defeated",
        "snowdrake_lost", "lesser_dog_state", "prior_neutral_completion", "soul_sold", "world_erased", "water_opportunity_active",
        "save_exists", "equipped_armor", "healing_items_used"
    };
    private static readonly string[] Domains =
    {
        "nonnegative int", "1..20", "nonnegative integer tenths", "boolean", "0..16; debug override becomes -1",
        "0 not killed,1 killed,2 extended interaction"
    };

    internal static JsonDocument Read(string file, string inputSha256, int bytecodeVersion)
    {
        var document = ProfileFields.Read(file);
        try
        {
            Validate(file, document.RootElement, inputSha256, bytecodeVersion);
            return document;
        }
        catch
        {
            document.Dispose();
            throw;
        }
    }

    private static void Validate(string file, JsonElement value, string inputSha256, int bytecodeVersion)
    {
        var root = new ProfileFields(file, "$", value, StringComparer.Ordinal, "ExpectedInputSha256", "BytecodeVersion",
            "Bindings", "Evidence", "RequiredRooms", "RequiredObjectParents", "RequiredObjectEvents", "RequiredRoomObjects", "RequiredEmptyEventObjects");
        if (root.Pattern("ExpectedInputSha256", Hash, "expected 64 lowercase hexadecimal digits") != inputSha256)
            throw root.Error("ExpectedInputSha256", "does not match the selected original input's SHA-256");
        if (root.Integer("BytecodeVersion", 1, byte.MaxValue) != bytecodeVersion)
            throw root.Error("BytecodeVersion", "does not match the selected original input's bytecode version");

        IEnumerable<ProfileFields> Rows(string field, params string[] keys) => root.Array(field).Select((row, index) =>
            new ProfileFields(file, $"$.{field}[{index}]", row, StringComparer.Ordinal, keys));

        string Name(ProfileFields row, string field) => row.Pattern(field, Identifier, "expected a GameMaker identifier");

        var resources = new HashSet<string>(StringComparer.Ordinal);
        foreach (var row in Rows("Evidence", "Resource", "DecompilerSha256", "Markers"))
        {
            if (!resources.Add(Name(row, "Resource"))) throw row.Error("Resource", "duplicate evidence resource");
            row.Pattern("DecompilerSha256", Hash, "expected 64 lowercase hexadecimal digits");
            var markers = new HashSet<string>(StringComparer.Ordinal);
            foreach (var marker in row.Array("Markers", nonempty: false))
                if (marker.ValueKind != JsonValueKind.String || string.IsNullOrWhiteSpace(marker.GetString()) || !markers.Add(marker.GetString()!))
                    throw row.Error("Markers", "expected distinct non-empty strings");
        }

        var facts = new HashSet<string>(StringComparer.Ordinal);
        foreach (var row in Rows("Bindings", "Fact", "Expression", "Domain", "EvidenceResource"))
        {
            string fact = Name(row, "Fact");
            if (!facts.Add(fact)) throw row.Error("Fact", "duplicate bound fact");
            if (!Domains.Contains(row.String("Domain"), StringComparer.Ordinal)) throw row.Error("Domain", "unsupported fact domain");
            row.String("Expression");
            string resource = Name(row, "EvidenceResource");
            if (!resources.Contains(resource)) throw row.Error("EvidenceResource", $"'{resource}' does not name a declared evidence resource");
        }
        var missing = RequiredFacts.Where(fact => !facts.Contains(fact)).ToArray();
        if (missing.Length > 0) throw root.Error("Bindings", "missing required facts: " + string.Join(", ", missing));

        var rooms = new HashSet<string>(StringComparer.Ordinal);
        var indices = new HashSet<long>();
        foreach (var row in Rows("RequiredRooms", "Resource", "Index"))
        {
            if (!rooms.Add(Name(row, "Resource"))) throw row.Error("Resource", "duplicate room resource");
            if (!indices.Add(row.Integer("Index", 0, int.MaxValue))) throw row.Error("Index", "duplicate room index");
        }
        foreach (string room in new[] { "room_tundra1", "room_water1", "room_fire1", "room_castle_front", "room_castle_trueexit" })
            if (!rooms.Contains(room)) throw root.Error("RequiredRooms", $"missing region boundary '{room}'");

        var parents = new HashSet<string>(StringComparer.Ordinal);
        foreach (var row in Rows("RequiredObjectParents", "Object", "Parent"))
        {
            string child = Name(row, "Object");
            if (!parents.Add(child)) throw row.Error("Object", "duplicate object inheritance entry");
            if (Name(row, "Parent") == child) throw row.Error("Parent", "an object cannot inherit from itself");
        }

        var events = new HashSet<string>(StringComparer.Ordinal);
        foreach (var row in Rows("RequiredObjectEvents", "Object", "Code"))
        {
            Name(row, "Object");
            string code = Name(row, "Code");
            if (!events.Add(code)) throw row.Error("Code", "duplicate object event entry");
            if (!resources.Contains(code)) throw row.Error("Code", $"'{code}' does not name a declared evidence resource");
        }

        var placements = new HashSet<(string, string)>();
        foreach (var row in Rows("RequiredRoomObjects", "Room", "Object"))
        {
            string room = Name(row, "Room");
            if (!rooms.Contains(room)) throw row.Error("Room", $"'{room}' does not name a declared required room");
            if (!placements.Add((room, Name(row, "Object")))) throw row.Error("Object", "duplicate room placement entry");
        }

        var emptyEvents = new HashSet<string>(StringComparer.Ordinal);
        foreach (var entry in root.Array("RequiredEmptyEventObjects"))
            if (entry.ValueKind != JsonValueKind.String || !Regex.IsMatch(entry.GetString()!, Identifier) || !emptyEvents.Add(entry.GetString()!))
                throw root.Error("RequiredEmptyEventObjects", "expected distinct GameMaker identifiers");
    }
}
