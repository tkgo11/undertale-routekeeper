using System.Text.RegularExpressions;
using RouteKeeper.Core;

if (args is ["--verify-locales"]) {
    foreach(var locale in TextCatalog.Languages)foreach(var key in TextCatalog.Keys)
        if(string.IsNullOrWhiteSpace(TextCatalog.Get(key,locale.Tag)))throw new Exception("Empty locale entry");
    if(TextCatalog.Migrate(null,0)!=0 || TextCatalog.Migrate(null,1)!=TextCatalog.Index("ko") || TextCatalog.Migrate("removed",1)!=0 || TextCatalog.Index("missing")!=0)throw new Exception("Locale migration");
    var random=new Random(393001);
    foreach(var locale in TextCatalog.Languages)for(int sample=0;sample<100;sample++) {
        var facts=RouteCatalog.Facts.ToDictionary(k=>k,k=>(int?)random.Next(2));
        var state=new GameState(facts);
        foreach(var route in Enum.GetValues<RouteId>())foreach(var spoilers in Enum.GetValues<SpoilerLevel>()) {
            var baseline=RouteEvaluator.Evaluate(route,state,spoilers);
            var translated=RouteEvaluator.Evaluate(route,state,locale.Tag,spoilers);
            if(baseline.Status!=translated.Status || baseline.MetRequirements!=translated.MetRequirements || baseline.TotalRequirements!=translated.TotalRequirements || !baseline.Reasons.SequenceEqual(translated.Reasons))throw new Exception("Locale changed route semantics");
            foreach(var mode in Enum.GetValues<GuidanceMode>()) {
                var a=GuidanceController.Update(mode,route,state,language:Language.English);
                var b=GuidanceController.Update(mode,route,state,language:(Language)TextCatalog.Index(locale.Tag));
                if(a.Status!=b.Status || a.Show!=b.Show || a.BlockDecision!=b.BlockDecision || a.Dismissible!=b.Dismissible || a.Enforcement!=b.Enforcement)throw new Exception("Locale changed guidance policy");
            }
        }
        if(facts.Any(f=>state[f.Key]!=f.Value))throw new Exception("Locale changed facts");
    }
    Console.WriteLine($"PASS {TextCatalog.Languages.Count} compiled locales, settings migration and language-independent policy");return;
}
var nativeFiles = GmlRuleEmitter.EmitNativeFiles();
if (args is ["--emit-native", var directory] || args is ["--emit-gml", var sourceFile])
{
    var outputDirectory = args[0] == "--emit-native" ? args[1] : Path.GetDirectoryName(Path.GetFullPath(args[1]))!;
    Directory.CreateDirectory(outputDirectory);
    foreach (var (name, source) in nativeFiles) File.WriteAllText(Path.Combine(outputDirectory, name), source);
    Console.WriteLine("PASS generated route scripts");
    return;
}
if (args is ["--verify-native", var checkedDirectory] || args is ["--verify-gml", var checkedFile])
{
    var inputDirectory = args[0] == "--verify-native" ? args[1] : Path.GetDirectoryName(Path.GetFullPath(args[1]))!;
    foreach (var (name, expected) in nativeFiles)
        if (File.ReadAllText(Path.Combine(inputDirectory, name)).Replace("\r\n", "\n") != expected.Replace("\r\n", "\n"))
            throw new InvalidOperationException("Stale generated " + name);
    Console.WriteLine("PASS checked-in native route scripts match shared rules");
    return;
}

var failures = new List<string>();
var count = 0;
void Check(string name, Action assertion)
{
    count++;
    try { assertion(); Console.WriteLine("PASS " + name); }
    catch (Exception e) { failures.Add(name + ": " + e.Message); Console.WriteLine("FAIL " + name); }
}
void Assert(bool condition, string message = "Assertion failed") { if (!condition) throw new Exception(message); }
GameState Candidate() => new(RouteCatalog.Get(RouteId.TruePacifist).Requirements.ToDictionary(r => r.Fact, r => (int?)r.Expected).Concat(new Dictionary<string, int?> { ["papyrus_hangout_available"] = 1, ["undyne_hangout_available"] = 1, ["alphys_date_available"] = 1, ["true_lab_available"] = 1, ["mettaton_defeated"] = 1 }).ToDictionary(x => x.Key, x => x.Value));
GameState With(GameState state, string key, int? value) => new(new Dictionary<string, int?>(state.Facts) { [key] = value });

