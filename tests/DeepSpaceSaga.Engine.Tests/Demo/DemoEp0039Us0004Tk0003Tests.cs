using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Engine.Scenario;
using Flight = DeepSpaceSaga.Engine.Tests.Demo.DemoEp0034Us0005Tk0001Tests.Flight;
namespace DeepSpaceSaga.Engine.Tests.Demo;

public sealed class DemoEp0039Us0004Tk0003Tests
{
    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void FreightRadioReservesOneRealOfferOrLeavesTheBoardUnchanged(bool accept)
    {
        using var engine = DemoEp0039Us0001Tk0003Tests.Ready();
        var flight = DemoEp0039Us0001Tk0003Tests.FinishFirst(engine);
        var message = Assert.Single(flight.Snapshot.DemoCampaign!.Story!.OptionalEvents);
        long credits = flight.Snapshot.PlayerCredits;
        Assert.True(flight.Campaign((id, rev) => new OpenDemoEventCommand(id, rev, message.Id)).Applied);
        Assert.Equal(message.DialogueId, flight.Snapshot.ActiveDialogue!.DialogueDefinitionId);
        var activeSave = engine.CaptureSaveStateForTests(flight.GameTime, SimulationSpeed.Speed0, flight.GameTime / 300);
        engine.LoadScenario(ScenarioLoader.LoadFromJson(ScenarioLoader.Serialize(activeSave), true, true), true);
        flight = flight.Continue(engine);
        string choice = accept ? "accept" : "decline";
        var cmd = new ChooseDemoEventCommand("decision", flight.Snapshot.DemoCampaign!.Revision, message.Id, choice);
        Assert.True(engine.ExecuteDemoCampaign(cmd).Applied);
        Assert.True(engine.ExecuteDemoCampaign(cmd).Applied);
        var after = flight.Capture().DemoCampaign!;
        Assert.Null(flight.Snapshot.ActiveDialogue);
        Assert.Equal(choice, after.Story!.OptionalEvents.Single().ChosenId);
        Assert.Equal(credits, flight.Snapshot.PlayerCredits);
        Assert.Equal(CampaignStoryIds.DangerousJob, after.Story.Objective!.ObjectiveId);
        var list = after.Transport!.StationJobs!.Offers.Where(o => o.Id == message.BindingId).ToArray();
        Assert.Equal(accept ? 1 : 0, list.Length);
        if (accept)
        {
            Assert.True(flight.Campaign((id, rev) => new AcceptJobOfferCommand(id, rev, message.BindingId)).Applied);
            Assert.Contains(flight.Snapshot.DemoCampaign!.Transport!.CargoContracts!.Contracts, c => c.OfferId == message.BindingId);
        }
        var final = engine.CaptureSaveStateForTests(flight.GameTime, SimulationSpeed.Speed0, flight.GameTime / 300);
        engine.LoadScenario(ScenarioLoader.LoadFromJson(ScenarioLoader.Serialize(final), true, true), true);
        Assert.True(engine.CaptureSnapshot().DemoCampaign!.Story!.OptionalEvents.Single().Consumed);
        var data = final.GameState.DemoCampaign!;
        Assert.Throws<ScenarioException>(() => engine.LoadScenario(final with
        {
            GameState = final.GameState with
            { DemoCampaign = data with { RadioEvents = data.RadioEvents.Remove(message.Id) } }
        }, true));
        Assert.True(engine.CaptureSnapshot().DemoCampaign!.Story!.OptionalEvents.Single().Consumed);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void BountyRadioTracksALivingOrdinaryGroupAndNeverPaysForTheChoice(bool accept)
    {
        using var engine = DemoEp0039Us0001Tk0003Tests.Ready();
        var flight = DemoEp0039Us0003Tk0003Tests.ReadyAtFarTrade(engine);
        var message = flight.Capture().DemoCampaign!.Story!.OptionalEvents.Single(e => e.Id == "bounty");
        Assert.True(flight.Campaign((id, rev) => new OpenDemoEventCommand(id, rev, message.Id)).Applied);
        var dialogue = flight.Capture().ActiveDialogue!;
        long money = engine.PlayerCredits;
        engine.ReceiveDialogueCommand(new("radio-reply", accept ? DialogueAction.Choose : DialogueAction.Abort,
            dialogue.InstanceId, dialogue.Revision, accept ? "accept" : null));
        var after = flight.Capture().DemoCampaign!;
        Assert.Equal(accept, after.Rewards!.Bounties!.Orders.Single(o => o.BountyId == message.BindingId).Tracking);
        Assert.Equal(accept ? "accept" : "decline", after.Story!.OptionalEvents.Single(e => e.Id == "bounty").ChosenId);
        Assert.Equal(money, engine.PlayerCredits);
        Assert.NotNull(after.Story.Captain);
    }
}
