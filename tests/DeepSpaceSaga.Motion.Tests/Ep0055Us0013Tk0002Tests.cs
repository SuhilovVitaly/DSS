using DeepSpaceSaga.Contracts;
using static DeepSpaceSaga.Motion.Tests.Ep0055Us0013Tk0001Tests;

namespace DeepSpaceSaga.Motion.Tests;

public sealed class Ep0055Us0013Tk0002Tests
{
    private static void Lap(FlightFrame f)
    {
        double travel = 0;
        for (int i = 0; i < 1000; i++)
        {
            var r = OrbitPlan.Step(f);
            var t = MeetingPlan.TargetAt(f, 100);
            Assert.True(Math.Abs(r.Ship.SpeedKmS - f.Ship.SpeedKmS) <= .100001);
            Assert.True(Math.Abs(ArrivalPlan.Delta(f.Ship.Direction, r.Ship.Direction)) <= 3.00001);
            if (i >= 600)
            {
                Assert.InRange(Math.Abs(r.State.ErrorKm!.Value), 0, .25);
                double angle = ArrivalPlan.Bearing(f.Ship.X - f.Target!.X, f.Ship.Y - f.Target.Y);
                double delta = ArrivalPlan.Delta(angle, ArrivalPlan.Bearing(r.Ship.X - t.X, r.Ship.Y - t.Y));
                Assert.True(f.State.Request.Clockwise == true ? delta > 0 : delta < 0);
                travel += Math.Abs(delta);
            }
            f = f with { Ship = r.Ship, Target = t, State = r.State, MotionTimeMs = f.MotionTimeMs + 100 };
        }
        Assert.True(travel > 360);
        Assert.Equal(FlightStatus.Running, f.State.Status);
    }
    [Fact]
    public void BothSidesInsideOutside()
    {
        foreach (bool side in new[] { true, false })
            foreach (double y in new[] { -20d, -80d })
            {
                var f = Circle();
                Lap(f with { Ship = f.Ship with { SpeedKmS = 0 }, Target = f.Target! with { Y = y }, State = f.State with { Request = f.State.Request with { Clockwise = side } } });
            }
    }

    [Fact]
    public void OverspeedEntry()
    {
        var f = Circle(); var first = OrbitPlan.Step(f);
        Assert.True(first.State.Slowed);
        Assert.InRange(first.Ship.SpeedKmS, 3.899999, 3.999999);
        Lap(f);
    }

    [Fact]
    public void MovingCircle()
    {
        Lap(Circle(.2));
    }

    [Fact]
    public void NoTeleport()
    {
        var f = Circle();
        var next = OrbitPlan.Step(f);
        Assert.InRange(ArrivalPlan.Range(f.Ship, next.Ship.X, next.Ship.Y), 0, .4);
        Assert.True(next.State.ErrorKm > 2);
    }

    [Fact]
    public void CircleModeMotion()
    {
        var f = Circle();
        var slower = OrbitPlan.Step(f with { State = f.State with { SpeedLimitKmS = 1 } });
        Assert.Equal(f.State.Request, slower.State.Request);
        Assert.True(slower.State.Slowed);
        Assert.True(slower.DistanceKm > 0);
    }
}
