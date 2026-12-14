using DeepSpaceSaga.Contracts;

namespace DeepSpaceSaga.Engine.Tests;

public sealed class Ep0053Us0012Tk0005Tests
{
    [Fact]
    public void ExpiryAcceptance()
    {
        foreach (long end in new[] { 99L, 100, 101 })
        {
            var hit = SimulationEngine.Visit(0, 150, t => (100 - t) * .001, t => t, end, null);
            Assert.Equal(100, hit.First);
            Assert.Equal(end >= 100, hit.Current.HasValue);
        }
        var pass = SimulationEngine.Visit(0, 500, t => (Math.Abs(200 - t) - 50) * .001, t => t, 200, null);
        Assert.Equal(150, pass.First);
        Assert.Null(pass.Current);
        using var game = ChapterFlow.Start();
        ChapterFlow.Freeport(game);
        var job = ChapterFlow.Accept(game, "passenger");
        ChapterFlow.Accept(game, "cargo");
        ChapterFlow.Send(game, "rescue-bridge", NavigationComputerCommandTypes.Undock);
        var cancel = new CancelTransportCommand("cancel", game.CaptureSnapshot().DemoCampaign!.Revision, job.ContractId);
        Assert.True(game.ExecuteDemoCampaign(cancel).Applied);
        Assert.True(game.ExecuteDemoCampaign(cancel).Applied);
        ChapterFlow.Advance(game, 576001);
        AuroraFlow.Reload(game);
        var board = ChapterFlow.Board(game);
        Assert.Equal(50, board.Debt);
        Assert.Equal(0, board.Loyalty);
        Assert.All(board.Obligations, j => Assert.True(j.ReturnRequired));
        var state = game.CaptureSaveState().GameState;
        Assert.Single(state.SpaceObjects.Single(o => o.ObjectId == state.PlayerShipObjectId).Passengers!);
        Assert.Equal(2, state.DemoCampaign!.Ledger!.Seals.Length);
    }
}
