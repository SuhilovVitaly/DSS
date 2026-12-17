using DeepSpaceSaga.Contracts;

namespace DeepSpaceSaga.Engine.Tests;

public sealed class Ep0053Us0007Tk0002Tests
{
    [Fact]
    public void BlastAcceptance()
    {
        using var game = ChapterFlow.Start();
        ChapterFlow.Confine(game);
        var saved = game.CaptureSaveState().GameState;
        Assert.Equal(0, saved.PlayerTokens);
        Assert.Equal("wake", saved.DialogueState!.ActiveDialogue!.CurrentNodeId);
        Assert.NotNull(game.TrySetSpeed(SimulationSpeed.Speed1));
        Assert.Contains("CHR-0001", saved.DemoCampaign!.MissingCrew!);
        Assert.Empty(saved.DemoCampaign.AuroraRescue!.LostCrewIds);
        Assert.Equal(SimulationEngine.LieutenantId, saved.DemoCampaign.AuroraRescue.CaptainId);
        Assert.Single(saved.SpaceObjects, o => o.ObjectType == "PlayerShip");
        Assert.NotEmpty(saved.DemoCampaign.PilotAwards);
        AuroraFlow.Reload(game);
        Assert.Equal(saved.DemoCampaign.PilotRanks!.OrderBy(p => p.Key),
            game.CaptureSaveState().GameState.DemoCampaign!.PilotRanks!.OrderBy(p => p.Key));
        Assert.Equal(saved.DemoCampaign.PilotAwards.ToArray(), game.CaptureSaveState().GameState.DemoCampaign!.PilotAwards.ToArray());
        DialogueTests.Choose(game, "wake");
        var identity = DialogueTests.Choose(game, "confirm");
        Assert.Equal("identity", identity.ActiveDialogue!.CurrentNodeId);
        Assert.Equal(saved.PlayerShipObjectId, identity.PlayerShipObjectId);
        AuroraFlow.Reload(game);
        Assert.Equal("identity", game.CaptureSnapshot().ActiveDialogue!.CurrentNodeId);
    }
}
