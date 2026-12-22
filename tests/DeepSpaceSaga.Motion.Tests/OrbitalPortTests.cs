using DeepSpaceSaga.Contracts;

namespace DeepSpaceSaga.Motion.Tests;

public sealed class OrbitalPortTests
{
    private static FlightFrame Start(double speed)
    {
        var ship = new ObjectMotionSnapshot("p", -3738220.6188383815, -41990071.66455408, speed, 0);
        var port = new ObjectMotionSnapshot("CLUSTER-1-STATION-10", -2124135.905771535, -42108581.42995221,
            .0060007105242601, 87.11220503188429, Orbit: new(42162122.61484358, 42162122.61484358,
                1324405309648328, 357, .11220394283708401, 0, "clockwise"), OrbitSampleSimulationTimeMs: 13355);
        var state = new FlightState("go", "p", "motor", new(FlightModes.AutoDock, PilotSpeed: true), port.ObjectId);
        return new(state, ship, port, .04, .04, 6, 4, 13355, 0);
    }

    [Theory]
    [InlineData(.9066)]
    [InlineData(3)]
    [InlineData(6)]
    public void ObservationsAlongStraightLegAndDuringPortCaptureDoNotChangeArrival(double speed)
    {
        var f = Start(speed);
        var whole = PilotNavigation.Step(f with { DeltaMs = 200000000 });
        long elapsed = 0;
        double km = 0;
        foreach (long until in new[] { 95413, 153893, whole.UsedMs / 2, whole.UsedMs - 173, whole.UsedMs - 31, whole.UsedMs + 1000 })
        {
            var part = PilotNavigation.Step(f with { DeltaMs = until - elapsed });
            km += part.DistanceKm;
            elapsed += part.UsedMs;
            f = f with
            {
                State = part.State, Ship = part.Ship, Target = MeetingPlan.TargetAt(f, part.UsedMs),
                MotionTimeMs = f.MotionTimeMs + part.UsedMs
            };
            if (until < whole.UsedMs) Assert.NotEqual("PortReady", part.State.Phase);
        }
        Assert.Equal("PortReady", f.State.Phase);
        Assert.Equal(whole.UsedMs, elapsed);
        Assert.Equal(whole.DistanceKm, km, 5);
        Assert.InRange(ArrivalPlan.Range(f.Ship, whole.Ship.X, whole.Ship.Y), 0, .00001);
    }

    [Theory]
    [InlineData(.9066)]
    [InlineData(3)]
    [InlineData(6)]
    public void PilotCanReachAnOrbitalStationEvenWhenTripExceedsADay(double speed)
    {
        var f = Start(speed);
        var launch = PilotNavigation.Step(f with { DeltaMs = 5000 });
        Assert.Null(launch.State.Reason);
        Assert.Equal(speed, launch.Ship.SpeedKmS);
        var whole = PilotNavigation.Step(f with { DeltaMs = 200000000 });
        Assert.Equal("PortReady", whole.State.Phase);
        var t = MeetingPlan.TargetAt(f, whole.UsedMs);
        Assert.True(VelocityPlan.Compatible(whole.Ship, t));
        Assert.InRange(ArrivalPlan.Range(whole.Ship, t.X, t.Y), 0, f.State.DockRangeKm);
        var final = PilotNavigation.Step(f with
        {
            Ship = launch.Ship, State = launch.State, Target = MeetingPlan.TargetAt(f, 5000),
            MotionTimeMs = 18355, DeltaMs = 200000000 - 5000
        });
        Assert.Equal(whole.UsedMs, 5000 + final.UsedMs);
        Assert.Equal(whole.DistanceKm, launch.DistanceKm + final.DistanceKm, 4);
    }
}
