using System.Diagnostics;
using DeepSpaceSaga.Client.UI.Screens.GameSession;
using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Motion;
using SkiaSharp;
using Fixture = DeepSpaceSaga.Client.Tests.ManualManeuverInputTests.Fixture;

namespace DeepSpaceSaga.Client.Tests;

public sealed class NavigationCoursePanelTests
{
    private static void Click(GameSessionScreen screen, SKRect rect, float scale = 1)
    {
        screen.OnMouseDown(rect.MidX * scale, rect.MidY * scale);
        screen.OnMouseUp(rect.MidX * scale, rect.MidY * scale);
    }

    [Theory]
    [InlineData(1f)]
    [InlineData(1.5f)]
    public async Task AdjacentScalesDoNotOverlapAndOnlyTheDraggedAxisChanges(float scale)
    {
        await using var f = new Fixture();
        var screen = f.Screen;
        screen.SetUiScale(scale);
        f.Render();
        var dial = screen.CourseDial;
        Assert.False(dial.IsEmpty);
        Assert.Equal(dial.Width, dial.Height, 3);
        Assert.False(screen.CourseDialHit(dial.Left, dial.Top));
        Assert.False(screen.SpeedDial.IntersectsWith(screen.CommandsPanel.BodyRect));
        Assert.False(screen.SpeedDial.IntersectsWith(screen.LastPanelRect));
        Assert.True(screen.SpeedDial.Right < dial.Left);
        Assert.Equal(screen.SpeedDial.Width, dial.Width, 3);
        Assert.Equal(screen.SpeedDial.MidY, dial.MidY, 3);
        var sync = screen.SyncCourseButton;
        Assert.True(screen.TurnLeftButton.Right < sync.Left && sync.Right < screen.TurnRightButton.Left);
        Assert.Equal(screen.TurnLeftButton.Size, sync.Size);
        Assert.Equal(screen.TurnRightButton.Size, sync.Size);
        Assert.Equal(screen.TurnLeftButton.Top, sync.Top);
        Assert.Equal(screen.TurnRightButton.Top, sync.Top);
        Assert.True(screen.TurnRightButton.Right < screen.HoldCourseButton.Left);
        Assert.Equal(sync.Top, screen.HoldCourseButton.Top);
        Assert.True(screen.HoldCourseButton.Right < dial.Left);
        foreach (var rect in new[] { dial, screen.TurnLeftButton, screen.TurnRightButton, screen.HoldCourseButton, screen.SyncCourseButton })
        {
            Assert.False(rect.IntersectsWith(screen.CommandsPanel.BodyRect));
            Assert.False(rect.IntersectsWith(screen.MapToolbarRect));
            Assert.False(rect.IntersectsWith(screen.LastMechanicsPanelRect));
        }
        Click(screen, screen.HoldCourseButton, scale);
        Click(screen, screen.SyncCourseButton, scale);
        Assert.Empty(f.Commands);
        screen.OnMouseDown((dial.Left + 2) * scale, dial.MidY * scale);
        screen.OnMouseMove(dial.MidX * scale, (dial.Bottom + 12) * scale);
        f.Render();
        Assert.Empty(f.Commands);
        Assert.Equal(180, screen.TargetCourseDegrees, 3);
        Assert.Equal(screen.CurrentSpeedFraction, screen.TargetSpeedFraction);
        screen.OnInputReset();
        screen.OnMouseUp(0, 0);
        Assert.Empty(f.Commands);
        Click(screen, dial, scale);
        Assert.Empty(f.Commands);
        screen.OnMouseDown(dial.MidX * scale, (dial.Top + 3) * scale);
        screen.OnMouseUp(dial.MidX * scale, (dial.Bottom + 12) * scale);
        var flight = Assert.Single(f.Commands).Flight!;
        Assert.Equal(FlightModes.AlignTo, flight.Mode);
        Assert.Equal(180, flight.HeadingDeg!.Value, 3);
        Assert.Null(flight.SpeedMps);
    }

    [Theory]
    [InlineData(0, -1, 0)]
    [InlineData(1, 0, 90)]
    [InlineData(0, 1, 180)]
    [InlineData(-1, 0, 270)]
    [InlineData(1, -1, 45)]
    [InlineData(-1, -1, 315)]
    public async Task DialClickUsesClockwiseMapBearing(int dx, int dy, double heading)
    {
        await using var f = new Fixture();
        var screen = f.Screen;
        var dial = screen.CourseDial;
        float x = dial.MidX + dx * dial.Width / 4, y = dial.MidY + dy * dial.Height / 4;
        screen.OnMouseDown(x, y);
        f.Render();
        Assert.Empty(f.Commands);
        Assert.Equal(heading, screen.TargetCourseDegrees, 3);
        screen.OnMouseUp(x, y);
        Assert.Equal(heading, Assert.Single(f.Commands).Flight!.HeadingDeg!.Value, 3);
    }

