using DeepSpaceSaga.Contracts;

namespace DeepSpaceSaga.Client.UI.Demo;

internal static class DroneReplacementPresentation
{
    internal static string Comparison(DroneUpgradeComparison? comparison)
    {
        if (comparison is null) return Localization.Get("Demo.Upgrade.Select");
        if (comparison.After is not { } after)
            return Localization.Get(comparison.Reason == CompanyServiceReasons.InvalidTarget ? "Demo.Upgrade.Condition" : "Demo.Upgrade.NoChange");
        var before = comparison.Before;
        string field = comparison.Kind switch
        {
            "weapon" => string.Format(Localization.Get("Demo.Upgrade.Weapon"), before.Range, after.Range,
                before.DamageMin, before.DamageMax, after.DamageMin, after.DamageMax),
            "armor" => string.Format(Localization.Get("Demo.Upgrade.Armor"), before.Armor, after.Armor),
            _ => string.Format(Localization.Get("Demo.Upgrade.Shield"), before.ShieldDefense, after.ShieldDefense)
        };
        return field + " · " + string.Format(Localization.Get("Demo.Upgrade.Mass"), before.MassKg, after.MassKg);
    }
}
