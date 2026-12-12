using DeepSpaceSaga.Engine.Content;
using DeepSpaceSaga.Contracts;
using System.Text.Json.Nodes;

namespace DeepSpaceSaga.Client.Tests;

public sealed class Ep0049Us0005Tk0003Tests
{
    [Fact]
    public void LossBranch()
    {
        var dir = Path.Combine(TestPaths.ClientOutput, "Scenarios/Aurora");
        var package = ScenarioContent.Load(Path.Combine(dir, "scenario.json"), "aurora")!;
        var nodes = JsonNode.Parse(File.ReadAllText(Path.Combine(dir, "Story/opening.json")))!["nodes"]!.AsArray();
        var loss = Assert.Single(nodes, n => n!["when"]!.ToString() == "ambushLost")!;
        Assert.Null(loss["next"]); Assert.Null(loss["onFailure"]); Assert.Equal("endAmbush", Assert.Single(loss["actions"]!.AsArray())!["type"]!.ToString());
        foreach (var key in new[] { "Aurora.Defeat", "Aurora.Defeat.Reason" }) Assert.NotEqual(package.Russian[key], package.English[key]);
    }
}
