using DeepSpaceSaga.Contracts;

namespace DeepSpaceSaga.Engine.Tests;

public sealed class Ep0053Us0011Tk0002Tests
{
    [Fact]
    public void PublishAcceptance()
    {
        using var game = ChapterFlow.Start();
        Assert.Null(game.CaptureSnapshot().DemoCampaign!.Transport?.StationJobs);
        ChapterFlow.Freeport(game);
        var state = game.CaptureSnapshot().DemoCampaign!;
        var board = state.Transport!.StationJobs!;
        Assert.Equal(board.Offers.ToArray(), game.CaptureSnapshot().DemoCampaign!.Transport!.StationJobs!.Offers.ToArray());
        var first = board.Offers.First(o => o.Type == "passenger");
        Assert.Null(first.Reason);
        Assert.True(first.Budget!.RoundTripKm < game.CaptureSnapshot().RescueShuttle!.RangeKm);
        var combat = board.Offers.Single(o => o.Type == "base");
        Assert.Equal("wing", combat.Reason);
        Assert.False(game.ExecuteDemoCampaign(new AcceptJobOfferCommand("base", state.Revision, combat.Id)).Applied);
        Assert.False(game.ExecuteDemoCampaign(new AcceptJobOfferCommand("stale", state.Revision - 1, first.Id)).Applied);
    }
}
