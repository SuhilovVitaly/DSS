using DeepSpaceSaga.Contracts;

namespace DeepSpaceSaga.Motion.Tests;

public sealed class WaypointBrakeTests
{
    private static FlightFrame Start(double speed, double heading, double range, double radians, bool near)
    {
        var request = new FlightRequest(FlightModes.Route, PilotSpeed: true,
            Points: [new(range * 10 * Math.Sin(radians), -range * 10 * Math.Cos(radians))],
            DistanceKm: near ? 100 : null, RadiusSource: near ? "Manual" : null,
            FinalMode: near ? FlightFinal.Near : FlightFinal.Stop);
        var state = RoutePlan.Select(new("route", "p", "motor", request), 0);
        return new(state, new("p", 0, 0, speed, heading), null, .04, .04, 6, 4, 13355, 0);
    }

    [Theory]
    [InlineData(3.5275, 150.299, 281.506, .5415, true)]
    [InlineData(5.4489, 350.814, 492.352, 4.0463, true)]
    [InlineData(3.7043, 176.908, 96.31, 4.8922, false)]
    [InlineData(2.4528, 256.117, 98.716, 5.5334, false)]
    public void BrakeTurnStaysOnTheSameCurveUntilStopped(double v, double heading, double km, double bearing, bool near)
    {
        var f = Start(v, heading, km, bearing, near);
        var whole = PilotNavigation.Step(f with { DeltaMs = 500000 });
        Assert.Equal(FlightStatus.Completed, whole.State.Status);
        long elapsed = 0;
        double path = 0;
        while (elapsed < whole.UsedMs && f.State.Status == FlightStatus.Running)
        {
            var part = PilotNavigation.Step(f with { DeltaMs = Math.Min(251, whole.UsedMs - elapsed) });
            Assert.True(part.UsedMs > 0);
            Assert.Null(part.State.Reason);
            path += part.DistanceKm;
            elapsed += part.UsedMs;
            f = f with { State = part.State, Ship = part.Ship, MotionTimeMs = f.MotionTimeMs + part.UsedMs };
        }
        Assert.Equal(FlightStatus.Completed, f.State.Status);
        Assert.Null(f.State.BrakeArc);
        Assert.Equal(0, f.Ship.SpeedKmS);
        Assert.Equal(whole.UsedMs, elapsed);
        Assert.Equal(whole.DistanceKm, path, 5);
        Assert.InRange(ArrivalPlan.Range(f.Ship, whole.Ship.X, whole.Ship.Y), 0, .00001);
        Assert.Equal(near ? 100 : 0, ArrivalPlan.Range(f.Ship, f.State.X!.Value, f.State.Y!.Value), 4);
    }

    [Theory]
    [InlineData(0, 1, true)]
    [InlineData(105, 1, true)]
    [InlineData(105, 6, false)]
    public void AnObjectiveAllowsStoppingAnywhereWithinItsBoundary(double distance, double speed, bool canStop)
    {
        var f = Start(speed, 0, distance, 0, true);
        var objective = f.State.Request with { RadiusSource = "Objective", ObjectiveId = "beacon" };
        f = f with { State = f.State with { Request = objective } };
        var step = PilotNavigation.Step(f with { DeltaMs = 160000 });
        if (canStop)
        {
            Assert.Equal(FlightStatus.Completed, step.State.Status);
            Assert.Equal(0, step.Ship.SpeedKmS);
            Assert.InRange(ArrivalPlan.Range(step.Ship, f.State.X!.Value, f.State.Y!.Value), 0, 100);
            Assert.Equal(25000, step.UsedMs);
        }
        else
        {
            // The initial pass is too fast. A long update can include a
            // second approach once there is room to brake.
            var first = PilotNavigation.Step(f with { DeltaMs = 45 });
            Assert.Equal("braking_distance", first.State.Reason);
            Assert.Equal(speed, first.Ship.SpeedKmS);
            var resumed = PilotNavigation.Step(f with { State = first.State, Ship = first.Ship,
                MotionTimeMs = f.MotionTimeMs + 45, DeltaMs = 160000 - 45 });
            Assert.Equal(step.State.Phase, resumed.State.Phase);
            Assert.Equal(step.Ship.SpeedKmS, resumed.Ship.SpeedKmS, 7);
            Assert.InRange(ArrivalPlan.Range(step.Ship, resumed.Ship.X, resumed.Ship.Y), 0, .00001);
            Assert.True(step.Ship.SpeedKmS < speed);
        }
    }

    [Fact]
    public void NewThrottleInvalidatesTheBrakingArc()
    {
        var f = Start(3.5275, 150.299, 281.506, .5415, true);
        var part = PilotNavigation.Step(f with { DeltaMs = 34000 });
        Assert.NotNull(part.State.BrakeArc);
        var next = PilotNavigation.Step(f with
        {
            State = part.State with { PilotTargetMps = 5000 }, Ship = part.Ship, DeltaMs = 1000,
            MotionTimeMs = f.MotionTimeMs + part.UsedMs
        });
        Assert.Null(next.State.BrakeArc);
        Assert.True(next.Ship.SpeedKmS > part.Ship.SpeedKmS);
    }
}
