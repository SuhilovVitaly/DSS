using DeepSpaceSaga.Contracts;

namespace DeepSpaceSaga.Motion;

public static partial class PilotNavigation
{
    private static long PortHorizonMs(FlightFrame f)
    {
        var port = f.Target!;
        double advance = f.Ship.SpeedKmS - CoastIntercept.MaxTargetSpeed(port);
        if (advance <= 0) return 86_400_000;
        double range = ArrivalPlan.Range(f.Ship, port.X, port.Y);
        // Allow for turning around and the diameter of the turn circle.
        double allowance = 480 * f.Ship.SpeedKmS / f.TurnDegS;
        return (long)Math.Clamp(Math.Ceiling(1000 * (range + allowance) / advance), 600_000, 1e13);
    }

    // The constant-speed leg is one arc and one tangent. Trace the arc
    // with the same path as execution and skip directly to the capture zone.
    public static FlightStep? ProjectPortEntry(FlightFrame f, Action<ObjectMotionSnapshot> trace)
    {
        if (f.State.Request is not { Mode: FlightModes.AutoDock, PilotSpeed: true } ||
            f.Target == null || f.State.Phase == "Matching" || f.Ship.SpeedKmS <= 0 ||
            PilotPreset(f) is double preset && Math.Abs(Math.Min(preset / 1000, f.MaxSpeedKmS) - f.Ship.SpeedKmS) > 1e-10 ||
            ArrivalPlan.Range(f.Ship, f.Target.X, f.Target.Y) <= f.State.DockRangeKm)
            return null;
        if (CoastIntercept.FindPath(f, 0, PortHorizonMs(f)) is not { } path) return null;
        long entry = CoastIntercept.FirstEntry(f, path, 10 * f.State.DockRangeKm);
        double turn = Math.Min(path.TurnMs, entry);
        int count = (int)Math.Ceiling(turn * Math.Abs(path.Rate) / 1000);
        for (int i = 1; i <= count; i++) trace(path.At(f.Ship, turn * i / count));
        var ship = path.At(f.Ship, entry);
        if (entry > turn) trace(ship);
        return FinishApproach(f with { State = f.State with { Reason = null, PilotTargetMps = null }, DeltaMs = entry }, ship, entry);
    }
}
