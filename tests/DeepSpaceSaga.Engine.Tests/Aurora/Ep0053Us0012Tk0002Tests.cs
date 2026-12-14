

namespace DeepSpaceSaga.Engine.Tests;

public sealed class Ep0053Us0012Tk0002Tests
{
    [Fact]
    public void MassAcceptance()
    {
        foreach (bool first in new[] { true, false })
        {
            using var game = ChapterFlow.Start();
            ChapterFlow.Freeport(game);
            var ship = game.RuntimeObjects.Single(o => o.ShipClassId == SimulationEngine.RescueClass);
            Assert.True(game.SealChapterCargo("large", 1001, ship, new()).IsDefault);
            if (first) ChapterFlow.Accept(game, "passenger");
            var job = ChapterFlow.Accept(game, "cargo");
            if (!first) ChapterFlow.Accept(game, "passenger");
            AuroraFlow.Reload(game);
            var ledger = game.CaptureSaveState().GameState.DemoCampaign!.Ledger!;
            Assert.Equal(new long[] { 500, 500 }, ledger.Seals.Select(s => s.MassKg));
            Assert.All(ledger.Seals, s => Assert.Equal(job.ContractId, s.ContractId));
            Assert.True(game.SealChapterCargo("more", 1, ship, ledger).IsDefault);
            Assert.All(ChapterFlow.Board(game).Offers.Where(o => o.Type == "cargo"), o => Assert.Equal("hold", o.Reason));
        }
    }
}
