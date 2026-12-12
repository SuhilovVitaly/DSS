using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Motion;
namespace DeepSpaceSaga.Motion.Tests;

public sealed class Ep0047Us0004Tk0001Tests
{
    [Fact]
    public void IntegratesArcsAndStops()
    {
        var circle = new ObjectMotionSnapshot("s", 0, 0, 1, 0, TurnHoldRateDegPerSec: 12);
        Assert.Equal(30m, FlightPathLength.Kilometres(circle, 30000));
        var stop = circle with { SpeedHoldAccelerationKmS2 = -0.25 };
        var fast = circle with { SpeedKmS = 0, SpeedHoldAccelerationKmS2 = 0.25, MaxSpeedKmS = 1 };
        Assert.Equal(2m, FlightPathLength.Kilometres(stop, 10000));
        Assert.Equal(8m, FlightPathLength.Kilometres(fast, 10000));
        foreach (var s in new[] { stop, fast, circle })
            Assert.Equal(FlightPathLength.Kilometres(s, 10000), FlightPathLength.Kilometres(s, 2250) + FlightPathLength.Kilometres(HoldMotion.Sample(s, 2250), 7750));
        Assert.Throws<ArgumentOutOfRangeException>(() => FlightPathLength.Kilometres(stop, -1));
        Assert.Throws<ArgumentException>(() => FlightPathLength.Kilometres(stop with { SpeedKmS = double.NaN }, 1));
    }
}
