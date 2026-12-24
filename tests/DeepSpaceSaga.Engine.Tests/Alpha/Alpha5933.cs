using DeepSpaceSaga.Contracts;

namespace DeepSpaceSaga.Engine.Tests;

public class Alpha5933
{
    [Fact]
    public void PriceBoundary()
    {
        using var game = ChapterFlow.Start();
        ChapterFlow.Freeport(game);
        Assert.Equal(new ChapterKit(1200, 350, 1550, false, "flight"), ChapterFlow.Store(game).Goal);
        ChapterFlow.Trip(game);
        ChapterFlow.Funds(game, 1549);
        Assert.Equal(new ChapterKit(1200, 350, 1, false, null), ChapterFlow.Store(game).Goal);
        ChapterFlow.Funds(game, 1550);
        Assert.Equal(0, ChapterFlow.Store(game).Goal!.Missing);
        Assert.True(game.ExecuteDemoCampaign(ChapterFlow.Order(game, "hull", ShopAction.Exchange)).Applied);
        Assert.Equal(new ChapterKit(0, 350, 0, false, null), ChapterFlow.Store(game).Goal);
        ChapterFlow.Fit(game, "wreck");
        Assert.Equal(0, game.PlayerCredits);
        Assert.True(ChapterFlow.Store(game).Goal!.Installed);
    }

    [Fact]
    public void StoredIsFree()
    {
        using var game = ChapterFlow.Start();
        ChapterFlow.BuyHull(game);
        ChapterFlow.Fit(game, "wreck");
        ChapterFlow.Fit(game, "wreck", action: ShopAction.Remove);
        var money = game.PlayerCredits;
        AuroraFlow.Reload(game);
        Assert.Equal(new ChapterKit(0, 0, 0, false, null), ChapterFlow.Store(game).Goal);
        ChapterFlow.Fit(game, "wreck");
        Assert.Equal(money, game.PlayerCredits);
        Assert.True(ChapterFlow.Store(game).Goal!.Installed);
    }

    [Fact]
    public void RecomputeOnVisit()
    {
        using var game = ChapterFlow.Start();
        ChapterFlow.Freeport(game);
        ChapterFlow.Trip(game);
        var store = ChapterFlow.Store(game);
        Assert.True(game.ExecuteDemoCampaign(ChapterFlow.Order(game, store.Invitation!.Id, ShopAction.Defer)).Applied);
        Assert.Equal(store.Goal, ChapterFlow.Store(game).Goal);
        var empty = store with { Offers = [.. store.Offers.Select(i => i.Id == "wreck" ? i with { Stock = 0 } : i)] };
        Assert.Equal("stockout", SimulationEngine.EquipmentGoal(empty, 5000)!.Blocker);
        Assert.Null(SimulationEngine.EquipmentGoal(store with { Offers = [] }, 5000));
        ChapterFlow.Funds(game, 5000);
        Assert.True(game.ExecuteDemoCampaign(ChapterFlow.Order(game, "hull", ShopAction.Exchange)).Applied);
        ChapterFlow.Fit(game, "optical");
        ChapterFlow.Fit(game, "cabin", "platform-2");
        Assert.Equal(new ChapterKit(0, 350, 0, false, "slot"), ChapterFlow.Store(game).Goal);
        var broken = ChapterFlow.Store(game) with { Slots = [new("platform-1", AuroraSlotKind.Equipment, "wreck", Operational: false)] };
        Assert.False(SimulationEngine.EquipmentGoal(broken, 5000)!.Installed);
        ChapterFlow.Send(game, "rescue-bridge", NavigationComputerCommandTypes.Undock);
        Assert.Null(ChapterFlow.Store(game).Goal);
    }
}
