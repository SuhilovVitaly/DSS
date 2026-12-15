using DeepSpaceSaga.Motion.TacticalBattle;

namespace DeepSpaceSaga.Motion.Tests.TacticalBattle;

public sealed class Ep0052Us0005Tk0001Tests
{
    [Fact]
    public void ThreeStates()
    {
        foreach (var (max, limit) in new[] { (40, 12), (55, 16) })
            foreach (var hp in new[] { 0, 1, limit, limit + 1 })
            {
                var result = SalvoDistribution.Evaluate(hp, max, 0, true, .3, []);
                Assert.Equal(hp == 0 ? 1 : 0, result.Destroyed);
                Assert.Equal(hp > 0 && hp <= limit ? 1 : 0, result.Disabled);
                Assert.Equal(hp > limit ? 1 : 0, result.Active);
                Assert.Equal(0, SalvoDistribution.Evaluate(hp, max, 0, false, .3, []).Disabled);
            }
    }

    [Fact]
    public void QueueOracle()
    {
        static SalvoAttack Shot(int damage, int piercing = 0) => new(.5, piercing, false, _ => [new(damage, 1)]);
        foreach (int damage in new[] { 10, 20 })
        {
            int[] totals = new int[3];
            foreach (var first in new[] { 0, 10 })
                foreach (var second in new[] { 0, damage })
                {
                    int hp = 20 - first;
                    if (hp > 12) hp -= second;
                    totals[hp > 12 ? 0 : hp > 0 ? 1 : 2]++;
                }
            var result = SalvoDistribution.Evaluate(20, 40, 0, true, .3, [Shot(10), Shot(damage)]);
            Assert.Equal(totals.Select(v => v / 4d), new[] { result.Active, result.Disabled, result.Destroyed });
        }
        var pierce = Shot(10, 10);
        var burn = Shot(30);
        Assert.Equal(.25, SalvoDistribution.Evaluate(20, 40, 10, true, .3, [pierce, burn]).Destroyed);
        Assert.Equal(.5, SalvoDistribution.Evaluate(20, 40, 10, true, .3, [burn, pierce]).Destroyed);
    }
}