Check("Runtime locale fallback and deterministic validation",()=>{
    var files=new Dictionary<string,string> {
        ["en"]="{\"z\":\"Hello {name}\",\"a\":\"English text\",\"b\":\"Another English text\"}",
        ["context"]="{}", ["ko"]="{\"z\":\"Hi {name}\",\"b\":\"\"}", ["fr"]="{\"a\":\"Bonjour\"}"
    };
    LocaleDictionaries Load(params string[] tags)=>new(tags, name=>files[name]);
    var catalog=Load("ko","fr","en");
    Assert(catalog.Keys.SequenceEqual(new[]{"a","b","z"}));
    Assert(catalog.Get("a","ko")=="English text" && catalog.Get("a","ko")==catalog.Get("a","ko"));
    Assert(catalog.Get("b","ko")=="Another English text" && catalog.Get("z","ko")=="Hi {name}");
    Assert(catalog.Get("a","unknown")=="English text" && catalog.Get("a",null)=="English text");
    Assert(catalog.Get("a","fr")=="Bonjour" && catalog.Get("z","fr")=="Hello {name}");
    files["ko"]="{\"z\":\"Hi\"}";
    try { Load("ko"); throw new Exception("Missing placeholder accepted"); }
    catch(InvalidDataException e) { Assert(e.Message=="ko.json: key 'z': placeholder mismatch",e.Message); }
    files["ko"]="{\"z\":42}";
    try { Load("ko"); throw new Exception("Malformed value accepted"); }
    catch(InvalidDataException e) { Assert(e.Message=="ko.json: key 'z': expected string",e.Message); }
    files["ko"]="{\"z\":42,\"a\":false}";
    files["fr"]="{\"z\":42}";
    foreach(var tags in new[]{new[]{"ko","fr"},new[]{"fr","ko"}})
        try { Load(tags); throw new Exception("Malformed locales accepted"); }
        catch(InvalidDataException e) { Assert(e.Message=="fr.json: key 'z': expected string",e.Message); }
    files["fr"]="{";
    try { Load("fr"); throw new Exception("Invalid JSON accepted"); }
    catch(InvalidDataException e) { Assert(e.Message=="fr.json: key '<root>': invalid JSON",e.Message); }
    Assert(TextCatalog.Get("ui.title","unknown")==TextCatalog.Get("ui.title","en"));
});

Check("Runtime context metadata rejects invalid schema deterministically",()=>{
    var files = new Dictionary<string,string> {
        ["en"]="{\"z\":\"Hello {name}\"}", ["ko"]="{\"z\":\"Hello\"}", ["context"]="{}"
    };
    void Reject(string json, string reason) {
        files["context"] = json;
        try { _ = new LocaleDictionaries(new[]{"ko"}, name => files[name]); throw new Exception("Invalid context accepted"); }
        catch (InvalidDataException e) { Assert(e.Message == "context.json: " + reason, e.Message); }
    }
    foreach (var json in new[]{"[]", "null", "42"}) Reject(json, "expected object at root");
    foreach (var json in new[]{"null", "[]", "42"}) Reject("{\"z\":" + json + "}", "expected metadata object");
    foreach (var json in new[]{"null", "42", "{}", "[\"name\",null]", "[42]"})
        Reject("{\"z\":{\"optionalPlaceholders\":" + json + "}}", "optionalPlaceholders must be an array of strings");
    Reject("{\"z\":{},\"z\":{}}", "duplicate property");
    Reject("{\"z\":{\"optionalPlaceholders\":[],\"optionalPlaceholders\":[]}}", "duplicate property");
    Reject("{\"z\":{\"context\":{\"x\":1,\"x\":2}}}", "duplicate property");
    Reject("{\"unknown\":{}}", "unknown text key");
    Reject("{\"z\":{\"unexpected\":true}}", "unknown metadata key");
    Reject("{\"z\":", "invalid JSON");
    Reject("{\"z\":{\"spoilers\":false}}", "spoilers must be a string");
    Reject("{\"z\":{\"placeholders\":[null]}}", "placeholders must be an array of strings");
    Reject("{\"z\":{\"unexpected secret\":true}}", "unknown metadata key");
    Reject("{\"z\":{\"unexpected\":true},\"unknown\":{}}", "unknown text key");
    Reject("{\"unknown\":{},\"z\":{\"unexpected\":true}}", "unknown text key");
    files["context"] = "{\"z\":{\"optionalPlaceholders\":[\"name\"]}}";
    Assert(new LocaleDictionaries(new[]{"ko"}, name => files[name]).Get("z", "ko") == "Hello");
    foreach (var text in new[]{"Hello {name", "Hello name}", "Hello {{name}}", "Hello {Name}"}) {
        files["ko"] = System.Text.Json.JsonSerializer.Serialize(new Dictionary<string,string> { ["z"] = text });
        try { _ = new LocaleDictionaries(new[]{"ko"}, name => files[name]); throw new Exception("Malformed braces accepted"); }
        catch (InvalidDataException e) { Assert(e.Message == "ko.json: key 'z': placeholder mismatch", e.Message); }
    }
});

