using System.Diagnostics;
using DeepSpaceSaga.Client.UI.Controls;
using DeepSpaceSaga.Client.UI.Screens.GameSession;
using DeepSpaceSaga.Motion;
using DeepSpaceSaga.Contracts;
using SkiaSharp;

namespace DeepSpaceSaga.Client.Tests;

public sealed class NavigationSpeedPanelTests
{
    [Theory]
    [InlineData(1f)]
    [InlineData(1.5f)]
    public async Task CancelOnlySendsOneOrderForTheActiveApproach(float scale)
    {
        await using var f = new ManualManeuverInputTests.Fixture();
        var screen = f.Screen;
        screen.SetUiScale(scale);
        f.Render();
        var button = screen.CancelManeuverButton;
        Assert.False(button.IsEmpty);
        Assert.False(button.IntersectsWith(screen.ApproachToButton));
        Assert.False(button.IntersectsWith(screen.NavigationSnapshotButton));
        Assert.False(button.IntersectsWith(screen.MapToolbarRect));
        Assert.InRange(button.Bottom, 0, 1200 / scale);
        void Click()
        {
            screen.OnMouseDown(button.MidX * scale, button.MidY * scale);
            screen.OnMouseUp(button.MidX * scale, button.MidY * scale);
        }

        Assert.Equal(ButtonState.Disabled, screen.CancelManeuverState);
        Click();
        Assert.Empty(f.Commands);

        var contact = Assert.Single(screen.FrameEvidenceSnapshot!.Objects, o => o.ObjectId != f.Player.ObjectId);
        await f.Session.SendFlightAsync(f.Player.ObjectId, screen.PlayerEngineModuleId,
            new(FlightModes.Route, Points: [new(null, null, contact.ObjectId)], FinalMode: FlightFinal.Pass, PilotSpeed: true), out var id);
        f.Emit();
        f.Render();
        f.Commands.Clear();
        Assert.NotEqual(ButtonState.Disabled, screen.CancelManeuverState);
        Click();
        Assert.Equal(ButtonState.Disabled, screen.CancelManeuverState);
        Click();
        var cancel = Assert.Single(f.Commands).Flight!;
        Assert.Equal(FlightModes.Cancel, cancel.Mode);
        Assert.Equal(id, cancel.ExpectedId);
        f.Emit();
        f.Render();
        Assert.Equal(FlightStatus.Cancelled, screen.CurrentFlightCard.Active!.Status);
        Assert.Equal(ButtonState.Disabled, screen.CancelManeuverState);
        Click();
        Assert.Single(f.Commands);
    }

    [Theory]
    [InlineData(FlightStatus.Completed, "first")]
    [InlineData(FlightStatus.Failed, "first")]
    [InlineData(FlightStatus.Running, "second")]
    public async Task CancelDoesNotAffectAnOrderThatChangedBetweenRenderAndClick(FlightStatus status, string id)
    {
        await using var f = new ManualManeuverInputTests.Fixture();
        var screen = f.Screen;
        var world = screen.FrameEvidenceSnapshot!;
        var order = new FlightState("first", f.Player.ObjectId, screen.PlayerEngineModuleId, new(FlightModes.AlignTo, HeadingDeg: 90));
        f.Session.Buffer.Update(world with { Flight = order, SnapshotSequence = world.SnapshotSequence + 1 });
        f.Render();
        Assert.NotEqual(ButtonState.Disabled, screen.CancelManeuverState);
        f.Session.Buffer.Update(world with
        {
            Flight = order with { Id = id, Status = status }, SnapshotSequence = world.SnapshotSequence + 2
        });
        var button = screen.CancelManeuverButton;
        screen.OnMouseDown(button.MidX, button.MidY);
        screen.OnMouseUp(button.MidX, button.MidY);
        Assert.Empty(f.Commands);
        Assert.Equal(ButtonState.Disabled, screen.CancelManeuverState);
    }

