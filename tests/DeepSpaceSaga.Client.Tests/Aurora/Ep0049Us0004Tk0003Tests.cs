using DeepSpaceSaga.Engine.Content;
using DeepSpaceSaga.Contracts;
using System.Text.Json.Nodes;

namespace DeepSpaceSaga.Client.Tests;

public sealed class Ep0049Us0004Tk0003Tests
{
    [Fact]
    public void OneExit()
    {
        var dir = Path.Combine(TestPaths.ClientOutput, "Scenarios/Aurora");
        var package = ScenarioContent.Load(Path.Combine(dir, "scenario.json"), "aurora")!;
        var nodes = JsonNode.Parse(File.ReadAllText(Path.Combine(dir, "Story/opening.json")))!["nodes"]!.AsArray();
        var handover = Assert.Single(nodes, n => n!["when"]!.ToString() == "evacuationConfirmed")!;
        Assert.Equal("handOverShuttle", Assert.Single(handover["actions"]!.AsArray())!["type"]!.ToString());
        Assert.Null(handover["next"]);
        var previous = Assert.Single(nodes, n => n!["next"]?.ToString() == handover["id"]!.ToString())!;
        Assert.Equal("motionReached", previous["when"]!.ToString());
        Assert.DoesNotContain(nodes, n => n!["onFailure"]?.ToString() == handover["id"]!.ToString());
    }
}
