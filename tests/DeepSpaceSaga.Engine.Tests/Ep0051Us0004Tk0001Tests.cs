using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Engine.Content;
using DeepSpaceSaga.Engine.Scenario;
using DeepSpaceSaga.Engine.Tests.Demo;
using DeepSpaceSaga.Engine.TacticalBattle;
using DeepSpaceSaga.Engine.LocalClient;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace DeepSpaceSaga.Engine.Tests;

public sealed class Ep0051Us0004Tk0001Tests
{
    [Fact]
    public void VictoryWithOnePod()
    {

        using var engine = AuroraFlow.Start();
        engine.MaterializePointVictory(new(Hull: 399, Ammo: [11, 11, 5, 5]));
        Assert.False(engine.IsTacticalBattleActive);
        var map = engine.GetTacticalBattleState()!;
        var own = map.Units.Where(u => u.Side == map.PlayerSide);
        Assert.Equal(399, own.Single(u => u.Kind == TacticalUnitKind.Carrier).Hull);
        Assert.Equal(new[] { 5, 5, 11, 11 }, own.Where(u => u.Kind == TacticalUnitKind.Drone).Select(u => u.AmmoCurrent!.Value).Order());
        Assert.All(map.Units.Where(u => u.Side != map.PlayerSide && u.Kind == TacticalUnitKind.Drone), u => Assert.Equal(TacticalUnitState.Destroyed, u.State));
        var before = engine.CaptureSnapshot().DemoCampaign!;
        var pod = Assert.Single(before.Rewards!.Loot!.Objects.Where(o => o.Pilot is { Alive: true }));
        Assert.StartsWith("escape-pod/", pod.ObjectId); Assert.False(pod.Pilot!.Captured);
        AuroraFlow.Reload(engine);
        Assert.Equal(pod.Pilot.SourcePilotId, engine.CaptureSnapshot().DemoCampaign!.Rewards!.Loot!.Objects.Single(o => o.ObjectId == pod.ObjectId).Pilot!.SourcePilotId);

    }
}
