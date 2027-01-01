using RouteKeeper.Core;

internal static class ExhaustiveContract
{
    private static readonly string[] Bosses = ["toriel", "papyrus", "undyne", "mettaton"];
    private static void Check(bool condition, string context)
    {
        if (!condition) throw new Exception("Neutral contract: " + context);
    }
    private static GameState With(GameState state, string key, int? value) =>
        new(new Dictionary<string, int?>(state.Facts) { [key] = value });
    private static GameState State(NeutralTarget target)
    {
        var facts = new Dictionary<string, int?> {
            ["hard_mode"] = 0, ["world_erased"] = 0, ["true_lab_completed"] = 0,
            ["kills"] = target.MinimumKills, ["murder_level"] = target.Id == NeutralEnding.Alphys ? 12 : 0,
            ["neutral_undyne_friendship"] = NeutralCatalog.FriendshipMinimum((int)target.Id),
            ["water_opportunity_missed"] = 0
        };
        int?[] deaths = [target.TorielDead, target.PapyrusDead, target.UndyneDead, target.MettatonDead];
        for (int i = 0; i < Bosses.Length; i++) {
            facts["neutral_" + Bosses[i] + "_dead"] = deaths[i] ?? 0;
            facts[Bosses[i] + "_resolved"] = 1;
        }
        return new(facts);
    }
    private static RouteStatus Status(int id, GameState state)
    {
        var status = NeutralCatalog.Evaluate(id, state).Status;
        foreach (var spoiler in Enum.GetValues<SpoilerLevel>())
            foreach (var language in Enum.GetValues<Language>())
                Check(NeutralCatalog.Evaluate(id, state, spoiler, language).Status == status, $"target {id} status varies with language/spoiler");
        return status;
    }
    public static void Run()
    {
        Check(NeutralCatalog.Targets.Select(t => (int)t.Id).SequenceEqual(Enumerable.Range(0, 19)), "target IDs");
        foreach (var target in NeutralCatalog.Targets) {
            int id = (int)target.Id;
            var state = State(target);
            Check(NeutralCatalog.Evaluate(id, state).Status == RouteStatus.ON_TRACK, $"target {id} baseline");
            foreach (var spoiler in Enum.GetValues<SpoilerLevel>())
                foreach (var language in Enum.GetValues<Language>())
                    Check(NeutralCatalog.Evaluate(id, state, spoiler, language).Status == RouteStatus.ON_TRACK, $"target {id} language/spoiler");
            foreach (string fact in new[] { "hard_mode", "world_erased", "true_lab_completed", "murder_level", "kills" })
                foreach (int? value in new int?[] { null, -1, FactDomains.Maximum(fact) == int.MaxValue ? null : FactDomains.Maximum(fact) + 1 })
                    Check(Status(id, With(state, fact, value)) == RouteStatus.UNKNOWN, $"target {id} unknown {fact}={value}");
            int?[] expected = [target.TorielDead, target.PapyrusDead, target.UndyneDead, target.MettatonDead];
            for (int i = 0; i < Bosses.Length; i++) {
                if (expected[i] is not int death) continue;
                string fact = "neutral_" + Bosses[i] + "_dead";
                foreach (int? value in new int?[] { null, -1, 2 })
                    Check(Status(id, With(state, fact, value)) == RouteStatus.UNKNOWN, $"target {id} unknown {fact}={value}");
                Check(Status(id, With(state, fact, 1 - death)) == RouteStatus.BLOCKED, $"target {id} irreversible {fact}");
            }
            int minimum = id == 1 ? 4 : id is 4 or 5 ? 1 : 0;
            Check(NeutralCatalog.FriendshipMinimum(id) == minimum, $"target {id} friendship minimum");
            foreach (int friendship in new[] { -1, 0, minimum - 1, minimum, minimum + 1 }.Distinct()) {
                var actual = Status(id, With(state, "neutral_undyne_friendship", friendship));
                var expectedStatus = id is >= 1 and <= 5 && friendship < 0 ? RouteStatus.UNKNOWN :
                    id == 1 && friendship < 4 ? RouteStatus.ACTION_REQUIRED :
                    id is 4 or 5 && friendship == 0 || id == 3 && friendship > 0 ? RouteStatus.BLOCKED : RouteStatus.ON_TRACK;
                Check(actual == expectedStatus, $"target {id} friendship={friendship}: {actual} != {expectedStatus}");
            }
        }
        Classification(); Goals(); Emitters();
        Console.WriteLine("PASS exhaustive Neutral catalog contract");
    }
    private static void Classification()
    {
        var bits = NeutralCatalog.ModifierRules.Select(r => r.Bit).ToArray();
        Check(bits.SequenceEqual(bits.Order()) && bits.Distinct().Count() == bits.Length && bits.All(b => b > 0 && (b & (b - 1)) == 0), "modifier bit ordering");
        foreach (int deaths in Enumerable.Range(0, 16))
        foreach (int kills in new[] { 0, 1, 4, 5, 9, 10, 19, 20 })
        foreach (int stage in new[] { 0, 11, 12, 15, 16 })
        foreach (int friendship in new[] { 0, 1, 3, 4, 5 })
        foreach (int flags in Enumerable.Range(0, 8)) {
            var s = State(NeutralCatalog.Get(0));
            for (int i = 0; i < 4; i++) s = With(s, "neutral_" + Bosses[i] + "_dead", (deaths >> i) & 1);
            s = With(With(With(s, "kills", kills), "murder_level", stage), "neutral_undyne_friendship", friendship);
            s = With(With(With(s, "prior_neutral_completion", flags & 1), "soul_sold", (flags >> 1) & 1), "true_lab_completed", (flags >> 2) & 1);
            s = With(With(With(With(With(s, "neutral_alphys_friendship", 10), "snowman_piece_carried", 1), "save_exists", 0), "equipped_armor", 4), "healing_items_used", 0);
            s = With(s, "level", 1);
            var result = NeutralCatalog.Classify(s);
            Check(NeutralCatalog.Targets.Any(t => t.Id == result.Ending), $"classification target {deaths}/{kills}/{stage}/{friendship}/{flags}");
            var selectedBits = result.Modifiers.Select(id => NeutralCatalog.ModifierRules.Single(r => r.Id == id).Bit).ToArray();
            Check(selectedBits.SequenceEqual(selectedBits.Order()) && result.ModifierMask == selectedBits.Aggregate(0, (a,b) => a | b), "classification modifier order/mask");
            var baseline = NeutralCatalog.Classify(With(With(With(s, "prior_neutral_completion", 0), "soul_sold", 0), "true_lab_completed", 0));
            Check(result.Ending == baseline.Ending && result.OriginalBranch == baseline.OriginalBranch && result.Modifiers.SequenceEqual(baseline.Modifiers), "unrelated history changes classification");
            Check(NeutralCatalog.OpeningSlotSources(s).Count == 7, "opening slot count");
        }
        foreach (string fact in Bosses.Select(b => "neutral_" + b + "_dead").Concat(new[] { "kills", "murder_level", "neutral_undyne_friendship" })) {
            try { NeutralCatalog.Classify(With(State(NeutralCatalog.Get(0)), fact, null)); throw new Exception("classification accepted missing " + fact); }
            catch (InvalidOperationException) { }
        }
    }
    private static void Goals()
    {
        int[,] outcomes = { {0,0,0,0}, {1,1,1,1}, {1,0,1,1}, {1,0,1,-1}, {0,1,0,0}, {0,1,0,0}, {0,1,0,0}, {0,1,0,0}, {0,1,0,0} };
        for (int goal = 0; goal <= 8; goal++) {
            for (int enemy = 0; enemy <= 5; enemy++)
                Check(NeutralGoals.BossOutcome(goal, enemy) == (enemy is >= 1 and <= 4 ? outcomes[goal, enemy-1] : 0), $"boss outcome {goal}/{enemy}");
            foreach (var target in NeutralCatalog.Targets) {
                var s = State(target);
                var a = NeutralGoals.Evaluate(goal, (int)target.Id, s, Language.English);
                var b = NeutralGoals.Evaluate(goal, (int)target.Id, s, Language.Korean);
                Check(a.Status == b.Status, $"goal language {goal}/{target.Id}");
                if (!NeutralGoals.Get(goal).CompatibleTargets.Contains((int)target.Id)) Check(a.Status == RouteStatus.BLOCKED, $"goal compatibility {goal}/{target.Id}");
            }
        }
        var statuses = new[] { RouteStatus.ON_TRACK, RouteStatus.ACTION_REQUIRED, RouteStatus.UNKNOWN, RouteStatus.BLOCKED };
        for (int a = 0; a < statuses.Length; a++) for (int b = 0; b < statuses.Length; b++) {
            var basis = new Evaluation(statuses[a], [new("base", "base")], ["base"], true);
            var goal = new Evaluation(statuses[b], [new("goal", "goal")], ["goal"], true);
            var merged = NeutralGoals.Merge(basis, goal);
            Check(merged.Status == statuses[Math.Max(a,b)] && merged.Reasons.SequenceEqual(new[] { "base", "goal" }), $"merge {a}/{b}");
            Check(merged.Objectives[0].Fact == (a == 3 && b != 3 ? "base" : "goal"), $"merge objective {a}/{b}");
        }
    }
    private static void Emitters()
    {
        var outputs = new Dictionary<string, Func<string>> {
            ["greeting_label.gml"] = NeutralGoals.EmitLabels, ["greeting_evaluate.gml"] = () => NeutralGoals.EmitEvaluation(),
            ["greeting_protect.gml"] = NeutralGoals.EmitProtection, ["neutral_label.gml"] = NeutralGmlEmitter.EmitLabels,
            ["neutral_modifiers.gml"] = NeutralGmlEmitter.EmitModifiers, ["neutral_classify.gml"] = NeutralGmlEmitter.EmitClassifier,
            ["neutral_evaluate.gml"] = NeutralGmlEmitter.EmitEvaluator, ["neutral_protect.gml"] = NeutralGmlEmitter.EmitProtection
        };
        var root = new DirectoryInfo(AppContext.BaseDirectory);
        while (root != null && !Directory.Exists(Path.Combine(root.FullName, "integration", "gml"))) root = root.Parent;
        Check(root != null, "repository root for GML fixtures");
        foreach (var (file, emit) in outputs) {
            var source = emit();
            Check(source == emit(), $"deterministic {file}");
            Check(source.Replace("\r\n", "\n") == File.ReadAllText(Path.Combine(root!.FullName, "integration", "gml", file)).Replace("\r\n", "\n"), $"checked-in {file}");
        }
    }
}
