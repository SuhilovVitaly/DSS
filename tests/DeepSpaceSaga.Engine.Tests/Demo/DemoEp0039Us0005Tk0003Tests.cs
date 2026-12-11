using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Engine.Scenario;

namespace DeepSpaceSaga.Engine.Tests.Demo;

public sealed class DemoEp0039Us0005Tk0003Tests
{
    internal static SimulationEngine Briefing()
    {
        var engine = DemoEp0043Us0005Tk0003Tests.Reveal();
        DialogueTests.Choose(engine, "continue");
        var save = engine.CaptureSaveState();
        var world = save.GameState;
        var target = world.SpaceObjects.Single(o => o.ObjectId == world.DemoCampaign!.Story!.OpeningInvestigation!.RecommendedStationId);
        engine.LoadScenario(save with
        {
            GameState = world with
            {
                SpaceObjects = world.SpaceObjects.Select(o =>
            o.ObjectId == world.PlayerShipObjectId ? o with
            {
                PositionX = target.PositionX,
                PositionY = target.PositionY,
                SpeedMps = 0,
                IsDocked = true,
                DockedStationObjectId = target.ObjectId,
                FirstPortFeeGameTimeMs = 0,
                NextPortFeeDueGameTimeMs = GameCalendar.DayMs
            } : o).ToArray()
            }
        }, true);
        var quote = engine.GetTradeQuote(new("intro-fuel", world.PlayerShipObjectId!, "MOD-PLAYER-ENGINE-01", TradeCommandTypes.Refuel, "item.fuel", 1));
        Assert.Null(quote.DisabledReason);
        engine.ReceiveCommand(new("fuel-before-story", 5, world.PlayerShipObjectId!, "MOD-PLAYER-ENGINE-01", TradeCommandTypes.Refuel,
            ItemTypeId: "item.fuel", Quantity: 1, QuoteId: quote.QuoteId, MarketRevision: quote.MarketRevision));
        engine.CaptureSnapshot();
        Assert.Equal("dialogue.demo-campaign-intro", engine.CaptureSnapshot().ActiveDialogue?.DialogueDefinitionId);
        return engine;
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void ReadOrSkipPublishesTheSameFirstJobOnceAndSurvivesLoad(bool skip)
    {
        using var engine = Briefing();
        var briefing = engine.CaptureSnapshot();
        Assert.Equal("Mari Lefeber", briefing.ActiveDialogue?.SpeakerDisplayName);
        long cash = engine.PlayerCredits;
        if (!skip)
        {
            Assert.Equal(CampaignStoryReasons.WrongStage, engine.ExecuteDemoCampaign(new AcknowledgeIntroCommand("too-early", briefing.DemoCampaign!.Revision, false)).Reason);
            DialogueTests.Choose(engine, "continue");
            DialogueTests.Choose(engine, "continue");
            DialogueTests.Choose(engine, "accept");
        }
        else
        {
            var command = new AcknowledgeIntroCommand("skip", briefing.DemoCampaign!.Revision, true);
            Assert.True(engine.ExecuteDemoCampaign(command).Applied);
            Assert.True(engine.ExecuteDemoCampaign(command).Applied);
        }
        var save = ScenarioLoader.LoadFromJson(ScenarioLoader.Serialize(engine.CaptureSaveState()), true, true);
        engine.LoadScenario(save, true);
        var current = engine.CaptureSnapshot();
        Assert.NotEqual("dialogue.demo-campaign-intro", current.ActiveDialogue?.DialogueDefinitionId);
        Assert.Equal(CampaignStoryIds.FirstJob, current.DemoCampaign!.Story!.Objective!.ObjectiveId);
        Assert.Equal(cash, engine.PlayerCredits);
        Assert.Equal(CampaignStoryReasons.AlreadySeen, engine.ExecuteDemoCampaign(new AcknowledgeIntroCommand("again", current.DemoCampaign.Revision, true)).Reason);
    }
}
