using DeepSpaceSaga.Client.UI.Controls;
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

    [Theory]
    [InlineData(1920, 1200, 1f, FlightRequest.CoastIntercept)]
    [InlineData(1280, 720, 1.5f, FlightRequest.CoastIntercept)]
    [InlineData(1920, 1200, 1f, "Match")]
    [InlineData(1280, 720, 1.5f, "Match")]
    public async Task NavigationButtonStartsOnePilotControlledIntercept(int width, int height, float scale, string kind)
    {
        await using var f = new ManualManeuverInputTests.Fixture();
        var world = f.Screen.FrameEvidenceSnapshot!;
        var target = Assert.Single(world.Objects, o => o.ObjectId != world.PlayerShipObjectId);
        var buffer = f.Session.Buffer;
        buffer.Update(world with { SelectedObjectId = target.ObjectId });
        var screen = new GameSessionScreen(buffer, new LinearMotionPredictor(), f.Session, uiScale: scale);
        using var surface = SKSurface.Create(new SKImageInfo(width, height));
        screen.Render(surface.Canvas, width, height);
        var button = kind == "Match" ? screen.RendezvousButton : screen.InterceptButton;
        Assert.False(button.IsEmpty);
        Assert.Equal(screen.ApproachToButton.Top, button.Top);
        Assert.True(screen.ApproachToButton.Right < screen.InterceptButton.Left);
        Assert.True(screen.InterceptButton.Right < screen.RendezvousButton.Left);
        Assert.True(screen.RendezvousButton.Right < screen.CancelManeuverButton.Left);
        Assert.True(screen.StopButton.Top >= 0);
        Assert.False(button.IntersectsWith(screen.MapToolbarRect));
        Assert.InRange(button.Bottom, 0, height / scale);
        Assert.NotEqual(ButtonState.Disabled, screen.InterceptButtonState);
        Assert.NotEqual(ButtonState.Disabled, screen.RendezvousButtonState);
        void Click()
        {
            screen.OnMouseDown(button.MidX * scale, button.MidY * scale);
            screen.OnMouseUp(button.MidX * scale, button.MidY * scale);
        }
        Click();
        Assert.Equal(ButtonState.Disabled, screen.InterceptButtonState);
        Assert.Equal(ButtonState.Disabled, screen.RendezvousButtonState);
        Click();
        var command = Assert.Single(f.Commands);
        Assert.Equal(target.ObjectId, command.TargetObjectId);
        Assert.Equal(FlightModes.Intercept, command.Flight!.Mode);
        Assert.Equal(kind, command.Flight.InterceptKind);
        Assert.True(command.Flight.PilotSpeed);
        f.Emit();
        screen.Render(surface.Canvas, width, height);
        Assert.Equal(FlightStatus.Running, screen.CurrentFlightCard.Active!.Status);
        Assert.Equal(target.ObjectId, screen.CurrentFlightCard.Active.TargetId);
        Assert.NotEqual(ButtonState.Disabled, screen.CancelManeuverState);
        Assert.Equal(3, f.Player.SpeedKmS);
    }

    [Theory]
    [InlineData("none")]
    [InlineData("self")]
    [InlineData("unknown")]
    [InlineData("destroyed")]
    [InlineData("lost")]
    public async Task InterceptRequiresAnObservedSelectionAtClickTime(string reason)
    {
        await using var f = new ManualManeuverInputTests.Fixture();
        var world = f.Screen.FrameEvidenceSnapshot!;
        var target = Assert.Single(world.Objects, o => o.ObjectId != world.PlayerShipObjectId);
        var ship = f.Player;
        var buffer = f.Session.Buffer;
        buffer.Update(world with
        {
            SelectedObjectId = reason switch { "none" => null, "self" => ship.ObjectId, _ => target.ObjectId },
            Objects = [ship, target with
            {
                IsDestroyed = reason == "destroyed",
                RenderObjectType = reason == "unknown" ? SpaceObjectType.UnknownSpaceObject : target.RenderObjectType
            }]
        });
        var screen = new GameSessionScreen(buffer, new LinearMotionPredictor(), f.Session);
        using var surface = SKSurface.Create(new SKImageInfo(1920, 1200));
        screen.Render(surface.Canvas, 1920, 1200);
        if (reason == "lost")
        {
            Assert.NotEqual(ButtonState.Disabled, screen.InterceptButtonState);
            buffer.Update(world with { SnapshotSequence = world.SnapshotSequence + 1, Objects = [ship] });
        }
        Assert.Equal(ButtonState.Disabled, screen.InterceptButtonState);
        Assert.Equal(ButtonState.Disabled, screen.RendezvousButtonState);
        foreach (var button in new[] { screen.InterceptButton, screen.RendezvousButton })
        {
            Assert.False(button.IsEmpty);
            screen.OnMouseDown(button.MidX, button.MidY);
            screen.OnMouseUp(button.MidX, button.MidY);
        }
        Assert.Empty(f.Commands);
    }

    [Fact]
    public void MeetingPreviewFollowsPursuitAndIncludesTheFinalVelocityMatch()
    {
        var f = Frame with
        {
            State = Frame.State with { Request = GameSessionScreen.MeetingRequest() with { PilotSpeed = true } },
            Ship = Frame.Ship with { Direction = 0 },
            Target = new("t", 1000, 0, 2, 90)
        };
        var pursuit = NavigationTrajectoryProjector.ProjectContact(f);
        Assert.Null(pursuit.Leg);
        Assert.True(pursuit.Points.Count > 2);
        Assert.True(pursuit.Points[1].X > 0);
        f = f with { Target = new("t", 0, -400, .5, 0) };
        var closing = PilotNavigation.Step(f).State;
        Assert.NotNull(closing.MeetingMs);
        var world = new AuthoritativeSnapshot(1, 0, SimulationSpeed.Speed1, [f.Ship, f.Target!], "p", Flight: closing);
        Assert.Null(GameSessionScreen.MeetingMarker(world));
        var line = NavigationTrajectoryProjector.ProjectContact(f);
        var end = PilotNavigation.Step(f with { DeltaMs = line.Leg!.Value.Ms });
        Assert.Equal(FlightStatus.Completed, end.State.Status);
        Assert.Equal(.5, end.Ship.SpeedKmS, 6);
        Assert.Equal(end.Ship.X, line.Points[^1].X, 6);
        Assert.Equal(end.Ship.Y, line.Points[^1].Y, 6);
    }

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
