using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Motion;

namespace DeepSpaceSaga.Motion.Tests;

public sealed class NavigationStepTests
{
    [Theory]
    [InlineData(-242, 176, 82929)]
    [InlineData(-240, 22, 86063)]
    [InlineData(-153, -241, 92070)]
    public void OppositeArcsAvoidTheLongOutsideTangent(double x, double y, long expected)
    {
        var request = new FlightRequest(FlightModes.Route, Points: [new(x, y)],
            FinalMode: FlightFinal.Pass, PilotSpeed: true);
        var f = new FlightFrame(RoutePlan.Select(new("flight", "p", "m", request), 0),
            new("p", 0, 0, 3.917, 0), null, .04, .04, 6, 4, 0, expected);
        var full = PilotNavigation.Step(f);
        Assert.Equal(FlightStatus.Completed, full.State.Status);
        Assert.Equal(expected, full.UsedMs);
        Assert.InRange(ArrivalPlan.Range(full.Ship, x, y), 0, .004);
        var current = f;
        for (long t = 0; t < expected; t += 517)
        {
            var step = PilotNavigation.Step(current with { DeltaMs = Math.Min(517, expected - t) });
            if (t == 0) Assert.True(step.State.BrakeArc!.Reverse);
            current = current with { State = step.State, Ship = step.Ship, MotionTimeMs = t + 517 };
        }
        Assert.Equal(FlightStatus.Completed, current.State.Status);
        Assert.InRange(ArrivalPlan.Range(current.Ship, full.Ship.X, full.Ship.Y), 0, .00001);
    }

    [Theory]
    [InlineData(FlightFinal.Pass, -242, 176, 1.45834743, 4.72784849)]
    [InlineData(FlightFinal.Pass, -240, 22, 18.29956, 1.33127)]
    [InlineData(FlightFinal.Pass, -153, -241, 225.09996, 1.56496)]
    [InlineData(FlightFinal.Stop, 13, -149, 338.96777, 1.06156)]
    [InlineData(FlightFinal.Near, 13, -149, 338.96777, 1.06156)]
    [InlineData("Moving", -242, 176, 1.45834743, 4.72784849)]
    [InlineData(FlightModes.Follow, 91, -203, 291.968347, 4.142337)]
    [InlineData(FlightModes.KeepDistance, 91, -203, 291.968347, 4.142337)]
    [InlineData("Trailer", 91, -203, 291.968347, 4.142337)]
    public void SameManeuverAcrossTimeScales(string kind, double x, double y, double direction, double speed)
    {
        bool contact = kind is "Moving" or "Trailer" or FlightModes.Follow or FlightModes.KeepDistance;
        string final = kind == "Moving" ? FlightFinal.Near : kind == "Trailer" ? FlightFinal.Follow : kind;
        var request = kind is FlightModes.KeepDistance or FlightModes.Follow
            ? new FlightRequest(kind, DistanceKm: 10, PilotSpeed: true)
            : new FlightRequest(FlightModes.Route, PilotSpeed: true, FinalMode: final,
                Points: [contact ? new(null, null, "rock") : new(x, y)],
                DistanceKm: contact || final == FlightFinal.Near ? 10 : null, RadiusSource: final == FlightFinal.Near ? "Manual" : null);
        var state = new FlightState("id", "p", "motor", request, contact ? "rock" : null);
        if (request.Mode == FlightModes.Route) state = RoutePlan.Select(state, 0);
        var start = new FlightFrame(state, new("p", 0, 0, x == 91 ? .7 : 3.917, 0),
            contact ? new("rock", x, y, speed, direction) : null, .04, .04, 6, 4, 0, 25000);
        var whole = FlightMotion.Step(start)!;
        foreach (int interval in new[] { 17, 100, 500, 1000, 2000, 10000 })
        {
            var f = start;
            while (f.MotionTimeMs < start.DeltaMs)
            {
                long dt = Math.Min(interval, start.DeltaMs - f.MotionTimeMs);
                var step = FlightMotion.Step(f with { DeltaMs = dt })!;
                Assert.Equal(dt, step.UsedMs);
                f = f with { Ship = step.Ship, State = step.State, MotionTimeMs = f.MotionTimeMs + dt,
                    Target = contact ? MeetingPlan.TargetAt(start, f.MotionTimeMs + dt) : null };
            }
            Assert.InRange(ArrivalPlan.Range(f.Ship, whole.Ship.X, whole.Ship.Y), 0, .00001);
            Assert.InRange(Math.Abs(ArrivalPlan.Delta(f.Ship.Direction, whole.Ship.Direction)), 0, 1e-6);
            Assert.Equal(whole.State.Phase, f.State.Phase);
        }
    }
}
