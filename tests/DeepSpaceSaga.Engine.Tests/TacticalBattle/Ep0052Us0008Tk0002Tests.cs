using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Engine.TacticalBattle;
namespace DeepSpaceSaga.Engine.Tests.TacticalBattle;

public class Ep0052Us0008Tk0002Tests
{
    [Fact]
    public void TrackTurns()
    {
        using var engine = SessionTests.CloseFireEngine();
        var b = engine.TacticalBattleSessionForTests!.Battle;
        var d = b.Drones[0]; var enemy = b.Drones[4];
        var ammo = d.AmmoCurrent;
        foreach (int amount in new[] { 10, 20, 20 })
        {
            var salvo = TacticalBattleSalvo.Fire(b, (u, _) => u == d ? new(enemy.Id, false, d.TrackingBonus == 0, Track: true) : new(null, false), u => u == enemy);
            Assert.Empty(salvo.Shots);
            Assert.Contains(salvo.Steps, s => s.SkipReason == TacticalFireSkipReason.Tracking);
            Assert.Equal(amount, d.TrackingBonus);
            Assert.Equal(0, enemy.TrackingBonus);
            Assert.Equal(ammo, d.AmmoCurrent);
        }
        Assert.Equal(1, d.DecoyCharges);
        var shot = Assert.Single(TacticalBattleSalvo.Fire(b, (u, _) => u == d ? new(enemy.Id, false, Aimed: true) : new(null, false)).Shots);
        Assert.Equal(20, shot.Factors!.CommandBonus);
        Assert.Equal("Fired", d.TrackingBreak);
        Assert.Equal(0, d.TrackingBonus);
    }
    [Theory]
    [InlineData(-30)]
    [InlineData(30)]
    [InlineData(30.01)]
    [InlineData(-30.01)]
    public void BreakMatrix(double turn)
    {
        using var engine = SessionTests.CloseFireEngine();
        var b = engine.TacticalBattleSessionForTests!.Battle;
        var d = b.Drones[0]; var enemy = b.Drones[4];
        void Check() { d.TrackingTargetId = enemy.Id; d.TrackingBonus = 10; TacticalBattleSalvo.CheckContact(b); }
        d.PreviousTurn = turn;
        Check();
        Assert.Equal(Math.Abs(turn) > 30 ? "Turn" : null, d.TrackingBreak);
        d.PreviousTurn = 0;
        d.Jammed = true; Check(); Assert.Equal("Contact", d.TrackingBreak);
        d.Jammed = false; d.AmmoCurrent = 0; Check(); Assert.Equal(0, d.TrackingBonus);
        d.AmmoCurrent = 1; enemy.Pose = new(9999, 9999, 0); Check(); Assert.Null(d.TrackingTargetId);
        enemy.Status = TacticalDroneStatus.Disabled; Check(); Assert.Equal("Contact", d.TrackingBreak);
    }
}
