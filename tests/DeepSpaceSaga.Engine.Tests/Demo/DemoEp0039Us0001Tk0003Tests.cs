using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Engine.Dialogue;
using DeepSpaceSaga.Engine.Scenario;
using Flight = DeepSpaceSaga.Engine.Tests.Demo.DemoEp0034Us0005Tk0001Tests.Flight;

namespace DeepSpaceSaga.Engine.Tests.Demo;

public sealed class DemoEp0039Us0001Tk0003Tests
{
    internal static SimulationEngine Ready(bool lostWing = false)
    {
        var engine = DemoEp0037Us0004Tk0001Tests.Docked(lostWing: lostWing);
        var save = engine.CaptureSaveState();
        var dialogue = save.GameState.DialogueState ?? new DialogueSaveState(null, DialogueProgressState.Empty, [], 0, 0, null);
        var progress = dialogue.Progress with { Flags = dialogue.Progress.Flags.Add("demo.main.survived-opening-loss") };
        engine.LoadScenario(save with { GameState = save.GameState with { DialogueState = dialogue with { Progress = progress } } }, true);
        var snap = engine.CaptureSnapshot();
        Assert.True(engine.ExecuteDemoCampaign(new AcknowledgeIntroCommand("skip-story", snap.DemoCampaign!.Revision, true)).Applied);
        engine.CaptureSnapshot();
        return engine;
    }

    internal static Flight FinishFirst(SimulationEngine engine)
    {
        var flight = new Flight(engine);
        var job = flight.Snapshot.DemoCampaign!.Story!.FirstJob!;
        Assert.NotNull(job.OfferId);
        var receipt = flight.Campaign((id, revision) => new AcceptStoryJobCommand(id, revision, job.OfferId!, CampaignStoryIds.FirstJob));
        Assert.True(receipt.Applied, receipt.Reason);
        Assert.NotEmpty(flight.Capture().DemoCampaign!.Transport!.PassengerContracts!.Active);
        flight.Trade(TradeCommandTypes.Buy, job.TradeItemId, 3);
        flight.Undock(job.DestinationStationId);
        flight.Arrive(job.DestinationStationId);
        Assert.True(flight.Capture().DemoCampaign!.Story!.FirstJob!.Delivered);
        Assert.Equal(CampaignStoryIds.FirstJob, flight.Snapshot.DemoCampaign.Story.Objective!.ObjectiveId);
        flight.Trade(TradeCommandTypes.Sell, job.TradeItemId, 3);
        var final = flight.Capture();
        Assert.Equal(CampaignStoryIds.DangerousJob, final.DemoCampaign!.Story!.Objective!.ObjectiveId);
        Assert.NotNull(final.DemoCampaign.Story.FirstJob!.QualifyingTradeReceiptId);
        return flight;
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void RealSaleAndDeliveryAdvanceOnceEvenWithLostWing(bool lostWing)
    {
        using var engine = Ready(lostWing);
        var final = FinishFirst(engine);
        var save = engine.CaptureSaveState();
        long cash = engine.PlayerCredits;
        engine.LoadScenario(ScenarioLoader.LoadFromJson(ScenarioLoader.Serialize(save), true, true), true);
        var loaded = final.Continue(engine).Capture();
        Assert.Equal(CampaignStoryIds.DangerousJob, loaded.DemoCampaign!.Story!.Objective!.ObjectiveId);
        Assert.Equal(cash, engine.PlayerCredits);
        Assert.Single(loaded.DemoCampaign.Transport!.StationJobs!.Obligations);
    }

    [Fact]
    public void RejectedStoryIdentityAndCancellationReopenRealBoardWithoutDuplicateReward()
    {
        using var engine = Ready();
        var snapshot = engine.CaptureSnapshot().DemoCampaign!;
        var offer = snapshot.Story!.FirstJob!.OfferId!;
        Assert.False(engine.ExecuteDemoCampaign(new AcceptStoryJobCommand("wrong", snapshot.Revision, offer, CampaignStoryIds.DangerousJob)).Applied);
        var cmd = new AcceptJobOfferCommand("ordinary", snapshot.Revision, offer);
        Assert.True(engine.ExecuteDemoCampaign(cmd).Applied);
        Assert.True(engine.ExecuteDemoCampaign(cmd).Applied);
        var accepted = engine.CaptureSnapshot().DemoCampaign!;
        var contract = accepted.Story!.FirstJob!.ContractId!;
        Assert.True(engine.ExecuteDemoCampaign(new CancelTransportCommand("cancel", accepted.Revision, contract)).Applied);
        var next = engine.CaptureSnapshot().DemoCampaign!.Story!.FirstJob!;
        Assert.NotEqual(offer, next.OfferId);
        Assert.Null(next.ContractId);
        Assert.Null(next.QualifyingTradeReceiptId);
    }
}
