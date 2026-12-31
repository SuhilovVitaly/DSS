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
            Math.Asin(Radius / (double)distance) * TacticalGeometry.DegreesPerRadian;
    }

    private enum Split { Initial, Speed, Turn }

    internal Access Classify(Func<Cell, Access> classify, bool witnessOnly = false)
    {
        int budget = 2048;
        bool yes = false, no = false, unresolved = false, exhausted = false;
        Visit(Low, High, -1, 1, 0, Split.Initial);
        if (yes && witnessOnly) return Access.Possible;
        if (exhausted) return Access.Unknown;
        return (yes, no, unresolved) switch
        {
            (true, true, _) => Access.Possible,
            (_, _, true) => Access.Unknown,
            (true, _, _) => Access.Guaranteed,
            _ => Access.Impossible
        };

        void Visit(double lo, double hi, double left, double right, int depth, Split split)
        {
            if (exhausted || yes && (no || witnessOnly)) return;
            double v = (lo + hi) * .5, u = (left + right) * .5;
            double dv = (hi - lo) * .5;
            double limit = Limit(v), lowLimit = Limit(lo), highLimit = Limit(hi);
            double dt = PyMath.Max(lowLimit, highLimit) * (right - left) * .5
                + Math.Abs(lowLimit - highLimit) * .5;
            double radius = dv + hi * dt * TacticalGeometry.RadiansPerDegree;
            var center = At(v, u * limit).Pose;
            var result = classify(new(center, radius, dt));
            if (result == Access.Guaranteed) { yes = true; return; }
            if (result == Access.Impossible) { no = true; return; }
            // The parent already classified both end rows (or columns) of a child.
            // Only the midpoint along the split dimension introduces new witnesses.
            ReadOnlySpan<double> speeds = split == Split.Speed ? [v] : [lo, v, hi];
            ReadOnlySpan<double> fractions = split == Split.Turn ? [u] : [left, u, right];
            foreach (double speed in speeds)
            {
                double turn = speed == v ? limit : speed == lo ? lowLimit : highLimit;
                foreach (double fraction in fractions)
                {
                    var sample = classify(new(At(speed, fraction * turn).Pose, 0, 0));
                    // A region can be refined. An unresolved exact witness has exhausted
                    // the field budget, so visiting siblings would only repeat the work.
                    if (witnessOnly && sample == Access.Unknown) { exhausted = true; return; }
                    yes |= sample == Access.Guaranteed;
                    no |= sample == Access.Impossible;
                    if (yes && (no || witnessOnly)) return;
                }
            }
            if (--budget <= 0 || depth >= 48 || radius == 0) { unresolved = true; return; }
            if (dv >= hi * limit * (right - left) * .5 * TacticalGeometry.RadiansPerDegree)
            {
                Visit(lo, v, left, right, depth + 1, Split.Speed);
                Visit(v, hi, left, right, depth + 1, Split.Speed);
            }
            else
            {
                Visit(lo, hi, left, u, depth + 1, Split.Turn);
                Visit(lo, hi, u, right, depth + 1, Split.Turn);
            }
        }
    }

    internal IEnumerable<ManeuverEnd> Outline()
    {
        const int arc = 64, side = 24;
        double low = Low, high = High;
        for (int i = 0; i <= arc; ++i)
            yield return At(low, Limit(low) * (2.0 * i / (double)arc - 1));
        if (low == high) yield break;
        for (int i = 1; i < side; ++i)
        {
            double v = low + (high - low) * i / (double)side;
            yield return At(v, Limit(v));
        }
        for (int i = arc; i >= 0; --i)
            yield return At(high, Limit(high) * (2.0 * i / (double)arc - 1));
        for (int i = side - 1; i > 0; --i)
        {
            double v = low + (high - low) * i / (double)side;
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
