using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Engine.Content;
using DeepSpaceSaga.Engine.Scenario;
using DeepSpaceSaga.Engine.Tests.Demo;
using DeepSpaceSaga.Engine.TacticalBattle;

namespace DeepSpaceSaga.Engine.Tests;

internal static class AuroraFlow
{
    internal static string Root => TestPaths.Repository + "/src/DeepSpaceSaga.Client/";
    internal static string Settings => Root + "Settings.json";
    internal static SimulationEngine Start() => EngineContentLoader.CreateEngineFromScenarioFile(Settings, Root + "Scenarios/Aurora/scenario.json");
    internal static void Reload(SimulationEngine e) => e.LoadScenario(ScenarioLoader.LoadFromJson(ScenarioLoader.Serialize(e.CaptureSaveState()), true, true), true);
    internal static void Ready(SimulationEngine e)
    {
        foreach (string choice in new[] { "continue", "sound-alarm", "enter-battle" }) DialogueTests.Choose(e, choice);
    }
    internal static DemoCampaignSnapshot Win(SimulationEngine e, bool pod = false)
    {
        Ready(e);
        Assert.True(e.StartTacticalBattle(DemoEp0043Us0002Tk0003Tests.Request(e, "opening")).Accepted);
        var session = e.TacticalBattleSessionForTests!;
        var enemies = session.Battle.Drones.Where(d => d.Side != session.PlayerSide).ToArray();
        foreach (var drone in enemies.Skip(1)) drone.Status = pod ? TacticalDroneStatus.Destroyed : TacticalDroneStatus.Disabled;
        Assert.True(e.DebugDestroyTacticalUnit(new("last", session.Id, session.Revision, enemies[0].Id)).Accepted);
        return DemoEp0043Us0003Tk0003Tests.Open(e);
    }
    internal static PrisonerSnapshot Capture(SimulationEngine e, bool pod = false)
    {
        var campaign = Win(e, pod);
        var loot = campaign.Rewards!.Loot!;
        var pilots = loot.Objects.Where(o => o.Pilot is { Alive: true }).ToArray();
        var chosen = pod ? Assert.Single(pilots) : pilots[1];
        var command = new ArrestPilotCommand("capture", campaign.Revision, loot.BattleId, chosen.ObjectId);
        var result = e.ExecuteDemoCampaign(command);
        Assert.True(result.Applied, result.Reason);
        Assert.Equal(result, e.ExecuteDemoCampaign(command));
        if (!pod)
        {
            var denied = e.ExecuteDemoCampaign(new ArrestPilotCommand("other", result.Revision, loot.BattleId, pilots[0].ObjectId));
            Assert.Equal("aurora_capture_limit", denied.Reason);
            Assert.Equal(denied.Reason, e.CaptureSnapshot().DemoCampaign!.Rewards!.Loot!.Objects.Single(o => o.ObjectId == pilots[0].ObjectId).Pilot!.CaptureReason);
        }
        var captured = e.CaptureSnapshot().DemoCampaign!;
        var prisoner = Assert.Single(captured.Company!.Prisoners!.Prisoners);
        Assert.Equal(chosen.Pilot!.SourcePilotId, prisoner.SourcePilotId);
        Assert.True(e.ExecuteDemoCampaign(new AcknowledgeBattleResultsCommand("close", captured.Revision, loot.BattleId, true)).Applied);
        return prisoner;
    }
    internal static AuthoritativeSnapshot Report(SimulationEngine e, bool pod = false)
    {
        Capture(e, pod);
        for (int i = 0; i < 3; i++) DialogueTests.Choose(e, "continue");
        return DialogueTests.Choose(e, "reveal-outpost");
    }
    internal static DemoCampaignSnapshot Lose(SimulationEngine e, bool destroyed)
    {
        var battle = e.StartTacticalBattle(DemoEp0043Us0002Tk0003Tests.Request(e, "lose")).State!;
        if (destroyed) e.TacticalBattleSessionForTests!.Battle.Carriers.Single(c => c.Side == battle.PlayerSide).Hull = 0;
        foreach (var drone in battle.Units.Where(u => u.Kind == TacticalUnitKind.Drone && u.Side == battle.PlayerSide))
        {
            var current = e.GetTacticalBattleState()!;
            if (current.Phase == TacticalBattlePhase.Over) break;
            Assert.True(e.DebugDestroyTacticalUnit(new("loss/" + drone.Id, battle.BattleId, current.Revision, drone.Id)).Accepted);
        }
        return DemoEp0043Us0003Tk0003Tests.Open(e);
    }
    internal static DialogueCommand Escape(SimulationEngine e)
    {
        Course(e);
        var snap = e.CaptureSnapshotForTests(750000, SimulationSpeed.Speed0, 2500);
        foreach (string id in new[] { "captive", "explosion", "escape" })
        {
            var scene = snap.ActiveDialogue!;
            Assert.Equal(id, scene.CurrentNodeId);
            var next = new DialogueCommand("scene-" + id, DialogueAction.Choose, scene.InstanceId, scene.Revision, "continue");
            if (id == "escape") return next;
            e.ReceiveDialogueCommand(next);
            snap = e.CaptureSnapshot();
        }
        throw new InvalidOperationException();
    }

    internal static AuthoritativeSnapshot Course(SimulationEngine e)
    {
        Report(e);
        return DialogueTests.Choose(e, "continue");
    }
}
