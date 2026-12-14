using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Engine.Content;
using DeepSpaceSaga.Engine.TacticalBattle;

namespace DeepSpaceSaga.Engine.Tests;

internal static class ChapterFlow
{
    internal static SimulationEngine Start() => EngineContentLoader.CreateEngineFromScenarioFile(AuroraFlow.Settings,
        AuroraFlow.Root + "Scenarios/AuroraV2/scenario.json");

    internal static void Ready(SimulationEngine engine, string call = "retry")
    {
        foreach (var choice in new[] { "display", "protocol", "check", "enter", "hail", call, "report", "launch" })
        {
            var active = engine.CaptureSnapshot().ActiveDialogue!;
            Assert.Contains(active.Choices, c => c.ChoiceId == choice && c.Enabled);
            DialogueTests.Choose(engine, choice);
        }
        Assert.Equal(DemoOpeningPhase.ReadyForAmbush, engine.CaptureSnapshot().DemoCampaign!.Opening!.Phase);
    }

    internal static DemoCampaignSnapshot Win(SimulationEngine engine, int disabled = int.MaxValue)
    {
        Ready(engine);
        var request = DemoEp0043Us0002Tk0003Tests.Request(engine, "chapter-start");
        var started = engine.StartTacticalBattle(request);
        Assert.True(started.Accepted);
        Assert.Equal(started.State!.BattleId, engine.StartTacticalBattle(request).State!.BattleId);
        var session = engine.TacticalBattleSessionForTests!;
        var enemies = session.Battle.Drones.Where(d => d.Side != session.PlayerSide).ToArray();
        foreach (var drone in enemies.Skip(1))
            drone.Status = disabled-- > 0 ? TacticalDroneStatus.Disabled : TacticalDroneStatus.Destroyed;
        Assert.True(engine.DebugDestroyTacticalUnit(new("last", session.Id, session.Revision, enemies[0].Id)).Accepted);
        return DemoEp0043Us0003Tk0003Tests.Open(engine);
    }
}