    [Theory]
    [InlineData(0, 2.4)]
    [InlineData(1.8, 2.4)]
    [InlineData(4.2, 3.6)]
    public async Task SyncCapturesSelectedSpeedWithoutChangingCourseOrReplacingRoute(double targetKmS, double afterOneSecond)
    {
        await using var f = new ManualManeuverInputTests.Fixture();
        await f.Session.SendFlightAsync(f.Player.ObjectId, f.Screen.PlayerEngineModuleId,
            new(FlightModes.Route, Points: [new(10000, -8000)], FinalMode: FlightFinal.Pass, PilotSpeed: true), out var routeId);
        f.Emit();
        f.Commands.Clear();
        var world = f.Screen.FrameEvidenceSnapshot!;
        var contact = Assert.Single(world.Objects, o => o.ObjectId != world.PlayerShipObjectId);
        var buffer = f.Session.Buffer;
        buffer.Update(world with
        {
            SelectedObjectId = contact.ObjectId,
            Objects = [f.Player, contact with { SpeedKmS = targetKmS }]
        });
        var screen = new GameSessionScreen(buffer, new LinearMotionPredictor(), f.Session);
        using var bitmap = new SKBitmap(1920, 1200);
        using var canvas = new SKCanvas(bitmap);
        screen.Render(canvas, 1920, 1200);
        var sync = screen.SyncSpeedButton;
        screen.OnMouseDown(sync.MidX, sync.MidY);
        screen.OnMouseUp(sync.MidX, sync.MidY);
        var order = Assert.Single(f.Commands).Flight!;
        Assert.Equal(FlightModes.SetSpeed, order.Mode);
        Assert.Equal(targetKmS * 1000, order.SpeedMps);
        screen.Render(canvas, 1920, 1200);
        Assert.True(targetKmS < 3 ? screen.TargetSpeedFraction < screen.CurrentSpeedFraction : screen.TargetSpeedFraction > screen.CurrentSpeedFraction);
        // Later snapshots restore the contact's original 0.4 km/s. The ship keeps the speed ordered at click time.
        f.Emit();
        f.Emit(1000);
        Assert.Equal(afterOneSecond, f.Player.SpeedKmS, 6);
        Assert.Equal(targetKmS * 1000, screen.FrameEvidenceSnapshot!.Flight!.PilotTargetMps);
        f.Emit(6000);
        Assert.Equal(targetKmS, f.Player.SpeedKmS, 6);
        Assert.Equal(0, f.Player.Direction, 6);
        Assert.Equal(routeId, screen.FrameEvidenceSnapshot!.Flight!.Id);
        Assert.Equal(FlightStatus.Running, screen.FrameEvidenceSnapshot.Flight.Status);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("self")]
    [InlineData("unknown")]
    [InlineData("destroyed")]
    [InlineData("too-fast")]
    public async Task SyncRequiresAnObservedReachableContact(string? selection)
    {
        await using var f = new ManualManeuverInputTests.Fixture();
        var world = f.Screen.FrameEvidenceSnapshot!;
        var contact = Assert.Single(world.Objects, o => o.ObjectId != world.PlayerShipObjectId);
        var buffer = f.Session.Buffer;
        buffer.Update(world with
        {
            SelectedObjectId = selection switch { null => null, "self" => f.Player.ObjectId, _ => contact.ObjectId },
            Objects = [f.Player, contact with
            {
                IsDestroyed = selection == "destroyed",
                RenderObjectType = selection == "unknown" ? SpaceObjectType.UnknownSpaceObject : contact.RenderObjectType,
                SpeedKmS = selection == "too-fast" ? 6 : contact.SpeedKmS
            }]
        });
        var screen = new GameSessionScreen(buffer, new LinearMotionPredictor(), f.Session);
        using var bitmap = new SKBitmap(1280, 720);
        using var canvas = new SKCanvas(bitmap);
        screen.Render(canvas, 1280, 720);
        var sync = screen.SyncSpeedButton;
        Assert.False(sync.IsEmpty);
        screen.OnMouseDown(sync.MidX, sync.MidY);
        screen.OnMouseUp(sync.MidX, sync.MidY);
        Assert.Empty(f.Commands);
    }

