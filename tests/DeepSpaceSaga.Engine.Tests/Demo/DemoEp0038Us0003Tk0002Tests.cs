using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Engine.Scenario;
using DeepSpaceSaga.Engine.TacticalBattle;

namespace DeepSpaceSaga.Engine.Tests.Demo;

public sealed class DemoEp0038Us0003Tk0002Tests
{
    [Fact]
    public void LossHireAndAssignment_PreserveSeparateHistoriesAfterSaveLoad()
    {
        using var engine = DemoEp0038Us0002Tk0002Tests.Eligible(out var pilot);
        var before = engine.CaptureSnapshot();
        var promoted = engine.ExecuteDemoCampaign(new ChooseSpecializationCommand("gunner", before.DemoCampaign!.Revision, pilot, "gunner"));
        Assert.True(promoted.Applied, promoted.Reason);
        var live = engine.CaptureSnapshot().DemoCampaign!.Progression!.History!.LiveEntries.Single(p => p.Member.Id == pilot);
        var battle = DemoEp0032Us0001Tk0002Tests.Start(engine, "farewell");
        var drone = engine.TacticalBattleSessionForTests!.Battle.Drones.Single(d => d.PilotId == pilot);
        drone.Status = TacticalDroneStatus.Destroyed;
        var exit = new ExitTacticalBattleRequest("exit", battle.State!.BattleId);
        engine.ExitTacticalBattle(exit);
        engine.ExitTacticalBattle(exit);
        var after = engine.CaptureSnapshot();
        var history = after.DemoCampaign!.Progression!.History!;
        var memorial = Assert.Single(history.MemorialEntries);
        Assert.Equal(live.Member, memorial.Member);
        Assert.Equal(50, memorial.Experience);
        Assert.Equal(2, memorial.Rank);
        Assert.Equal("gunner", memorial.Specialization);
        Assert.Equal(CrewHistoryReasons.DroneDestroyed, memorial.DeathReason);
        Assert.Equal(battle.State.BattleId, memorial.DeathBattleId);
        Assert.Null(memorial.AssignedDroneId);
        Assert.DoesNotContain(history.LiveEntries, p => p.Member.Id == pilot);
        Assert.Equal(before.CarrierOperations!.CabinReservation!.OccupiedCabins - 1, after.CarrierOperations!.CabinReservation!.OccupiedCabins);
        var offer = after.DemoCampaign.Company!.Recruitment!.Offers.First();
        var hire = engine.ExecuteDemoCampaign(new HirePilotCommand("new-hire", after.DemoCampaign.Revision, offer.Id));
        Assert.True(hire.Applied, hire.Reason);
        var otherDrone = after.CarrierOperations.OwnedDrones.First(d => d.Id != drone.Id && d.CurrentHull > 0);
        var assign = engine.ExecuteDemoCampaign(new AssignPilotCommand("new-assignment", hire.Revision, offer.CrewId, otherDrone.Id));
        Assert.True(assign.Applied, assign.Reason);
        var serialized = ScenarioLoader.Serialize(engine.CaptureSaveState());
        engine.LoadScenario(ScenarioLoader.LoadFromJson(serialized, true, true), true);
        var restored = engine.CaptureSnapshot();
        var entries = restored.DemoCampaign!.Progression!.History!;
        Assert.Equal(memorial, Assert.Single(entries.MemorialEntries));
        var baseline = engine.CaptureSaveState();
        var campaign = baseline.GameState.DemoCampaign!;
        foreach (var invalid in new[] { campaign with { PilotRanks = campaign.PilotRanks!.Remove(pilot) }, campaign with { PilotRanks = null },
            campaign with { PilotAwards = campaign.PilotAwards.Add(new(pilot, memorial.DeathBattleId!, 20, PilotAwardReasons.Victory)) } })
        {
            Assert.Throws<ScenarioException>(() => engine.LoadScenario(baseline with { GameState = baseline.GameState with { DemoCampaign = invalid } }, true));
            Assert.Equal(ScenarioLoader.Serialize(baseline), ScenarioLoader.Serialize(engine.CaptureSaveState()));
        }
        var historicalPilot = memorial.Member with { Accuracy = 40, Maneuver = 47 };
        var oldLoss = campaign.PilotMemorial.Single() with { Pilot = historicalPilot };
        var oldJournal = campaign with { PilotRankVersion = null, PilotRanks = null, PilotMemorial = [oldLoss] };
        engine.LoadScenario(baseline with { GameState = baseline.GameState with { DemoCampaign = oldJournal } }, true);
        var migrated = Assert.Single(engine.CaptureSnapshot().DemoCampaign!.Progression!.History!.MemorialEntries);
        Assert.Equal(1, migrated.Rank);
        Assert.Equal(45, migrated.Member.Accuracy);
        Assert.Equal(47, migrated.Member.Maneuver);
        Assert.Null(migrated.Specialization);
        var unknown = oldLoss with { Pilot = oldLoss.Pilot with { Accuracy = 0, Maneuver = 0, Initiative = 0 } };
        var unknownJournal = oldJournal with { PilotMemorial = [unknown] };
        engine.LoadScenario(baseline with { GameState = baseline.GameState with { DemoCampaign = unknownJournal } }, true);
        engine.LoadScenario(ScenarioLoader.LoadFromJson(ScenarioLoader.Serialize(engine.CaptureSaveState()), true, true), true);
        var unresolved = Assert.Single(engine.CaptureSnapshot().DemoCampaign!.Progression!.History!.MemorialEntries);
        Assert.Equal(1, unresolved.Rank);
        Assert.Equal(0, unresolved.Member.Accuracy);
        Assert.Equal(0, unresolved.Member.Maneuver);
        var recruit = entries.LiveEntries.Single(p => p.Member.Id == offer.CrewId);
        Assert.NotEqual(pilot, recruit.Member.Id);
        Assert.Equal(otherDrone.Id, recruit.AssignedDroneId);
        Assert.Equal(0, recruit.Experience);
        Assert.Equal(0, recruit.Rank);
        Assert.Null(recruit.Specialization);
        Assert.Equal(restored.CarrierOperations!.Crew.Select(c => c.Id), entries.LiveEntries.Select(c => c.Member.Id));
    }
}
