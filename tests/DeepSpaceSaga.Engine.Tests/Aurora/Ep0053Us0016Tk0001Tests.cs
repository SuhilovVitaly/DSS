using DeepSpaceSaga.Contracts;

namespace DeepSpaceSaga.Engine.Tests;

public sealed class Ep0053Us0016Tk0001Tests
{
    [Fact]
    public void FitAcceptance()
    {
        using var game = ChapterFlow.Start();
        ChapterFlow.BuyHull(game);
        var max = game.CaptureSnapshot().CarrierOperations!.HullMax;
        ChapterFlow.Fit(game, "wreck");
        ChapterFlow.Fit(game, "trap", "platform-2");
        Assert.False(game.ExecuteDemoCampaign(ChapterFlow.Order(game, "tank", ShopAction.Install, "platform-2")).Applied);
        Assert.False(game.ExecuteDemoCampaign(ChapterFlow.Order(game, "tank", ShopAction.Install, "bay-1")).Applied);
        ChapterFlow.Fit(game, "hold", action: ShopAction.Replace);
        AuroraFlow.Reload(game);
        var stock = ChapterFlow.Store(game).Offers.Single(o => o.Id == "wreck");
        Assert.Equal(1, stock.Stored);
        Assert.Equal(0, stock.Due);
        long money = game.PlayerCredits;
        ChapterFlow.Fit(game, "wreck", action: ShopAction.Replace);
        Assert.Equal(money, game.PlayerCredits);
        Assert.Equal(0, ChapterFlow.Store(game).Offers.Single(o => o.Id == "wreck").Stored);
        Assert.Equal(max, game.CaptureSnapshot().CarrierOperations!.HullMax);
    }
}
