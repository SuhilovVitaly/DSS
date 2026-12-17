using DeepSpaceSaga.Contracts;

namespace DeepSpaceSaga.Motion.Tests;

public sealed class Ep0055Us0011Tk0001Tests
{
    private static FlightFrame Frame(double distance) => new(new("r", "s", "m", new(FlightModes.KeepDistance, DistanceKm: 5), "t"),
 new("s", 0, 0, 0, 0), new("t", 0, -distance, 0, 0), 1, 1, 4, 45, 0, 100);
    [Fact]
    public void FromTwoAndEight()
    {
        foreach (int start in new[] { 20, 80 })
        {
            var f = Frame(start);
            int transitions = 0;
            for (int i = 0; i < 850; i++)
            {
                var step = RangePlan.Step(f);
                if (step.State.Correcting != f.State.Correcting) transitions++;
                if (i >= 249) Assert.InRange(Math.Abs(step.State.ErrorKm!.Value), 0, .25);
                f = f with { State = step.State, Ship = step.Ship, MotionTimeMs = f.MotionTimeMs + 100 };
            }
            Assert.Equal(2, transitions);
            Assert.Equal(0, f.Ship.SpeedKmS);
        }
    }

    [Fact]
    public void HysteresisAtFive()
    {
        Assert.False(RangePlan.Correct(5, .25, false));
        Assert.True(RangePlan.Correct(5, -.251, false));
        Assert.True(RangePlan.Correct(5, .126, true));
        Assert.False(RangePlan.Correct(5, -.125, true));
        Assert.Equal(.1, RangePlan.Tolerance(1));
    }

    [Fact]
    public void HeadingOnlyChange()
    {
        var f = Frame(50);
        var step = RangePlan.Step(f with { Target = f.Target! with { Direction = 90 }, DeltaMs = 60000 });
        Assert.Equal(f.Ship.Direction, step.Ship.Direction);
        Assert.Equal(0, step.DistanceKm);
    }

    [Fact]
    public void FreePositionMotion()
    {
        var f = Frame(50);
        var step = RangePlan.Step(f with { Target = f.Target! with { X = 50, Y = 0 }, DeltaMs = 60000 });
        Assert.Equal(0, step.DistanceKm);
        Assert.False(step.State.Correcting);
        Assert.Equal(FlightStatus.Running, step.State.Status);
    }
}
