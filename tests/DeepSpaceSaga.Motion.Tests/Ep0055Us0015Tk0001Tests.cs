using DeepSpaceSaga.Contracts;

namespace DeepSpaceSaga.Motion.Tests;

public sealed class Ep0055Us0015Tk0001Tests
{
    private static FlightFrame Route(FlightRequest r) => new(RoutePlan.Select(new("r", "p", "m", r), 0), new("p", 0, 0, 2, 0), null, 1, 1, 4, 45, 0, 90000);
    [Fact]
    public void RepeatedPointInOrder()
    {
        var f = Route(new(FlightModes.Route, Points: [new(0, -10), new(0, -30), new(0, -10)]));
        Assert.Equal(1, RoutePlan.Step(f with { DeltaMs = 500 }).State.Index);
        var end = RoutePlan.Step(f);
        Assert.Equal(2, end.State.Index); Assert.Equal(FlightStatus.Completed, end.State.Status);
        Assert.True(end.DistanceKm > 4.5);
    }

    [Fact]
    public void FutureCrossingIgnored()
    {
        var f = Route(new(FlightModes.Route, Points: [new(0, -40), new(0, -10)], FinalMode: FlightFinal.Pass));
        Assert.Equal(0, RoutePlan.Step(f with { DeltaMs = 600 }).State.Index);
        Assert.Equal(FlightStatus.Completed, RoutePlan.Step(f).State.Status);
    }

    [Fact]
    public void AllFiveEndModes()
    {
        foreach (int count in new[] { 1, 2, 16 })
            foreach (string mode in new[] { FlightFinal.Stop, FlightFinal.Pass, FlightFinal.Near, FlightFinal.Dock, FlightFinal.Follow })
            {
                bool live = mode is FlightFinal.Dock or FlightFinal.Follow;
                FlightPoint last = live ? new(null, null, "t") : new(0, -300);
                var f = Route(new(FlightModes.Route, Points: [.. Enumerable.Range(1, count - 1).Select(i => new FlightPoint(0, -10 * i)), last], FinalMode: mode, DistanceKm: 5, RadiusSource: "Manual"));
                var step = RoutePlan.Step(f with { Target = live ? new("t", 0, -300, 1, 0) : null });
                if (!live) Assert.Equal(FlightStatus.Completed, step.State.Status);
                else Assert.Equal(mode == FlightFinal.Follow ? FlightModes.Follow : FlightModes.AutoDock, step.State.Request.Mode);
            }
    }

    [Fact]
    public void FinalActionMotion()
    {
        var f = Route(new(FlightModes.Route, Points: [new(0, -10), new(null, null, "t")], FinalMode: FlightFinal.Follow, DistanceKm: 5));
        Assert.Equal("target_lost", RoutePlan.Step(f).State.Reason);
        var end = RoutePlan.Step(f with { Target = new("t", 0, -100, 1, 0) });
        Assert.Equal(FlightStatus.Running, end.State.Status);
        Assert.True(end.State.ErrorKm <= .25);
    }
}
