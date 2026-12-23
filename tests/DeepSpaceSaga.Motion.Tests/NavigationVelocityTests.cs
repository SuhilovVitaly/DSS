using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Motion;

namespace DeepSpaceSaga.Motion.Tests;

public sealed class NavigationVelocityTests
{
    [Theory]
    [InlineData(1.5649632279636643, 225.09996839453947, 58801)]
    [InlineData(3.917, 30.012, 7503)]
    public void StopsAtFirstCompatibleMillisecond(double speed, double course, long expected)
    {
        var frame = new FlightFrame(new("id", "p", "m", new(FlightModes.MatchVelocity), "rock"),
            new("p", 0, 0, 3.917, 0), new("rock", 0, 10, speed, course), .04, .04, 6, 4, 0, 60000);
        var end = VelocityPlan.Step(frame);
        Assert.Equal(expected, end.UsedMs);
        Assert.Equal(FlightStatus.Completed, end.State.Status);
        Assert.Equal(FlightStatus.Running, VelocityPlan.Step(frame with { DeltaMs = expected - 1 }).State.Status);
    }
}
