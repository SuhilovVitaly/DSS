using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Engine.Content;
using DeepSpaceSaga.Engine.Scenario;
using DeepSpaceSaga.Engine.Tests.Demo;
using DeepSpaceSaga.Engine.TacticalBattle;

namespace DeepSpaceSaga.Engine.Tests;

public sealed class Ep0048Us0002Tk0001SnapshotTests
{
    [Fact]
    public void VerifySnapshot()
    {
        var root = TestPaths.Repository + "/src/DeepSpaceSaga.Client/";
        string settings = root + "Settings.json", path = root + "Scenarios/Aurora/scenario.json";
        using var e = EngineContentLoader.CreateEngineFromScenarioFile(settings, path);

        DialogueTests.Choose(e, "continue"); DialogueTests.Choose(e, "sound-alarm"); DialogueTests.Choose(e, "enter-battle");
        var start = e.StartTacticalBattle(DemoEp0043Us0002Tk0003Tests.Request(e, "opening")); Assert.True(start.Accepted); var session = e.TacticalBattleSessionForTests!; var enemies = session.Battle.Drones.Where(d => d.Side != session.PlayerSide).ToArray(); foreach (var drone in enemies.Skip(1)) drone.Status = TacticalDroneStatus.Destroyed; Assert.True(e.DebugDestroyTacticalUnit(new("last", session.Id, session.Revision, enemies[0].Id)).Accepted);
        var captured = DemoEp0043Us0003Tk0003Tests.Arrest(e, DemoEp0043Us0003Tk0003Tests.Open(e)); Assert.True(e.ExecuteDemoCampaign(new AcknowledgeBattleResultsCommand("close", captured.Revision, captured.BattleResults!.BattleId, true)).Applied); for (int i = 0; i < 3; i++) DialogueTests.Choose(e, "continue"); var report = DialogueTests.Choose(e, "reveal-outpost"); Assert.Equal("Navigator", report.ActiveDialogue!.SpeakerRole); var guided = DialogueTests.Choose(e, "continue");
        var target = guided.DemoCampaign!.Story!.OpeningInvestigation!;
        Assert.Equal("Aurora.Target", target.NextStepKey);
        var save = e.CaptureSaveStateForTests(3600000, SimulationSpeed.Speed0);
        var campaign = save.GameState.DemoCampaign!;
        Assert.Null(campaign.StationJobs);
        Assert.Empty(campaign.RadioEvents);
        Assert.Null(campaign.PirateWorld);
        var forged = campaign with { Story = campaign.Story! with { OpeningInvestigation = target with { OutpostY = 42 } } };
        Assert.Throws<ScenarioException>(() => e.LoadScenario(save with { GameState = save.GameState with { DemoCampaign = forged } }, true));
        e.LoadScenario(save, true);
        Assert.Equal(target, e.CaptureSnapshot().DemoCampaign!.Story!.OpeningInvestigation);
    }
}
