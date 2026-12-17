using DeepSpaceSaga.Contracts;

namespace DeepSpaceSaga.Engine.Tests;

public sealed class Ep0053Us0012Tk0001Tests
{
    [Fact]
    public void BoardAcceptance()
    {
        using var game = ChapterFlow.Start();
        ChapterFlow.Freeport(game);
        var job = ChapterFlow.Accept(game, "passenger");
        var next = ChapterFlow.Board(game).Offers.First(o => o.Type == "passenger");
        Assert.Equal("cabin", next.Reason);
        Assert.False(game.ExecuteDemoCampaign(new AcceptJobOfferCommand("again", game.CaptureSnapshot().DemoCampaign!.Revision, next.Id)).Applied);
        AuroraFlow.Reload(game);
        var world = game.CaptureSaveState().GameState;
        Assert.Equal(SimulationEngine.PassengerIdFor(job.ContractId, 1),
            Assert.Single(world.SpaceObjects.Single(o => o.ObjectId == world.PlayerShipObjectId).Passengers!).PassengerId);
    }
}
