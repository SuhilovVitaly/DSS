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
        Assert.Equal("Alex Morgan", first.ActiveDialogue!.SpeakerDisplayName);
        var second = DialogueTests.Choose(engine, "continue");
        Assert.Equal("Irina Volskaya", second.ActiveDialogue!.SpeakerDisplayName);
        Assert.Equal("Alex Morgan", second.ActiveDialogue.PreviousUtterance!.SpeakerDisplayName);
    }

    [Fact]
    public void OnlyFinalChoiceArmsSingleAmbush()
    {
        using var engine = DemoEp0033Us0001Tk0003Tests.Demo();
        Assert.False(engine.StartTacticalBattle(Request(engine, "early")).Accepted);
        DialogueTests.Choose(engine, "continue");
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
