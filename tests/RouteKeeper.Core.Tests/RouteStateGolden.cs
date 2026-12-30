using System.Text;
using System.Text.Json;
using RouteKeeper.Core;

// These source-bounded models take no clock or RNG inputs: combat outcomes are
// explicit script inputs, not simulated encounters. Reset creates a fresh model.
static class RouteStateGolden
{
    static readonly string Pathname = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory,
        "../../../../../tests/golden/route-state.json"));

    public static void Verify()
    {
        var run = new RunTransitionModel();
        var genocide = new GenocideTransitionModel();
        var snapshots = new List<object>();
        void Capture(string step)
        {
            var state = run.Snapshot();
            var evaluation = RouteEvaluator.Evaluate(RouteId.TruePacifist, state);
            snapshots.Add(new {
                step,
                facts = new SortedDictionary<string, int?>(state.Facts.ToDictionary(x => x.Key, x => x.Value), StringComparer.Ordinal),
                status = evaluation.Status.ToString(),
                genocideFacts = new SortedDictionary<string, int?>(genocide.Snapshot(false).Facts.ToDictionary(x => x.Key, x => x.Value), StringComparer.Ordinal),
                genocideFlags = new SortedDictionary<int, int>(genocide.Flags.ToDictionary(x => x.Key, x => x.Value))
            });
        }
        Capture("fresh");
        run.KillOrdinary(); Capture("kill ordinary");
        run.ResolveBoss(false); Capture("spare Toriel");
        run = new RunTransitionModel(); genocide = new GenocideTransitionModel(); Capture("reset");
        genocide.Ordinary(1); Capture("genocide kill 1");
        genocide.Ordinary(19); Capture("genocide quota reached");
        // Settle with no pending kills is a real repeated no-op on the snapshot.
        genocide.Settle(); Capture("no-op 1");
        genocide.Settle(); Capture("no-op 2");

        string actual = JsonSerializer.Serialize(snapshots, new JsonSerializerOptions { WriteIndented = true }).Replace("\r\n", "\n") + "\n";
        if (Environment.GetEnvironmentVariable("UPDATE_GOLDEN") == "1") {
            File.WriteAllText(Pathname, actual, new UTF8Encoding(false));
            return;
        }
        string expected = File.ReadAllText(Pathname).Replace("\r\n", "\n");
        if (expected != actual) throw new InvalidOperationException("Route state golden mismatch:\n" + Diff(expected, actual));
    }

    // A single unified hunk with LCS preserves useful context and line numbers.
    static string Diff(string expected, string actual)
    {
        var a = expected.TrimEnd('\n').Split('\n');
        var b = actual.TrimEnd('\n').Split('\n');
        var lengths = new int[a.Length + 1, b.Length + 1];
        for (int i = a.Length - 1; i >= 0; i--)
            for (int j = b.Length - 1; j >= 0; j--)
                lengths[i, j] = a[i] == b[j] ? lengths[i + 1, j + 1] + 1 : Math.Max(lengths[i + 1, j], lengths[i, j + 1]);
        var diff = new StringBuilder($"--- expected/route-state.json\n+++ actual/route-state.json\n@@ -1,{a.Length} +1,{b.Length} @@\n");
        int x = 0, y = 0;
        while (x < a.Length || y < b.Length) {
            if (x < a.Length && y < b.Length && a[x] == b[y]) { diff.Append(' ').AppendLine(a[x]); x++; y++; }
            else if (x < a.Length && (y == b.Length || lengths[x + 1, y] >= lengths[x, y + 1])) diff.Append('-').AppendLine(a[x++]);
            else diff.Append('+').AppendLine(b[y++]);
        }
        return diff.ToString();
    }
}
