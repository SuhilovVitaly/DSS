using DeepSpaceSaga.Contracts;
namespace DeepSpaceSaga.Motion;

/// <summary>Distance through space on one constant control segment, independent of the heading.</summary>
public static class FlightPathLength
{
    public static decimal Kilometres(ObjectMotionSnapshot state, long elapsedMs)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(elapsedMs);
        double a = state.SpeedHoldAccelerationKmS2 ?? 0;
        if (!double.IsFinite(a) || !double.IsFinite(state.SpeedKmS) || state.SpeedKmS < 0 ||
           !double.IsFinite(state.Direction) || !double.IsFinite(state.TurnHoldRateDegPerSec ?? 0) ||
           !double.IsFinite(state.MaxSpeedKmS ?? 0) || !double.IsFinite(state.X) || !double.IsFinite(state.Y) ||
           a > 0 && state.MaxSpeedKmS is not > 0)
            throw new ArgumentException("Invalid flight segment.", nameof(state));
        decimal total = elapsedMs / 1000m;
        double limit = HoldMotion.LimitMs(state, a);
        decimal powered = limit >= elapsedMs ? total : (decimal)limit / 1000m;
        return powered * ((decimal)state.SpeedKmS + (decimal)a * powered / 2m)
            + (total - powered) * (a > 0 ? (decimal)state.MaxSpeedKmS!.Value : 0);
    }
}
