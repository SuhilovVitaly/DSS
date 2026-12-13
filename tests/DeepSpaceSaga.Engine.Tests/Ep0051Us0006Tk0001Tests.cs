using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Engine.Content;
using DeepSpaceSaga.Engine.Scenario;
using DeepSpaceSaga.Engine.Tests.Demo;
using DeepSpaceSaga.Engine.TacticalBattle;
using DeepSpaceSaga.Engine.LocalClient;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace DeepSpaceSaga.Engine.Tests;

public sealed class Ep0051Us0006Tk0001Tests
{
    [Fact]
    public void ValidAndMalformedCatalog()
    {

        using var pair = new ScenarioPair();
        ScenarioContent Get() => ScenarioContent.Load(pair.FileFor("a"), "a")!;
        Assert.Empty(ScenarioPointReader.Read(Get()).Points);
        string file = Install(pair);
        var scope = Get(); var raw = File.ReadAllText(file);
        Assert.Equal("end", Assert.Single(ScenarioPointReader.Read(scope).Points).NodeId);
        foreach (string invalid in new[] { raw.Replace("dialogue\"", "script\""), raw.Replace("number\":1", "number\":2"), raw.Replace("\"end\"", "\"missing\""), raw.Replace("\"a2\"", "\"absent\""), raw.Replace("\"seed\":1", "\"seed\":1,\"seed\":2"), raw.Replace("\"op\"", "\"next\":1,\"op\"") })
        {
            File.WriteAllText(file, invalid);
            Assert.Contains("points.json", Assert.Throws<ContentException>(() => ScenarioPointReader.Read(scope)).Message);
        }
        Assert.Throws<ContentException>(() => ScenarioPointReader.Read(scope with { Manifest = scope.Manifest with { DebugPoints = "../b/local.json" } }));
    }
    internal static string Install(ScenarioPair p, string id = "a")
    {
        string Write(string name, object data) { string file = Path.Combine(p.Folder(id), name); File.WriteAllText(file, JsonSerializer.Serialize(data)); return file; }
        var manifest = JsonNode.Parse(File.ReadAllText(p.Manifest(id)))!;
        manifest["debugPoints"] = "points.json"; manifest["story"] = "story.json";
        File.WriteAllText(p.Manifest(id), manifest.ToJsonString());
        Write("story.json", new
        {
            entry = "intro",
            nodes = new object[]{
new{id="intro",when="start",actions=new[]{new{type="dialogue",args=new{dialogueId="x"}}},next="decision"},
new{id="decision",when="choice",actions=Array.Empty<object>(),next="end"},
new{id="end",when="choice",actions=Array.Empty<object>()}}
        });
        return Write("points.json", new
        {
            version = 1,
            scenarioId = id,
            storyVersion = 1,
            seed = 1,
            points = new[]{
new{number=1,nodeId="end",when="nodeEntry",titleKey=id,descriptionKey=id+"2",
recipe=new[]{new{op="dialogue",args=new{dialogueId="x",choiceId="continue"}}}}}
        });

    }

    [Fact]
    public void RejectIncompatibleActionsBeforeStarting()
    {
        using var pair = new ScenarioPair();
        string file = Install(pair);
        var content = ScenarioContent.Load(pair.FileFor("a"), "a")!;
        var points = JsonNode.Parse(File.ReadAllText(file))!;
        var recipe = points["points"]![0]!["recipe"]!.AsArray();
        foreach (string op in new[] { "capture", "advanceMotion" })
        {
            recipe[0] = new JsonObject { ["op"] = op, ["args"] = op == "capture" ? new JsonObject() : new JsonObject { ["movingMs"] = 2500 } };
            File.WriteAllText(file, points.ToJsonString());
            Assert.Contains("recipe[0]", Assert.Throws<ContentException>(() => ScenarioPointReader.Read(content)).Message);
        }
    }
}
