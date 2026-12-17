using DeepSpaceSaga.Contracts;

namespace DeepSpaceSaga.Motion;

public static class ArrivalEventPlan
{
    public const long LeadMs = 5000;
    public readonly record struct Event(long OffsetMs, SimulationSpeed Pace, string Reason);

    public static Event? Next(FlightState order, long deltaMs, SimulationSpeed pace, long? finishMs, long? entryMs)
    {
        if (deltaMs <= 0 || order.Status != FlightStatus.Running) return null;
        Event? first = null;
        if (pace > SimulationSpeed.Speed1 && order.Request.SlowOnArrival && !order.Slowed && finishMs is >= 0)
        {
            long at = Math.Max(0, finishMs.Value - LeadMs);
            if (at <= deltaMs) first = new(at, SimulationSpeed.Speed1, "TimeSlow");
        }
        if (order.Request.PauseInZone && !order.ZoneHandled && entryMs is >= 0 && entryMs <= deltaMs &&
            (first == null || entryMs <= first.Value.OffsetMs))
            return new(entryMs.Value, SimulationSpeed.Speed0, "TimeZone");
        return first;
    }
}
