using DeepSpaceSaga.Engine.TacticalBattle;
using DeepSpaceSaga.Motion.TacticalBattle;

namespace DeepSpaceSaga.Engine.Tests.TacticalBattle;

public sealed class Ep0052Us0006Tk0002Tests
{
    [Fact]
    public void EachPotentialFirst()
    {
        using var engine = SessionTests.CloseFireEngine();
        var battle = engine.TacticalBattleSessionForTests!.Battle;
        var second = battle.Drones[5];
        second.Status = TacticalDroneStatus.Air;
        second.Pose = battle.Drones[4].Pose;
        var own = battle.Drones[0];
        long calls = battle.Random.Calls;
        var rows = TacticalBattleSnapshotBuilder.Incoming(battle, own.Side);
        Assert.Equal(2, rows.Length);
        Assert.Single(rows, x => x.ChanceIfDecoy.HasValue);
        foreach (var row in rows)
        {
            double pass = 1 - row.Absorption;
            Assert.Equal(TacticalHitChance.WithDecoy(row.Chance / pass, 1.5, .05) * pass, row.ChanceAsFirstWithDecoy!.Value, 10);
        }
        Assert.Equal(.32, TacticalHitChance.WithDecoy(.6, 1.5, .05) * .8, 10);
        Assert.Equal(.48, .6 * .8, 10);
        Assert.Equal(rows.ToArray(), TacticalBattleSnapshotBuilder.Incoming(battle, own.Side).ToArray());
        Assert.Equal(calls, battle.Random.Calls);
        Assert.Equal(2, own.DecoyCharges);
    }

    [Fact]
    public void NoChargesOrCarrier()
    {
        using var engine = SessionTests.CloseFireEngine();
        var battle = engine.TacticalBattleSessionForTests!.Battle;
        battle.Drones[0].DecoyCharges = 0;
        Assert.Null(Assert.Single(TacticalBattleSnapshotBuilder.Incoming(battle, "A")).ChanceAsFirstWithDecoy);
        battle.Carrier("A").Pose = battle.Drones[0].Pose;
        battle.Drones[0].Status = TacticalDroneStatus.Disabled;
        Assert.Null(Assert.Single(TacticalBattleSnapshotBuilder.Incoming(battle, "A")).ChanceAsFirstWithDecoy);
    }
}
