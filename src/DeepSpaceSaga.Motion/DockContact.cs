using System.Collections.Immutable;
using DeepSpaceSaga.Contracts;

namespace DeepSpaceSaga.Motion;

public sealed record DockResult(DockPose Pose, string Status, string? Reason = null, int? NearDock = null);

public static partial class DockMotion
{
    public const int MaxInputs = 65_536;
    public const int MaxElapsedMs = int.MaxValue;

    public static DockResult Evaluate(DockPermit permit, ImmutableArray<DockInput> inputs, long toMs) => Run(permit, inputs, toMs);
    public static DockResult Replay(DockPermit permit, ImmutableArray<DockInput> inputs) => Run(permit, inputs, null);

    private static DockResult Run(DockPermit permit, ImmutableArray<DockInput> inputs, long? until)
    {
        var p = Start(permit);
        DockResult Invalid() => new(p, "invalid", "gate");
        if (inputs.IsDefault || inputs.Length > MaxInputs || until is < 0 or > MaxElapsedMs ||
           permit.Dock is < 1 or > 6 || permit.OffsetSign is not (-1 or 1) || permit.AngleMilliDeg is < 0 or >= 360000 ||
           permit.StationDegPerSec is 0 or < -3 or > 3 || permit.BusyMask is < 0 or > 63 ||
           System.Numerics.BitOperations.PopCount((uint)permit.BusyMask) != 2 || (permit.BusyMask & (1 << (permit.Dock - 1))) != 0) return Invalid();
        long previous = 0;
        foreach (var i in inputs)
        {
            if (i == null || i.AtMs < previous || i.AtMs > MaxElapsedMs ||
                (i.Key == "set" ? i.SpeedTenths is not (>= -10 and <= 30) :
                i.SpeedTenths != null || i.Key is not ("a" or "d" or "w" or "s" or "b" or "f" or "stop" or "capture" or "q" or "e" or "c"))) return Invalid();
            previous = i.AtMs;
        }
        foreach (var i in inputs)
        {
            if (i.AtMs > until) break;
            if (Crossing(permit, p, i.AtMs) is { } hit) return hit;
            p = Apply(permit, p, i);
        }
        return Crossing(permit, p, until) ?? new(until is long time ? Advance(permit, p, time) : p, "flying");
    }

    // Compare integral 0.1 mm ticks before evaluating the fractional intersection.
    public static DockResult? Crossing(DockPermit permit, DockPose p, long? until)
    {
        if (p.V10 <= 0) return null;
        long ticks = (long)Math.Round(p.Range * 10000);
        if (until is long to && ticks > (to - p.AtMs) * p.V10) return null;
        // Replay extrapolates beyond the last input. The intersection must still be in range.
        if (ticks > (MaxElapsedMs - p.AtMs) * p.V10) return new(p, "invalid", "gate");
        double seconds = ticks / (1000d * p.V10);
        long denominator = 10000L * p.V10;
        long x = (long)Math.Round(p.X * 10000) * p.V10 + p.Vx10 * ticks;
        long y = (long)Math.Round(p.Y * 10000) * p.V10 + p.Vy10 * ticks;
        long radius = 4200L * p.V10;
        bool outside = (Int128)x * x + (Int128)y * y > (Int128)radius * radius;
        var touch = p with
        {
            AtMs = p.AtMs + (ticks + p.V10 - 1) / p.V10,
            Range = 0,
            X = (double)x / denominator,
            Y = (double)y / denominator,
            Angle = Wrap(p.Angle + RelativeSpin(permit, p) * seconds)
        };
        return Contact(permit, touch, outside);
    }

    internal static DockResult Contact(DockPermit permit, DockPose p, bool? outside = null)
    {
        double angle = p.Angle * Math.PI / 180;
        int nearest = permit.Dock + (int)Math.Round((p.X * Math.Cos(angle) + p.Y * Math.Sin(angle)) / 5.8);
        string? reason = nearest is < 1 or > 6 ? "wrong" :
          (permit.BusyMask & (1 << (nearest - 1))) != 0 ? "busy" :
          nearest != permit.Dock ? "closed" :
          p.V10 <= 0 || p.V10 / 10d > .65 ? "speed" :
          (outside ?? double.Hypot(p.X, p.Y) > .42) ? "offset" :
          double.Hypot(p.Vx10, p.Vy10) >= 2.4 ? "drift" :
          RelativeSpin(permit, p) != 0 ? "spin" :
          Math.Abs(RollError(p.Angle)) > 6 ? "roll" : null;
        return new(p, reason == null ? "lock" : "impact", reason, nearest is >= 1 and <= 6 ? nearest : null);
    }
}
