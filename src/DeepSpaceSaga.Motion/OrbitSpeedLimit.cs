using DeepSpaceSaga.Contracts;

namespace DeepSpaceSaga.Motion;

/// <summary>Extrema over a full revolution about a uniformly translating centre.</summary>
public static class OrbitSpeedLimit
{
    public readonly record struct Solution(double SpeedKmS, double BrakeKm, string? Reason);

    // The largest absolute heading rate occurs opposite the centre velocity.
    // At v == c world velocity passes through zero and its direction reverses.
    public static bool Feasible(FlightFrame f, double v)
    {
        double r = f.State.Request.DistanceKm!.Value, c = f.Target!.SpeedKmS;
        return v > 0 && v != c && v + c <= (f.State.SpeedLimitKmS ?? f.MaxSpeedKmS) + 1e-10 &&
            v * v <= r * Math.Abs(v - c) * f.TurnDegS * Math.PI / 180 + 1e-12 &&
            v * Math.Min(v, c) <= r * Math.Min(f.AccelerationKmS2, f.BrakeKmS2) + 1e-12;
    }

    public static Solution Solve(FlightFrame f)
    {
        if (f.Target is not { } t) return new(0, 0, "target_lost");
        if (f.State.Request.DistanceKm is not (> 0 and < double.PositiveInfinity) || f.State.Request.Clockwise == null)
            return new(0, 0, "flight_payload");
        double r = f.State.Request.DistanceKm.Value, c = t.SpeedKmS;
        double w = r * f.TurnDegS * Math.PI / 180;
        double a = r * Math.Min(f.AccelerationKmS2, f.BrakeKmS2);
        double cap = (f.State.SpeedLimitKmS ?? f.MaxSpeedKmS) - c;
        if (cap <= 0 || w <= 0) return new(0, 0, "orbit_impossible");
        if (a <= 0) return new(0, 0, "orbit_thrust");
        double v = Math.Min(w, cap);
        if (c > 0)
        {
            // v² <= Rω |v-c| has two disjoint regions. Test the upper one first.
            double upper = w >= 4 * c ? w * (1 + Math.Sqrt(1 - 4 * c / w)) / 2 : 0;
            v = Math.Min(Math.Min(cap, a / c), upper);
            if (v <= c || !Feasible(f, v))
                v = Math.Min(Math.Min(cap, Math.Sqrt(a)), 2 * c / (1 + Math.Sqrt(1 + 4 * c / w)));
        }
        if (!Feasible(f, v)) return new(0, 0, "orbit_impossible");
        double initial = VelocityPlan.Relative(f.Ship, t);
        return new(v, Math.Max(0, initial * initial - v * v) / (2 * f.BrakeKmS2), null);
    }
}
