using DeepSpaceSaga.Contracts;

namespace DeepSpaceSaga.Motion.Tests;

public sealed class Ep0055ReviewTests
{
    [Fact]
    public void MatchReportsContactTimeAndCoastsForRemainder()
    {
        var state = new FlightState("v", "p", "m", new(FlightModes.MatchVelocity), "t");
        var frame = new FlightFrame(state, new("p", 0, 0, .9, 0), new("t", 0, -500, 1, 0), 1, 1, 4, 4, 0, 1000);
        var step = VelocityPlan.Step(frame);
        Assert.Equal(100, step.UsedMs);
        Assert.Equal(.995, step.DistanceKm, 8);
        Assert.Equal(.095, VelocityPlan.Step(frame with { DeltaMs = step.UsedMs }).DistanceKm, 8);
        Assert.Equal(0, VelocityPlan.Step(frame with { Ship = step.Ship }).UsedMs);
    }
}
