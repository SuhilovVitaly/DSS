using DeepSpaceSaga.Motion.TacticalBattle;
namespace DeepSpaceSaga.Motion.Tests.TacticalBattle;

public class Ep0052Us0010Tk0001Tests
{
    [Fact]
    public void Normalize()
    {
        var r = RearDistribution.Build(10, 3, [new(10, 2), new(8, 3), new(1, 5)], 1.25, 1.6);
        Assert.Equal(.25, r.Rolls[2].Probability, 12);
        Assert.Equal(.48, r.Rolls[1].Probability, 12);
        Assert.Equal(.27, r.Rolls[0].Probability, 12);
        var heavy = RearDistribution.Build(10, 3, [new(10, 4), new(8, 4), new(1, 2)], 1.25, 1.6);
        Assert.Equal(2, heavy.Rolls.Length);
        Assert.Equal(.4386, heavy.Rolls[1].Probability, 4);
        Assert.Equal(1, heavy.Rolls.Sum(x => x.Probability), 12);
        Assert.Equal(1, Assert.Single(RearDistribution.Weapon(5, 2, 9, 9, 1, 1.25, 1.6).Rolls).Probability);
    }
    [Fact]
    public void SpearOracle()
    {
        RearDistribution Distribution(int h) => RearDistribution.Weapon(h, 15, 40, 60, 1, 1.25, 1.6);
        var r = Distribution(55);
        Assert.Equal(6, r.Rolls.Count(x => x.Damage >= 55));
        Assert.Equal(5.0 / 21, r.Rolls.Where(x => x.Damage >= 55).Sum(x => x.Probability), 12);
        double edge = 0;
        foreach (var roll in r.Rolls)
        {
            Assert.Equal(roll.Damage, r.Select(edge));
            edge += roll.Probability;
        }
        Assert.Equal(60, r.Select(Math.BitDecrement(1)));
        var shot = new SalvoAttack(.6, 0, true, h => Distribution(h).Rolls);
        var result = SalvoDistribution.Evaluate(55, 55, 80, true, .3, [shot, shot]);
        Assert.Equal(.16, result.Active, 12);
        Assert.Equal(.84 * 5 / 21, result.Destroyed, 12);
    }
}
