using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Engine.Content;
using DeepSpaceSaga.Engine.Scenario;
using DeepSpaceSaga.Engine.Tests.Demo;
using DeepSpaceSaga.Engine.TacticalBattle;

namespace DeepSpaceSaga.Engine.Tests;

public sealed class Ep0049Us0006Tk0002Tests
{
    [Fact]
    public void RunMismatch()
    {

        using var e = AuroraFlow.Start(); e.ReceiveDialogueCommand(AuroraFlow.Escape(e)); var state = e.CaptureSaveState();
        var c = state.GameState.ScenarioContext!;
        bool Match(string run, string branch) => e.MatchesRescueOrigin("aurora", run, branch, c.StoryVersion);
        Assert.True(Match(c.CampaignRunId, "normal"));
        Assert.False(Match(Guid.NewGuid().ToString("N"), "normal"));
        Assert.False(Match(c.CampaignRunId, "debug"));
        Assert.Throws<ScenarioException>(() => e.LoadScenario(state with { GameState = state.GameState with { ScenarioContext = c with { BranchKind = "other" } } }, true));
        e.CaptureSaveStateForTests(1500000, SimulationSpeed.Speed0, 5000); Assert.False(Match(c.CampaignRunId, "normal"));
    }
}
