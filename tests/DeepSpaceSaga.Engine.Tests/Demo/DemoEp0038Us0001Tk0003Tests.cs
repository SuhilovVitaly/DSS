using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Engine.Scenario;

namespace DeepSpaceSaga.Engine.Tests.Demo;

public sealed class DemoEp0038Us0001Tk0003Tests
{
    [Fact]
    public void HappyPath_MatchesStory()
    {
        using var engine = DemoEp0036Us0007Tk0003Tests.Won();
        var state = engine.CaptureSnapshot();
        var entries = state.DemoCampaign!.Progression!.Experience.Where(e => e.EarnedDelta > 0).ToArray();
        Assert.NotEmpty(entries);
        Assert.All(entries, e => { Assert.Equal(20, e.TotalXp); Assert.Equal(PilotAwardReasons.Victory, e.AwardReason); Assert.Equal(50, e.NextThreshold); });
        Assert.All(entries, e => Assert.Contains(state.CarrierOperations!.OwnedDrones, d => d.CrewId == e.CrewId));
    }

    [Fact]
    public void InvalidOrDuplicate_NoPartialMutation()
    {
        using var engine = DemoEp0037Us0004Tk0001Tests.Docked();
        DemoEp0037Us0002Tk0002Tests.Depart(engine);
        DemoEp0032Us0001Tk0002Tests.Start(engine, "start-abortable");
        Assert.True(engine.ExitTacticalBattle(new("abort", engine.TacticalBattleSessionForTests!.Id)).Accepted);
        Assert.Empty(engine.CaptureSaveState().GameState.DemoCampaign!.PilotAwards);
    }

    [Fact]
    public void CorruptAwardAmountAndWrongEncounterOutcomeAreRejectedBeforeMutation()
    {
        using var engine = DemoEp0036Us0007Tk0003Tests.Won();
        var save = engine.CaptureSaveState();
        var state = save.GameState.DemoCampaign!;
        var award = state.PilotAwards[0];
        foreach (var invalid in new[] { award with { Delta = int.MaxValue }, award with { Delta = 10, Reason = PilotAwardReasons.Participation } })
        {
            var broken = state with { PilotAwards = state.PilotAwards.SetItem(0, invalid) };
            Assert.Throws<ScenarioException>(() => engine.LoadScenario(save with { GameState = save.GameState with { DemoCampaign = broken } }, true));
            Assert.Equal(ScenarioLoader.Serialize(save), ScenarioLoader.Serialize(engine.CaptureSaveState()));
        }
    }

    [Fact]
    public void SaveLoad_PreservesOutcome()
    {
        using var engine = DemoEp0036Us0007Tk0003Tests.Won();
        var saved = engine.CaptureSaveState();
        var state = saved.GameState.DemoCampaign!;
        var before = state.PilotAwards;
        engine.LoadScenario(ScenarioLoader.LoadFromJson(ScenarioLoader.Serialize(saved), true, true), true);
        Assert.Equal(before.ToArray(), engine.CaptureSaveState().GameState.DemoCampaign!.PilotAwards.ToArray());
        var invalid = state with { PilotAwards = before.Add(before[0]) };
        Assert.Throws<ScenarioException>(() => engine.LoadScenario(saved with { GameState = saved.GameState with { DemoCampaign = invalid } }, true));
        Assert.Equal(before.Length, engine.CaptureSaveState().GameState.DemoCampaign!.PilotAwards.Length);
    }
}