    [Fact]
    public async Task HoldIsInactiveAtCruiseAndWhenTheRequestedSpeedIsReached()
    {
        await using var f = new ManualManeuverInputTests.Fixture();
        var screen = f.Screen;
        void Click(SKRect button)
        {
            screen.OnMouseDown(button.MidX, button.MidY);
            screen.OnMouseUp(button.MidX, button.MidY);
        }

        Click(screen.HoldSpeedButton);
        Assert.Empty(f.Commands);
        var dial = screen.SpeedDial;
        screen.OnMouseDown(dial.MidX, dial.Top + 4);
        screen.OnMouseUp(dial.MidX, dial.Top + 4);
        f.Emit();
        f.Emit(2000);
        f.Render();
        Assert.Equal(2.5, f.Player.SpeedKmS);
        Assert.Equal(screen.TargetSpeedFraction, screen.CurrentSpeedFraction);
        Click(screen.HoldSpeedButton);
        Assert.Single(f.Commands);
    }

    [Theory]
    [InlineData(true, false, 3075)]
    [InlineData(false, false, 2925)]
    [InlineData(true, true, 3075)]
    [InlineData(false, true, 2925)]
    public async Task HoldCapturesDisplayedSpeedBetweenSnapshots(bool accelerating, bool onRoute, int expectedMps)
    {
        long ticks = 0;
        var buffer = new SnapshotBuffer(() => ticks);
        await using var f = new ManualManeuverInputTests.Fixture(buffer);
        var screen = f.Screen;
        string? routeId = null;
        if (onRoute)
        {
            await f.Session.SendFlightAsync(f.Player.ObjectId, screen.PlayerEngineModuleId,
                new(FlightModes.Route, Points: [new(10000, -8000)], FinalMode: FlightFinal.Pass, PilotSpeed: true), out routeId);
            f.Emit();
            f.Render();
        }
        void Click(SKRect rect)
        {
            screen.OnMouseDown(rect.MidX, rect.MidY);
            screen.OnMouseUp(rect.MidX, rect.MidY);
        }

        Click(accelerating ? screen.FullSpeedButton : screen.StopButton);
        f.Emit();
        f.Commands.Clear();
        buffer.CurrentSpeed = SimulationSpeed.Speed1;
        ticks += Stopwatch.Frequency / 2;
        f.Render();
        Assert.Equal(3, f.Player.SpeedKmS);
        Assert.NotEqual(screen.CurrentSpeedFraction, screen.TargetSpeedFraction);
        Click(screen.HoldSpeedButton);
        f.Render();
        Assert.Equal(screen.CurrentSpeedFraction, screen.TargetSpeedFraction, 3);
        Click(screen.HoldSpeedButton);
        var request = Assert.Single(f.Commands).Flight!;
        Assert.Equal(FlightModes.SetSpeed, request.Mode);
        Assert.Equal(expectedMps, request.SpeedMps!.Value, 6);
        f.Emit(125);
        f.Emit(3000);
        Assert.Equal(expectedMps, f.Player.SpeedKmS * 1000, 6);
        if (onRoute)
        {
            Assert.Equal(routeId, screen.FrameEvidenceSnapshot!.Flight!.Id);
            Assert.Equal(FlightStatus.Running, screen.FrameEvidenceSnapshot.Flight.Status);
        }
    }

