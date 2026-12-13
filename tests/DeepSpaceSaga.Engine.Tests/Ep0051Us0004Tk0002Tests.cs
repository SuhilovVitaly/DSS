using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Engine.Content;
using DeepSpaceSaga.Engine.Scenario;
using DeepSpaceSaga.Engine.Tests.Demo;
using DeepSpaceSaga.Engine.TacticalBattle;
using DeepSpaceSaga.Engine.LocalClient;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace DeepSpaceSaga.Engine.Tests;

public sealed class Ep0051Us0004Tk0002Tests
{
    [Fact]
    public async Task JumpFromActiveEncounter()
    {

        using var pair = new ScenarioPair();
        var e = AuroraFlow.Start(); AuroraFlow.Ready(e);
        var map = e.StartTacticalBattle(DemoEp0043Us0002Tk0003Tests.Request(e, "step")).State!;
        string root = Path.Combine(pair.Folder("a"), "Saves");
        await using var connection = new LocalGameSessionConnection(e, root, true);
        var state = await connection.ListScenarioPointsAsync();
        var command = new ScenarioPointRequest(Guid.NewGuid(), state.SessionEpoch, state.Revision, map.BattleId, map.Revision + 1);
        Assert.Equal(PointFailure.Stale, (await connection.PrepareScenarioPointAsync(command)).Failure);
        Assert.Equal(map.Revision, e.GetTacticalBattleState()!.Revision);
        Assert.True(e.IsTacticalBattleActive); Assert.False(Directory.Exists(root));
        Assert.Throws<InvalidOperationException>(() => e.CaptureSaveState());
    }
}
