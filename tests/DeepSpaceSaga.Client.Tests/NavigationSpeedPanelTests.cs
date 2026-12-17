using DeepSpaceSaga.Contracts;
using SkiaSharp;

namespace DeepSpaceSaga.Client.Tests;

public sealed class NavigationSpeedPanelTests
{
    [Theory]
    [InlineData(1f)]
    [InlineData(1.5f)]
    public async Task SliderCommitsOnceOnReleaseAndCollapses(float scale)
    {
        await using var f = new ManualManeuverInputTests.Fixture();
        var screen = f.Screen;
        screen.SetUiScale(scale);
        f.Render();
        var compact = screen.FineSpeedButton;
        Assert.Equal(screen.FullSpeedButton.Width, compact.Width);
        Assert.Equal(screen.StopButton.MidX, compact.MidX);
        Assert.True(screen.FullSpeedButton.Bottom < compact.Top && compact.Bottom < screen.StopButton.Top);
        if (scale == 1) Assert.Equal(960, compact.MidX);
        screen.OnMouseDown(compact.MidX * scale, compact.MidY * scale);
        screen.OnMouseUp(compact.MidX * scale, compact.MidY * scale);
        f.Render();
        var slider = screen.FineSpeedButton;
        Assert.True(slider.Width > compact.Width);
        Assert.False(slider.IntersectsWith(screen.MapToolbarRect));
        Assert.False(slider.IntersectsWith(screen.LastMechanicsPanelRect));
        var focus = (screen.CameraFocusX, screen.CameraFocusY);
        screen.OnMouseDown(slider.Left * scale, slider.MidY * scale);
        screen.OnMouseMove(slider.MidX * scale, slider.Bottom * scale);
        f.Render();
        Assert.Empty(f.Commands);
        Assert.Equal(focus, (screen.CameraFocusX, screen.CameraFocusY));
        screen.OnMouseUp(slider.MidX * scale, slider.Bottom * scale);
        var request = Assert.Single(f.Commands).Flight!;
        Assert.Equal(FlightModes.SetSpeed, request.Mode);
        Assert.Equal(2500, request.SpeedMps!.Value, 3);
        f.Render();
        Assert.False(screen.FineSpeedOpen);
        Assert.Equal(compact, screen.FineSpeedButton);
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
        var button = screen.FineSpeedButton;
        screen.OnMouseDown(button.MidX, button.MidY);
        screen.OnMouseUp(button.MidX, button.MidY);
        f.Render();
        screen.OnMouseDown(button.MidX, button.MidY);
        screen.OnInputReset();
        screen.OnMouseUp(0, 0);
        Assert.False(screen.FineSpeedOpen);
        Assert.Empty(f.Commands);
    }
}