Check("Unknown initialization covers optional observations and all domain facts",()=>{
    var source=GmlRuleEmitter.EmitNativeFiles()["fact_init.gml"];
    foreach(var fact in FactDomains.KnownFacts.Concat(NeutralCatalog.Facts).Concat(NeutralGoals.Facts).Distinct())
        Assert(source.Contains($"global.rk_{fact} = -1;"),"Uninitialized observation: "+fact);
    Assert(!source.Contains("global.rk_target_greeting ="),"Settings must survive state refresh");
});

Check("Gameplay guidance omits developer implementation text",()=>{
    var text=Enum.GetValues<RouteId>().SelectMany(route=>RouteCatalog.Get(route).Requirements.SelectMany(r=>new[]{r.Minimal,r.Detailed,r.KoreanMinimal,r.KoreanDetailed})
        .Concat(ObjectiveRules.For(route).SelectMany(r=>new[]{r.Minimal,r.Detailed,r.KoreanMinimal,r.KoreanDetailed})));
    foreach(var line in text)Assert(!new[]{"ROUTEKEEPER","by the mod","모드는 영구 기록을","system_information","flag was set"}.Any(line.Contains),line);
});
Check("Unknown facts never imply success", () => Assert(RouteEvaluator.Evaluate(RouteId.TruePacifist, GameState.From()).Status == RouteStatus.UNKNOWN));
Check("Invalid observations remain unknown", () => {
    Assert(RouteEvaluator.Evaluate(RouteId.TruePacifist, With(Candidate(), "experience", -1)).Status == RouteStatus.UNKNOWN);
    Assert(RouteEvaluator.Evaluate(RouteId.TruePacifist, With(Candidate(), "papyrus_alive", 2)).Status == RouteStatus.UNKNOWN);
});
Check("Implemented requirements can establish on-track state", () => {
    var result = RouteEvaluator.Evaluate(RouteId.TruePacifist, Candidate());
    Assert(result.Status == RouteStatus.ON_TRACK && result.CompleteCoverage);
});
Check("EXP invalidates pacifist even with unknown prerequisites", () => Assert(RouteEvaluator.Evaluate(RouteId.TruePacifist, GameState.From(("experience", 1))).Status == RouteStatus.BLOCKED));
Check("Missing friendship requires action instead of reset", () => Assert(RouteEvaluator.Evaluate(RouteId.TruePacifist, With(Candidate(), "papyrus_friendship", 0)).Status == RouteStatus.ACTION_REQUIRED));
Check("Missed water opportunity invalidates current run", () => Assert(RouteEvaluator.Evaluate(RouteId.TruePacifist, With(Candidate(), "water_opportunity_missed", 1)).Status == RouteStatus.BLOCKED));
Check("Unknown history prevents an unaltered ending guarantee", () => Assert(RouteEvaluator.Evaluate(RouteId.TruePacifist, With(Candidate(), "soul_sold", null)).Status == RouteStatus.UNKNOWN));
Check("Sold soul distinguishes pacifist variants", () => {
    var state = With(Candidate(), "soul_sold", 1);
    Assert(RouteEvaluator.Evaluate(RouteId.TruePacifist, state).Status == RouteStatus.BLOCKED);
    Assert(RouteEvaluator.Evaluate(RouteId.SoullessPacifist, state).Status == RouteStatus.ON_TRACK);
    Assert(state["soul_sold"] == 1);
});
Check("Minimal spoilers hide named friends", () => {
    var state = With(Candidate(), "papyrus_friendship", 0);
    Assert(!RouteEvaluator.Evaluate(RouteId.TruePacifist, state).Objectives[0].Text.Contains("Papyrus"));
    Assert(RouteEvaluator.Evaluate(RouteId.TruePacifist, state, SpoilerLevel.Detailed).Objectives[0].Text.Contains("Papyrus"));
});
Check("Korean objectives are localized", () => Assert(RouteEvaluator.Evaluate(RouteId.TruePacifist, With(Candidate(), "experience", 2), language: Language.Korean).Objectives[0].Text == "EXP 획득을 피하세요."));
Check("Passive hides incomplete ordinary prerequisites", () => Assert(!GuidanceController.Update(GuidanceMode.Passive, RouteId.TruePacifist, With(Candidate(), "papyrus_friendship", 0)).Show));
Check("Active displays current objective", () => Assert(GuidanceController.Update(GuidanceMode.Active, RouteId.TruePacifist, With(Candidate(), "papyrus_friendship", 0)).Show));
var kill = new PendingDecision("kill", new Dictionary<string, int?> { ["experience"] = 10 }, true);
Check("Warn before irreversible EXP gain", () => {
    var result = GuidanceController.Update(GuidanceMode.Passive, RouteId.TruePacifist, Candidate(), kill);
    Assert(result.Status == RouteStatus.AT_RISK && result.Show && result.Dismissible && !result.BlockDecision);
    Assert(Candidate()["experience"] == 0);
});
Check("Battle and cutscene UI is deferred", () => Assert(!GuidanceController.Update(GuidanceMode.Active, RouteId.TruePacifist, Candidate(), kill, false).Show));
Check("Off disables warnings", () => Assert(!GuidanceController.Update(GuidanceMode.Off, RouteId.TruePacifist, Candidate(), kill).Show));
Check("Forced does not claim an unverified interception", () => {
    var result = GuidanceController.Update(GuidanceMode.Forced, RouteId.TruePacifist, Candidate(), kill);
    Assert(result.Enforcement == "UNVERIFIED_NO_INTERVENTION" && !result.BlockDecision);
});
Check("Permanent history decisions are never applied", () => {
    var state = Candidate();
    var decision = new PendingDecision("sell_soul", new Dictionary<string, int?> { ["soul_sold"] = 1 }, true, true);
    var result = GuidanceController.Update(GuidanceMode.Forced, RouteId.TruePacifist, state, decision);
    Assert(result.Status == RouteStatus.AT_RISK && !result.BlockDecision && state["soul_sold"] == 0);
});
Check("Neutral evaluation requires observed branch facts", () => Assert(RouteEvaluator.Evaluate(RouteId.Neutral, GameState.From()).Status == RouteStatus.UNKNOWN));
Check("Genocide aborted flag overrides missing progress", () => Assert(RouteEvaluator.Evaluate(RouteId.Genocide, GameState.From(("genocide_aborted", 1))).Status == RouteStatus.BLOCKED));
Check("Genocide quotas include shared Hotland CORE", () => Assert(RouteCatalog.RegionalQuotas["hotland_core"] == 40 && RouteCatalog.RegionalQuotas["waterfall"] == 18));
Check("GML uses unknown-safe normalized namespace", () => {
    var gml = GmlRuleEmitter.EmitEvaluator(RouteId.TruePacifist);
    Assert(gml.Contains("global.rk_experience < 0") && gml.Contains("global.rk_soul_sold == 0") && gml.EndsWith("return 0;\n"));
});
Check("State snapshots survive adapter dictionary updates", () => {
    var observations = new Dictionary<string, int?> { ["experience"] = 0 };
    var snapshot = GameStateReader.ReadNormalized(observations);
    observations["experience"] = 100;
    Assert(snapshot["experience"] == 0);
    Assert(snapshot.Facts is not Dictionary<string, int?>);
});
Check("Invalid routes are rejected", () => {
    try { RouteEvaluator.Evaluate((RouteId)999, Candidate()); throw new Exception("Invalid route accepted"); }
    catch (ArgumentOutOfRangeException) { }
});
Check("Alphys objective waits for friendships and prior Neutral", () => {
    var state = With(With(With(Candidate(), "prior_neutral_completion", 0), "alphys_friendship", 0), "true_lab_completed", 0);
    Assert(RouteEvaluator.Evaluate(RouteId.TruePacifist, state).Objectives.Single().Fact == "prior_neutral_completion");
    state = With(state, "prior_neutral_completion", 1);
    Assert(RouteEvaluator.Evaluate(RouteId.TruePacifist, state).Objectives.Single().Fact == "alphys_friendship");
    state = With(state, "alphys_friendship", 1);
    Assert(RouteEvaluator.Evaluate(RouteId.TruePacifist, state).Objectives.Single().Fact == "true_lab_completed");
});
Check("Unavailable or unobserved hangouts are not actionable", () => {
    var state = With(With(Candidate(), "papyrus_friendship", 0), "papyrus_hangout_available", null);
    Assert(RouteEvaluator.Evaluate(RouteId.TruePacifist, state).Objectives.Count == 0);
    state = With(state, "papyrus_hangout_available", 0);
    Assert(RouteEvaluator.Evaluate(RouteId.TruePacifist, state).Objectives.Count == 0);
    state = With(state, "papyrus_hangout_available", 1);
    Assert(RouteEvaluator.Evaluate(RouteId.TruePacifist, state).Objectives.Single().Fact == "papyrus_friendship");
});
Check("Active explains unavailable objectives without directing a premature action", () => {
    var state = With(With(Candidate(), "papyrus_friendship", 0), "papyrus_hangout_available", null);
    var guidance = GuidanceController.Update(GuidanceMode.Active, RouteId.TruePacifist, state);
    Assert(guidance.Show && guidance.Message == "Your next step is not clear yet.");
});
Check("Undyne objective waits for Papyrus even if available", () => {
    var state = With(With(Candidate(), "papyrus_friendship", 0), "undyne_friendship", 0);
    Assert(RouteEvaluator.Evaluate(RouteId.TruePacifist, state).Objectives.Single().Fact == "papyrus_friendship");
});
Check("No objective suggests selling a soul", () => {
    var result = RouteEvaluator.Evaluate(RouteId.SoullessPacifist, Candidate());
    Assert(result.Status == RouteStatus.BLOCKED && result.Objectives.All(x => !x.Text.Contains("Sell your", StringComparison.Ordinal)));
});
Check("Erased world is blocked without touching permanent history", () => {
    var state=With(Candidate(),"world_erased",1);
    Assert(RouteEvaluator.Evaluate(RouteId.TruePacifist,state).Status==RouteStatus.BLOCKED && state["world_erased"]==1);
});
Check("Future Genocide deadlines do not block early progress", () => {
    var state=GameState.From(("hard_mode",0),("world_erased",0),("genocide_aborted",0),("genocide_stage",0),
        ("soul_sold",0),("toriel_resolved",0),("papyrus_resolved",0),("undyne_resolved",0),("mettaton_defeated",0),("kills_ruins",3),("kills_snowdin",0),("snowdrake_lost",0),("sans_defeated",0));
    Assert(RouteEvaluator.Evaluate(RouteId.Genocide,state).Status==RouteStatus.ACTION_REQUIRED);
    Assert(RouteEvaluator.Evaluate(RouteId.Genocide,state).Objectives.Single().Text.Contains("17"));
    Assert(RouteEvaluator.Evaluate(RouteId.Genocide,With(state,"toriel_resolved",1)).Status==RouteStatus.BLOCKED);
});
Check("All ordered Genocide stages provide actionable objectives", () => {
    for(int stage=0;stage<=16;stage++) {
        var facts=new Dictionary<string,int?>{{"genocide_stage",stage},{"sans_defeated",0},{"kills_ruins",0},{"kills_snowdin",0},{"kills_waterfall",0},{"kills_hotland_core",0}};
        Assert(ObjectiveRules.For(RouteId.Genocide).Any(r=>r.Condition.Matches(new GameState(facts))));
    }
});
Check("Epilogue mismatch only blocks after the choice resolves", () => {
    var state=With(With(Candidate(),"epilogue_matches",0),"epilogue_resolved",0);
    Assert(RouteEvaluator.Evaluate(RouteId.TruePacifist,state).Status==RouteStatus.ON_TRACK);
    Assert(RouteEvaluator.Evaluate(RouteId.TruePacifist,With(state,"epilogue_resolved",1)).Status==RouteStatus.BLOCKED);
});
Check("Intermediate Genocide witness reports the Ruins quota", () => {
    var model = new GenocideTransitionModel();
    model.Ordinary(19);
    var result = RouteEvaluator.Evaluate(RouteId.Genocide, model.Snapshot(false), SpoilerLevel.Detailed);
    var next = result.Objectives.SingleOrDefault();
    Assert(next?.Fact == "quota_ruins" && Regex.Match(next.Text, @"[0-9]+").Value == "1",
        "Expected a Ruins quota objective with one kill remaining at 19 settled kills.");
});
Check("Modeled Genocide transitions match native facts and guidance in both variants", () => {
    var adapter = File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "state_read.gml"));
    var adapterFacts = new[]
    {
        "kills_ruins", "kills_snowdin", "kills_waterfall", "kills_hotland_core",
        "genocide_stage", "murder_level", "genocide_aborted", "genocide_requirements_completed", "sans_defeated",
        "snowdrake_killed", "snowdrake_lost", "doggo_killed", "dogi_killed", "greater_dog_killed",
        "shyren_killed", "glad_dummy_killed", "monster_kid_attacked", "royal_guards_killed", "muffet_killed",
        "neutral_toriel_dead", "neutral_papyrus_dead", "neutral_undyne_dead", "neutral_mettaton_dead",
        "toriel_resolved", "papyrus_resolved", "undyne_resolved", "mettaton_resolved", "mettaton_defeated"
    };
    // Evaluate the selected native assignments in source order. Supply the
    // modeled murder stage (audited independently), an early plot value, and
    // representative XP below the Sans floor until his modeled defeat.
    var adapterLines = adapter.Split('\n').Where(line => adapterFacts.Any(fact =>
        line.StartsWith($"global.rk_{fact} = ", StringComparison.Ordinal)));
    var adapterSlice = string.Join("\n", adapterLines) + "\nreturn 0;";
    var objectiveSource = nativeFiles["route_objective.gml"];
    void Verify(GenocideTransitionModel model, int stage, string objective,
        RouteStatus status = RouteStatus.ACTION_REQUIRED, bool snowdrakePresent = false, string? region = null, int settled = 0,
        int? remaining = null)
    {
        foreach (bool sold in new[] { false, true })
        {
            var route = sold ? RouteId.SoullessGenocide : RouteId.Genocide;
            var state = model.Snapshot(sold, snowdrakePresent);
            Assert(state["genocide_stage"] == stage, $"Expected stage {stage}");
            if (region is not null) Assert(state["kills_" + region] == settled, $"Expected {settled} in {region}");
            var source = Regex.Replace(adapterSlice, @"global\.flag\[(\d+)\]",
                match => model.Flags.GetValueOrDefault(int.Parse(match.Groups[1].Value)).ToString());
            source = source.Replace("scr_murderlv()", stage.ToString())
                .Replace("instance_exists(obj_snowdrake)", snowdrakePresent ? "1" : "0")
                .Replace("global.plot", "0").Replace("global.xp", objective == "genocide_throne" ? "99999" : "0");
            var native = new GmlObjectiveInterpreter(source, new Dictionary<string, int?>());
            native.Run();
            foreach (var fact in adapterFacts)
                Assert(native.Integer(fact) == state[fact], $"Native adapter differs on {fact} at stage {stage}");

            var facts = new Dictionary<string, int?>(state.Facts) { ["target_route"] = (int)route };
            foreach (var fact in adapterFacts) facts[fact] = native.Integer(fact);
            Assert(new GmlSubsetInterpreter(nativeFiles[$"route_evaluate_{(int)route}.gml"], facts).Run() == (int)status,
                $"Native status mismatch at {objective}");
            foreach (var language in Enum.GetValues<Language>())
            foreach (var spoilers in Enum.GetValues<SpoilerLevel>())
            {
                var result = RouteEvaluator.Evaluate(route, state, spoilers, language);
                var next = result.Objectives.FirstOrDefault();
                Assert(result.Status == status && next?.Fact == objective, $"Expected {status}/{objective} for {route}");
                if (remaining is int count)
                    Assert(Regex.Match(next!.Text, @"[0-9]+").Value == count.ToString(), $"Expected {count} remaining for {objective}");
                facts["language"] = (int)language;
                facts["spoilers"] = (int)spoilers;
                var nativeObjective = new GmlObjectiveInterpreter(objectiveSource, facts);
                Assert(nativeObjective.Run() == next!.Text && nativeObjective.Text("objective_id") == objective &&
                    nativeObjective.Integer("progress_met") == result.MetRequirements &&
                    nativeObjective.Integer("progress_total") == result.TotalRequirements,
                    $"Native objective or progress differs at {objective}");
            }
            var wrongHistory = sold ? RouteId.Genocide : RouteId.SoullessGenocide;
            Assert(RouteEvaluator.Evaluate(wrongHistory, state).Reasons.Contains("invalidated:soul_sold"),
                "Snapshot history must select only the matching variant.");
        }
    }

    void SnowdinDogs(GenocideTransitionModel model)
    {
        model.Unique(52, 2, 1, "Doggo");
        model.Unique(53, 3, 2, "Dogi");
        model.Unique(54, 4, 1, "GreaterDog");
    }

    var mixed = new GenocideTransitionModel();
    mixed.Ordinary(19);
    mixed.Toriel();
    SnowdinDogs(mixed);
    mixed.Ordinary(11);
    int preBattleKills = mixed.Snapshot(false)["kills"] ?? throw new Exception("Missing global kill count.");
    mixed.Ordinary(1, settleLastKill: false);
    Assert(mixed.Snapshot(false)["kills"] == preBattleKills + 1, "The mixed battle increments the global count.");
    Verify(mixed, 5, "snowdrake", snowdrakePresent: true, region: "snowdin", settled: 15);
    mixed.Settle();
    Assert(mixed.Snapshot(false)["kills"] == preBattleKills + 1, "Returning settles the delta once.");
    Verify(mixed, 5, "snowdrake_lost", RouteStatus.BLOCKED, region: "snowdin", settled: 16);
    // Also probe the adapter's live-at-quota predicate with an explicit actor
    // observation on the same numeric flags, independently of encounter order.
    Verify(mixed, 5, "snowdrake", snowdrakePresent: true, region: "snowdin", settled: 16);
    Assert(RouteEvaluator.Evaluate(RouteId.Genocide, mixed.Snapshot(false, snowdrakePresent: null)).Status
        == RouteStatus.UNKNOWN, "Unobserved final encounter presence must remain unknown.");

    foreach (bool abandon in new[] { false, true })
    {
        var model = new GenocideTransitionModel();
        Verify(model, 0, "quota_ruins", region: "ruins", settled: 0, remaining: 20);
        model.Ordinary(19);
        Verify(model, 0, "quota_ruins", region: "ruins", settled: 19, remaining: 1);
        if (!abandon)
        {
            model.Ordinary(1, settleLastKill: false);
            Verify(model, 0, "quota_ruins", region: "ruins", settled: 19, remaining: 1);
            var pendingEvents = model.Events.ToArray();
            bool refused = false;
            try { model.Toriel(); }
            catch (InvalidOperationException) { refused = true; }
            Assert(refused && model.Snapshot(false)["toriel_resolved"] == 0 && model.Events.SequenceEqual(pendingEvents),
                "A pending ordinary kill must settle before the model can start Toriel.");
            model.Settle();
            Verify(model, 1, "toriel", region: "ruins", settled: 20);
        }
        model.Toriel();
        Verify(model, 2, "doggo", region: "ruins", settled: abandon ? 20 : 21);
        SnowdinDogs(model);
        model.Ordinary(10);
        Verify(model, 5, "snowdrake", region: "snowdin", settled: 14);
        model.Unique(57, 5, 1, "Snowdrake");
        Verify(model, 6, "quota_snowdin", region: "snowdin", settled: 15, remaining: 1);
        model.Ordinary(1);
        Verify(model, 7, "papyrus", region: "snowdin", settled: 16);
        model.Papyrus();
        model.Unique(81, 8, 1, "Shyren");
        model.Unique(252, 9, 1, "GladDummy");
        model.Ordinary(15);
        Verify(model, 10, "quota_waterfall", region: "waterfall", settled: 17, remaining: 1);
        model.Ordinary(1);
        Verify(model, 11, "undyne", region: "waterfall", settled: 18);
        model.Undying();
        model.Unique(402, 12, 2, "RoyalGuards");
        model.Unique(397, 13, 1, "Muffet");
        model.Ordinary(36);
        Verify(model, 14, "quota_hotland_core", region: "hotland_core", settled: 39, remaining: 1);
        if (!abandon)
        {
            model.Ordinary(1);
            Verify(model, 15, "mettaton_neo", region: "hotland_core", settled: 40);
        }
        var beforeNeo = model.Snapshot(false);
        model.Neo();
        var pending = model.Snapshot(false);
        int quotaCount = abandon ? 39 : 40;
        Assert(beforeNeo["kills"] is int beforeKills && pending["kills"] == beforeKills + 1 &&
            pending["kills_total"] == pending["kills"] &&
            pending["experience"] is null && pending["level"] is null && pending["plot10"] is null,
            "NEO updates total kills before settlement; unmodeled numeric observations must remain unknown.");
        Verify(model, abandon ? 14 : 16, abandon ? "genocide_aborted" : "genocide_final",
            abandon ? RouteStatus.BLOCKED : RouteStatus.ACTION_REQUIRED, region: "hotland_core", settled: quotaCount);
        model.Settle();
        Assert(model.Snapshot(false)["kills"] == pending["kills"], "Settlement must not count NEO twice.");
        Verify(model, abandon ? 15 : 16, abandon ? "genocide_aborted" : "genocide_final",
            abandon ? RouteStatus.BLOCKED : RouteStatus.ACTION_REQUIRED, region: "hotland_core", settled: quotaCount + 1);
        if (!abandon)
        {
            model.Sans();
            Assert(model.Snapshot(false)["experience"] == 99999 && model.Snapshot(false)["kills"] == pending["kills"],
                "Sans grants the modeled EXP floor without another counted kill.");
            Verify(model, 16, "genocide_throne", RouteStatus.ON_TRACK);
        }
    }

});
Check("Missing Snowdrake blocks before an exhausted region's boss", () => {
    var state=GameState.From(("hard_mode",0),("world_erased",0),("genocide_aborted",0),("genocide_stage",5),
        ("soul_sold",0),("toriel_resolved",1),("papyrus_resolved",0),("undyne_resolved",0),("mettaton_defeated",0),
        ("snowdrake_killed",0),("kills_snowdin",16),("snowdrake_lost",1),("sans_defeated",0));
    Assert(RouteEvaluator.Evaluate(RouteId.Genocide,state).Status==RouteStatus.BLOCKED);
    Assert(RouteEvaluator.Evaluate(RouteId.Genocide,With(state,"snowdrake_lost",0)).Status==RouteStatus.ACTION_REQUIRED,"A live final-encounter Snowdrake is still recoverable");
});
Check("Final objectives advance after the barrier and Sans", () => {
    var complete=With(With(Candidate(),"epilogue_resolved",1),"barrier_broken",1);
    Assert(RouteEvaluator.Evaluate(RouteId.TruePacifist,complete).Objectives.First().Fact=="ending_complete");
    var facts=RouteCatalog.Facts.ToDictionary(f=>f,f=>(int?)0);facts["genocide_stage"]=16;facts["sans_defeated"]=1;facts["snowdrake_killed"]=1;
    Assert(RouteEvaluator.Evaluate(RouteId.Genocide,new GameState(facts)).Objectives.First().Fact=="genocide_throne");
});
Check("Generated GML semantics match C# over randomized snapshots", () => {
    var random = new Random(72144);
    foreach (var route in Enum.GetValues<RouteId>().Where(r => r != RouteId.Neutral))
    {
        var gml = GmlRuleEmitter.EmitEvaluator(route);
        for (var sample = 0; sample < 1500; sample++)
        {
            var requirements = RouteCatalog.Get(route).Requirements;
            var facts = requirements.SelectMany(r => r.GuardFact is null ? new[] { r.Fact } : new[] { r.Fact, r.GuardFact })
                .Distinct().ToDictionary(f => f, f => sample == 0 ? (int?)0 : random.Next(0, 7) switch
                { 0 => null, 1 => -1, 2 => 0, 3 => 1, 4 => 2, 5 => 16, _ => int.MaxValue });
            var expected = (int)RouteEvaluator.Evaluate(route, new GameState(facts)).Status;
            var actual = new GmlSubsetInterpreter(gml, facts).Run();
            Assert(expected == actual, $"Route {route} sample {sample}: C# {expected}, GML subset {actual}");
        }
    }
});
Check("Generated objectives and progress match C# in both languages and spoiler levels", () => {
    var random=new Random(15039);
    var source=GmlRuleEmitter.EmitObjectives();
    foreach(var route in Enum.GetValues<RouteId>().Where(r=>r!=RouteId.Neutral))
    foreach(var language in Enum.GetValues<Language>())
    foreach(var spoilers in Enum.GetValues<SpoilerLevel>())
    for(int sample=0;sample<100;sample++) {
        var facts=RouteCatalog.Facts.ToDictionary(f=>f,f=>(int?)(random.Next(5) switch {0=>-1,1=>0,2=>1,3=>16,_=>2}));
        facts["target_route"]=(int)route; facts["language"]=(int)language; facts["spoilers"]=(int)spoilers;
        var state=new GameState(facts);
        var expected=RouteEvaluator.Evaluate(route,state,spoilers,language);
        var interpreter=new GmlObjectiveInterpreter(source,facts);
        var actual=interpreter.Run();
        var expectedText=expected.Objectives.FirstOrDefault()?.Text ?? (language==Language.Korean?"다음 목표를 아직 알 수 없습니다.":"Your next step is not clear yet.");
        Assert(actual==expectedText,$"Objective mismatch {route}/{language}/{spoilers}/{sample}: {actual} != {expectedText}");
        Assert(interpreter.Integer("progress_met")==expected.MetRequirements && interpreter.Integer("progress_total")==expected.TotalRequirements,"Progress mismatch");
    }
});
Check("Published localization and rule collections reject mutation",()=>{
    bool Frozen<T>(IReadOnlyList<T> values){if(values is not IList<T> list)return true;try{list[0]=list[0];return false;}catch(NotSupportedException){return true;}}
    Assert(Frozen(TextCatalog.Languages));
    var rule=ObjectiveRules.For(RouteId.TruePacifist)[0];Assert(Frozen(ObjectiveRules.For(RouteId.TruePacifist))&&Frozen(rule.Condition.Tests));
    var goal=NeutralGoals.Get(1);Assert(Frozen(goal.CompatibleTargets)&&Frozen(goal.Requirements)&&Frozen(goal.Requirements[0].Alternatives));
    var tests=new[]{new FactTest("kills",Comparison.Equal,0)};var condition=new ObjectiveCondition(tests);tests[0]=new("kills",Comparison.AtLeast,10);
    Assert(condition.Matches(GameState.From(("kills",0))));
    var model=GenocideTransitionModel.Witness(true);bool immutable=false;
    try{((IDictionary<int,int>)model.Flags)[205]=40;}catch(NotSupportedException){immutable=true;}Assert(immutable);
});
GuardAndPlannerContract.Run(Check);
Console.WriteLine($"{count - failures.Count}/{count} PASS; authentic runtime: NOT_RUN");
foreach (var failure in failures) Console.Error.WriteLine(failure);
Environment.ExitCode = failures.Count == 0 ? 0 : 1;
