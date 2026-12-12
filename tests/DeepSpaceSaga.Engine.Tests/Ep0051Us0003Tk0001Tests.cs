using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Engine.Content;
using DeepSpaceSaga.Engine.Scenario;
using DeepSpaceSaga.Engine.Tests.Demo;
using DeepSpaceSaga.Engine.TacticalBattle;
using DeepSpaceSaga.Engine.LocalClient;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace DeepSpaceSaga.Engine.Tests;

public sealed class Ep0051Us0003Tk0001Tests
{
    [Fact]
    public void ReplayCanonicalPoint()
    {

        using var pair = new ScenarioPair(); Ep0051Us0002Tk0002Tests.Install(pair);
        using var start = SimulationEngine.CreateFromSettingsFile(pair.Settings);
        static PointCandidate Go(SimulationEngine e, int n) => e.PreparePoint(new(Guid.NewGuid(), Guid.NewGuid(), e.ListScenarioPoints().Revision, Number: n));
        using var first = Go(start, 1); using var one = first.World;
        var expected = ScenarioLoader.Serialize(one.CaptureSaveState());
        using var last = Go(one, 2); using var two = last.World;
        Assert.Equal(2, two.ListScenarioPoints().LastReached);
        using var again = Go(two, 1); using var back = again.World;
        Assert.Equal(expected, ScenarioLoader.Serialize(back.CaptureSaveState()));
        Assert.Equal(PointFailure.InvalidNumber, Assert.Throws<PointException>(() => Go(back, 3)).Reason);
        using var repeat = Go(back, 1); using var same = repeat.World;
        Assert.Equal(expected, ScenarioLoader.Serialize(same.CaptureSaveState()));
        Assert.Equal((ulong)1, same.CaptureSaveState().GameState.MasterSeed);

    }
}
