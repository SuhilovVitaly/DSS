using DeepSpaceSaga.Contracts;
using static DeepSpaceSaga.Motion.ArrivalEventPlan;

namespace DeepSpaceSaga.Motion.Tests;

public sealed class Ep0055Us0022Tk0001Tests
{
    private static FlightState S => new("f", "p", "m", new(FlightModes.Route, SlowOnArrival: true, PauseInZone: true));
    [Fact]
    public void ThresholdAtFive()
    {
        Assert.Equal(5000, Next(S, 5000, SimulationSpeed.Speed4, 10000, null)!.Value.OffsetMs);
        Assert.Null(Next(S, 4999, SimulationSpeed.Speed4, 10000, null));
        Assert.Null(Next(S, 5000, SimulationSpeed.Speed0, 1000, null));
        Assert.Equal(0, Next(S, 1, SimulationSpeed.Speed4, 2000, null)!.Value.OffsetMs);
    }

    [Fact]
    public void ZoneWithinStep()
    {
        var e = Next(S, 60000, SimulationSpeed.Speed1, 12000, 4567)!.Value;
        Assert.Equal(4567, e.OffsetMs); Assert.Equal(SimulationSpeed.Speed0, e.Pace);
        Assert.Null(Next(S with { ZoneHandled = true }, 60000, SimulationSpeed.Speed1, 12000, 4567));
    }

    [Fact]
    public void FirstEventOnly()
    {
        Assert.Equal("TimeZone", Next(S, 60000, SimulationSpeed.Speed4, 9000, 4000)!.Value.Reason);
        Assert.Equal("TimeSlow", Next(S, 60000, SimulationSpeed.Speed4, 9000, 5000)!.Value.Reason);
        Assert.Null(Next(S with { Slowed = true, ZoneHandled = true }, 60000, SimulationSpeed.Speed4, 9000, 5000));
    }
}
