using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Engine.Tests.Demo;

namespace DeepSpaceSaga.Engine.Tests;

public class DemoEp0043Us0002Tk0003Tests
{
    internal static StartTacticalBattleRequest Request(SimulationEngine engine, string id)
    {
        var ship = engine.CaptureSnapshot().CarrierOperations!;
        return new(id, 1, "initial") { SourceShipId = ship.ShipId, ExpectedCarrierRevision = ship.Revision, RequireBattleResults = true };
    }

    [Fact]
    public void NewDemoStartsPausedWithEngineer()
    {
        using var engine = DemoEp0033Us0001Tk0003Tests.Demo();
        var first = engine.CaptureSnapshot();
        Assert.Equal(SimulationSpeed.Speed0, first.CurrentSpeed);
        Assert.Equal(DemoOpeningPhase.Intro, first.DemoCampaign!.Opening!.Phase);
        Assert.Equal("Astrid Lind", first.ActiveDialogue!.SpeakerDisplayName);
        Assert.Equal("Images/Persons/W11/Whole/Astrid_Lind/IVORYFLIGHT/portrait/indifference.png", first.ActiveDialogue.SpeakerPortraitImage);
        var second = DialogueTests.Choose(engine, "continue");
        Assert.Equal("Vera Lisova", second.ActiveDialogue!.SpeakerDisplayName);
        Assert.Equal("Images/Persons/W11/Whole/Vera_Lisova/IVORYFLIGHT/portrait/indifference.png", second.ActiveDialogue.SpeakerPortraitImage);
        Assert.Equal("Astrid Lind", second.ActiveDialogue.PreviousUtterance!.SpeakerDisplayName);
        Assert.Equal(first.ActiveDialogue.SpeakerPortraitImage, second.ActiveDialogue.PreviousUtterance.SpeakerPortraitImage);
    }

    [Fact]
    public async Task LocalSpeedReflectsTheOpeningBlock()
    {
        using var engine = DemoEp0033Us0001Tk0003Tests.Demo();
        await using IGameSessionConnection local = new LocalClient.LocalGameSessionConnection(engine);
        await local.SetSimulationSpeedAsync(SimulationSpeed.Speed4);
        Assert.Equal(SimulationSpeed.Speed0, local.EffectiveSimulationSpeed);
    }

    [Fact]
    public void OnlyFinalChoiceArmsSingleAmbush()
    {
        using var engine = DemoEp0033Us0001Tk0003Tests.Demo();
        Assert.False(engine.StartTacticalBattle(Request(engine, "early")).Accepted);
        DialogueTests.Choose(engine, "continue");
        var announced = DialogueTests.Choose(engine, "sound-alarm");
        Assert.Equal("captain", announced.ActiveDialogue!.CurrentNodeId);
        Assert.Equal("Dunkan Su", announced.ActiveDialogue.SpeakerDisplayName);
        Assert.False(engine.StartTacticalBattle(Request(engine, "during-announcement")).Accepted);
        var armed = DialogueTests.Choose(engine, "enter-battle");
        Assert.Null(armed.ActiveDialogue);
        Assert.Equal("opening_ambush_pending", engine.TrySetSpeed(SimulationSpeed.Speed4));
        Assert.Equal(SimulationSpeed.Speed0, engine.CaptureSnapshot().CurrentSpeed);
        Assert.Equal(DemoOpeningPhase.ReadyForAmbush, armed.DemoCampaign!.Opening!.Phase);
        Assert.False(engine.StartTacticalBattle(Request(engine, "wrong") with { Seed = 2 }).Accepted);
        var response = engine.StartTacticalBattle(Request(engine, "start"));
        Assert.True(response.Accepted, response.Code.ToString());
        Assert.Equal(response.State!.BattleId, engine.CaptureSnapshot().DemoCampaign!.Opening!.BattleId);
        Assert.False(engine.StartTacticalBattle(Request(engine, "again")).Accepted);
    }

    [Fact]
    public void LegacySaveDoesNotStartIntro()
    {
        using var engine = DemoEp0033Us0001Tk0003Tests.Demo();
        var save = engine.CaptureSaveState();
        engine.LoadScenario(save with
        {
            GameState = save.GameState with
            {
                DialogueState = null,
                DemoCampaign = save.GameState.DemoCampaign! with { Opening = null }
            }
        }, isSave: true);
        Assert.Null(engine.CaptureSnapshot().DemoCampaign!.Opening);
        Assert.Null(engine.CaptureSnapshot().ActiveDialogue);
    }
}
