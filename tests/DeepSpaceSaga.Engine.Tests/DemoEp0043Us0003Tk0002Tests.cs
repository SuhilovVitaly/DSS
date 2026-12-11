using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Engine.Scenario;
using DeepSpaceSaga.Engine.TacticalBattle;
using DeepSpaceSaga.Engine.Tests.Demo;

namespace DeepSpaceSaga.Engine.Tests;

public class DemoEp0043Us0003Tk0002Tests
{
    internal static SimulationEngine Won(bool disable = false)
    {
        var engine = DemoEp0033Us0001Tk0003Tests.Demo();
        DialogueTests.Choose(engine, "continue");
        DialogueTests.Choose(engine, "sound-alarm");
        DialogueTests.Choose(engine, "enter-battle");
        var start = engine.StartTacticalBattle(DemoEp0043Us0002Tk0003Tests.Request(engine, "opening"));
        Assert.True(start.Accepted);
        var session = engine.TacticalBattleSessionForTests!;
        var enemies = session.Battle.Drones.Where(d => d.Side != session.PlayerSide).ToArray();
        foreach (var drone in enemies.Skip(1)) drone.Status = disable ? TacticalDroneStatus.Disabled : TacticalDroneStatus.Destroyed;
        Assert.True(engine.DebugDestroyTacticalUnit(new("last", session.Id, session.Revision, enemies[0].Id)).Accepted);
        return engine;
    }

    [Fact]
    public void OpeningVictoryWithOnlyDestroyedEnemiesHasOneCapturablePilot()
    {
        using var engine = Won();
        var loot = engine.CaptureSaveState().GameState.DemoCampaign!.LootSession!;
        var pod = Assert.Single(loot.Sources.Where(s => s.Kind == LootSourceKinds.EscapePod));
        Assert.NotNull(pod.Pilot);
        Assert.Empty(pod.Modules);
        Assert.Empty(pod.Consumables);
        Assert.Null(pod.Scrap);
        Assert.False(loot.DebugSortie);
    }

    [Fact]
    public void NormalBattleNeverAddsOpeningEscapePod()
    {
        using var engine = DemoEp0036Us0007Tk0003Tests.Won();
        Assert.DoesNotContain(engine.CaptureSaveState().GameState.DemoCampaign!.LootSession!.Sources, s => s.Kind == LootSourceKinds.EscapePod);
    }

    [Fact]
    public void ContinuePreservesPilotIdentity()
    {
        using var engine = Won();
        var save = engine.CaptureSaveState();
        var pilot = save.GameState.DemoCampaign!.LootSession!.Sources.Single(s => s.Kind == LootSourceKinds.EscapePod).Pilot;
        using var loaded = DemoEp0033Us0001Tk0003Tests.Demo();
        loaded.LoadScenario(ScenarioLoader.LoadFromJson(ScenarioLoader.Serialize(save), true, true), true);
        Assert.Equal(pilot, loaded.CaptureSaveState().GameState.DemoCampaign!.LootSession!.Sources.Single(s => s.Kind == LootSourceKinds.EscapePod).Pilot);
    }
}
