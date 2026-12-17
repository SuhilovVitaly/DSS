using DeepSpaceSaga.Engine.Scenario;

namespace DeepSpaceSaga.Engine.Tests;

public sealed class Ep0053Us0001Tk0004Tests
{
    [Fact]
    public void ResumeAcceptance()
    {
        using var game = AuroraFlow.Start();
        DialogueTests.Choose(game, "continue");
        var save = game.CaptureSaveState();
        var state = save.GameState;
        var context = state.ScenarioContext!;
        var campaign = state.DemoCampaign!;
        var mark = ChapterCheckpoint.Create(context, campaign, state.PlayerShipObjectId!);
        Assert.NotEqual(mark, ChapterCheckpoint.Create(context with { NodeId = "wrong" }, campaign, state.PlayerShipObjectId!));
        Assert.NotEqual(mark, ChapterCheckpoint.Create(context with { CampaignRunId = "other" }, campaign, state.PlayerShipObjectId!));
        Assert.NotEqual(mark, ChapterCheckpoint.Create(context with { AppliedEventIds = [] }, campaign, state.PlayerShipObjectId!));
        var mixed = state with { DemoCampaign = campaign with { ChapterCheckpoint = mark } };
        Assert.Throws<ScenarioException>(() => game.LoadScenario(save with { GameState = mixed }, true));
        var inconsistent = state with { ScenarioContext = context with { StoryVersion = 2 } };
        Assert.Throws<ScenarioException>(() => game.LoadScenario(save with { GameState = inconsistent }, true));
        AuroraFlow.Reload(game);
        Assert.Equal(context.Revision, game.PointOwner!.Revision);
        Assert.Equal(context.AppliedEventIds.ToArray(), game.PointOwner.AppliedEventIds.ToArray());
        Assert.Equal(state.DialogueState!.ActiveDialogue!.CurrentNodeId, game.CaptureSnapshot().ActiveDialogue!.CurrentNodeId);
    }
}
