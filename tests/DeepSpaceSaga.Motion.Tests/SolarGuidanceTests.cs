using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Motion;

namespace DeepSpaceSaga.Motion.Tests;

public sealed class SolarGuidanceTests
{
    [Fact]
    public void SplitMeetingStepMatchesOneObservation()
    {
        var order = new FlightState("match", "p", "drive", new(FlightModes.Intercept, InterceptKind: "Match"), "target");
        var f = new FlightFrame(order, new("p", 0, 0, 1.8, 0), new("target", 850, -4200, 1, 22), .04, .04, 4, 4, 0, 1000);
        var direct = RendezvousPlan.Step(f);
        var first = RendezvousPlan.Step(f with { DeltaMs = 137 });
        var split = RendezvousPlan.Step(f with
        {
            Ship = first.Ship, Target = MeetingPlan.TargetAt(f, 137), State = first.State, MotionTimeMs = 137, DeltaMs = 863
        });
        Assert.Equal(direct.Ship.X, split.Ship.X, 8);
        Assert.Equal(direct.Ship.Y, split.Ship.Y, 8);
        Assert.Equal(direct.State.HorizonMs, split.State.HorizonMs);
    }

    [Theory]
    [InlineData(137)]
    [InlineData(1600)]
    [InlineData(25000)]
    public void FractionalPortEntryBrakesOnTheSameSample(int stride)
    {
        var order = new FlightState("dock", "p", "m", new(FlightModes.AutoDock, PilotSpeed: true), "port");
        var f = new FlightFrame(order, new("p", 11000, 17000, .8, 0),
            new("port", 11000, 11000, 0, 0), .04, .04, 6, 4, 0, 520000);
        var direct = PilotNavigation.Step(f);
        while (f.MotionTimeMs < 520000)
        {
            long dt = Math.Min(stride, 520000 - f.MotionTimeMs);
            var step = PilotNavigation.Step(f with { DeltaMs = dt });
            f = f with { Ship = step.Ship, State = step.State, MotionTimeMs = f.MotionTimeMs + dt };
        }
        Assert.Equal("PortReady", f.State.Phase);
        Assert.Equal(direct.Ship.Y, f.Ship.Y, 6);
        Assert.Equal(0, f.Ship.SpeedKmS, 6);
    }
}