    [Theory]
    [InlineData(1520)]
    [InlineData(1480)]
    public void CurrentMarkerFollowsMotionBetweenSnapshotsAndFreezesOnPause(int targetMps)
    {
        long ticks = 0;
        var buffer = new SnapshotBuffer(() => ticks);
        var ship = new ObjectMotionSnapshot("p", 0, 0, 1.5, 0, RenderObjectType: SpaceObjectType.PlayerShip);
        buffer.Update(new AuthoritativeSnapshot(1, 0, SimulationSpeed.Speed1, [ship], "p",
            InstalledModules: [new("engine", "module.engine.basic", "motor", 0,
                [ShipEngineCommandTypes.FlightOrder], PowerState: "On", StructurePoints: 100, EngineMotion: new(6, .04, 4))],
            Flight: new("flight", "p", "engine", new(FlightModes.SetSpeed, SpeedMps: targetMps))));
        var screen = new GameSessionScreen(buffer, new LinearMotionPredictor());
        using var bitmap = new SKBitmap(1280, 720);
        using var canvas = new SKCanvas(bitmap);
        screen.Render(canvas, 1280, 720);
        double start = screen.CurrentSpeedFraction, target = screen.TargetSpeedFraction;
        Assert.True(targetMps > 1500 ? target > start : target < start);

        void AdvanceHalfSecond(float fraction)
        {
            ticks += Stopwatch.Frequency / 2;
            screen.Render(canvas, 1280, 720);
            Assert.Equal(target, screen.TargetSpeedFraction);
            Assert.Equal(start + (target - start) * fraction, screen.CurrentSpeedFraction, 3);
        }

        AdvanceHalfSecond(.25f); // 5 m/s at ×1
        buffer.CurrentSpeed = SimulationSpeed.Speed0;
        AdvanceHalfSecond(.25f);
        buffer.CurrentSpeed = SimulationSpeed.Speed2; // ×5 reaches the target within this frame
        AdvanceHalfSecond(1);
        AdvanceHalfSecond(1);
    }

