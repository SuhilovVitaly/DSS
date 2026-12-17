using DeepSpaceSaga.Contracts;

namespace DeepSpaceSaga.Engine.Tests;

public sealed class Ep0053Us0014Tk0003Tests
{
    [Fact]
    public void PriceAcceptance()
    {
        using var game = ChapterFlow.Start();
        ChapterFlow.Freeport(game, "shop");
        var shop = ChapterFlow.Store(game);
        Assert.Equal(0, game.CaptureSnapshot().PlayerCredits);
        Assert.Empty(shop.Slots);
        Assert.Equal("carrier", shop.Offers.Single(o => o.Id == "wreck").Blocker);
        var hull = shop.Offers.Single(o => o.Category == "hull");
        Assert.Equal(hull.Price * 3 / 10, hull.Due);
        var command = ChapterFlow.Order(game, "wreck", ShopAction.Install, "platform-1");
        Assert.Equal("visit", game.ExecuteDemoCampaign(command with { VisitId = "stale" }).Reason);
        Assert.False(game.ExecuteDemoCampaign(command with { CommandId = "again" }).Applied);
        AuroraFlow.Reload(game);
        Assert.Equal(shop.VisitId, ChapterFlow.Store(game).VisitId);
        Assert.Equal(shop.Offers.ToArray(), ChapterFlow.Store(game).Offers.ToArray());
    }
}
