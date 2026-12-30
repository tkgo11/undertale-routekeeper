using RouteKeeper.Core;

static class GuardAndPlannerContract
{
    public static void Run(Action<string, Action> check)
    {
        static void Assert(bool value, string message = "Assertion failed") { if (!value) throw new Exception(message); }
        static GameState With(GameState state, string key, int? value) => new(new Dictionary<string, int?>(state.Facts) { [key] = value });
        static GameState Candidate() => new(RouteCatalog.Get(RouteId.TruePacifist).Requirements.ToDictionary(r => r.Fact, r => (int?)r.Expected)
            .Concat(new Dictionary<string, int?> { ["papyrus_hangout_available"] = 1, ["undyne_hangout_available"] = 1, ["alphys_date_available"] = 1, ["true_lab_available"] = 1, ["mettaton_defeated"] = 1, ["epilogue_resolved"] = 0 }).ToDictionary(x => x.Key, x => x.Value));

        foreach (var comparison in Enum.GetValues<Comparison>())
        foreach (var value in new int?[] { null, -1, 1, 2, 3, int.MaxValue })
        foreach (var guard in new int?[] { null, -1, 0, 1, 2, 17 })
        foreach (var minimum in new[] { -1, 0, 1, 2 })
        {
            var c = comparison; var v = value; var g = guard; var min = minimum;
            check($"guard {c} fact={v?.ToString() ?? "null"} guard={g?.ToString() ?? "null"} minimum={min}", () => {
                var requirement = new Requirement("area", 2, true, "", "", c, "genocide_stage", min);
                int? validFact = v is >= 0 and <= 4 ? v : null;
                int? validGuard = g is >= 0 and <= 16 ? g : null;
                bool? expected = validGuard is null ? null : validGuard < min ? true : validFact is null ? null : c switch {
                    Comparison.Equal => validFact == 2, Comparison.AtLeast => validFact >= 2, _ => validFact <= 2 };
                Assert(requirement.IsMet(GameState.From(("area", v), ("genocide_stage", g))) == expected);
            });
        }
        check("Unguarded comparison boundaries and unknown values", () => {
            foreach (var comparison in Enum.GetValues<Comparison>())
            foreach (var value in new int?[] { null, -1, 1, 2, 3, 5 }) {
                var r = new Requirement("area", 2, false, "", "", comparison);
                bool? expected = value is null or < 0 or > 4 ? null : comparison switch {
                    Comparison.Equal => value == 2, Comparison.AtLeast => value >= 2, _ => value <= 2 };
                Assert(r.IsMet(GameState.From(("area", value))) == expected);
            }
        });
        check("Fact domains and indexer bounds", () => {
            foreach (var (fact, max) in new[] { ("papyrus_alive", 1), ("area", 4), ("genocide_stage", 16), ("murder_level", 16), ("experience", int.MaxValue), ("unlisted", int.MaxValue) }) {
                Assert(FactDomains.Maximum(fact) == max, fact);
                foreach (var value in new int?[] { null, -1, 0, max, max == int.MaxValue ? null : max + 1 }) {
                    var expected = value is >= 0 && value <= max ? value : null;
                    Assert(GameState.From((fact, value))[fact] == expected, fact);
                }
            }
            Assert(GameState.From()["missing"] is null);
        });
        check("Route catalog validates every route", () => {
            foreach (var route in Enum.GetValues<RouteId>()) Assert(RouteCatalog.Get(route).Id == route);
            try { RouteCatalog.Get((RouteId)(-1)); throw new Exception("Invalid route accepted"); } catch (ArgumentOutOfRangeException) { }
        });
        check("Evaluation precedence and unknown versus blocked", () => {
            var state = Candidate();
            Assert(RouteEvaluator.Evaluate(RouteId.TruePacifist, state).Status == RouteStatus.ON_TRACK);
            state = With(state, "papyrus_friendship", 0);
            Assert(RouteEvaluator.Evaluate(RouteId.TruePacifist, state).Status == RouteStatus.ACTION_REQUIRED);
            state = With(state, "undyne_alive", null);
            Assert(RouteEvaluator.Evaluate(RouteId.TruePacifist, state).Status == RouteStatus.UNKNOWN);
            state = With(state, "experience", 1);
            var result = RouteEvaluator.Evaluate(RouteId.TruePacifist, state);
            Assert(result.Status == RouteStatus.BLOCKED && result.Reasons.Contains("invalidated:experience") && result.Reasons.Contains("unobserved:undyne_alive"));
        });
        check("Genocide progress handles invalid stage and Sans", () => {
            foreach (var route in new[] { RouteId.Genocide, RouteId.SoullessGenocide })
            foreach (var (stage, sans, met) in new (int?, int?, int)[] { (0, 0, 0), (16, 0, 16), (16, 1, 17), (17, 0, 0), (17, 1, 1), (null, 1, 1), (-1, null, 0) }) {
                var result = RouteEvaluator.Evaluate(route, GameState.From(("genocide_stage", stage), ("sans_defeated", sans)));
                Assert(result.MetRequirements == met && result.TotalRequirements == 17, $"{route}: {stage}/{sans}");
            }
        });
        check("Planner prioritizes all irreversible failures in requirement order", () => {
            var state = With(With(With(Candidate(), "papyrus_friendship", 0), "experience", 1), "hard_mode", 1);
            var objectives = ObjectivePlanner.Plan(RouteCatalog.Get(RouteId.TruePacifist), state);
            Assert(objectives.Select(o => o.Fact).SequenceEqual(new[] { "hard_mode", "experience" }));
            state = With(With(state, "experience", 0), "hard_mode", 0);
            Assert(ObjectivePlanner.Plan(RouteCatalog.Get(RouteId.TruePacifist), state).Single().Fact == "papyrus_friendship");
        });
        check("Decision monitor ignores no-ops and reversible effects", () => {
            foreach (var route in Enum.GetValues<RouteId>()) {
                var state = Candidate();
                Assert(!DecisionMonitor.BreaksRoute(route, state, new("noop", new Dictionary<string, int?>(), true)));
                Assert(!DecisionMonitor.BreaksRoute(route, state, new("reversible", new Dictionary<string, int?> { ["experience"] = 1, ["world_erased"] = 1 }, false)));
            }
            Assert(DecisionMonitor.BreaksRoute(RouteId.TruePacifist, Candidate(), new("kill", new Dictionary<string, int?> { ["experience"] = 1 }, true)));
            Assert(DecisionMonitor.BreaksRoute(RouteId.Neutral, GameState.From(("hard_mode", 0), ("world_erased", 0)), new("erase", new Dictionary<string, int?> { ["world_erased"] = 1 }, true)));
        });
        foreach (var mode in Enum.GetValues<GuidanceMode>())
        foreach (var risky in new[] { false, true })
        foreach (var safe in new[] { false, true }) {
            var m = mode; var risk = risky; var display = safe;
            check($"Guidance {m} risk={risk} safe={display}", () => {
                var decision = risk ? new PendingDecision("kill", new Dictionary<string, int?> { ["experience"] = 1 }, true) : null;
                var result = GuidanceController.Update(m, RouteId.TruePacifist, Candidate(), decision, display);
                var show = display && m != GuidanceMode.Off && (m != GuidanceMode.Passive || risk);
                Assert(result.Status == (risk ? RouteStatus.AT_RISK : RouteStatus.ON_TRACK));
                Assert(result.Show == show && result.Dismissible == (m != GuidanceMode.Forced) && !result.BlockDecision);
                Assert(result.Enforcement == (m == GuidanceMode.Forced ? "UNVERIFIED_NO_INTERVENTION" : "OBSERVE_ONLY"));
                Assert((result.Message is not null) == show);
            });
        }
    }
}
