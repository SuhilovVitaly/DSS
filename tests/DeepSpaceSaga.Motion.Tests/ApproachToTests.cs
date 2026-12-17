using DeepSpaceSaga.Contracts;

namespace DeepSpaceSaga.Motion.Tests;

public sealed class ApproachToTests
{
    private static FlightFrame Frame(double dx, double dy, double heading)
    {
        var ship = new ObjectMotionSnapshot("p", -23449072, 16082089, .7, 7);
        var request = new FlightRequest(FlightModes.Route, Points: [new(ship.X + dx, ship.Y + dy)],
            HeadingDeg: heading, FinalMode: FlightFinal.Pass, PilotSpeed: true);
        return new(RoutePlan.Select(new("pass", "p", "m", request), 0), ship, null, .04, .04, 6, 4, 0, 0);
    }

    [Fact]
    public void RangePassMatchesInitialCurveAtShortUnevenTicks()
    {
        var random = new Random(42);
        for (int i = 0; i < 100; i++)
        {
            var f = Frame(random.Next(-300, 301), random.Next(-300, 301), random.NextDouble() * 360);
            var route = PilotNavigation.PlanApproachTo(f)!;
            while (f.State.Status == FlightStatus.Running && f.MotionTimeMs <= route.DurationMs)
            {
                long dt = random.Next(4, 34);
                var step = PilotNavigation.Step(f with { DeltaMs = dt });
                f = f with { State = step.State, Ship = step.Ship, MotionTimeMs = f.MotionTimeMs + dt };
                var expected = ApproachLineCaptureMath.PredictPose(route, f.MotionTimeMs);
                double delta = Math.Abs(expected.X - f.Ship.X) + Math.Abs(expected.Y - f.Ship.Y);
                if (delta > .001 || Math.Abs(ArrivalPlan.Delta(expected.Direction, f.Ship.Direction)) > .001)
                    Assert.Fail($"At {f.MotionTimeMs} ms, expected {expected}, actual {(f.Ship.X, f.Ship.Y, f.Ship.Direction)}. {route} -> {PilotNavigation.PlanApproachTo(f)}");
            }
            Assert.Equal(FlightStatus.Completed, f.State.Status);
        }
    }

    [Theory]
    [InlineData(-268, 259, 123)]
    [InlineData(180, -110, 270)]
    [InlineData(15, 20, 187)]
    [InlineData(0, -600, 0)]
    [InlineData(0, 0, 7)]
    public void RepeatedStepsFollowPreviewThroughCapturedPose(double dx, double dy, double heading)
    {
        var f = Frame(dx, dy, heading);
        var route = PilotNavigation.PlanApproachTo(f)!;
        var crossing = ApproachLineCaptureMath.PredictPose(route, route.DurationMs);
        Assert.Equal(f.State.X!.Value, crossing.X, 5);
        Assert.Equal(f.State.Y!.Value, crossing.Y, 5);
        long finish = (long)Math.Ceiling(route.DurationMs) + 1000;
        while (f.MotionTimeMs < finish && f.State.Status == FlightStatus.Running)
        {
            long dt = Math.Min(137, finish - f.MotionTimeMs);
            var step = PilotNavigation.Step(f with { DeltaMs = dt });
            f = f with { State = step.State, Ship = step.Ship, MotionTimeMs = f.MotionTimeMs + dt };
            var expected = ApproachLineCaptureMath.PredictPose(route, f.MotionTimeMs);
            Assert.True(Math.Abs(ArrivalPlan.Delta(expected.Direction, f.Ship.Direction)) < .001,
                $"At {f.MotionTimeMs} ms of {route.DurationMs}, expected {expected.Direction}, actual {f.Ship.Direction}. {route} -> {PilotNavigation.PlanApproachTo(f)}");
            Assert.InRange(Math.Abs(expected.X - f.Ship.X) + Math.Abs(expected.Y - f.Ship.Y), 0, .001);
            Assert.Equal(.7, f.Ship.SpeedKmS);
        }
        Assert.Equal(FlightStatus.Completed, f.State.Status);
        Assert.Equal(heading, f.Ship.Direction);
        var pass = Frame(dx, dy, heading) with { DeltaMs = finish };
        var exit = PilotNavigation.Step(pass).Ship;
        double extra = (finish - route.DurationMs) * .007;
        Assert.Equal(crossing.X + extra * Math.Sin(heading * Math.PI / 180), exit.X, 5);
        Assert.Equal(crossing.Y - extra * Math.Cos(heading * Math.PI / 180), exit.Y, 5);
    }

    [Fact]
    public void WaitingAtZeroSpeedKeepsThePoseForTheNextThrottleChange()
    {
        var f = Frame(500, -400, 235);
        var waiting = PilotNavigation.Step(f with { Ship = f.Ship with { SpeedKmS = 0 }, DeltaMs = 1000 });
        Assert.Equal("need_speed", waiting.State.Reason);
        var resumed = PilotNavigation.Step(f with { State = waiting.State, DeltaMs = 1000 });
        Assert.Equal(f.State.Request, resumed.State.Request);
        Assert.Null(resumed.State.Reason);
        Assert.Equal(.7, resumed.DistanceKm, 6);
    }
}
