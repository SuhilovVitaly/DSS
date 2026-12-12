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

    // A cell covers a speed interval and a fraction of the allowed turn at each speed.
    // Each substep varies by at most dv/n + vmax/n * dTurnRadians (chord <= arc).
    internal readonly record struct Cell(TacticalPose Center, double Radius, double HeadingError)
    {
        internal double BearingError(double distance) => Radius == 0 ? 0 : distance <= Radius ? 180 :
            Math.Asin(Radius / distance) * TacticalGeometry.DegreesPerRadian;
    }

    internal Access Classify(Func<Cell, Access> classify, bool witnessOnly = false)
    {
        int budget = 2048;
        bool yes = false, no = false, unresolved = false;
        Visit(Low, High, -1, 1, 0);
        if (yes && witnessOnly) return Access.Possible;
        return (yes, no, unresolved) switch
        {
            (true, true, _) => Access.Possible,
            (_, _, true) => Access.Unknown,
            (true, _, _) => Access.Guaranteed,
            _ => Access.Impossible
        };

        void Visit(double lo, double hi, double left, double right, int depth)
        {
            if (yes && (no || witnessOnly)) return;
            double v = (lo + hi) / 2, u = (left + right) / 2;
            double dv = (hi - lo) / 2;
            double limit = Limit(v);
            double dt = Math.Max(Limit(lo), Limit(hi)) * (right - left) / 2
                + Math.Abs(Limit(lo) - Limit(hi)) / 2;
            double radius = dv + hi * dt * TacticalGeometry.RadiansPerDegree;
            var center = At(v, u * limit).Pose;
            var result = classify(new(center, radius, dt));
            if (result == Access.Guaranteed) { yes = true; return; }
            if (result == Access.Impossible) { no = true; return; }
            foreach (var speed in new[] { lo, v, hi })
                foreach (var fraction in new[] { left, u, right })
                {
                    var sample = classify(new(At(speed, fraction * Limit(speed)).Pose, 0, 0));
                    yes |= sample == Access.Guaranteed;
                    no |= sample == Access.Impossible;
                    if (yes && (no || witnessOnly)) return;
                }
            if (--budget <= 0 || depth >= 48 || radius == 0) { unresolved = true; return; }
            if (dv >= hi * limit * (right - left) / 2 * TacticalGeometry.RadiansPerDegree)
            {
                Visit(lo, v, left, right, depth + 1);
                Visit(v, hi, left, right, depth + 1);
            }
            else
            {
                Visit(lo, hi, left, u, depth + 1);
                Visit(lo, hi, u, right, depth + 1);
            }
        }
    }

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
