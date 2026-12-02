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
