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
        manifest["dockRequested"] = "x";
        File.WriteAllText(pair.Manifest("a"), manifest.ToJsonString());
        Assert.Throws<ContentException>(() => ScenarioContent.Load(pair.FileFor("a"), "a"));
    }
}
