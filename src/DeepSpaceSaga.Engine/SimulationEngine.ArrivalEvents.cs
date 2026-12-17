using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Motion;

namespace DeepSpaceSaga.Engine;

public sealed partial class SimulationEngine
{
    private SimulationClockState? _arrivalStop;
    private SimulationSpeed _stepPace;
    private bool CycleHelp => _flight is { Status: FlightStatus.Running, Phase: "Cycle" } pass &&
        (pass.Request.SlowOnArrival && !pass.Slowed || pass.Request.PauseInZone && !pass.ZoneHandled);

    private ArrivalEventPlan.Event? PlanArrival(long end)
    {
        long start = _appliedMotionTimeMs, dt = end - start;
        if (dt <= 0 || (!HasFlight && !CycleHelp) || _flight is not { } order) return null;
        var r = order.Request;
        bool slow = r.SlowOnArrival && !order.Slowed && _stepPace > SimulationSpeed.Speed1;
        bool pause = r.PauseInZone && !order.ZoneHandled;
        if (!slow && !pause) return null;
        var ship = _objects.FirstOrDefault(o => o.InitialMotion.ObjectId == order.ObjectId);
        if (ship == null) return null;
        if (order.Phase == "Cycle")
        {
            // Only a straight locked approach has a reliable fixed-speed ETA.
            var pose = RuntimeMotion.At(ship, start);
            if (order.X is not double x || order.Y is not double y || pose.SpeedKmS <= 0 ||
                Math.Abs(ArrivalPlan.Delta(pose.Direction, ArrivalPlan.Bearing(x - pose.X, y - pose.Y))) > .001) return null;
            double ms = Math.Max(0, ArrivalPlan.Range(pose, x, y) - NavigationWaypointMath.ArrivalEpsilon / 10) * 1000 / pose.SpeedKmS;
            if (ms > dt + 5000) return null;
            long crossing = (long)Math.Ceiling(ms);
            return ArrivalEventPlan.Next(order, dt, _stepPace, crossing, crossing);
        }
        long until = slow && end <= long.MaxValue - ArrivalEventPlan.LeadMs ? end + ArrivalEventPlan.LeadMs : end;
        if (PreviewFlight(ship, until) is not { } step) return null;
        long? finish = step.State.Status == FlightStatus.Completed || step.State.Phase == "PortReady" ? step.UsedMs : null;
        long? entry = finish;
        if (pause && r.Mode is FlightModes.Route or FlightModes.AutoDock or FlightModes.Intercept)
        {
            var point = r.Mode == FlightModes.Route ? r.Points[^1] : new FlightPoint(null, null, order.TargetId);
            double radius = r.Mode == FlightModes.AutoDock || r.FinalMode == FlightFinal.Dock ? order.DockRangeKm :
                r.DistanceKm is double km ? km + (r.RadiusSource == "Objective" ? 0 : RangePlan.Tolerance(km)) : NavigationWaypointMath.ArrivalEpsilon / 10;
            bool Inside(long ms)
            {
                if (PreviewFlight(ship, start + ms) is not { } at) return false;
                if (at.State.Request.Mode == FlightModes.Route && at.State.Index < r.Points.Length - 1) return false;
                var t = FlightTarget(point.ObjectId, start + ms);
                return (t != null || point.IsCoordinate) && ArrivalPlan.Range(at.Ship, t?.X ?? point.X!.Value, t?.Y ?? point.Y!.Value) <= radius + 1e-9;
            }
            long right = Math.Min(dt, finish ?? dt);
            if (Inside(0)) entry = 0;
            else if (Inside(right))
            {
                long left = 0;
                while (right - left > 1)
                {
                    long mid = left + (right - left) / 2;
                    if (Inside(mid)) right = mid; else left = mid;
                }
                entry = right;
            }
        }
        return ArrivalEventPlan.Next(order, dt, _stepPace, finish, entry);
    }

    private bool ApplyArrival(long at, Func<long, long> calendar, bool wasFlying, ArrivalEventPlan.Event? timing)
    {
        if (_flight is not { } order || _dialogue.Active != null || PirateWorldMustRemainPaused || IsStoppedByStationSecurity) return false;
        if (wasFlying && (order.Status == FlightStatus.Failed || order.Status == FlightStatus.Cancelled && order.Reason != null))
            timing = new(0, SimulationSpeed.Speed0, "TimeFailure");
        if (timing is not { } e) return false;
        _flight = order with
        {
            Slowed = order.Slowed || e.Reason == "TimeSlow",
            ZoneHandled = order.ZoneHandled || e.Reason == "TimeZone",
            TimeReason = e.Reason
        };
        _arrivalStop = new(calendar(at), e.Pace, at);
        return true;
    }

    private bool FinishArrivalStep()
    {
        if (_arrivalStop is not { } stop) return false;
        _processedWorldTimeMs = stop.GameTimeMs;
        _processedSimulationTimeMs = stop.MotionTimeMs;
        SynchronizeOrbitalBindings(_objects, stop.MotionTimeMs);
        UpdateVoyageForMotion(stop.MotionTimeMs);
        _clock.Reset(stop.GameTimeMs, stop.Speed, stop.MotionTimeMs);
        return true;
    }
}
