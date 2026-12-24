using DeepSpaceSaga.Contracts;

namespace DeepSpaceSaga.Engine.Tests;

public class Alpha5922
{
    private static CancelTransportCommand Cancel(SimulationEngine game)
    {
        var cost = Assert.Single(ChapterFlow.Board(game).Cancellations);
        return new("cancel", game.CaptureSnapshot().DemoCampaign!.Revision, cost.ContractId) { ExpectedCancellation = cost };
    }

    [Fact]
    public void ChargeAndDebt()
    {
        foreach (int money in new[] { 10, 25 })
        {
            using var game = ChapterFlow.Start();
            ChapterFlow.Freeport(game);
            ChapterFlow.Funds(game, money);
            var job = ChapterFlow.Accept(game, "cargo");
            var cancel = Cancel(game);
            Assert.Equal(new ChapterCancellation(job.ContractId, money, 25 - money, false), cancel.ExpectedCancellation);
            var stale = cancel with { CommandId = "stale", ExpectedCancellation = cancel.ExpectedCancellation! with { Debit = 0 } };
            Assert.Equal("quote_changed", game.ExecuteDemoCampaign(stale).Reason);
            Assert.Equal(money, game.PlayerCredits);
            Assert.Equal(0, ChapterFlow.Board(game).Debt);
            Assert.True(game.ExecuteDemoCampaign(cancel).Applied);
            Assert.Equal(25 - money, ChapterFlow.Board(game).Debt);
            Assert.Equal(0, game.PlayerCredits);
            Assert.Empty(ChapterFlow.Board(game).Cancellations);
            Assert.Empty(game.CaptureSaveState().GameState.DemoCampaign!.Ledger!.Seals);
        }
    }

    [Fact]
    public void AtPortVsInSpace()
    {
        foreach (bool fly in new[] { false, true })
        {
            using var game = ChapterFlow.Start();
            ChapterFlow.Freeport(game);
            ChapterFlow.Accept(game, "passenger");
            if (fly) ChapterFlow.Send(game, "rescue-bridge", NavigationComputerCommandTypes.Undock);
            AuroraFlow.Reload(game);
            var command = Cancel(game);
            Assert.Equal(fly, command.ExpectedCancellation!.ReturnRequired);
            Assert.True(game.ExecuteDemoCampaign(command).Applied);
            AuroraFlow.Reload(game);
            Assert.True(game.ExecuteDemoCampaign(command).Applied);
            Assert.Equal(25, ChapterFlow.Board(game).Debt);
            Assert.Equal(fly, Assert.Single(ChapterFlow.Board(game).Obligations).ReturnRequired);
            var world = game.CaptureSaveState().GameState;
            Assert.Equal(fly ? 1 : 0, world.SpaceObjects.Single(o => o.ObjectId == world.PlayerShipObjectId).Passengers?.Count ?? 0);
        }
    }

    [Fact]
    public void ExpiredAndReplay()
    {
        using var game = ChapterFlow.Start();
        ChapterFlow.Freeport(game);
        var job = ChapterFlow.Accept(game, "cargo");
        var cancel = Cancel(game);
        var now = game.CaptureSnapshot();
        var expired = game.CaptureSaveStateForTests(job.DeadlineGameTimeMs + 1, SimulationSpeed.Speed0,
            now.MotionTimeMs + (job.DeadlineGameTimeMs - now.GameTimeMs) / 300);
        game.LoadScenario(expired, true);
        Assert.False(game.ExecuteDemoCampaign(cancel).Applied);
        Assert.Equal(25, ChapterFlow.Board(game).Debt);
        Assert.Equal("failed", Assert.Single(ChapterFlow.Board(game).Obligations).Status);
        Assert.Empty(ChapterFlow.Board(game).Cancellations);
    }
}
