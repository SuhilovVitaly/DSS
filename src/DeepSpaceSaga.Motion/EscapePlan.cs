using DeepSpaceSaga.Contracts;

namespace DeepSpaceSaga.Motion;

public static class EscapePlan
{
    public readonly record struct Candidate(double Heading, double Turn, double MinimumKm, double EndKm);

    public static double Closest(double x, double y, double u, double v)
    {
        double dx = u - x, dy = v - y;
        double d = dx * dx + dy * dy;
        double t = d == 0 ? 0 : Math.Clamp(-(x * dx + y * dy) / d, 0, 1);
        return double.Hypot(x + t * dx, y + t * dy) / 10;
    }

    public static bool Better(Candidate next, Candidate best)
    {
        if (Math.Abs(next.MinimumKm - best.MinimumKm) > 1e-8) return next.MinimumKm > best.MinimumKm;
        if (Math.Abs(next.EndKm - best.EndKm) > 1e-8) return next.EndKm > best.EndKm;
        if (Math.Abs(next.Turn) != Math.Abs(best.Turn)) return Math.Abs(next.Turn) < Math.Abs(best.Turn);
        return next.Turn < best.Turn;
    }

    // Compare the actual accelerating turn and the following coasting segment.
    public static Candidate Choose(FlightFrame f)
    {
        var threat = f.Target!;
        double away = ArrivalPlan.Bearing(f.Ship.X - threat.X, f.Ship.Y - threat.Y);
        double cap = f.State.SpeedLimitKmS ?? f.MaxSpeedKmS;
        Candidate? best = null;
        foreach (double heading in new[] { away, (away + 315) % 360, (away + 45) % 360, (away + 270) % 360, (away + 90) % 360, f.Ship.Direction })
        {
            var ship = f.Ship;
            double x = ship.X - threat.X, y = ship.Y - threat.Y, minimum = double.Hypot(x, y) / 10;
            for (long ms = 0; ms < f.State.EscapeRemainingMs;)
            {
                long dt = Math.Min(250, f.State.EscapeRemainingMs - ms);
                ship = MeetingPlan.Steer(f with { Ship = ship }, heading, cap, dt).Ship;
                ms += dt;
                var target = MeetingPlan.TargetAt(f, ms);
                double u = ship.X - target.X, v = ship.Y - target.Y;
                minimum = Math.Min(minimum, Closest(x, y, u, v));
                x = u; y = v;
            }
            var choice = new Candidate(heading, ArrivalPlan.Delta(f.Ship.Direction, heading), minimum, double.Hypot(x, y) / 10);
            if (best == null || Better(choice, best.Value)) best = choice;
        }
        return best!.Value;
    }

    public static FlightStep Step(FlightFrame f)
    {
        if (f.Target == null) return RangePlan.Lost(f, "threat_lost");
        var ship = f.Ship; var order = f.State;
        double cap = order.SpeedLimitKmS ?? f.MaxSpeedKmS, path = 0;
        long elapsed = 0;
        bool stopped = order.Request.PilotSpeed && ship.SpeedKmS == 0;
        if (stopped)
        {
            elapsed = Math.Min(order.EscapeRemainingMs, f.DeltaMs);
            order = order with
            {
                EscapeRemainingMs = order.EscapeRemainingMs - elapsed, RemainingMs = 0,
                LeaderHeading = null, Phase = "Start", Reason = "need_speed"
            };
        }
        while (!stopped && order.EscapeRemainingMs > 0)
        {
            var current = f with { State = order, Ship = ship, Target = MeetingPlan.TargetAt(f, elapsed) };
            if (order.LeaderHeading == null || order.RemainingMs == 0)
            {
                var chosen = Choose(current);
                order = order with
                {
                    LeaderHeading = chosen.Heading,
                    ErrorKm = chosen.MinimumKm,
                    RemainingMs = Math.Min(order.EscapeRemainingMs, 5000),
                    Phase = current.Target.SpeedKmS >= cap || chosen.MinimumKm <= 20 ? "EscapeRisk" : "Escaping"
                };
            }
            if (elapsed == f.DeltaMs) break;
            long interval = (order.RemainingMs - 1) % 250 + 1;
            long dt = Math.Min(interval, f.DeltaMs - elapsed);
            var step = MeetingPlan.Steer(current, order.LeaderHeading!.Value, cap, dt, interval);
            elapsed += dt; ship = step.Ship; path += step.PathKm;
            order = order with { RemainingMs = order.RemainingMs - dt, EscapeRemainingMs = order.EscapeRemainingMs - dt };
        }
        long rest = f.DeltaMs - elapsed;
        if (order.EscapeRemainingMs == 0) order = order with { Status = FlightStatus.Completed, Axes = FlightAxes.None, Phase = "EscapeEnd", Reason = "escape_timeout" };
        return new(HoldMotion.Sample(ship, rest), order, path + rest * ship.SpeedKmS / 1000, elapsed);
    }
}
