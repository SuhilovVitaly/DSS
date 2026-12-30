using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Motion.TacticalBattle;

namespace DeepSpaceSaga.Client.UI.Screens.TacticalBattle;

internal sealed record TacticalSalvoForecast(int Shots, double DisableChance, int MinDamage, int MaxDamage, double Destroyed = 0, bool Drone = true)
{
    // Conditional on every assigned shooter reaching its place in the queue. Enemy orders are hidden.
    internal static TacticalSalvoForecast? Calculate(TacticalBattleSnapshot battle, TacticalFirePlan plan)
    {
        if (plan.Selected?.Target is not { } selected ||
            battle.Units.FirstOrDefault(unit => unit.Id == selected.TargetId) is not { } target)
            return null;

        if (target.State is not (TacticalUnitState.Air or TacticalUnitState.Alive)) return null;
        bool drone = target.Kind == TacticalUnitKind.Drone;
        if (drone && battle.Rules.DisabledHullFraction is null) return null;
        var shooters = plan.Rows.Where(row => !row.Track && !row.Evade && !row.Hold && !row.Drone.Jammed && !row.Drone.InDust &&
                row.Drone.State == TacticalUnitState.Air && row.Drone.AmmoCurrent != 0 &&
                row.Target?.TargetId == target.Id && row.Drone.Build is not null)
            .ToDictionary(row => row.Drone.Id, StringComparer.Ordinal);
        var queue = battle.FireQueue.Where(entry => shooters.ContainsKey(entry.ShooterId))
            .OrderBy(entry => entry.Index).Select(entry => shooters[entry.ShooterId]).ToArray();
        if (queue.Length == 0) return null;
        var attacks = queue.Select(row => Attack(row.Drone.Build!, row.Target!.Chance, row.Target.Rear, row.Target.RearKillChance,
            row.Aimed ? battle.Rules.Modifiers!.AimDamageFactor : 1, battle.Rules, target));
        var result = SalvoDistribution.Evaluate(target.Hull, target.MaxHull, target.Armor, drone,
            battle.Rules.DisabledHullFraction ?? 0, attacks);
        return new(queue.Length, PyMath.Clamp(result.Disabled + result.Destroyed, 0, 1), result.MinLoss,
            result.MaxLoss, result.Destroyed, drone);
    }

    internal static TacticalTargetCandidateSnapshot Aim(TacticalTargetCandidateSnapshot candidate, TacticalForecastRules rules)
    {
        if (candidate.Factors is not { } f || rules.Modifiers is not { } m) return candidate;
        double bonus = FireModifiers.Bonus(m.AimBonus, f.CommandBonus);
        double raw = f.Accuracy + f.Maneuver + f.Base + f.Weapon + f.Range + f.Angle + f.Rear + f.Shield + f.Evasion + bonus;
        double hit = PyMath.Clamp(raw, rules.Hit.MinChance, rules.Hit.MaxChance);
        return candidate with { Chance = hit / 100d * (1 - f.Absorption), Factors = f with { CommandBonus = bonus, Clamp = hit - raw } };
    }

    internal static SalvoAttack Attack(TacticalBuildSnapshot gun, double chance, bool rear, double legacyKill, double damageFactor = 1,
        TacticalForecastRules? rules = null, TacticalUnitSnapshot? target = null)
    {
        if (target?.Kind == TacticalUnitKind.Carrier) rear = false;
        if (rear && rules is { RearWeighted: true, Modifiers: { } m, DisabledHullFraction: { } fraction } && target is not null)
        {
            int threshold = TacticalDamageMath.DisabledHull(target.MaxHull, fraction);
            return new(chance, gun.Piercing, true, hull => RearDistribution.Weapon(hull, threshold, gun.DamageMin, gun.DamageMax,
                damageFactor, m.RearKillWeight, m.RearDisableWeight).Rolls);
        }
        return new(chance, gun.Piercing, rear, Rolls);
        IEnumerable<DamageRoll> Rolls(int hull)
        {
            double kill = rear ? legacyKill : 0;
            if (kill > 0) yield return new(hull, kill);
            double weight = (1 - kill) / (double)(gun.DamageMax - gun.DamageMin + 1);
            for (int damage = gun.DamageMin; damage <= gun.DamageMax; damage++)
                yield return new(FireModifiers.Damage(damage, damageFactor), weight);
        }
    }

    internal double Active => 1 - DisableChance;
    internal double Disabled => PyMath.Max(0, DisableChance - Destroyed);
    internal int[] Percentages()
    {
        double[] weights = Drone ? [Active, Disabled, Destroyed] : [Active, Destroyed];
        var parts = weights.Select(w => (int)Math.Floor(w * 100)).ToArray();
        foreach (int i in Enumerable.Range(0, parts.Length).OrderByDescending(i => weights[i] * 100 - parts[i]).Take(100 - parts.Sum()))
            parts[i]++;
        return parts;
    }

    internal IEnumerable<string> Lines()
    {
        var parts = Percentages();
        yield return BattleFormat.Localize("Outcomes.Active") + " " + parts[0] + "%";
        if (Drone) yield return BattleFormat.Localize("Outcomes.Disabled") + " " + parts[1] + "%";
        yield return BattleFormat.Localize("Outcomes.Destroyed") + " " + parts[^1] + "%";
    }
}
