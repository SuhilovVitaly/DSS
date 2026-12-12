using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Engine.Content;
using DeepSpaceSaga.Engine.Scenario;
using DeepSpaceSaga.Engine.Tests.Demo;
using DeepSpaceSaga.Engine.TacticalBattle;

namespace DeepSpaceSaga.Engine.Tests;

public sealed class Ep0048Us0004Tk0005OpeningOnlyTests
{
    [Fact]
    public void VerifyOpeningOnly()
    {
        var root = TestPaths.Repository + "/src/DeepSpaceSaga.Client/";
        string settings = root + "Settings.json", path = root + "Scenarios/Aurora/scenario.json";
        using var e = EngineContentLoader.CreateEngineFromScenarioFile(settings, path);

        var save = e.CaptureSaveStateForTests(0, SimulationSpeed.Speed0);
        var objects = save.GameState.SpaceObjects.Select(o => o.ObjectType == "Station" ? o with { Inventory = o.Inventory!.Select(row => row with { Quantity = 0 }).ToArray() } : o).ToArray();
        e.LoadScenario(save with { GameState = save.GameState with { PlayerTokens = 0, SpaceObjects = objects } }, true);
        DialogueTests.Choose(e, "continue"); DialogueTests.Choose(e, "sound-alarm"); DialogueTests.Choose(e, "enter-battle");
        var start = e.StartTacticalBattle(DemoEp0043Us0002Tk0003Tests.Request(e, "opening")); Assert.True(start.Accepted); var session = e.TacticalBattleSessionForTests!; var enemies = session.Battle.Drones.Where(d => d.Side != session.PlayerSide).ToArray(); foreach (var drone in enemies.Skip(1)) drone.Status = TacticalDroneStatus.Destroyed; Assert.True(e.DebugDestroyTacticalUnit(new("last", session.Id, session.Revision, enemies[0].Id)).Accepted);
        var captured = DemoEp0043Us0003Tk0003Tests.Arrest(e, DemoEp0043Us0003Tk0003Tests.Open(e)); Assert.True(e.ExecuteDemoCampaign(new AcknowledgeBattleResultsCommand("close", captured.Revision, captured.BattleResults!.BattleId, true)).Applied); for (int i = 0; i < 3; i++) DialogueTests.Choose(e, "continue"); var report = DialogueTests.Choose(e, "reveal-outpost"); Assert.Equal("Navigator", report.ActiveDialogue!.SpeakerRole); var guided = DialogueTests.Choose(e, "continue");
        Assert.Equal("SPC-0002", guided.DemoCampaign!.Story!.OpeningInvestigation!.RecommendedStationId);
        Assert.Equal("Speed0", e.CaptureSaveState().GameState.CurrentSpeed);
        e.LoadScenario(e.CaptureSaveState(), true);
        var later = e.CaptureSnapshotForTests(3600000).DemoCampaign!;
        Assert.Null(later.WorldEncounter);
        Assert.Null(later.Transport?.StationJobs);
        Assert.Null(later.Transport?.CargoContracts);
        Assert.Null(later.Transport?.PassengerContracts);
        Assert.Single(later.Company!.Prisoners!.Prisoners);
        Assert.Null(later.Encounters);
        Assert.Equal(guided.DemoCampaign.Story.OpeningInvestigation, later.Story!.OpeningInvestigation);
    }
}
