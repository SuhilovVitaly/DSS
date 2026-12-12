using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Engine.TacticalBattle;

namespace DeepSpaceSaga.Engine.Tests.TacticalBattle;

public sealed class Ep0052Us0007Tk0003Tests
{
    [Fact]
    public void AtomicAim()
    {
        using var engine = SessionTests.CloseFireEngine();
        var battle = engine.TacticalBattleSessionForTests!.Battle;
        var second = battle.Drones[1];
        second.Status = TacticalDroneStatus.Air;
        second.PreviousTurn = 16;
        var frame = engine.GetTacticalBattleState()!;
        var own = battle.Drones[0];
        var calls = battle.Random.Calls;
        var bad = new TacticalFireTarget(second.Id, battle.Drones[4].Id) { Aimed = true };
        Assert.False(engine.FireTacticalBattle(new("bad", frame.BattleId, frame.Revision,
            [new(own.Id, null, Decoy: true), bad])).Accepted);
        Assert.Equal(2, own.DecoyCharges);
        Assert.Equal(calls, battle.Random.Calls);
        Assert.Equal(frame.Revision, engine.GetTacticalBattleState()!.Revision);
    }

    [Fact]
    public void AimResolution()
    {
        using var engine = SessionTests.CloseFireEngine();
        var battle = engine.TacticalBattleSessionForTests!.Battle;
        var own = battle.Drones[0];
        battle.Drones[4].Jammed = true;
        var state = engine.GetTacticalBattleState()!;
        Assert.True(state.Units.Single(d => d.Id == own.Id).CanAim);
        var target = new TacticalFireTarget(own.Id, battle.Drones[4].Id, Decoy: true) { Aimed = true };
        int ammo = own.AmmoCurrent;
        var request = new FireTacticalBattleRequest("aim", state.BattleId, state.Revision, [target]);
        var reply = engine.FireTacticalBattle(request);
        Assert.True(reply.Accepted);
        var shot = Assert.Single(reply.State!.Shots);
        Assert.True(shot.Aimed);
        Assert.Equal(15, shot.Factors!.CommandBonus);
        if (shot.Hit) Assert.InRange(shot.Damage, (int)(own.Weapon.DamageMin * .75), (int)Math.Ceiling(own.Weapon.DamageMax * .75));
        Assert.Same(reply, engine.FireTacticalBattle(request));
        Assert.Equal(TacticalBattleRejectionCode.IdentityConflict, engine.FireTacticalBattle(request with { Targets = [target with { Aimed = false }] }).Code);
        Assert.Equal(ammo - 1, own.AmmoCurrent);
        Assert.Equal(1, own.DecoyCharges);
    }
}
