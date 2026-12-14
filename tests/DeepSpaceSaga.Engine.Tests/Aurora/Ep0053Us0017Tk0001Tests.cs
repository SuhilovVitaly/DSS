using DeepSpaceSaga.Contracts;

namespace DeepSpaceSaga.Engine.Tests;

public sealed class Ep0053Us0017Tk0001Tests
{
    [Fact]
    public void BuyAcceptance()
    {
        using var game = ChapterFlow.Start();
        ChapterFlow.BuyHull(game);
        Assert.Empty(game.CaptureSnapshot().CarrierOperations!.OwnedDrones);
        long start = game.PlayerCredits;
        ChapterFlow.Drone(game);
        ChapterFlow.Drone(game, "shmel");
        var wing = game.CaptureSnapshot().CarrierOperations!.OwnedDrones;
        Assert.Equal(2, wing.Select(d => d.Id).Distinct().Count());
        Assert.False(game.ExecuteDemoCampaign(ChapterFlow.Order(game, "mukha", ShopAction.BuyDrone)).Applied);
        Assert.Equal(start - 530, game.PlayerCredits);
        AuroraFlow.Reload(game);
        var loaded = game.CaptureSnapshot().CarrierOperations!.OwnedDrones;
        Assert.Equal(wing.Select(d => d.Id), loaded.Select(d => d.Id));
        Assert.All(ChapterFlow.Store(game).Slots.Where(s => s.Kind == AuroraSlotKind.Equipment), s => Assert.Null(s.ItemId));
    }
}
