using DeepSpaceSaga.Contracts;

namespace DeepSpaceSaga.Engine.Tests;

public sealed class Ep0053Us0016Tk0002Tests
{
    [Fact]
    public void CapacityAcceptance()
    {
        using var game = ChapterFlow.Start();
        ChapterFlow.BuyHull(game);
        ChapterFlow.Fit(game, "cabin");
        ChapterFlow.Fit(game, "tank", "platform-2");
        AuroraFlow.Reload(game);
        var state = ChapterFlow.Store(game);
        Assert.Equal(2, state.FreeCabins);
        Assert.Equal(200, state.TankKg);
        Assert.Equal(2000, state.FreeHoldKg);
        ChapterFlow.Fit(game, "hold", "platform-2", ShopAction.Replace);
        Assert.Equal(150, ChapterFlow.Store(game).TankKg);
        Assert.Equal(2500, ChapterFlow.Store(game).FreeHoldKg);
        ChapterFlow.Accept(game, "cargo", "relay");
        Assert.False(game.ExecuteDemoCampaign(ChapterFlow.Order(game, "hold", ShopAction.Remove, "platform-2")).Applied);
        ChapterFlow.Accept(game, "passenger", "relay");
        ChapterFlow.Accept(game, "passenger", "drift");
        Assert.False(game.ExecuteDemoCampaign(ChapterFlow.Order(game, "cabin", ShopAction.Remove, "platform-1")).Applied);
        Assert.Equal(0, ChapterFlow.Store(game).FreeCabins);
    }
}
