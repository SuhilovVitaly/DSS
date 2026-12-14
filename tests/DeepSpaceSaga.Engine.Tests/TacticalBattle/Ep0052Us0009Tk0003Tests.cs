using System.Collections.Immutable;
using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Engine.TacticalBattle;
namespace DeepSpaceSaga.Engine.Tests.TacticalBattle;

public class Ep0052Us0009Tk0003Tests
{
    [Fact]
    public void ReturnAtomic()
    {
        using var fixture = new Ep0029Us0007Tk0002Tests();
        using var engine = fixture.StartBattle(out var id);
        var b = engine.TacticalBattleSessionForTests!.Battle;
        var d = b.ActiveDrones("A").First();
        var state = engine.GetTacticalBattleState()!;
        var order = new TacticalDroneOrder(d.Id, 50, 0) { ReturnToCarrier = true };
        var req = new MoveTacticalBattleRequest("move", id, state.Revision, [order]);
        Assert.False(engine.MoveTacticalBattle(req with { CommandId = "healthy" }).Accepted);
        d.Hull--; d.TrackingTargetId = "lost"; d.TrackingBonus = 10;
        Assert.False(engine.MoveTacticalBattle(req with { CommandId = "bad", Orders = [order, order] }).Accepted);
        Assert.False(d.Returning); Assert.Equal(10, d.TrackingBonus);
        var result = engine.MoveTacticalBattle(req);
        Assert.True(result.Accepted); Assert.Same(result, engine.MoveTacticalBattle(req));
        Assert.True(d.Returning); Assert.Equal(0, d.TrackingBonus);
        var next = result.State!;
        if (next.Phase == TacticalBattlePhase.Fire) next = engine.FireTacticalBattle(new("fire", id, next.Revision, [])).State!;
        Assert.True(engine.MoveTacticalBattle(new("cancel", id, next.Revision, [order with { ReturnToCarrier = false }])).Accepted);
        Assert.False(d.Returning);
    }
    [Fact]
    public void LandingPreservesFlightEndpoint()
    {
        using var engine = SessionTests.CloseFireEngine();
        var b = engine.TacticalBattleSessionForTests!.Battle;
        var d = b.Drones[0];
        d.Hull--;
        d.Returning = true;
        var home = b.Carrier("A");
        home.Pose = d.Pose with { X = d.Pose.X - 30 };
        var before = engine.GetTacticalBattleState()!;
        b.Firing((shooter, _) => new(shooter.Side == d.Side ? null : d.Id, false));
        var actual = Assert.Single(b.LastSalvo!.Shots, s => s.Target.Id == d.Id);
        var shot = TacticalBattleSnapshotBuilder.Shot(actual, before.Turn);
        Assert.Equal(TacticalDroneStatus.Recovered, d.Status);
        Assert.Equal(home.Pose, d.Pose);
        Assert.Equal(before.Units.Single(u => u.Id == d.Id).Pose, shot.To);
        Assert.NotEqual(d.Pose.X, shot.To.X);
    }

    [Fact]
    public void DefenseOnly()
    {
        using var engine = SessionTests.CloseFireEngine();
        var b = engine.TacticalBattleSessionForTests!.Battle;
        var d = b.Drones[0]; d.Hull--; d.Returning = true;
        var f = engine.GetTacticalBattleState()!;
        Assert.Empty(f.Targets.Single(x => x.DroneId == d.Id).List);
        Assert.Contains(f.Incoming, i => i.TargetId == d.Id);
        var ammo = d.AmmoCurrent;
        Assert.False(engine.FireTacticalBattle(new("shot", f.BattleId, f.Revision, [new(d.Id, b.Drones[4].Id)])).Accepted);
        Assert.True(engine.FireTacticalBattle(new("def", f.BattleId, f.Revision, [new(d.Id, null, Decoy: true)])).Accepted);
        Assert.Equal(ammo, d.AmmoCurrent); Assert.Equal(1, d.DecoyCharges);
    }
    [Fact]
    public void ReturnCampaign()
    {
        using var fixture = new Ep0029Us0007Tk0002Tests();
        using var engine = fixture.StartBattle(out var id);
        var b = engine.TacticalBattleSessionForTests!.Battle;
        var f = engine.GetTacticalBattleState()!;
        var orders = b.ActiveDrones("A").Select(d =>
        {
            d.Armor--; d.Pose = new(-50, 0, 0); d.Speed = 50;
            return new TacticalDroneOrder(d.Id, 50, 0) { ReturnToCarrier = true };
        }).ToImmutableArray();
        b.Carrier("A").Pose = new(0, 0, 0);
        foreach (var enemy in b.ActiveDrones("B")) enemy.Jammed = true;
        var result = engine.MoveTacticalBattle(new("land", id, f.Revision, orders));
        Assert.True(result.Accepted);
        Assert.True(result.State!.FireSkipped);
        Assert.Equal(TacticalBattleOutcomeCode.B, result.State.Outcome!.Kind);
        Assert.Single(result.NewEvents, e => e.Kind == TacticalBattleLogKind.Outcome);
        Assert.All(result.State.Units.Where(u => u.Side == "A" && u.Kind == TacticalUnitKind.Drone), u => Assert.Equal(TacticalUnitState.Recovered, u.State));
    }
}
