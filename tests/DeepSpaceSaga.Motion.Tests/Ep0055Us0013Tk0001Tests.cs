using DeepSpaceSaga.Contracts;

namespace DeepSpaceSaga.Motion.Tests;

public sealed class Ep0055Us0013Tk0001Tests
{
    internal static FlightFrame Circle(double center = 0, double turn = 30) => new(new("c", "p", "m", new(FlightModes.OrbitObject, DistanceKm: 5, Clockwise: true), "t"),
 new("p", 0, 0, 4, 0), new("t", 0, -80, center, 0), 1, 1, 4, turn, 0, 100);
    [Fact]
    public void StaticLimit()
    {
        var s = OrbitSpeedLimit.Solve(Circle());
        Assert.Equal(5 * Math.PI / 6, s.SpeedKmS, 9);
        Assert.Equal((16 - s.SpeedKmS * s.SpeedKmS) / 2, s.BrakeKm, 8);
        Assert.Equal(4, OrbitSpeedLimit.Solve(Circle(turn: 90)).SpeedKmS);
    }

    [Fact]
    public void MovingCenterWorldBounds()
    {
        foreach (double speed in new[] { .001, .2, 1, 2, 3.999 })
        {
            var f = Circle(speed);
            double v = OrbitSpeedLimit.Solve(f).SpeedKmS;
            Assert.True(OrbitSpeedLimit.Feasible(f, v));
            Assert.False(OrbitSpeedLimit.Feasible(f, v + .00001));
            Assert.False(OrbitSpeedLimit.Feasible(f, speed));
            for (int i = 0; i <= 360; i++)
            {
                double a = i * Math.PI / 180;
                double u = Math.Sqrt(v * v + speed * speed + 2 * v * speed * Math.Cos(a));
                Assert.InRange(u, 0, 4.00001);
                Assert.True(Math.Abs(v * v * (v + speed * Math.Cos(a)) / (5 * u * u)) <= Math.PI / 6 + 1e-6);
                Assert.True(Math.Abs(speed * v * v * Math.Sin(a) / (5 * u)) <= 1.00001);
            }
        }
    }

    [Fact]
    public void NoFeasibleSpeed()
    {
        Assert.Equal("orbit_impossible", OrbitSpeedLimit.Solve(Circle(4)).Reason);
        Assert.Equal("orbit_thrust", OrbitSpeedLimit.Solve(Circle() with { AccelerationKmS2 = 0 }).Reason);
    }

    [Fact]
    public void CircleModeMotion()
    {
        var f = Circle(.1);
        Assert.Equal(OrbitSpeedLimit.Solve(f), OrbitSpeedLimit.Solve(f with { State = f.State with { Request = f.State.Request with { Clockwise = false } } }));
        Assert.Equal("flight_payload", OrbitSpeedLimit.Solve(f with { State = f.State with { Request = new(FlightModes.OrbitObject) } }).Reason);
    }
}
