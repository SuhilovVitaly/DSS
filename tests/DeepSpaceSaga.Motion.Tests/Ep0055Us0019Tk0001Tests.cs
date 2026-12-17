using DeepSpaceSaga.Contracts;

namespace DeepSpaceSaga.Motion.Tests;

public sealed class Ep0055Us0019Tk0001Tests
{
    private static FlightFrame Frame => new(new("r", "s", "m", new(FlightModes.Intercept, InterceptKind: "Match"), "t"), new("s", 0, 0, 0, 0), new("t", 0, -100, 1, 0), 1, 1, 4, 60, 0, 60000);
    [Fact]
    public void ZoneOrOffset()
    {
        foreach (double radius in new[] { 5d, 10, 8 })
        {
            var mode = radius == 8 ? "Manual" : "Objective";
            var f = Frame with { Target = null, State = new("r", "s", "m", new(FlightModes.Route, DistanceKm: radius, FinalMode: FlightFinal.Near, RadiusSource: mode), X: 0, Y: -200) };
            var step = RendezvousPlan.Step(f);
            Assert.Equal(FlightStatus.Completed, step.State.Status);
            Assert.InRange(ArrivalPlan.Range(step.Ship, 0, -200), mode == "Manual" ? 7.6 : 0, mode == "Manual" ? 8.4 : radius);
            Assert.Equal(0, step.Ship.SpeedKmS);
            if (mode == "Objective") Assert.Equal(0, RendezvousPlan.Step(f with { State = f.State with { Y = -10 } }).DistanceKm);
        }
    }

    [Fact]
    public void CrossingIsNotArrival()
    {
        var f = Frame with { Ship = new("s", 0, 0, 4, 0), Target = new("t", 0, -.1, 1, 0) };
        var first = RendezvousPlan.Step(f with { DeltaMs = 10 });
        Assert.Equal(FlightStatus.Running, first.State.Status);
        var end = RendezvousPlan.Step(Frame);
        Assert.Equal(FlightStatus.Completed, end.State.Status);
        Assert.True(end.State.RelativeKmS <= 1e-6);
        Assert.True(end.State.ErrorKm <= .1);
    }

    [Fact]
    public void SearchBudget()
    {
        Assert.Equal("horizon", RendezvousPlan.Step(Frame with { Target = new("t", 0, -50000, 1, 0) }).State.Reason);
        Assert.Equal("unreachable", RendezvousPlan.Step(Frame with { Target = new("t", 0, -50, 5, 0) }).State.Reason);
        Assert.Equal("target_lost", RendezvousPlan.Step(Frame with { Target = null }).State.Reason);
    }
}
