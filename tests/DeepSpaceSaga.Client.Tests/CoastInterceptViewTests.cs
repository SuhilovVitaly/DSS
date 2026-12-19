using DeepSpaceSaga.Client.UI.Controls;
using DeepSpaceSaga.Client.UI.Screens.GameSession;
using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Engine.Content;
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
    [InlineData(FlightRequest.CoastIntercept)]
    [InlineData("Match")]
    public async Task DashboardCanInterceptOrMeetStartStationOutsideDockLesson(string kind)
    {
        if (PublicDemoProfile.Enabled) return;
        var path = Path.Combine(AppContext.BaseDirectory, "Scenarios", "Default_500", "scenario.json");
        using var engine = EngineContentLoader.CreateEngineFromScenarioFile(DefaultSystemContentTests.Settings, path, 42);
        var connection = new ManualManeuverInputTests.ProbeConnection(engine);
        await using var session = new GameSessionHandle(connection, deferDebugTuningWrites: true);
        var world = engine.CaptureSnapshotForTests() with { SelectedObjectId = "SPC-0002" };
        var station = GameSessionScreen.ObservedContact(world, world.SelectedObjectId);
        Assert.Equal(SpaceObjectType.Station, station?.ObjectType);
        Assert.Equal("Unavailable", GameSessionScreen.PickerReason(FlightModes.Intercept, true, true, true, false, false));
        Assert.Equal("Unavailable", GameSessionScreen.PickerReason("Escort", true, true, true, false, false));

        using var surface = SKSurface.Create(new SKImageInfo(1920, 1080));
        void Click(AuthoritativeSnapshot snapshot, bool lesson)
        {
            session.Buffer.Update(snapshot);
            var screen = new GameSessionScreen(session.Buffer, new LinearMotionPredictor(), session);
            screen.Render(surface.Canvas, 1920, 1080);
            var button = kind == "Match" ? screen.RendezvousButton : screen.InterceptButton;
            Assert.False(button.IsEmpty);
            screen.OnMouseMove(button.MidX, button.MidY);
            screen.Render(surface.Canvas, 1920, 1080);
            var state = kind == "Match" ? screen.RendezvousButtonState : screen.InterceptButtonState;
            Assert.Equal(lesson ? ButtonState.Disabled : ButtonState.Hovered, state);
            if (lesson) Assert.Equal(Localization.Get("Flight.Unavailable"), screen.NavigationHint.Detail);
            else Assert.Contains(Localization.Get(kind == "Match" ? "Flight.NavMatch" : "Flight.NavCatch"), screen.NavigationHint.Detail);
            Assert.Empty(connection.Commands);
            screen.OnMouseDown(button.MidX, button.MidY);
            screen.OnMouseUp(button.MidX, button.MidY);
        }

        Click(world with { DemoCampaign = new(0, 0) { Aurora = new("rescued", world.SelectedObjectId, ArrivalReached: true) } }, true);
        Assert.Empty(connection.Commands);
        Click(world with { SnapshotSequence = world.SnapshotSequence + 1 }, false);
        var command = Assert.Single(connection.Commands);
        Assert.Equal(world.SelectedObjectId, command.TargetObjectId);
        var flight = engine.CaptureSnapshotForTests().Flight;
        Assert.Equal(FlightStatus.Running, flight?.Status);
        Assert.Equal(world.SelectedObjectId, flight!.TargetId);
        Assert.Equal(FlightModes.Intercept, flight.Request.Mode);
        Assert.Equal(kind, flight.Request.InterceptKind);
        Assert.True(flight.Request.PilotSpeed);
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

    [Theory]
    [InlineData(FlightRequest.CoastIntercept)]
    [InlineData("Match")]
    public void ParallelContactPreviewFollowsBothTurnsAcrossCourseChecks(string kind)
    {
        var initial = Frame;
        var f = initial with
        {
            Ship = initial.Ship with { Direction = 0, SpeedKmS = .98244 },
            Target = new("t", 50, 0, .6581401992273264, 0),
            AccelerationKmS2 = .04, BrakeKmS2 = .04,
            State = initial.State with { Request = initial.State.Request with { PilotSpeed = true, InterceptKind = kind } }
        };
        var mid = PilotNavigation.Step(f with { DeltaMs = 11321 });
        var frame = f with { State = mid.State, Ship = mid.Ship, MotionTimeMs = 11321, Target = MeetingPlan.TargetAt(f, 11321) };
        var line = NavigationTrajectoryProjector.ProjectContact(frame);
        long ms = line.Leg!.Value.Ms;
        Assert.InRange(ms + 11321, 1, kind == "Match" ? 95200 : 57000);
        Assert.True(line.Points.Count > 80);
        var end = PilotNavigation.Step(frame with { DeltaMs = ms });
        Assert.Equal(FlightStatus.Completed, end.State.Status);
        Assert.Equal(end.Ship.X, line.Points[^1].X, 6);
        Assert.Equal(end.Ship.Y, line.Points[^1].Y, 6);
        Assert.Equal(kind == "Match" ? f.Target.SpeedKmS : f.Ship.SpeedKmS, end.Ship.SpeedKmS, 6);
    }

    [Fact]
    public void MeetingPreviewFollowsTheLockedTurnUntilTheOtherSideReopens()
    {
        // Snapshot 245, 25.7 s into acceleration. No exact right tangent exists
        // at this speed. The forecast must fly the remaining commitment first.
        var f = new FlightFrame(new("meet", "p", "engine",
            new(FlightModes.Intercept, InterceptKind: "Match", PilotSpeed: true), "t",
            Phase: "Closing", RemainingMs: 300, TurnLock: new(1, null, 4400)),
            new("p", -33354239.023536824, 337955.5826569233, 2.01044, 301.9961495968246),
            new("t", -33354095.693500124, 338017.5756290093, .6581401992273264, 46.88479879613355),
            .04, .04, 6, 4, 25700, 0);
        var line = NavigationTrajectoryProjector.ProjectContact(f);
        var turn = PilotNavigation.Step(f with { DeltaMs = 4000 });
        Assert.Equal(f.Ship.Direction + 16, turn.Ship.Direction, 6);
        Assert.Equal(turn.Ship.X, line.Points[8].X, 6);
        Assert.Equal(turn.Ship.Y, line.Points[8].Y, 6);
        var end = PilotNavigation.Step(f with { DeltaMs = line.Leg!.Value.Ms });
        Assert.Equal(FlightStatus.Completed, end.State.Status);
        Assert.Null(end.State.TurnLock);
        // Compare physical separation (0.1 mm), independent of coordinate rounding.
        Assert.InRange(ArrivalPlan.Range(end.Ship, line.Points[^1].X, line.Points[^1].Y), 0, 1e-7);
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
