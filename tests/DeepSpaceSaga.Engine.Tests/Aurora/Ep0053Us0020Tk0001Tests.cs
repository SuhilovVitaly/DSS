using DeepSpaceSaga.Contracts;

namespace DeepSpaceSaga.Engine.Tests;

public sealed class Ep0053Us0020Tk0001Tests
{
    [Fact]
    public void FuelAcceptance()
    {
        using var game = ChapterFlow.Start();
        ChapterFlow.Freeport(game);
        var first = ChapterFlow.Board(game).Offers.Single(o => o.Type == "cargo" && o.ObjectiveId == "pier");
        Assert.True(first.Budget!.NetTokens > 0);
        Assert.Null(first.Budget.UnavailableReason);
        Assert.Equal(0, game.PlayerCredits);
        ChapterFlow.Trip(game);
        var before = ChapterFlow.Store(game);
        var refill = ChapterFlow.Order(game, "fuel", ShopAction.Refill, quantity: 20);
        long start = game.PlayerCredits;
        Assert.True(game.ExecuteDemoCampaign(refill).Applied);
        Assert.True(game.ExecuteDemoCampaign(refill).Applied);
        Assert.Equal(before.FuelKg + 20, ChapterFlow.Store(game).FuelKg);
        Assert.Equal(start - 40, game.PlayerCredits);
        Assert.False(game.ExecuteDemoCampaign(ChapterFlow.Order(game, "food", ShopAction.Refill, quantity: 99)).Applied);
        Assert.False(game.ExecuteDemoCampaign(ChapterFlow.Order(game, "fuel", ShopAction.Refill, quantity: 3001)).Applied);
        ChapterFlow.Funds(game, 9);
        var food = ChapterFlow.Order(game, "food", ShopAction.Refill, quantity: 2);
        Assert.False(game.ExecuteDemoCampaign(food).Applied);
        Assert.Equal(before.FoodDays, ChapterFlow.Store(game).FoodDays);
        Assert.Equal(9, game.PlayerCredits);
    }
}
