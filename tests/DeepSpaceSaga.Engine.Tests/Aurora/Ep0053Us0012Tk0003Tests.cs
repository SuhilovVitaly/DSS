

namespace DeepSpaceSaga.Engine.Tests;

public sealed class Ep0053Us0012Tk0003Tests
{
    [Fact]
    public void HandoffAcceptance()
    {
        using var game = ChapterFlow.Start();
        ChapterFlow.Freeport(game);
        var cargo = ChapterFlow.Accept(game, "cargo");
        var passenger = ChapterFlow.Accept(game, "passenger");
        Assert.False(ChapterFlow.Deliver(game, cargo).Applied);
        ChapterFlow.Pier(game);
        Assert.False(ChapterFlow.Deliver(game, cargo, "relay").Applied);
        Assert.True(ChapterFlow.Deliver(game, cargo).Applied);
        Assert.False(ChapterFlow.Deliver(game, cargo).Applied);
        Assert.Equal(cargo.Payout, game.CaptureSnapshot().PlayerCredits);
        Assert.True(ChapterFlow.Deliver(game, passenger).Applied);
        AuroraFlow.Reload(game);
        Assert.Equal(cargo.Payout + passenger.Payout, game.CaptureSnapshot().PlayerCredits);
        Assert.Equal(4, ChapterFlow.Board(game).Loyalty);
        Assert.Empty(game.CaptureSaveState().GameState.DemoCampaign!.Ledger!.Seals);
    }
}
