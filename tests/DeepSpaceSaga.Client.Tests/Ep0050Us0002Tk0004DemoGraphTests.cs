using DeepSpaceSaga.Engine.Content;

namespace DeepSpaceSaga.Client.Tests;

public sealed class Ep0050Us0002Tk0004DemoGraphTests
{
    [Fact]
    public void VerifyDemoGraph()
    {
        var package = ScenarioContent.Load(Path.Combine(AppContext.BaseDirectory, "Scenarios/Demo/scenario.json"), "demo")!;
        Assert.Equal("Story/opening.json", package.Manifest.Story);
        Assert.Equal("dialogue.station-docking", package.Manifest.DockRequested);
        Assert.Equal("dialogue.sensor-pirate-contact", package.Manifest.SensorContact);
        var graph = package.Graph!;
        string? id = graph.Entry;
        foreach (var action in new[] { "beginOpening", "enterAmbush", "pause", "interrogate", "revealOutpost", "recommendRefuel", "guide" })
        {
            var node = graph.Node(id!);
            Assert.Equal(action, Assert.Single(node.Actions).Type);
            id = node.Next;
        }
        Assert.Null(id);
        var loss = graph.Node(graph.Handler("interrogate")!.OnFailure!);
        Assert.Equal("demo.main.survived-opening-loss", loss.Guard!.Get("key"));
        var campaign = graph.Campaign!;
        Assert.Contains("survivedLoss", campaign.StationVisited);
        Assert.Equal(new[] { "first-job", "dangerous-job", "captain" }, campaign.QuestChanged);
        Assert.Equal(new[] { "freight", "bounty" }, campaign.Radio);
        Assert.Equal(3, campaign.Outcome.Count);
    }
}
