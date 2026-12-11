using DeepSpaceSaga.Client.UI.Demo;
using DeepSpaceSaga.Contracts;
using static DeepSpaceSaga.Client.Tests.Demo.DemoEp0037Us0001Tk0001Tests;

namespace DeepSpaceSaga.Client.Tests.Demo;

public sealed class DemoEp0040Us0001Tk0001Tests
{
    [Fact]
    public void PublishedStoryOfferTakesPriorityOverAnUnrelatedPassengerAlreadyAboard()
    {
        using var engine = StartDemo();
        AtDock(engine, Start);
        var campaign = engine.CaptureSnapshot().DemoCampaign!;
        var jobs = campaign.Transport!.StationJobs!;
        var accepted = jobs.Offers.First(o => o.OriginStationId == Start && StationJobTypes.CarriesPassengers(o.Type)
            && StationJobReasons.AcceptBlocker(jobs, o.Id) is null);
        Assert.True(engine.ExecuteDemoCampaign(new AcceptJobOfferCommand("side", campaign.Revision, accepted.Id)).Applied);
        campaign = engine.CaptureSnapshot().DemoCampaign!;
        var storyOffer = campaign.Transport!.StationJobs!.Offers.First(o => o.Id != accepted.Id && o.OriginStationId == Start);
        campaign = campaign with { Story = new() { FirstJob = new(Start, storyOffer.DestinationStationId, Alloy, storyOffer.Id, null, null, false, null) } };
        var hint = Assert.IsType<VoyageGuidanceStep>(FirstVoyageGuidance.Select(campaign, true));
        Assert.Equal("offer", hint.Trigger);
        Assert.Equal(storyOffer.Id, hint.Binding);
    }

    [Fact]
    public void HintAdvancesOnlyAfterConfirmedBoardingAndSurvivesLoad()
    {
        using var engine = StartDemo();
        AtDock(engine, Start);
        var campaign = engine.CaptureSnapshot().DemoCampaign!;
        var first = Assert.IsType<VoyageGuidanceStep>(FirstVoyageGuidance.Select(campaign, true));
        Assert.Equal("offer", first.Trigger);
        long balance = engine.PlayerCredits;
        Assert.False(engine.ExecuteDemoCampaign(new AcceptJobOfferCommand("wrong-hint", campaign.Revision, "missing")).Applied);
        Assert.Equal(first, FirstVoyageGuidance.Select(engine.CaptureSnapshot().DemoCampaign, true));
        Assert.Null(FirstVoyageGuidance.Select(campaign, false));
        Assert.Equal(balance, engine.PlayerCredits);
        var board = campaign.Transport!.StationJobs!;
        var offer = board.Offers.First(o => o.OriginStationId == Start && StationJobTypes.CarriesPassengers(o.Type) &&
            StationJobReasons.AcceptBlocker(board, o.Id) is null);
        Assert.True(engine.ExecuteDemoCampaign(new AcceptJobOfferCommand("board-hint", campaign.Revision, offer.Id)).Applied);
        var accepted = FirstVoyageGuidance.Select(engine.CaptureSnapshot().DemoCampaign, true)!;
        Assert.Equal("preflight", accepted.Trigger);
        Assert.Equal(offer.DestinationStationId, accepted.Destination);
        Assert.NotNull(accepted.Deadline);
        engine.LoadScenario(engine.CaptureSaveState(), true);
        Assert.Equal(accepted, FirstVoyageGuidance.Select(engine.CaptureSnapshot().DemoCampaign, true));
    }
}
