using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Motion.TacticalBattle;
using static DeepSpaceSaga.Client.UI.Screens.TacticalBattle.BattleDesign;

namespace DeepSpaceSaga.Client.UI.Screens.TacticalBattle;

internal static class DefenseComparison
{
    internal enum Mode { Standard, Evade, Decoy }

    internal static SalvoDistribution? Risk(TacticalBattleSnapshot battle, TacticalUnitSnapshot target,
        Mode mode, bool skipFirst = false)
    {
        if (battle.Rules.DisabledHullFraction is not { } threshold) return null;
        List<SalvoAttack> attacks = [];
        foreach (var shot in battle.Incoming.Where(i => i.TargetId == target.Id))
        {
            var shooter = battle.Units.FirstOrDefault(u => u.Id == shot.ShooterId);
            if (shooter is null) return null;
            if (shooter.State != TacticalUnitState.Air || shooter.InDust || shooter.Jammed || shooter.AmmoCurrent == 0) continue;
            if (skipFirst) { skipFirst = false; continue; }
            double? chance = mode switch
            {
                Mode.Evade => shot.ChanceIfEvading,
                Mode.Decoy when attacks.Count == 0 => shot.ChanceAsFirstWithDecoy ?? shot.ChanceIfDecoy,
                _ => shot.Chance
            };
            if (chance is null || shooter.Build is not { } gun) return null;
            attacks.Add(TacticalSalvoForecast.Attack(gun, chance.Value, shot.Rear, shot.RearKillChance, rules: battle.Rules, target: target));
        }
        return SalvoDistribution.Evaluate(target.Hull, target.MaxHull, target.Armor, true, threshold, attacks);
    }

    internal static IEnumerable<string> Lines(TacticalBattleSnapshot battle, TacticalUnitSnapshot target)
    {
        int count = battle.Incoming.Count(x => x.TargetId == target.Id);
        if (count == 0) yield return M("Outcomes.NoThreat");
        else
        {
            yield return M("Outcomes.Defense");
            yield return M("Outcomes.Disabled") + " + " + M("Outcomes.Destroyed") + " = " + M("Outcomes.Risk");
            yield return Format(M("Command.Normal"), Risk(battle, target, Mode.Standard));
        }
        if (target.Build?.DecoyId is not null)
        {
            if (target.DecoyCharges is not > 0) yield return M("Outcomes.NoCharge");
            else
            {
                yield return M("Outcomes.FirstActual");
                yield return Format(M("Outcomes.DecoyCost", 1), Risk(battle, target, Mode.Decoy));
                if (count > 1) yield return Format(M("Outcomes.Skipped"), Risk(battle, target, Mode.Decoy, true));
            }
        }
        if (battle.Rules.Evasion is { } evade)
            yield return target.Consciousness >= evade.MinConsciousness
                ? Format(M("Outcomes.EvadeCost", evade.Cost), Risk(battle, target, Mode.Evade))
                : M("Outcomes.LowFocus", evade.MinConsciousness);
    }

    private static string Format(string label, SalvoDistribution? value)
    {
        if (value is not { } risk) return label + " · " + M("Contact.Unknown");
        var parts = new TacticalSalvoForecast(0, risk.Disabled + risk.Destroyed, 0, 0, risk.Destroyed).Percentages();
        return $"{label} · {parts[1]}% + {parts[2]}% = {parts[1] + parts[2]}%";
    }
}
