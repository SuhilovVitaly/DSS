using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Engine.Scenario;

namespace DeepSpaceSaga.Engine.Tests.Demo;

public sealed class DemoEp0038Us0002Tk0002Tests
{
    internal static SimulationEngine Eligible(out string pilot)
    {
        var engine = DemoEp0037Us0004Tk0001Tests.Docked();
        var snapshot = engine.CaptureSnapshot();
        pilot = snapshot.CarrierOperations!.OwnedDrones.First().CrewId!;
        var save = engine.CaptureSaveState();
        var state = save.GameState.DemoCampaign! with
        {
            PilotRankVersion = null,
            PilotRanks = null,
            PilotAwards =
            [new(pilot, "ambush", 20, PilotAwardReasons.Victory), new(pilot, "shipping", 20, PilotAwardReasons.Victory),
             new(pilot, "patrol", 10, PilotAwardReasons.Participation)]
        };
        engine.LoadScenario(save with { GameState = save.GameState with { DemoCampaign = state } }, true);
        return engine;
    }

    [Theory]
    [InlineData("gunner")]
    [InlineData("navigator")]
    public void HappyPath_MatchesStory(string specialization)
    {
        using var engine = Eligible(out var id);
        var snapshot = engine.CaptureSnapshot().DemoCampaign!;
        var earned = snapshot.Progression!.Promotions.Single(p => p.CrewId == id);
        Assert.Equal(1, earned.Rank);
        Assert.Equal(earned.BeforeSkills.Accuracy + 5, earned.AfterSkills.Accuracy);
        var expected = earned.Choices.Single(c => c.Id == specialization).After;
        var previousCarrier = engine.CaptureSnapshot().CarrierOperations!;
        var selected = engine.ExecuteDemoCampaign(new ChooseSpecializationCommand("select", snapshot.Revision, id, specialization));
        Assert.True(selected.Applied, selected.Reason);
        var current = engine.CaptureSnapshot();
        Assert.Equal(previousCarrier.Revision + 1, current.CarrierOperations!.Revision);
        var staleSortie = engine.StartTacticalBattle(new("stale-launch", 1, "initial")
            { SourceShipId = previousCarrier.ShipId, ExpectedCarrierRevision = previousCarrier.Revision });
        Assert.Equal(TacticalBattleRejectionCode.StaleCarrierState, staleSortie.Code);
        var rank = current.DemoCampaign!.Progression!.Promotions.Single(p => p.CrewId == id);
        Assert.Equal(2, rank.Rank);
        Assert.Equal(expected, rank.AfterSkills);
        Assert.Empty(rank.Choices);
        var pilot = current.CarrierOperations!.Crew.Single(p => p.Id == id);
        Assert.Equal(expected, new PilotSkillSnapshot(pilot.Accuracy, pilot.Maneuver));
        DemoEp0032Us0001Tk0002Tests.Start(engine, "promoted-sortie");
        var drone = engine.TacticalBattleSessionForTests!.Battle.Drones.Single(d => d.PilotId == id);
        Assert.Equal(expected.Accuracy, drone.Accuracy);
        Assert.Equal(expected.Maneuver, drone.Maneuver);
    }

    [Fact]
    public void InvalidOrDuplicate_NoPartialMutation()
    {
        using var engine = Eligible(out var id);
        var state = engine.CaptureSnapshot().DemoCampaign!;
        var rejected = engine.ExecuteDemoCampaign(new ChooseSpecializationCommand("bad", state.Revision, id, "other"));
        Assert.Equal(PilotPromotionReasons.InvalidChoice, rejected.Reason);
        var choose = new ChooseSpecializationCommand("choice", state.Revision, id, "gunner");
        var applied = engine.ExecuteDemoCampaign(choose);
        Assert.True(applied.Applied);
        Assert.Equal(applied.Revision, engine.ExecuteDemoCampaign(choose).Revision);
        Assert.Equal(PilotPromotionReasons.AlreadyChosen, engine.ExecuteDemoCampaign(choose with
        { CommandId = "alternate", ExpectedRevision = applied.Revision, SpecializationId = "navigator" }).Reason);
    }

    [Fact]
    public void UnassignedLegacyPilotWaitsForAuthenticFlightSkillsBeforeApplyingRank()
    {
        using var engine = Eligible(out var id);
        var save = engine.CaptureSaveState();
        var ship = save.GameState.SpaceObjects.Single(o => o.ObjectId == save.GameState.PlayerShipObjectId);
        var drone = ship.CarrierState!.OwnedDrones!.First(d => d.CrewId == id);
        var legacy = ship with
        {
            Crew = ship.Crew!.Select(c => c.CrewId == id ? c with { AccuracySkill = 0, ManeuverabilitySkill = 0, Initiative = 0 } : c).ToArray(),
            CarrierState = ship.CarrierState with { OwnedDrones = ship.CarrierState.OwnedDrones!.Select(d => d.CrewId == id ? d with { CrewId = "" } : d).ToArray() }
        };
        engine.LoadScenario(save with { GameState = save.GameState with
        {
            SpaceObjects = save.GameState.SpaceObjects.Select(o => o.ObjectId == ship.ObjectId ? legacy : o).ToArray(),
            DemoCampaign = save.GameState.DemoCampaign! with { PilotRankVersion = null, PilotRanks = null }
        } }, true);
        engine.LoadScenario(ScenarioLoader.LoadFromJson(ScenarioLoader.Serialize(engine.CaptureSaveState()), true, true), true);
        var state = engine.CaptureSnapshot().DemoCampaign!;
        var pending = state.Progression!.Promotions.Single(p => p.CrewId == id);
        Assert.Equal(1, pending.Rank);
        Assert.Equal(PilotPromotionReasons.NeedsAssignment, pending.UnavailableReason);
        Assert.True(engine.ExecuteDemoCampaign(new AssignPilotCommand("assign-again", state.Revision, id, drone.DroneId)).Applied);
        var rank = engine.CaptureSnapshot().DemoCampaign!.Progression!.Promotions.Single(p => p.CrewId == id);
        Assert.True(rank.BeforeSkills.Accuracy > 0 && rank.BeforeSkills.Maneuver > 0);
        Assert.Equal(rank.BeforeSkills.Accuracy + 5, rank.AfterSkills.Accuracy);
        Assert.Equal(2, rank.Choices.Length);
        DemoEp0032Us0001Tk0002Tests.Start(engine, "after-reassignment");
        var unit = engine.TacticalBattleSessionForTests!.Battle.Drones.Single(d => d.PilotId == id);
        Assert.Equal(rank.AfterSkills.Accuracy, unit.Accuracy);
        Assert.Equal(rank.AfterSkills.Maneuver, unit.Maneuver);
        Assert.True(unit.Initiative > 0);
    }

