using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Motion;

namespace DeepSpaceSaga.Motion.Tests;

public sealed class TrackingCadenceTests
{
    private static FlightFrame Frame(string mode, bool pilot, double? throttle)
    {
        var ship = new ObjectMotionSnapshot("p", -3738220.6188383815, -41990071.66455408, 3, 0);
        var target = new ObjectMotionSnapshot("AST-0009", -3738392.9314566404, -41990368.97838866,
            2.3129539208007177, 323.13575470330824);
        var request = new FlightRequest(mode, DistanceKm: mode == FlightModes.OrbitObject ? 200 : 30,
            Clockwise: mode == FlightModes.OrbitObject ? true : null, PilotSpeed: pilot);
        return new(new("order", ship.ObjectId, "engine", request, target.ObjectId, PilotTargetMps: throttle),
            ship, target, .04, .04, 6, 4, 13355, 0);
    }

    [Theory]
    [InlineData(FlightModes.Follow, true, null)]
    [InlineData(FlightModes.KeepDistance, true, null)]
    [InlineData(FlightModes.OrbitObject, true, null)]
    [InlineData(FlightModes.Follow, true, 4700d)]
    [InlineData(FlightModes.KeepDistance, true, 4700d)]
    [InlineData(FlightModes.OrbitObject, true, 4700d)]
    [InlineData(FlightModes.Follow, false, null)]
    [InlineData(FlightModes.KeepDistance, false, null)]
    [InlineData(FlightModes.OrbitObject, false, null)]
    [InlineData(FlightModes.Escape, true, null)]
    [InlineData(FlightModes.Escape, false, null)]
    public void ControlSurvivesIrregularRenderAndSimulationTicks(string mode, bool pilot, double? throttle)
    {
        var start = Frame(mode, pilot, throttle);
        const long total = 48237;
        var full = FlightMotion.Step(start with { DeltaMs = total })!;
        var frame = start;
        double km = 0;
        var random = new Random(42);
        for (long ms = 0; ms < total;)
        {
            long dt = Math.Min(total - ms, random.Next(1, 134));
            var step = FlightMotion.Step(frame with { DeltaMs = dt })!;
            Assert.Equal(FlightStatus.Running, step.State.Status);
            Assert.Equal(dt, step.UsedMs);
            Assert.InRange(Math.Abs(ArrivalPlan.Delta(frame.Ship.Direction, step.Ship.Direction)), 0, dt * .004 + 1e-6);
            ms += dt;
            km += step.DistanceKm;
            frame = frame with { Ship = step.Ship, State = step.State, MotionTimeMs = start.MotionTimeMs + ms,
                Target = MeetingPlan.TargetAt(start, ms) };
        }
        Assert.InRange(ArrivalPlan.Range(frame.Ship, full.Ship.X, full.Ship.Y), 0, .00001);
        Assert.InRange(Math.Abs(ArrivalPlan.Delta(frame.Ship.Direction, full.Ship.Direction)), 0, .00001);
        Assert.Equal(full.Ship.SpeedKmS, frame.Ship.SpeedKmS, 7);
        Assert.Equal(full.DistanceKm, km, 6);
    }
}
