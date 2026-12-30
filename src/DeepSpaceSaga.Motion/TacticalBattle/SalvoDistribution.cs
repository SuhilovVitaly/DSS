namespace DeepSpaceSaga.Motion.TacticalBattle;

public readonly record struct DamageRoll(int Damage, double Probability);
public readonly record struct SalvoAttack(double Chance, int Piercing, bool Rear,
    Func<int, IEnumerable<DamageRoll>> OnHit);

public readonly record struct SalvoDistribution(double Active, double Disabled, double Destroyed, int MinLoss, int MaxLoss)
{
    public static SalvoDistribution Evaluate(int hull, int maxHull, int armor, bool drone, double fraction, IEnumerable<SalvoAttack> shots)
    {
        int threshold = drone ? TacticalDamageMath.DisabledHull(maxHull, fraction) : 0;
        Dictionary<(int Hull, int Armor), double> states = new() { [(hull, armor)] = 1 };
        foreach (var shot in shots)
        {
            Dictionary<(int Hull, int Armor), double> next = new();
            foreach (var (state, weight) in states)
            {
                if (state.Hull <= threshold || shot.Chance == 0)
                {
                    Add(state, weight);
                    continue;
                }
                Add(state, weight * (1 - shot.Chance));
                foreach (var roll in shot.OnHit(state.Hull))
                {
                    var (body, plates) = drone && shot.Rear ? (roll.Damage, 0) :
                        TacticalDamageMath.Split(roll.Damage, shot.Piercing, state.Armor);
                    Add(((int)PyMath.Max(0, state.Hull - body), state.Armor - plates), weight * shot.Chance * roll.Probability);
                }
            }
            states = next;

            void Add((int, int) key, double mass)
            {
                if (mass > 0) next[key] = next.GetValueOrDefault(key) + mass;
            }
        }
        int Loss((int Hull, int Armor) state) => hull - state.Hull + armor - state.Armor;
        return new(states.Where(s => s.Key.Hull > threshold).Sum(s => s.Value),
            states.Where(s => s.Key.Hull > 0 && s.Key.Hull <= threshold).Sum(s => s.Value),
            states.Where(s => s.Key.Hull == 0).Sum(s => s.Value), states.Keys.Min(Loss), states.Keys.Max(Loss));
    }
}
