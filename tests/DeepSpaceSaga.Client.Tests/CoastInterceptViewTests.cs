using DeepSpaceSaga.Client.UI.Screens.GameSession;
using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Motion;
using SkiaSharp;

namespace DeepSpaceSaga.Client.Tests;

public sealed class CoastInterceptViewTests
{
    private static FlightFrame Frame => new(
        new("order", "p", "motor", new(FlightModes.Intercept, InterceptKind: FlightRequest.CoastIntercept), "t"),
        new("p", 0, 0, 1.5, 7, RenderObjectType: SpaceObjectType.PlayerShip),
        new("t", -242, 176, .6, 225, RenderObjectType: SpaceObjectType.Asteroid), .4, .4, 6, 4, 0, 0);

    [Fact]
    public void PreviewShowsShipPositionsAndEndsAtMovingContact()
    {
        var f = Frame;
        var line = NavigationTrajectoryProjector.ProjectContact(f);
        Assert.True(GameSessionScreen.CanStartProposal(line));
        Assert.Equal(new FutureTrajectoryPoint(f.Ship.X, f.Ship.Y), line.Points[0]);
        var leg = line.Leg!.Value;
        Assert.Equal(f.Ship.SpeedKmS * leg.Ms / 1000, leg.Km, 8);
        var ship = MeetingPlan.Step(f with { DeltaMs = leg.Ms }).Ship;
        Assert.Equal(new FutureTrajectoryPoint(ship.X, ship.Y), line.Points[^1]);
        Assert.NotEqual(f.Target!.X, line.Final.MeetingX);
        var target = MeetingPlan.TargetAt(f, leg.Ms);
        Assert.Equal(target.X, line.Final.MeetingX);
        Assert.Equal(target.Y, line.Final.MeetingY);
        Assert.True(line.Points.Count > 30);
        Assert.NotEqual(line.Points[^1], NavigationTrajectoryProjector.ProjectContact(
            f with { Target = f.Target with { Direction = 45 } }).Points[^1]);
    }

    [Fact]
    public void NoPathOrStartWhenSpeedCannotReachContact()
    {
        var frame = Frame;
        var line = NavigationTrajectoryProjector.ProjectContact(frame with { Target = new("t", 0, -100, 3, 0) });
        Assert.False(GameSessionScreen.CanStartProposal(line));
        Assert.Equal("unreachable", line.Final.Reason);
        Assert.Single(line.Points);
        Assert.Null(line.Leg);
        Assert.Null(line.Final.MeetingMs);
    }

    [Fact]
    public void RenderDrawsOnePlayerPathAndRestoresFreeFlightAfterCancel()
    {
        var frame = Frame;
        var world = new AuthoritativeSnapshot(1, 0, SimulationSpeed.Speed0, [frame.Ship, frame.Target!], "p",
            InstalledModules: [new("motor", "engine", "drive", 0, [], EngineMotion: new(6, .4, 4))],
            Flight: frame.State);
        var buffer = new SnapshotBuffer(() => 0);
        buffer.Update(world);
        var screen = new GameSessionScreen(buffer, new LinearMotionPredictor(), timestampProvider: () => 0);
        using var bitmap = new SKBitmap(1280, 720);
        using var canvas = new SKCanvas(bitmap);
        screen.Render(canvas, 1280, 720);
        Assert.Empty(screen.ExternalPlayerTrajectory);
        Assert.Equal(NavigationTrajectoryProjector.ProjectContact(frame).Points[^1], screen.DisplayedPlayerTrajectoryEnd);
        buffer.Update(world with { SnapshotSequence = 2, Flight = null });
        screen.Render(canvas, 1280, 720);
        Assert.Equal(2, screen.ExternalPlayerTrajectory.Count);
    }
}
