using System.Text.Json.Nodes;
using DeepSpaceSaga.Engine.Content;

namespace DeepSpaceSaga.Engine.Tests;

public sealed class Ep0050Us0002Tk0003WorldHooksTests
{
    [Fact]
    public void VerifyWorldHooks()
    {
        using var pair = new ScenarioPair();
        var manifest = JsonNode.Parse(File.ReadAllText(pair.Manifest("a")))!;
        manifest["sensorContact"] = "x";
        File.WriteAllText(pair.Manifest("a"), manifest.ToJsonString());
        Assert.Throws<ContentException>(() => ScenarioContent.Load(pair.FileFor("a"), "a"));
        string path = Path.Combine(pair.Folder("a"), "local.json");
        var data = JsonNode.Parse(File.ReadAllText(path))!;
        data["dialogues"]![0]!["allowManualStart"] = false;
        File.WriteAllText(path, data.ToJsonString());
        Assert.Equal("x", ScenarioContent.Load(pair.FileFor("a"), "a")!.Manifest.SensorContact);
        Assert.Null(ScenarioContent.Load(pair.FileFor("b"), "b")!.Manifest.SensorContact);
        foreach (var field in new[] { "sensorContact", "dockRequested" })
        {
            var copy = manifest.DeepClone();
            copy.AsObject().Remove("sensorContact");
            copy[field] = "x";
            File.WriteAllText(pair.Manifest("a"), copy.ToJsonString());
            Ep0050Us0006Tk0001FlowSchemaTests.Story(pair, "a", """
                {"entry":"bad","nodes":[{"id":"bad","when":"start","actions":[{"type":"dialogue","args":{"dialogueId":"x"}}]}]}
                """);
            var error = Assert.Throws<ContentException>(() => ScenarioContent.Load(pair.FileFor("a"), "a"));
            Assert.Contains("bad", error.Message);
            Assert.Contains("world event", error.Message);
        }
        manifest["dockRequested"] = "x";
        File.WriteAllText(pair.Manifest("a"), manifest.ToJsonString());
        Assert.Throws<ContentException>(() => ScenarioContent.Load(pair.FileFor("a"), "a"));
    }
}
