using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Client.UI.Screens.GameSession;
using static DeepSpaceSaga.Client.UI.Screens.GameSession.GameSessionScreen;
using DeepSpaceSaga.Motion;
using static DeepSpaceSaga.Client.UI.Screens.GameSession.NavigationTrajectoryProjector;

namespace DeepSpaceSaga.Client.Tests;

public sealed class Ep0055Us0016Tk0002Tests
{
    private static FlightFrame Frame(int count) => new(RoutePlan.Select(new("r", "s", "m", new(FlightModes.Route, Points: [.. Enumerable.Range(1, count).Select(i => new FlightPoint(0, -100 * i))], FinalMode: FlightFinal.Stop)), 0), new("s", 0, 0, 1, 0), null, 1, 1, 4, 45, 0, 0);
    [Fact]
    public void PreviewEqualsExecution()
    {
        var f = Frame(1);
        var route = ProjectRoute(f);
        var actual = RoutePlan.Step(f with { DeltaMs = route.Leg!.Value.Ms });
        Assert.Equal(actual.Ship.Y, route.Points[^1].Y, 6);
        foreach (var mode in new[] { FlightModes.Follow, FlightModes.KeepDistance })
        {
            var a = f with { Target = new("t", 0, -100, 1, 0), State = new("id", "s", "m", new(mode, DistanceKm: 5), "t") };
            var line = ProjectContact(a); var step = mode == FlightModes.Follow ? FormationPlan.Step(a with { DeltaMs = 1000 }) : RangePlan.Step(a with { DeltaMs = 1000 });
            Assert.Equal(step.Ship.Y, line.Points[1].Y, 6); Assert.Null(line.Leg);
        }
    }

    [Fact]
    public void TargetChangeInvalidates()
    {
        foreach (int count in new[] { 1, 16 })
        {
            var c = new ForecastCache(); var f = Frame(count);
            var start = System.Diagnostics.Stopwatch.StartNew();
            var a = c.Get(f, null, 3); for (int i = 0; i < 50; i++) Assert.Same(a, c.Get(f, null, 3));
            Assert.Equal(1, c.Calculations); Assert.True(start.Elapsed < TimeSpan.FromSeconds(10));
            c.Get(f with { Target = new("t", 1, 0, 1, 0) }, null, 3);
            c.Get(f with { Target = new("t", 1, 0, 2, 0) }, null, 3);
            Assert.Equal(3, c.Calculations);
            c.Clear(); Assert.NotSame(a, c.Get(f, null, 3));
        }
    }

    [Fact]
    public void UnknownFutureStops()
    {
        var f = Frame(1) with { State = new("a", "s", "m", new(FlightModes.Intercept), "lost", MeetingX: 1, MeetingY: 3, MeetingMs: 100) };
        var line = ProjectContact(f); Assert.Single(line.Points); Assert.Null(line.Leg); Assert.Null(line.Final.MeetingMs);
    }

    [Fact]
    public void TwoBlocksView()
    {
        var c = new ForecastCache(); var f = Frame(1);
        var first = c.Get(f, new(10, 2, 0), 1);
        Assert.NotSame(first, c.Get(f, new(9, 2, 0), 1));
        c.Get(f, new(9, 2, 0), 2);
        var pass = f with { State = f.State with { Request = f.State.Request with { FinalMode = FlightFinal.Pass } } };
        Assert.NotEqual(first.Leg, c.Get(pass, null, 2).Leg); Assert.Equal(4, c.Calculations);
    }
}
