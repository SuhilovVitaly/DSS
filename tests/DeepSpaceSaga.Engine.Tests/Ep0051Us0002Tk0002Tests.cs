using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Engine.Content;
using DeepSpaceSaga.Engine.Scenario;
using DeepSpaceSaga.Engine.Tests.Demo;
using DeepSpaceSaga.Engine.TacticalBattle;
using DeepSpaceSaga.Engine.LocalClient;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace DeepSpaceSaga.Engine.Tests;

public sealed class Ep0051Us0002Tk0002Tests
{
    [Fact]
    public void AdvanceFromFacts()
    {

        using var pair = new ScenarioPair(); var file = Install(pair);
        using var e = SimulationEngine.CreateFromSettingsFile(pair.Settings);
        var before = ScenarioLoader.Serialize(e.CaptureSaveState());
        var request = new ScenarioPointRequest(Guid.NewGuid(), Guid.Empty, e.ListScenarioPoints().Revision);
        Assert.Equal(PointFailure.Stale, Assert.Throws<PointException>(() => e.PreparePoint(request with { ExpectedRevision = request.ExpectedRevision + 1 })).Reason);
        using var lease = e.PreparePoint(request); using var first = lease.World;
        Assert.Equal(1, first.ListScenarioPoints().LastReached); Assert.Equal("debug", first.PointOwner!.BranchKind);
        Assert.Equal(before, ScenarioLoader.Serialize(e.CaptureSaveState()));
        Assert.Equal(e.PointOwner!.CampaignRunId, first.PointOwner.CampaignRunId);
        using var second = first.PreparePoint(request with { ExpectedRevision = first.ListScenarioPoints().Revision }); using var end = second.World;
        Assert.Equal(2, end.ListScenarioPoints().LastReached);
        Assert.Equal(PointFailure.End, Assert.Throws<PointException>(() => end.PreparePoint(request with { ExpectedRevision = end.ListScenarioPoints().Revision })).Reason);
    }
    internal static string Install(ScenarioPair pair)
    {
        string file = Ep0051Us0006Tk0001Tests.Install(pair);
        var catalog = JsonNode.Parse(File.ReadAllText(file))!;
        var points = catalog["points"]!.AsArray(); var p = points[0]!;
        p["recipe"]!.AsArray().Add(p["recipe"]![0]!.DeepClone());
        var q = p.DeepClone(); q["number"] = 2; q["nodeId"] = "done"; points.Add(q);
        File.WriteAllText(file, catalog.ToJsonString());
        string graph = Path.Combine(pair.Folder("a"), "story.json");
        var story = JsonNode.Parse(File.ReadAllText(graph))!; var nodes = story["nodes"]!.AsArray();
        nodes[0]!["actions"] = new JsonArray(); nodes[2]!["next"] = "done";
        nodes.Add(new JsonObject { ["id"] = "done", ["when"] = "choice", ["actions"] = new JsonArray() });
        File.WriteAllText(graph, story.ToJsonString()); return file;
    }
}
