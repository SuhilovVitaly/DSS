using DeepSpaceSaga.Client.UI.Screens.GameSession;
using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Motion;

namespace DeepSpaceSaga.Client.Tests;

public sealed class MeetingGuidanceTests
{
    [Theory]
    [InlineData(SimulationSpeed.Speed1)]
    [InlineData(SimulationSpeed.SpeedDouble)]
    [InlineData(SimulationSpeed.Speed2)]
    [InlineData(SimulationSpeed.SpeedTen)]
    [InlineData(SimulationSpeed.Speed3)]
    [InlineData(SimulationSpeed.Speed4)]
    public void Ast0005MeetsOnTheForecastTickAcrossPause(SimulationSpeed speed)
    {
        var origin = new FlightFrame(
            new("meet", "p", "engine", new(FlightModes.Intercept, InterceptKind: "Match", PilotSpeed: true),
                "AST-0005", PilotTargetMps: 5894.14129576164),
            new("p", -38171481.78648377, -11681063.929824602, 3.9169999999998515, 171.2871017737274),
            new("AST-0005", -38171516.67634725, -11680504.160909245, 1.3362764569959602, 145.01151064098133),
            .04, .04, 6, 4, 89600, 0);
        var line = NavigationTrajectoryProjector.ProjectContact(origin);
        var leg = line.Leg!.Value;
        Assert.InRange(leg.Ms, 1, 134000);
        Assert.InRange(leg.Km, 1, 229);
        long elapsed = 0;
        var frame = origin;
        double distance = 0;
        long stride = (long)(64 * speed.MotionTimeMultiplier());
        while (elapsed < leg.Ms)
        {
            if (elapsed == 12345)
            {
                var pause = PilotNavigation.Step(frame with { DeltaMs = (long)(64 * SimulationSpeed.Speed0.MotionTimeMultiplier()) });
                Assert.Equal(frame.Ship, pause.Ship);
                Assert.Equal(frame.State, pause.State);
                var remaining = NavigationTrajectoryProjector.ProjectContact(frame);
                Assert.Equal(leg.Ms - elapsed, remaining.Leg!.Value.Ms);
                Assert.Equal(remaining.Points, NavigationTrajectoryProjector.ProjectContact(frame).Points);
            }
            long dt = Math.Min(stride, (elapsed < 12345 ? 12345 : leg.Ms) - elapsed);
            var step = PilotNavigation.Step(frame with { DeltaMs = dt });
            Assert.Equal(dt, step.UsedMs);
            distance += step.DistanceKm;
            elapsed += dt;
            frame = origin with { Ship = step.Ship, State = step.State, Target = MeetingPlan.TargetAt(origin, elapsed),
                MotionTimeMs = origin.MotionTimeMs + elapsed };
            Assert.Equal(elapsed == leg.Ms ? FlightStatus.Completed : FlightStatus.Running, frame.State.Status);
        }
        Assert.Equal(leg.Km, distance, 5);
        Assert.InRange(ArrivalPlan.Range(frame.Ship, line.Points[^1].X, line.Points[^1].Y), 0, .00001);
        Assert.InRange(ArrivalPlan.Range(frame.Ship, frame.Target!.X, frame.Target.Y), 0, .1);
        Assert.True(VelocityPlan.Compatible(frame.Ship, frame.Target));
    }
}
