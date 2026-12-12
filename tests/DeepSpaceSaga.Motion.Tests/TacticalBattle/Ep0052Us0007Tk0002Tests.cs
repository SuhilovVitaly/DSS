using DeepSpaceSaga.Motion.TacticalBattle;

namespace DeepSpaceSaga.Motion.Tests.TacticalBattle;

public sealed class Ep0052Us0007Tk0002Tests
{
    [Fact]
    public void InclusiveLimits()
    {
        foreach (var sign in new[] { 1, -1 })
        {
            Assert.True(FireModifiers.CanAim(50, 110, 80, sign * 15, .5, 15));
            Assert.False(FireModifiers.CanAim(50, 110, 80.01, 0, .5, 15));
            Assert.False(FireModifiers.CanAim(50, 110, 80, sign * 15.01, .5, 15));
        }
        Assert.False(FireModifiers.CanAim(50, 80, 70, 0, .5, 15));
        Assert.True(FireModifiers.CanAim(50, 50, 50, 0, .5, 15));
    }

    [Fact]
    public void BonusAndDamage()
    {
        var hit = new TacticalHitRules(60, 5, 95, 0, 0, 10, 30);
        var input = new TacticalShotInput(0, 0, 0, 100, 30, 30, 0, 90, true, 0, 0, 45,
            CommandBonus: FireModifiers.Bonus(15, 10));
        Assert.Equal(.75, TacticalHitChance.Chance(hit, input));
        Assert.Equal(.8, TacticalHitChance.Chance(hit, input with { CommandBonus = FireModifiers.Bonus(15, 20) }));
        Assert.Equal(.95, TacticalHitChance.Chance(hit with { Base = 90 }, input));
        Assert.Equal(.625, TacticalHitChance.WithDecoy(.75, 1.5, .05));
        Assert.Equal(new[] { 30, 34, 35, 35, 45 }, new[] { 40, 45, 46, 47, 60 }.Select(n => FireModifiers.Damage(n, .75)));
    }
}
