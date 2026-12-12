using DeepSpaceSaga.Engine.Content;
using DeepSpaceSaga.Contracts;
using System.Text.Json.Nodes;

namespace DeepSpaceSaga.Client.Tests;

public sealed class Ep0049Us0003Tk0004Tests
{
    [Fact]
    public void SceneGraph()
    {
        var dir = Path.Combine(TestPaths.ClientOutput, "Scenarios/Aurora");
        var package = ScenarioContent.Load(Path.Combine(dir, "scenario.json"), "aurora")!;
        var nodes = JsonNode.Parse(File.ReadAllText(Path.Combine(dir, "Story/opening.json")))!["nodes"]!.AsArray();
        var course = nodes.Single(n => n!["id"]!.ToString() == "course")!;
        var action = Assert.Single(course["actions"]!.AsArray())!;
        Assert.Equal("showSabotage", action["type"]!.ToString());
        Assert.Equal("2500", action["args"]!["movingMs"]!.ToString());
        Assert.Equal("openingPrisoner", action["args"]!["participant"]!.ToString());
        Assert.Equal("evacuationConfirmed", nodes.Single(n => n!["id"]!.ToString() == course["next"]!.ToString())!["when"]!.ToString());
        foreach (var lang in new[] { package.Russian, package.English })
            foreach (var key in new[] { "Captive", "Explosion", "Escape" }) Assert.False(string.IsNullOrWhiteSpace(lang["Aurora.Sabotage." + key]));
    }
}
