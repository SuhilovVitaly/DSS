using DeepSpaceSaga.Contracts;

namespace DeepSpaceSaga.Motion.Tests;

public sealed class Ep0055Us0007Tk0001Tests
{
    private static FlightFrame Case() => new(new("i", "p", "m", new(FlightModes.MatchVelocity), "t"),
        new("p", 0, 0, 1, 0), new("t", 100, 0, 1, 180), 1, 1, 4, 10, 0, 20000);

    [Fact]
    public void OppositeVelocities()
    {
        var frame = Case();
        Assert.Equal(2, VelocityPlan.Relative(frame.Ship, frame.Target!), 8);
        var mid = VelocityPlan.Step(frame with { DeltaMs = 1000 });
        Assert.Equal(350, mid.Ship.Direction, 7);
        Assert.Equal(FlightStatus.Running, mid.State.Status);
        Assert.Equal(FlightStatus.Completed, VelocityPlan.Step(frame).State.Status);
    }

    [Fact]
    public void MovingTangent()
    {
        var orbit = new OrbitalElements(20, 20, 30000000, 0, 0, 0, "clockwise");
        var target = new ObjectMotionSnapshot("t", 0, -20, 0, 0, Orbit: orbit);
        var result = VelocityPlan.Step(Case() with { Target = target, DeltaMs = 1000 });
        Assert.Equal(VelocityPlan.Relative(result.Ship, OrbitalMotionMath.At(target, orbit, 1000)), result.State.RelativeKmS!.Value, 8);
    }

    [Fact]
    public void StaticTarget()
    {
        var end = VelocityPlan.Step(Case() with { Target = new("t", 0, 1, 0, 90) });
        Assert.Equal(0, end.Ship.SpeedKmS);
        Assert.Equal(90, end.Ship.Direction, 6);
        Assert.Equal(FlightStatus.Completed, end.State.Status);
    }

    [Fact]
    public void TooFast()
    {
        var end = VelocityPlan.Step(Case() with { Target = new("t", 0, 0, 5, 0) });
        Assert.Equal("target_fast", end.State.Reason);
        Assert.Equal(FlightStatus.Failed, end.State.Status);
    }

    [Fact]
    public void TutorialModesMotion()
    {
        var frame = Case();
        var t = frame.Target! with { SpeedKmS = 2 };
        Assert.False(VelocityPlan.Compatible(frame.Ship with { SpeedKmS = 2 }, t));
        Assert.False(VelocityPlan.Compatible(frame.Ship with { Direction = 180 }, t));
        Assert.True(VelocityPlan.Compatible(VelocityPlan.Step(frame with { Target = t }).Ship, t));
    }
}
