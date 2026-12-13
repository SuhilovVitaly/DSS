using System.Text.Json.Nodes;
using DeepSpaceSaga.Engine.Content;
using DeepSpaceSaga.Engine.Scenario;

namespace DeepSpaceSaga.Engine.Tests;

public sealed class Ep0050Us0005Tk0002SaveOwnerTests
{
    [Fact]
    public void VerifySaveOwner()
    {
        using var pair = new ScenarioPair();
        var path = pair.FileFor("a");
        var world = JsonNode.Parse(File.ReadAllText(path))!;
        world["gameState"]!["masterSeed"] = 1234;
        File.WriteAllText(path, world.ToJsonString());
        using var first = EngineContentLoader.CreateEngineFromSettingsFile(pair.Settings);
        using var second = EngineContentLoader.CreateEngineFromSettingsFile(pair.Settings);
        var save = first.CaptureSaveState();
        var context = Assert.IsType<ScenarioContext>(save.GameState.ScenarioContext);
        Assert.NotEqual(context.CampaignRunId, second.CaptureSnapshotForTests().Scenario!.CampaignRunId);
        Assert.Equal(save.GameState.MasterSeed, second.CaptureSaveState().GameState.MasterSeed);
        Assert.Equal(first.CaptureSnapshotForTests().Objects.Select(o => o.ObjectId),
            second.CaptureSnapshotForTests().Objects.Select(o => o.ObjectId));
        second.LoadScenario(save, isSave: true);
        Assert.Equal(context.View, second.CaptureSnapshotForTests().Scenario);
        Assert.Equal(context.Revision, second.CaptureSaveState().GameState.ScenarioContext!.Revision);
        var receipt = new ScenarioEventReceipt("one", "effect");
        foreach (var bad in new[] { context with { Revision = -1 },
            context with { Revision = 2, AppliedEventIds = [receipt, receipt] } })
        {
            Assert.Throws<ScenarioException>(() => second.LoadScenario(save with
            { GameState = save.GameState with { ScenarioContext = bad } }, isSave: true));
            Assert.Equal(context.View, second.CaptureSnapshotForTests().Scenario);
        }
    }
}
