using System.Globalization;
using System.Security.Cryptography;
using System.Text.Json;
using System.Text.RegularExpressions;
using RouteKeeper.Core;

internal static class GoldenRouteReplay
{
    private const string ExpectedSha256 = "27A1F712618411CBE3A4598AC2E09D4C8A792886CE7393BC6A18DE7CD425759F";
    private const string MurderStageResource = "gml_Script_scr_murderlv";

    private sealed record Region(int CounterFlag, int Quota);
    private sealed record Checkpoint(string[] Events, KeyValuePair<int, int>[] Flags,
        KeyValuePair<string, int?>[] Facts, RouteStatus Status, string[] Objectives);

    public static void Verify()
    {
        string path = Path.Combine(AppContext.BaseDirectory, "profiles", "bindings.json");
        using var profile = JsonDocument.Parse(File.ReadAllBytes(path));
        var bindings = profile.RootElement.GetProperty("Bindings");
        var markers = profile.RootElement.GetProperty("Evidence").EnumerateArray()
            .Single(entry => entry.GetProperty("Resource").GetString() == MurderStageResource)
            .GetProperty("Markers");

        var ruins = ReadRegion(bindings, markers, "kills_ruins");
        var snowdin = ReadRegion(bindings, markers, "kills_snowdin");
        var waterfall = ReadRegion(bindings, markers, "kills_waterfall");
        var hotland = ReadRegion(bindings, markers, "kills_hotland_core");
        var model = new GenocideTransitionModel();
        var trace = new List<Checkpoint>();
        int eventsCaptured = 0;

        void Capture()
        {
            var state = model.Snapshot(sold: false);
            var result = RouteEvaluator.Evaluate(RouteId.Genocide, state);
            var events = model.Events;
            trace.Add(new Checkpoint(events.Skip(eventsCaptured).ToArray(),
                model.Flags.OrderBy(flag => flag.Key).ToArray(),
                state.Facts.OrderBy(fact => fact.Key, StringComparer.Ordinal).ToArray(),
                result.Status, result.Objectives.Select(objective => objective.Fact).ToArray()));
            eventsCaptured = events.Count;
        }

        void Apply(Action transition)
        {
            transition();
            Capture();
        }

        void Ordinary(int count)
        {
            for (int encounter = 0; encounter < count; encounter++)
                Apply(() => model.Ordinary(1));
        }

        void CheckMilestone(Region region, int expectedKills, int expectedStage)
        {
            int actualKills = model.Flags.GetValueOrDefault(region.CounterFlag);
            if (actualKills != expectedKills || model.Stage != expectedStage)
                throw new InvalidOperationException($"Flag {region.CounterFlag}: expected {expectedKills} kills at stage {expectedStage}, got {actualKills} kills at stage {model.Stage}.");
        }

        Capture();
        Ordinary(ruins.Quota - 1); // Toriel supplies the final Ruins kill.
        Apply(model.Toriel);
        CheckMilestone(ruins, ruins.Quota, 2);

        Apply(() => model.Unique(52, 2, 1, "Doggo"));
        Apply(() => model.Unique(53, 3, 2, "Dogi"));
        Apply(() => model.Unique(54, 4, 1, "GreaterDog"));
        Apply(() => model.Unique(57, 5, 1, "Snowdrake"));
        Ordinary(snowdin.Quota - model.Flags[snowdin.CounterFlag]);
        Apply(model.Papyrus);
        CheckMilestone(snowdin, snowdin.Quota + 1, 8);

        Apply(() => model.Unique(81, 8, 1, "Shyren"));
        Apply(() => model.Unique(252, 9, 1, "GladDummy"));
        Ordinary(waterfall.Quota - model.Flags[waterfall.CounterFlag]);
        Apply(model.Undying);
        CheckMilestone(waterfall, waterfall.Quota + 1, 12);

        Apply(() => model.Unique(402, 12, 2, "RoyalGuards"));
        Apply(() => model.Unique(397, 13, 1, "Muffet"));
        Ordinary(hotland.Quota - model.Flags[hotland.CounterFlag]);
        CheckMilestone(hotland, hotland.Quota, 15);
        Apply(model.Neo);
        CheckMilestone(hotland, hotland.Quota, 16);
        Apply(model.Settle);
        CheckMilestone(hotland, hotland.Quota + 1, 16);
        Apply(model.Sans);

        var final = model.Snapshot(sold: false);
        int expectedTotal = ruins.Quota + snowdin.Quota + waterfall.Quota + hotland.Quota + 3;
        if (final["kills_total"] != expectedTotal || final["experience"] != 99999 || trace[^1].Status != RouteStatus.ON_TRACK)
            throw new InvalidOperationException($"Expected a completed Genocide witness with {expectedTotal} kills and Sans defeated.");

        // Hash UTF-8 JSON with fixed property order, ordinal fact keys and numeric flag IDs.
        // Capture only newly emitted events and stable objective IDs at every boundary.
        string actual = Convert.ToHexString(SHA256.HashData(JsonSerializer.SerializeToUtf8Bytes(trace)));
        if (!string.Equals(ExpectedSha256, actual, StringComparison.Ordinal))
            throw new InvalidOperationException($"Expected Genocide trace SHA-256 {ExpectedSha256}, got {actual} ({trace.Count} checkpoints).");
    }

    private static Region ReadRegion(JsonElement bindings, JsonElement markers, string fact)
    {
        var binding = bindings.EnumerateArray().Single(entry => entry.GetProperty("Fact").GetString() == fact);
        string expression = binding.GetProperty("Expression").GetString()!;
        var match = Regex.Match(expression, @"\Aglobal\.flag\[([0-9]+)\]\z", RegexOptions.CultureInvariant);
        if (!match.Success || binding.GetProperty("EvidenceResource").GetString() != MurderStageResource)
            throw new InvalidOperationException($"profiles/bindings.json: {fact} must bind a regional flag verified by {MurderStageResource}.");

        string prefix = expression + " >= ";
        string? marker = markers.EnumerateArray().Select(entry => entry.GetString())
            .SingleOrDefault(entry => entry?.StartsWith(prefix, StringComparison.Ordinal) == true);
        if (marker is null || !int.TryParse(marker.AsSpan(prefix.Length), NumberStyles.None, CultureInfo.InvariantCulture, out int quota) || quota <= 0)
            throw new InvalidOperationException($"profiles/bindings.json: {fact} is missing its positive quota in {MurderStageResource} markers.");

        int flag = int.Parse(match.Groups[1].Value, CultureInfo.InvariantCulture);
        return new Region(flag, quota);
    }
}
