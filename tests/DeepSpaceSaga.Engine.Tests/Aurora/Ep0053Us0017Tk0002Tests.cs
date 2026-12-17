using DeepSpaceSaga.Contracts;

namespace DeepSpaceSaga.Engine.Tests;

public sealed class Ep0053Us0017Tk0002Tests
{
    [Fact]
    public void HireAcceptance()
    {
        using var game = ChapterFlow.Start();
        ChapterFlow.BuyHull(game);
        ChapterFlow.Drone(game);
        ChapterFlow.Drone(game);
        var wing = game.CaptureSnapshot().CarrierOperations!.OwnedDrones;
        Assert.Single(wing, d => d.CrewId == SimulationEngine.LieutenantId);
        Assert.Single(wing, d => d.CrewId == "");
        var saved = game.CaptureSaveState();
        ChapterFlow.Accept(game, "passenger", "relay");
        Assert.False(game.ExecuteDemoCampaign(ChapterFlow.Order(game, "pilot", ShopAction.Hire)).Applied);
        game.LoadScenario(saved, true);
        ChapterFlow.Funds(game, 149);
        Assert.False(game.ExecuteDemoCampaign(ChapterFlow.Order(game, "pilot", ShopAction.Hire)).Applied);
        ChapterFlow.Funds(game, 190);
        var hired = game.ExecuteDemoCampaign(ChapterFlow.Order(game, "pilot", ShopAction.Hire));
        Assert.True(hired.Applied, hired.Reason);
        AuroraFlow.Reload(game);
        var loaded = ChapterFlow.Store(game).Slots.Where(s => s.Kind == AuroraSlotKind.Drone).ToArray();
        Assert.Equal(2, loaded.Select(s => s.PilotId).Distinct().Count());
        Assert.All(loaded, s => Assert.True(s.Operational));
        ChapterFlow.Advance(game, 288000);
        Assert.Equal(20, game.PlayerCredits);
        Assert.Equal(20, game.CaptureSnapshot().DemoCampaign!.Company!.Upkeep!.Paid);
    }
}
