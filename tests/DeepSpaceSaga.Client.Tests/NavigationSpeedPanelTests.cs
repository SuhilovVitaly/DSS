using System.Diagnostics;
using DeepSpaceSaga.Client.UI.Screens.GameSession;
using DeepSpaceSaga.Motion;
using DeepSpaceSaga.Contracts;
using SkiaSharp;

namespace DeepSpaceSaga.Client.Tests;

public sealed class NavigationSpeedPanelTests
{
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
        Assert.NotEqual(screen.CurrentSpeedX, screen.TargetSpeedX);
        Click(screen.HoldSpeedButton);
        f.Render();
        Assert.Equal(screen.CurrentSpeedX, screen.TargetSpeedX, 3);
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
        float start = screen.CurrentSpeedX, target = screen.TargetSpeedX;
        Assert.True(targetMps > 1500 ? target > start : target < start);

        void AdvanceHalfSecond(float fraction)
        {
            ticks += Stopwatch.Frequency / 2;
            screen.Render(canvas, 1280, 720);
            Assert.Equal(target, screen.TargetSpeedX);
            Assert.Equal(start + (target - start) * fraction, screen.CurrentSpeedX, 3);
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
    public async Task SliderStaysOpenAndShowsBothSpeedsThroughBraking(float scale)
    {
        await using var f = new ManualManeuverInputTests.Fixture();
        var screen = f.Screen;
        screen.SetUiScale(scale);
        f.Render();
        var slider = screen.SpeedSlider;
        Assert.True(slider.Width > screen.StopButton.Width);
        Assert.Equal(screen.StopButton.MidX, slider.MidX);
        Assert.True(screen.FullSpeedButton.Bottom < slider.Top && slider.Bottom < screen.HoldSpeedButton.Top);
        Assert.True(screen.HoldSpeedButton.Bottom < screen.StopButton.Top);
        Assert.Equal(slider.MidX, screen.HoldSpeedButton.MidX);
        Assert.False(screen.HoldSpeedButton.IntersectsWith(screen.MapToolbarRect));
        if (scale == 1) Assert.Equal(960, slider.MidX);
        float initialX = screen.CurrentSpeedX;
        Assert.Equal(initialX, screen.TargetSpeedX);
        Assert.False(slider.IntersectsWith(screen.MapToolbarRect));
        Assert.False(slider.IntersectsWith(screen.LastMechanicsPanelRect));
        var focus = (screen.CameraFocusX, screen.CameraFocusY);
        screen.OnMouseDown(slider.Left * scale, slider.MidY * scale);
        screen.OnMouseMove(slider.MidX * scale, slider.Bottom * scale);
        f.Render();
        Assert.Empty(f.Commands);
        Assert.Equal(slider.MidX, screen.TargetSpeedX, 3);
        Assert.Equal(initialX, screen.CurrentSpeedX);
        Assert.Equal(focus, (screen.CameraFocusX, screen.CameraFocusY));
        screen.OnMouseUp(slider.MidX * scale, slider.Bottom * scale);
        var request = Assert.Single(f.Commands).Flight!;
        Assert.Equal(FlightModes.SetSpeed, request.Mode);
        Assert.Equal(2500, request.SpeedMps!.Value, 3);
        f.Render();
        Assert.Equal(slider, screen.SpeedSlider);
        Assert.Equal(slider.MidX, screen.TargetSpeedX, 3);
        Assert.Equal(initialX, screen.CurrentSpeedX);
        f.Emit();
        f.Emit(400);
        f.Render();
        Assert.Equal(slider.MidX, screen.TargetSpeedX, 3);
        Assert.True(screen.CurrentSpeedX > screen.TargetSpeedX && screen.CurrentSpeedX < initialX);
        f.Emit(2000);
        f.Render();
        Assert.Equal(slider, screen.SpeedSlider);
        Assert.Equal(screen.CurrentSpeedX, screen.TargetSpeedX, 3);
        Assert.Equal(slider.MidX, screen.CurrentSpeedX, 3);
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
        Assert.True(full ? screen.TargetSpeedX > screen.CurrentSpeedX : screen.TargetSpeedX < screen.CurrentSpeedX);
        f.Emit(); // Accept the command before advancing motion time.
        f.Emit(20000);
        f.Render();
        Assert.Equal(full ? 5 : 0, f.Player.SpeedKmS);
        f.Commands.Clear();
        Click(full ? screen.FullSpeedButton : screen.StopButton);
        Assert.Empty(f.Commands);
        Click(full ? screen.StopButton : screen.FullSpeedButton);
        Assert.Equal(full ? 0 : 5000, Assert.Single(f.Commands).Flight!.SpeedMps);
    }

    [Fact]
    public async Task InterruptedDragDoesNotSendSpeed()
    {
        await using var f = new ManualManeuverInputTests.Fixture();
        var screen = f.Screen;
        var slider = screen.SpeedSlider;
        screen.OnMouseDown(slider.Left, slider.MidY);
        f.Render();
        Assert.True(screen.TargetSpeedX < screen.CurrentSpeedX);
        screen.OnInputReset();
        screen.OnMouseUp(0, 0);
        f.Render();
        Assert.Equal(slider, screen.SpeedSlider);
        Assert.Equal(screen.CurrentSpeedX, screen.TargetSpeedX);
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
        Assert.True(screen.CurrentSpeedX < screen.SpeedSlider.MidX);
        Assert.True(screen.TargetSpeedX > screen.SpeedSlider.MidX);
        Assert.Equal(screen.SpeedSlider.MidX, (screen.CurrentSpeedX + screen.TargetSpeedX) / 2, 3);
    }
}