    [Fact]
    public void ThreeFinishedSortiesPromoteTheSameLegacyPilotAcrossSaveLoad()
    {
        using var engine = DemoEp0037Us0004Tk0001Tests.Docked();
        var world = engine.CaptureSaveState();
        var ship = world.GameState.SpaceObjects.Single(o => o.ObjectId == world.GameState.PlayerShipObjectId);
        string id = ship.CarrierState!.OwnedDrones!.First().CrewId;
        var legacy = ship with { Crew = ship.Crew!.Select(c => c.CrewId == id ?
            c with { AccuracySkill = 0, ManeuverabilitySkill = 0, Initiative = 0 } : c).ToArray() };
        engine.LoadScenario(world with { GameState = world.GameState with
            { SpaceObjects = world.GameState.SpaceObjects.Select(o => o.ObjectId == ship.ObjectId ? legacy : o).ToArray() } }, true);
        int accuracy = 0, maneuver = 0, initiative = 0;
        for (int i = 1; i <= 3; i++)
        {
            DemoEp0032Us0001Tk0002Tests.Start(engine, $"sortie-{i}");
            var session = engine.TacticalBattleSessionForTests!;
            var flown = session.Battle.Drones.Single(d => d.PilotId == id);
            if (i == 1) (accuracy, maneuver, initiative) = (flown.Accuracy, flown.Maneuver, flown.Initiative);
            Assert.True(accuracy > 0 && maneuver > 0 && initiative > 0);
            Assert.Equal(i == 1 ? accuracy : accuracy + 5, flown.Accuracy);
            Assert.Equal(maneuver, flown.Maneuver);
            Assert.Equal(initiative, flown.Initiative);
            foreach (var enemy in session.Battle.Drones.Where(d => d.Side != session.PlayerSide).ToArray())
                Assert.True(engine.DebugDestroyTacticalUnit(new($"destroy-{i}-{enemy.Id}", session.Id, session.Revision, enemy.Id)).Accepted);
            Assert.NotNull(session.Battle.Result);
            if (engine.IsTacticalBattleActive) Assert.True(engine.ExitTacticalBattle(new($"exit-{i}", session.Id)).Accepted);
            var campaign = engine.CaptureSnapshot().DemoCampaign!;
            if (campaign.Rewards?.Loot is { Phase: LootPhases.Open } loot)
                Assert.True(engine.ExecuteDemoCampaign(new FinishBattleLootCommand($"finish-{i}", campaign.Revision, loot.BattleId, true)).Applied);
            var save = ScenarioLoader.LoadFromJson(ScenarioLoader.Serialize(engine.CaptureSaveState()), true, true);
            engine.LoadScenario(save, true);
            var progression = engine.CaptureSnapshot().DemoCampaign!.Progression!;
            Assert.Equal(20 * i, progression.Experience.Single(e => e.CrewId == id).TotalXp);
            Assert.Equal(i >= 3 ? 2 : 0, progression.Promotions.Single(p => p.CrewId == id).Choices.Length);
        }
        var state = engine.CaptureSnapshot().DemoCampaign!;
        Assert.True(engine.ExecuteDemoCampaign(new ChooseSpecializationCommand("choose-final", state.Revision, id, "navigator")).Applied);
        DemoEp0032Us0001Tk0002Tests.Start(engine, "fourth-sortie");
        var final = engine.TacticalBattleSessionForTests!.Battle.Drones.Single(d => d.PilotId == id);
        Assert.Equal((accuracy + 5, maneuver + 5, initiative), (final.Accuracy, final.Maneuver, final.Initiative));
    }

    [Fact]
    public void SaveLoad_PreservesOutcome()
    {
        using var engine = Eligible(out var id);
        var choose = new ChooseSpecializationCommand("choice", engine.CaptureSnapshot().DemoCampaign!.Revision, id, "navigator");
        Assert.True(engine.ExecuteDemoCampaign(choose).Applied);
        var save = engine.CaptureSaveState();
        engine.LoadScenario(ScenarioLoader.LoadFromJson(ScenarioLoader.Serialize(save), true, true), true);
        Assert.True(engine.ExecuteDemoCampaign(choose).Applied);
        Assert.Equal("navigator", engine.CaptureSnapshot().DemoCampaign!.Progression!.Promotions.Single(p => p.CrewId == id).Selected);
    }
}
