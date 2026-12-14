using DeepSpaceSaga.Contracts;

namespace DeepSpaceSaga.Engine.Tests;

public sealed class Ep0053Us0015Tk0003Tests
{
    [Fact]
    public void SwapAcceptance()
    {
        using var game = ChapterFlow.Start();
        ChapterFlow.Freeport(game);
        ChapterFlow.Trip(game);
        ChapterFlow.Funds(game, 1199);
        var before = ChapterFlow.Store(game);
        Assert.False(game.ExecuteDemoCampaign(ChapterFlow.Order(game, "hull", ShopAction.Exchange)).Applied);
        Assert.Equal(before.ShipId, ChapterFlow.Store(game).ShipId);
        ChapterFlow.Funds(game, 1200);
        var command = ChapterFlow.Order(game, "hull", ShopAction.Exchange);
        Assert.False(game.ExecuteDemoCampaign(command with { CommandId = "stale", ExpectedRevision = 0 }).Applied);
        var receipt = game.ExecuteDemoCampaign(command);
        Assert.True(receipt.Applied, receipt.Reason);
        AuroraFlow.Reload(game);
        var after = ChapterFlow.Store(game);
        Assert.True(after.LightCarrier);
        Assert.NotEqual(before.ShipId, after.ShipId);
        Assert.Equal(before.FuelKg, after.FuelKg);
        Assert.Equal(before.FoodDays, after.FoodDays);
        Assert.Equal(2000, after.FreeHoldKg);
        Assert.Null(after.Invitation);
        Assert.True(game.ExecuteDemoCampaign(command).Applied);
        Assert.Equal(0, game.CaptureSnapshot().PlayerCredits);
    }
}
