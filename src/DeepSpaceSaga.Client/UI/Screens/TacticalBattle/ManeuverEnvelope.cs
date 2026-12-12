using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Motion.TacticalBattle;

namespace DeepSpaceSaga.Client.UI.Screens.TacticalBattle;

internal readonly record struct ManeuverEnd(double Speed, double Turn, TacticalPose Pose);

/// <summary>The continuous maneuver domain. Only the outline used for painting is tessellated.</summary>
internal sealed class ManeuverEnvelope(TacticalUnitSnapshot unit, TacticalForecastRules rules)
{
    private readonly TacticalLimits _limits = Limits(unit.Limits!);
    private readonly TacticalPose _start = new(unit.Pose.X, unit.Pose.Y, unit.Pose.Course);

    private static TacticalLimits Limits(TacticalMovementLimits l) =>
        new(l.Mass, l.MassFactor, l.MinSpeed, l.MaxSpeed, l.Change, l.Turn);

    internal double Low => _limits.ClampSpeed(_limits.MinSpeed, unit.Speed);
    internal double High => _limits.ClampSpeed(_limits.MaxSpeed, unit.Speed);
    internal double Limit(double speed) => _limits.TurnLimit(speed, rules.TurnAtMaxSpeedFraction);
    internal ManeuverEnd Straight => At(_limits.ClampSpeed(unit.Speed, unit.Speed), 0);

    internal ManeuverEnd At(double speed, double turn) =>
        new(speed, turn, TacticalGeometry.Integrate(_start, speed, turn, rules.Substeps));

    internal IEnumerable<ManeuverEnd> Outline()
    {
        const int arc = 64, side = 24;
        double low = Low, high = High;
        for (int i = 0; i <= arc; ++i)
            yield return At(low, Limit(low) * (2.0 * i / arc - 1));
        if (low == high) yield break;
        for (int i = 1; i < side; ++i)
        {
            double v = low + (high - low) * i / side;
            yield return At(v, Limit(v));
        }
        for (int i = arc; i >= 0; --i)
            yield return At(high, Limit(high) * (2.0 * i / arc - 1));
        for (int i = side - 1; i > 0; --i)
        {
            double v = low + (high - low) * i / side;
            yield return At(v, -Limit(v));
        }
    }

    internal static ManeuverEnvelope? Hovered(TacticalBattleFrame frame)
    {
        if (frame.Pending || frame.Movement is null || frame.Salvo is not null ||
            frame.Battle.Phase != TacticalBattlePhase.Move || frame.HoverPoint is null) return null;
        var enemy = frame.Battle.Units.FirstOrDefault(u => u.Id == frame.HoverUnitId);
        return enemy is { State: TacticalUnitState.Air, Kind: TacticalUnitKind.Drone, Limits: not null } &&
            enemy.Side != frame.Battle.PlayerSide ? new(enemy, frame.Battle.Rules) : null;
    }
}
