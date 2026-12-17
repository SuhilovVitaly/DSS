using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Client.UI.Screens.GameSession;
using static DeepSpaceSaga.Client.UI.Screens.GameSession.GameSessionScreen;
using DeepSpaceSaga.Motion;

namespace DeepSpaceSaga.Client.Tests;

public sealed class Ep0055Us0015Tk0005Tests
{
    private static FlightRequest Route => new(FlightModes.Route, Points: [new(0, -20), new(0, -150)], FinalMode: FlightFinal.Stop);
    private static NavigationTrajectoryProjector.RouteLine Preview(FlightRequest r, int index, ObjectMotionSnapshot? t = null) =>
 NavigationTrajectoryProjector.ProjectRoute(new(RoutePlan.Select(new("x", "s", "m", r), index), new("s", 0, 0, 1, 0), t, 1, 1, 4, 45, 0, 0));
    [Fact]
    public void NumberingSurvivesReorder()
    {
        var r = EditRoute(Route, 1, "up")!;
        var list = Numbered(r).ToArray();
        Assert.Equal(new[] { 1, 2 }, list.Select(i => i.Number));
        Assert.Equal(Route.Points[1], list[0].Point);
    }

    [Fact]
    public void PreviewAllFiveEndModes()
    {
        foreach (var mode in new[] { FlightFinal.Stop, FlightFinal.Pass, FlightFinal.Near, FlightFinal.Follow, FlightFinal.Dock })
        {
            bool live = mode is FlightFinal.Follow or FlightFinal.Dock;
            var r = FinishRoute(Route, mode, live ? new(null, null, "t") : new(0, -200), 5)!;
            var line = Preview(r, 0, live ? new("t", 0, -200, 1, 0) : null);
            Assert.True(line.Points.Count > 1);
            Assert.NotEqual(FlightStatus.Failed, line.Final.Status);
            if (!live) Assert.Equal(FlightStatus.Completed, line.Final.Status);
        }
    }

    [Fact]
    public void ResumeAtNextPoint()
    {
        var line = Preview(Route, 1);
        Assert.Equal(1, line.Final.Index);
        Assert.Equal(FlightStatus.Completed, line.Final.Status);
        Assert.Equal(0, line.Points[0].Y);
    }

    [Fact]
    public void FinalActionView()
    {
        var line = Preview(FinishRoute(Route, FlightFinal.Follow, new(null, null, "t"), 5)!, 0, new("t", 0, -200, 1, 0));
        Assert.True(line.JoinMs > 0);
        Assert.Equal(FlightStatus.Running, line.Final.Status);
    }
}
