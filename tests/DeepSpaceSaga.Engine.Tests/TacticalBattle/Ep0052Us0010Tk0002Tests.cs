using DeepSpaceSaga.Engine.TacticalBattle;
namespace DeepSpaceSaga.Engine.Tests.TacticalBattle;

public class Ep0052Us0010Tk0002Tests
{
    [Theory]
    [InlineData(45, true, 100)]
    [InlineData(-45, true, 100)]
    [InlineData(45.01, false, 100)]
    [InlineData(0, true, 0)]
    public void RearDrawOrder(double angle, bool rear, double chance)
    {
        var (b, a, t) = SalvoTests.Arena(chance: chance, killChance: 1);
        t.Pose = t.Pose with { Course = angle };
        long before = b.Random.Calls;
        var shot = Assert.Single(TacticalBattleSalvo.Fire(b, (d, _) => new(d == a ? t.Id : null, false)).Shots);
        Assert.False(shot.Kill);
        Assert.Equal(rear, shot.Rear);
        Assert.Equal(chance == 0 ? 1 : 2, b.Random.Calls - before);
        Assert.Equal(chance == 0 ? 100 : 60, t.Hull);
    }
    [Theory]
    [InlineData(true, 120)]
    [InlineData(false, 120)]
    [InlineData(false, 80)]
    public void RearAccounting(bool own, int damage)
    {
        var (b, a, t) = SalvoTests.Arena(damage: damage);
        if (!own) (a, t) = (t, a);
        t.Pose = t.Pose with { Course = a.Pose.Course };
        t.Armor = 80;
        var salvo = TacticalBattleSalvo.Fire(b, (d, _) => new(d == a ? t.Id : null, false));
        var shot = Assert.Single(salvo.Shots);
        Assert.True(shot.Rear);
        Assert.Equal(damage >= 100, shot.Kill);
        Assert.Equal(shot.Kill, shot.LethalImpact);
        Assert.Equal(80, t.Armor);
        Assert.Equal(Math.Min(100, damage), shot.SoloHullLoss);
        Assert.Equal(shot.SoloHullLoss, b.Statistics.Hull);
        Assert.Equal(shot.Kill ? 1 : 0, b.Statistics.RearKills);
        Assert.Equal(shot.Kill ? TacticalDroneStatus.Destroyed : TacticalDroneStatus.Disabled, t.Status);
        Assert.NotNull(b.Result);
    }
}