    [Theory]
    [InlineData(1f)]
    [InlineData(1.5f)]
    public async Task DialShowsBothSpeedsThroughBraking(float scale)
    {
        await using var f = new ManualManeuverInputTests.Fixture();
        var screen = f.Screen;
        screen.SetUiScale(scale);
        f.Render();
        var dial = screen.SpeedDial;
        Assert.True(dial.Width > screen.StopButton.Width);
        Assert.Equal(dial.Width, dial.Height, 3);
        var sync = screen.SyncSpeedButton;
        Assert.True(screen.StopButton.Right < sync.Left && sync.Right < screen.FullSpeedButton.Left);
        Assert.Equal(screen.StopButton.Size, sync.Size);
        Assert.Equal(screen.FullSpeedButton.Size, sync.Size);
        Assert.Equal(screen.StopButton.Top, sync.Top);
        Assert.Equal(screen.FullSpeedButton.Top, sync.Top);
        Assert.True(dial.Right < screen.StopButton.Left);
        Assert.True(screen.FullSpeedButton.Right < screen.HoldSpeedButton.Left);
        Assert.Equal(sync.Top, screen.HoldSpeedButton.Top);
        Assert.False(screen.SyncSpeedButton.IntersectsWith(screen.LastMechanicsPanelRect));
        Assert.False(screen.SyncSpeedButton.IntersectsWith(screen.MapToolbarRect));
        Assert.Equal(screen.NavigationBounds.MidY, dial.MidY, 3);
        Assert.False(screen.HoldSpeedButton.IntersectsWith(screen.MapToolbarRect));
        Assert.Equal(screen.NavigationBounds.MidX, (dial.MidX + screen.CourseDial.MidX) / 2, 3);
        double initial = screen.CurrentSpeedFraction;
        Assert.Equal(initial, screen.TargetSpeedFraction);
        Assert.False(dial.IntersectsWith(screen.MapToolbarRect));
        Assert.False(dial.IntersectsWith(screen.LastMechanicsPanelRect));
        var focus = (screen.CameraFocusX, screen.CameraFocusY);
        screen.OnMouseDown(dial.Left * scale, dial.MidY * scale);
        screen.OnMouseMove(dial.MidX * scale, (dial.Top - 12) * scale);
        f.Render();
        Assert.Empty(f.Commands);
        Assert.Equal(0.5, screen.TargetSpeedFraction, 6);
        Assert.Equal(initial, screen.CurrentSpeedFraction);
        Assert.Equal(focus, (screen.CameraFocusX, screen.CameraFocusY));
        screen.OnMouseUp(dial.MidX * scale, (dial.Top - 12) * scale);
        var request = Assert.Single(f.Commands).Flight!;
        Assert.Equal(FlightModes.SetSpeed, request.Mode);
        Assert.Equal(2500, request.SpeedMps!.Value, 3);
        f.Render();
        Assert.Equal(dial, screen.SpeedDial);
        Assert.Equal(0.5, screen.TargetSpeedFraction, 6);
        Assert.Equal(initial, screen.CurrentSpeedFraction);
        f.Emit();
        f.Emit(400);
        f.Render();
        Assert.Equal(0.5, screen.TargetSpeedFraction, 6);
        Assert.True(screen.CurrentSpeedFraction > screen.TargetSpeedFraction && screen.CurrentSpeedFraction < initial);
        f.Emit(2000);
        f.Render();
        Assert.Equal(dial, screen.SpeedDial);
        Assert.Equal(screen.CurrentSpeedFraction, screen.TargetSpeedFraction, 3);
        Assert.Equal(0.5, screen.CurrentSpeedFraction, 6);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task SpeedButtonsDisableOnlyAtTheirOwnLimit(bool full)
    {
        await using var f = new ManualManeuverInputTests.Fixture();
        var screen = f.Screen;
        void Click(SKRect r)
        {
            screen.OnMouseDown(r.MidX, r.MidY);
            screen.OnMouseUp(r.MidX, r.MidY);
        }
        Click(full ? screen.FullSpeedButton : screen.StopButton);
        Assert.Equal(full ? 5000 : 0, Assert.Single(f.Commands).Flight!.SpeedMps);
        f.Render();
        Assert.True(full ? screen.TargetSpeedFraction > screen.CurrentSpeedFraction : screen.TargetSpeedFraction < screen.CurrentSpeedFraction);
        f.Emit(); // Accept the command before advancing motion time.
        f.Emit(20000);
        f.Render();
        Assert.Equal(full ? 5 : 0, f.Player.SpeedKmS);
        f.Commands.Clear();
        Click(full ? screen.FullSpeedButton : screen.StopButton);
        Click(screen.HoldSpeedButton);
        Assert.Empty(f.Commands);
        Click(full ? screen.StopButton : screen.FullSpeedButton);
        Assert.Equal(full ? 0 : 5000, Assert.Single(f.Commands).Flight!.SpeedMps);
    }

    [Theory]
    [InlineData(-1, 1, 0)]
    [InlineData(-1, -1, 1.0 / 3)]
    [InlineData(0, -1, .5)]
    [InlineData(1, -1, 2.0 / 3)]
    [InlineData(1, 1, 1)]
    public async Task SpeedDialMapsArcToInstalledEngineRange(int dx, int dy, double fraction)
    {
        await using var f = new ManualManeuverInputTests.Fixture();
        var screen = f.Screen;
        var dial = screen.SpeedDial;
        float x = dial.MidX + dx * dial.Width / 4, y = dial.MidY + dy * dial.Height / 4;
        screen.OnMouseDown(x, y);
        f.Render();
        Assert.Empty(f.Commands);
        Assert.Equal(fraction, screen.TargetSpeedFraction, 6);
        Assert.Equal(.6, screen.CurrentSpeedFraction, 6);
        Assert.Equal(screen.CurrentCourseDegrees, screen.TargetCourseDegrees);
        screen.OnMouseUp(x, y);
        var order = Assert.Single(f.Commands).Flight!;
        Assert.Equal(FlightModes.SetSpeed, order.Mode);
        Assert.Equal(fraction * 5000, order.SpeedMps!.Value, 6);
        Assert.Null(order.HeadingDeg);
    }

    [Fact]
    public async Task SpeedDialCentreIsInertAndDraggingIntoGapSelectsMaximum()
    {
        await using var f = new ManualManeuverInputTests.Fixture();
        var screen = f.Screen;
        var dial = screen.SpeedDial;
        screen.OnMouseDown(dial.MidX, dial.MidY);
        screen.OnMouseUp(dial.MidX, dial.MidY);
        Assert.Empty(f.Commands);
        screen.OnMouseDown(dial.MidX, dial.Top + 4);
        screen.OnMouseMove(dial.MidX, dial.Bottom - 4);
        f.Render();
        Assert.Equal(1, screen.TargetSpeedFraction);
        Assert.Empty(f.Commands);
        screen.OnMouseUp(dial.MidX, dial.Bottom - 4);
        Assert.Equal(5000, Assert.Single(f.Commands).Flight!.SpeedMps);
    }

    [Theory]
    [InlineData(-39)]
    [InlineData(0)]
    [InlineData(39)]
    public async Task EntireGapBetweenMinAndMaxSelectsFullSpeed(int offset)
    {
        await using var f = new ManualManeuverInputTests.Fixture();
        var dial = f.Screen.SpeedDial;
        float unit = dial.Width / 164;
        float x = dial.MidX + offset * unit, y = dial.MidY + 40 * unit;
        f.Screen.OnMouseDown(x, y);
        f.Render();
        Assert.Equal(1, f.Screen.TargetSpeedFraction);
        f.Screen.OnMouseUp(x, y);
        Assert.Equal(5000, Assert.Single(f.Commands).Flight!.SpeedMps);
    }

    [Fact]
    public async Task InterruptedDragDoesNotSendSpeed()
    {
        await using var f = new ManualManeuverInputTests.Fixture();
        var screen = f.Screen;
        var dial = screen.SpeedDial;
        screen.OnMouseDown(dial.Left, dial.MidY);
        f.Render();
        Assert.True(screen.TargetSpeedFraction < screen.CurrentSpeedFraction);
        screen.OnInputReset();
        screen.OnMouseUp(0, 0);
        f.Render();
        Assert.Equal(dial, screen.SpeedDial);
        Assert.Equal(screen.CurrentSpeedFraction, screen.TargetSpeedFraction);
        Assert.Empty(f.Commands);
    }

    [Fact]
    public void ActiveRouteShowsPilotTargetSeparatelyFromActualSpeed()
    {
        var ship = new ObjectMotionSnapshot("p", 0, 0, 1.5, 0, RenderObjectType: SpaceObjectType.PlayerShip);
        var request = new FlightRequest(FlightModes.Route, Points: [new(250, -500)], FinalMode: FlightFinal.Pass, PilotSpeed: true);
        var route = RoutePlan.Select(new("flight", "p", "engine", request), 0) with { PilotTargetMps = 4500 };
        var buffer = new SnapshotBuffer();
        buffer.Update(new AuthoritativeSnapshot(1, 0, SimulationSpeed.Speed0, [ship], "p",
            InstalledModules: [new("engine", "module.engine.drive", "motor", 0,
                [ShipEngineCommandTypes.FlightOrder], PowerState: "On", StructurePoints: 100, EngineMotion: new(6, .4, 4))],
            Flight: route));
        var screen = new GameSessionScreen(buffer, new LinearMotionPredictor());
        using var bitmap = new SKBitmap(1280, 720);
        using var canvas = new SKCanvas(bitmap);
        screen.Render(canvas, 1280, 720);
        Assert.True(screen.CurrentSpeedFraction < 0.5);
        Assert.True(screen.TargetSpeedFraction > 0.5);
        Assert.Equal(0.5, (screen.CurrentSpeedFraction + screen.TargetSpeedFraction) / 2, 3);
    }
}
