using DeepSpaceSaga.Contracts;
using SkiaSharp;

namespace DeepSpaceSaga.Client.UI.Screens.TacticalBattle;

internal static partial class TacticalBattleMapRenderer
{
    internal const float IdleBobAmplitude = 2.4f;
    internal const double IdleBobPeriodMs = 2000;

    /// <summary>
    /// Cosmetic vertical sway for own drones still waiting for a manual move order: the player sees at a glance
    /// which drones are untouched. Purely visual; it never changes poses, paths or hit areas.
    /// </summary>
    internal static SKPoint IdleBobOffset(TacticalBattleFrame f, TacticalUnitSnapshot u)
    {
        if (f.Movement is not { } movement || u.Kind != TacticalUnitKind.Drone || u.Side != f.Battle.PlayerSide ||
            u.State is TacticalUnitState.Disabled or TacticalUnitState.Destroyed)
            return SKPoint.Empty;
        var order = movement.Orders.FirstOrDefault(o => o.Unit.Id == u.Id);
        if (order is null || order.Touched) return SKPoint.Empty;
        double phase = f.ClockMilliseconds / (double)IdleBobPeriodMs + StablePhase(u.Id);
        return new(0, IdleBobAmplitude * (float)Math.Sin(2 * Math.PI * phase));
    }

    // Deterministic per-drone phase so neighbouring drones do not sway in lockstep.
    private static double StablePhase(string id)
    {
        uint hash = 2166136261;
        foreach (char ch in id) hash = (hash ^ ch) * 16777619;
        return (hash % 1000) / 1000d;
    }
}