    [Fact]
    public async Task DragAcrossNorthPreviewsThenCommitsOnlyTheFinalBearing()
    {
        await using var f = new Fixture();
        var screen = f.Screen;
        var dial = screen.CourseDial;
        var focus = (screen.CameraFocusX, screen.CameraFocusY);
        screen.OnMouseDown(dial.MidX - 1, dial.Top + 4);
        f.Render();
        Assert.InRange(screen.TargetCourseDegrees, 358, 360);
        screen.OnMouseMove(dial.MidX + 1, dial.Top + 4);
        f.Render();
        Assert.InRange(screen.TargetCourseDegrees, 0, 2);
        Assert.Empty(f.Commands);
        Assert.Equal(focus, (screen.CameraFocusX, screen.CameraFocusY));
        screen.OnMouseUp(dial.MidX + 1, dial.Top + 4);
        Assert.Equal(screen.TargetCourseDegrees, Assert.Single(f.Commands).Flight!.HeadingDeg);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task TapStepsAndLongPressTurnsUntilRelease(bool left)
    {
        await using var f = new Fixture();
        var screen = f.Screen;
        var rect = left ? screen.TurnLeftButton : screen.TurnRightButton;
        Click(screen, rect);
        Assert.Equal(left ? ShipEngineCommandTypes.TurnLeftStep : ShipEngineCommandTypes.TurnRightStep,
            Assert.Single(f.Commands).CommandType);
        screen.OnMouseDown(rect.MidX, rect.MidY);
        screen.UpdateAxisPress(Environment.TickCount64 + 250);
        Assert.Equal(ShipEngineCommandTypes.TurnHold, f.Commands[^1].CommandType);
        Assert.Equal(left ? TurnDirection.Left : TurnDirection.Right, f.Commands[^1].TurnDirection);
        Assert.True(f.Commands[^1].Active);
        screen.OnMouseUp(0, 0);
        Assert.False(f.Commands[^1].Active);
        Assert.Equal(3, f.Commands.Count);
    }

    [Fact]
    public async Task SyncCopiesHeadingOnceAndTurnsAcrossNorthAtEngineRate()
    {
        await using var f = new Fixture();
        var buffer = f.Session.Buffer;
        var world = f.Screen.FrameEvidenceSnapshot!;
        var contact = Assert.Single(world.Objects, o => o.ObjectId != f.Player.ObjectId);
        buffer.Update(world with
        {
            SelectedObjectId = contact.ObjectId,
            Objects = [f.Player, contact with { Direction = 10 }]
        });
        var screen = new GameSessionScreen(buffer, new LinearMotionPredictor(), f.Session);
        using var bitmap = new SKBitmap(1920, 1200);
        using var canvas = new SKCanvas(bitmap);
        await f.Session.SendFlightAsync(f.Player.ObjectId, screen.PlayerEngineModuleId,
            new(FlightModes.AlignTo, HeadingDeg: 350, PilotSpeed: true), out _);
        f.Emit();
        f.Emit(1000);
        Assert.Equal(350, f.Player.Direction, 6);
        f.Commands.Clear();
        var current = screen.FrameEvidenceSnapshot!;
        buffer.Update(current with { Objects = [f.Player, contact with { Direction = 10 }] });
        screen.Render(canvas, 1920, 1200);
        Click(screen, screen.SyncCourseButton);
        var command = Assert.Single(f.Commands);
        Assert.Equal(10, command.Flight!.HeadingDeg);
        Assert.Null(command.TargetObjectId);
        Assert.Null(command.Flight.SpeedMps);
        screen.Render(canvas, 1920, 1200);
        Assert.Equal(350, screen.CurrentCourseDegrees, 6);
        Assert.Equal(10, screen.TargetCourseDegrees, 6);
        Click(screen, screen.SyncCourseButton);
        Assert.Single(f.Commands);
        f.Emit();
        f.Emit(1250);
        Assert.Equal(355, f.Player.Direction, 6);
        f.Emit(2500);
        Assert.Equal(10, f.Player.Direction, 6);
        Assert.Equal(3, f.Player.SpeedKmS);
    }

    [Fact]
    public async Task HoldCapturesTheCurrentRenderedHeadingDuringATurn()
    {
        long ticks = 0;
        var buffer = new SnapshotBuffer(() => ticks);
        await using var f = new Fixture(buffer);
        var screen = f.Screen;
        await f.Session.SendFlightAsync(f.Player.ObjectId, screen.PlayerEngineModuleId,
            new(FlightModes.AlignTo, HeadingDeg: 90, PilotSpeed: true), out _);
        f.Emit();
        f.Commands.Clear();
        buffer.CurrentSpeed = SimulationSpeed.Speed1;
        ticks = Stopwatch.Frequency / 2;
        f.Render();
        Assert.Equal(2.5, screen.CurrentCourseDegrees, 6);
        Assert.Equal(90, screen.TargetCourseDegrees, 6);
        Click(screen, screen.HoldCourseButton);
        Assert.Equal(2.5, Assert.Single(f.Commands).Flight!.HeadingDeg!.Value, 6);
        f.Emit(125);
        f.Emit(3000);
        f.Render();
        Assert.Equal(2.5, f.Player.Direction, 6);
        Assert.Equal(3, f.Player.SpeedKmS);
        Click(screen, screen.HoldCourseButton);
        Assert.Single(f.Commands);
    }
}
