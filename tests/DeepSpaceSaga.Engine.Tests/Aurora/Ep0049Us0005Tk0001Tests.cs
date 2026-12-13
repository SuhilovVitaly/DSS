using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Engine.Content;
using DeepSpaceSaga.Engine.Scenario;
using DeepSpaceSaga.Engine.Tests.Demo;
using DeepSpaceSaga.Engine.TacticalBattle;

namespace DeepSpaceSaga.Engine.Tests;

public sealed class Ep0049Us0005Tk0001Tests
{
    [Fact]
    public void TerminalLoss()
    {

        foreach (bool destroyed in new[] { false, true })
        {
            using var e = AuroraFlow.Start(); AuroraFlow.Ready(e);
            var outcome = AuroraFlow.Lose(e, destroyed);
            Assert.True(outcome.Aurora!.Terminal); Assert.False(outcome.BattleResults!.CanLoot);
            var ack = new AcknowledgeBattleResultsCommand("exit", outcome.Revision, outcome.BattleResults.BattleId);
            var result = e.ExecuteDemoCampaign(ack); Assert.True(result.Applied, result.Reason);
            Assert.Equal(result, e.ExecuteDemoCampaign(ack));
            if (!destroyed) AuroraFlow.Reload(e);
            Assert.NotNull(e.TrySetSpeed(SimulationSpeed.Speed1));
            var snap = e.CaptureSnapshot();
            Assert.Null(snap.RescueShuttle); Assert.Null(snap.ActiveDialogue);
            Assert.Equal("defeated", snap.DemoCampaign!.Aurora!.Phase);
            Assert.Equal(destroyed, snap.CarrierOperations!.IsDestroyed);
        }
    }
}
