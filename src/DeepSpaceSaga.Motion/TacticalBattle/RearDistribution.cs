using System.Collections.Immutable;

namespace DeepSpaceSaga.Motion.TacticalBattle;

/// <summary>Conditional drone damage given a confirmed rear hit, ordered for one uniform draw.</summary>
public sealed class RearDistribution
{
    public ImmutableArray<DamageRoll> Rolls { get; }
    private RearDistribution(ImmutableArray<DamageRoll> rolls) => Rolls = rolls;

    public static RearDistribution Weapon(int hull, int threshold, int min, int max, double factor, double killWeight, double disableWeight) =>
        Build(hull, threshold, Enumerable.Range(min, max - min + 1).Select(d => new DamageRoll(FireModifiers.Damage(d, factor), 1)), killWeight, disableWeight);

    public static RearDistribution Build(int hull, int threshold, IEnumerable<DamageRoll> values, double killWeight, double disableWeight)
    {
        if (hull <= 0 || threshold < 0 || !double.IsFinite(killWeight) || !double.IsFinite(disableWeight) ||
            killWeight < 1 || disableWeight < 1) throw new ArgumentOutOfRangeException(nameof(hull));
        int Group(int damage) => damage >= hull ? 2 : hull - damage <= threshold ? 1 : 0;
        var totals = new double[3];
        var weights = new SortedDictionary<int, double>();
        foreach (var (damage, weight) in values)
        {
            if (damage < 0 || weight < 0 || !double.IsFinite(weight)) throw new ArgumentException("Invalid roll", nameof(values));
            if (weight == 0) continue;
            weights[damage] = weights.GetValueOrDefault(damage) + weight;
            totals[Group(damage)] += weight;
        }
        double total = totals.Sum();
        if (total == 0 || !double.IsFinite(total)) throw new ArgumentException("Invalid total weight", nameof(values));
        double killed = totals[2] / (double)total * killWeight, disabled = totals[1] / (double)total * disableWeight;
        double z = PyMath.Max(1, killed + disabled);
        double[] mass = [PyMath.Max(0, 1 - killed - disabled), disabled / (double)z, killed / (double)z];
        var rolls = ImmutableArray.CreateBuilder<DamageRoll>();
        double prefix = 0;
        foreach (var (damage, weight) in weights)
        {
            int group = Group(damage);
            if (mass[group] == 0) continue;
            double p = mass[group] * (weight / (double)totals[group]);
            rolls.Add(new(damage, p));
            prefix += p;
        }
        rolls[^1] = rolls[^1] with { Probability = rolls[^1].Probability + (1 - prefix) };
        return new(rolls.ToImmutable());
    }

    public int Select(double u)
    {
        if (!(u >= 0 && u < 1)) throw new ArgumentOutOfRangeException(nameof(u));
        double sum = 0;
        foreach (var roll in Rolls)
        {
            sum += roll.Probability;
            if (u < sum) return roll.Damage;
        }
        return Rolls[^1].Damage;
    }
}
