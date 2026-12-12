using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Engine.Content;
using DeepSpaceSaga.Engine.Scenario;
using DeepSpaceSaga.Engine.Tests.Demo;
using DeepSpaceSaga.Engine.TacticalBattle;
using DeepSpaceSaga.Engine.LocalClient;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace DeepSpaceSaga.Engine.Tests;

public sealed class Ep0051Us0005Tk0002Tests
{
    [Fact]
    public void ChosenPrisonerAndScene()
    {

        using var start = AuroraFlow.Start(); AuroraFlow.Ready(start);
        for (int n = 1; n <= 5; n++)
        {
            using var point = Go(start, n); using var w = point.World;
            AuroraFlow.Reload(w);
            Assert.Equal(n, w.ListScenarioPoints().LastReached); Assert.Equal(n + 1, w.ListScenarioPoints().Next);
            var snap = w.CaptureSnapshot();
            Assert.Equal(n is 2 or 3 or 5, snap.ActiveDialogue != null);
            if (snap.ActiveDialogue != null) Assert.Equal(PointFailure.Dialogue, Assert.Throws<PointException>(() => Go(w, 1)).Reason);
            if (n is 2 or 5)
            {
                Assert.Equal(PointPosition.At, w.ListScenarioPoints().Position);
                DialogueTests.Choose(w, "continue", time: w.CaptureSaveState().GameState.GameTimeMs);
                var progress = w.ListScenarioPoints(); Assert.Equal(n, progress.LastReached); Assert.Equal(n + 1, progress.Next); Assert.Equal(PointPosition.Between, progress.Position);
            }
            if (n == 4)
            {
                w.LoadScenario(w.CaptureSaveStateForTests(300000, SimulationSpeed.Speed0, 1000), true);
                Assert.Equal(PointPosition.Between, w.ListScenarioPoints().Position);
                using var jump = Go(w, null); using var first = jump.World;
                Assert.Equal("captive", first.CaptureSnapshot().ActiveDialogue!.CurrentNodeId);
                Assert.Equal(750000, first.CaptureSaveState().GameState.GameTimeMs);
            }
        }
        using var actual = AuroraFlow.Start();
        var won = AuroraFlow.Win(actual);
        Assert.Equal(PointFailure.ChooseCaptive, Assert.Throws<PointException>(() => Go(actual, null)).Reason);
        var loot = won.Rewards!.Loot!;
        var selected = loot.Objects.Last(x => x.Pilot is { Alive: true });
        Assert.True(actual.ExecuteDemoCampaign(new ArrestPilotCommand("select", won.Revision, loot.BattleId, selected.ObjectId)).Applied);
        using var jump2 = Go(actual, null); using var interrogation = jump2.World;
        Assert.Equal(selected.Pilot!.SourcePilotId, interrogation.CaptureSnapshot().DemoCampaign!.Company!.Prisoners!.Prisoners.Single().SourcePilotId);
    }
    internal static PointCandidate Go(SimulationEngine e, int? n)
    {
        var battle = e.IsTacticalBattleActive ? e.GetTacticalBattleState() : null;
        return e.PreparePoint(new(Guid.NewGuid(), Guid.NewGuid(), e.ListScenarioPoints().Revision, battle?.BattleId, battle?.Revision, n));
    }
}
