using System.Text.Json;
using System.Text.Json.Nodes;
using RouteKeeper.Tool;

internal static class RouteProfileContract
{
    private static string ShippedProfile(string file) => Path.Combine(AppContext.BaseDirectory, "profiles", file);

    internal static void Registry(string root, CompatibilityProfile profile)
    {
        if (CompatibilityRegistry.Load(ShippedProfile("registry.json")).Single().Status != "InspectedOnly")
            throw new Exception("Shipped compatibility profile must retain its diagnostic status.");

        string path = Path.Combine(root, "registry.json");
        void Check(string content, string field)
        {
            File.WriteAllText(path, content);
            Reject(() => CompatibilityRegistry.Load(path), path, field);
        }

        string Serialized(Action<JsonObject> mutate)
        {
            var entry = JsonSerializer.SerializeToNode(profile)!.AsObject();
            mutate(entry);
            return new JsonArray(entry).ToJsonString();
        }

        Check("null", "$:");
        Check("[null]", "$[0]");
        Check("[", "JSON");
        Check(Serialized(entry => entry.Remove("BytecodeVersion")), "$[0].BytecodeVersion");
        Check(Serialized(entry => entry["Status"] = "verified"), "$[0].Status");
        Check(Serialized(entry => entry["OriginalSize"] = -1), "$[0].OriginalSize");
        Check(Serialized(entry => entry["OriginalSha256"] = new string('x', 64)), "$[0].OriginalSha256");
        Check(Serialized(entry => entry["PatchedSha256"] = null), "$[0].PatchedSha256");
        Check(Serialized(entry => entry["PatchedSHA256"] = profile.PatchedSha256), "$[0].PatchedSHA256");
        Check(Serialized(entry => entry["UnexpectedField"] = true), "$[0].UnexpectedField");
        Check(Serialized(entry => entry["ExecutableRelativePath"] = "UNDERTALE.exe"), "$[0].ExecutableSha256");
        Check(JsonSerializer.Serialize(new[] { profile, profile }), "$[1].Id");
    }

    internal static void Bindings(string root, CompatibilityProfile profile, string original)
    {
        string assets = Path.Combine(root, "binding-assets");
        string profiles = Path.Combine(assets, "profiles");
        string integration = Path.Combine(assets, "integration");
        Directory.CreateDirectory(profiles);
        Directory.CreateDirectory(integration);
        File.WriteAllText(Path.Combine(profiles, "registry.json"), JsonSerializer.Serialize(new[] { profile }));
        File.WriteAllText(Path.Combine(integration, "patch.csx"), "SYNTHETIC COMPILER CONTRACT ONLY");
        File.WriteAllText(Path.Combine(integration, "verify.csx"), "SYNTHETIC COMPILER CONTRACT ONLY");
        string path = Path.Combine(profiles, "bindings.json");
        string output = Path.Combine(assets, "never-created", "candidate.win");
        void Check(Action<JsonObject> mutate, string field)
        {
            var entry = BindingsFor(profile);
            mutate(entry);
            File.WriteAllText(path, entry.ToJsonString());
            Reject(() => ModBuilder.BuildAsync(original, output, Path.Combine(root, "never-run-compiler"), assets).GetAwaiter().GetResult(), path, field);
            if (Directory.Exists(Path.GetDirectoryName(output)))
                throw new Exception("Malformed profile created a candidate workspace.");
        }

        Check(entry => entry["ExpectedInputSha256"] = new string('a', 64), "$.ExpectedInputSha256");
        Check(entry => entry["BytecodeVersion"] = 17, "$.BytecodeVersion");
        Check(entry => entry.Remove("RequiredRooms"), "$.RequiredRooms");
        Check(entry => entry["Evidence"] = new JsonArray(), "$.Evidence");
        Check(entry => entry["Bindings"]!.AsArray().RemoveAt(0), "experience");
        Check(entry => entry["Bindings"]!.AsArray().Add(entry["Bindings"]![0]!.DeepClone()), "$.Bindings[34].Fact");
        Check(entry => entry["Bindings"]![0]!["EvidenceResource"] = "gml_Script_unlisted", "$.Bindings[0].EvidenceResource");
        Check(entry => entry["Bindings"]![0]!["Domain"] = "unknown domain", "$.Bindings[0].Domain");
        Check(entry => entry["Evidence"]![0]!["DecompilerSha256"] = new string('x', 64), "$.Evidence[0].DecompilerSha256");
    }

    internal static JsonObject BindingsFor(CompatibilityProfile profile)
    {
        var manifest = JsonNode.Parse(File.ReadAllText(ShippedProfile("bindings.json")))!.AsObject();
        manifest["ExpectedInputSha256"] = profile.OriginalSha256;
        manifest["BytecodeVersion"] = profile.BytecodeVersion;
        return manifest;
    }

    private static void Reject(Action action, string path, string field)
    {
        try { action(); }
        catch (InvalidDataException ex) when (ex.Message.Contains(path, StringComparison.Ordinal) &&
                                              ex.Message.Contains(field, StringComparison.Ordinal)) { return; }
        throw new Exception($"Expected profile '{path}' to reject {field} with a field diagnostic.");
    }
}
