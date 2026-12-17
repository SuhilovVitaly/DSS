using DeepSpaceSaga.Client.UI.Controls;
using DeepSpaceSaga.Contracts;
using SkiaSharp;

namespace DeepSpaceSaga.Client.UI.Screens.GameSession;

public sealed partial class GameSessionScreen
{
    internal SKRect FullSpeedButton { get; private set; }
    internal SKRect FineSpeedButton { get; private set; }
    internal SKRect StopButton { get; private set; }
    internal bool FineSpeedOpen { get; private set; }
    private bool _draggingSpeed;
    private const float SliderInset = 9;

    private bool NavigationSpeedHit(float x, float y) =>
        FullSpeedButton.Contains(x, y) || FineSpeedButton.Contains(x, y) || StopButton.Contains(x, y);

    private void CloseFineSpeed()
    {
        FineSpeedOpen = _draggingSpeed = false;
    }

    private double SliderFraction(float x) =>
        Math.Clamp((x - FineSpeedButton.Left - SliderInset) / (FineSpeedButton.Width - 2 * SliderInset), 0, 1);

    private bool NavigationSpeedDown(float x, float y)
    {
        if (_draggingSpeed) return true;
        if (!NavigationSpeedHit(x, y))
        {
            CloseFineSpeed();
            return false;
        }
        if (!TryNavigationSpeed(out var speed, out var maximum) || _flightCard.Pending != null) return true;
        _angleInput = _speedInput = null;
        if (FineSpeedButton.Contains(x, y))
        {
            _draggingSpeed = FineSpeedOpen;
            FineSpeedOpen = true;
            _uiMouseX = x;
            return true;
        }
        bool full = FullSpeedButton.Contains(x, y);
        if (full ? speed < maximum : speed > 0)
        {
            CloseFineSpeed();
            SubmitFlight(SpeedPreset(full ? 4 : 0, maximum));
        }
        return true;
    }

    private void ReleaseNavigationSpeed(float x)
    {
        if (!_draggingSpeed) return;
        CloseFineSpeed();
        if (TryNavigationSpeed(out _, out var maximum) && _flightCard.Pending == null)
            SubmitFlight(new(FlightModes.SetSpeed, SpeedMps: maximum * 1000 * SliderFraction(x)));
    }

    private bool TryNavigationSpeed(out double speed, out double maximum)
    {
        speed = maximum = 0;
        if (_speedStrip.IsEmpty || _buffer.Presented?.Snapshot is not { ActiveDialogue: null } world ||
            PanelEngine?.EngineMotion is not { MaxSpeedKmS: > 0 } motor || !ManeuverEngineReady(PanelEngine) ||
            FindPlayerShipMotion(world) is not { IsDocked: false, IsDestroyed: false } ship) return false;
        speed = ship.SpeedKmS;
        maximum = motor.MaxSpeedKmS;
        return true;
    }

    private void DrawNavigationSpeed(SKCanvas canvas)
    {
        if (!TryNavigationSpeed(out var speed, out var maximum))
        {
            CloseFineSpeed();
            FullSpeedButton = FineSpeedButton = StopButton = SKRect.Empty;
            return;
        }

        // Keep the arrows fixed when the slider opens. The map toolbar may occupy
        // the centre on narrow viewports, so use the nearest free bottom space.
        const float size = 52, fineHeight = 20, gap = 6;
        float left = _panelVisible ? _lastPanelRect.Right + PanelMargin : PanelMargin;
        float right = Math.Min(_mapToolbarRect.Left, _lastScalePanelRect.Left) - PanelMargin;
        float bottom = _uiViewportH - PanelMargin;
        float button = size;
        if (right - size < _commandsPanel.BodyRect.Right + PanelMargin)
            button = Math.Clamp((bottom - _commandsPanel.BodyRect.Bottom - fineHeight - 2 * gap - PanelMargin) / 2, 32, size);
        float middle = Math.Min(_uiViewportW / 2, right - button / 2);
        float width = FineSpeedOpen ? Math.Max(button, Math.Min(182, right - left)) : button;
        float trackLeft = Math.Min(middle - width / 2, right - width);
        StopButton = SKRect.Create(middle - button / 2, bottom - button, button, button);
        FineSpeedButton = SKRect.Create(trackLeft, StopButton.Top - gap - fineHeight, width, fineHeight);
        FullSpeedButton = SKRect.Create(StopButton.Left, FineSpeedButton.Top - gap - button, button, button);

        using var paint = new SKPaint
        {
            IsAntialias = true, StrokeCap = SKStrokeCap.Round,
            Style = SKPaintStyle.Stroke, StrokeWidth = 2
        };
        void Button(SKRect rect, bool enabled)
        {
            var state = !enabled ? ButtonState.Disabled :
                rect.Contains(_uiMouseX, _uiMouseY) ? ButtonState.Hovered : ButtonState.Normal;
            TabletopStyle.Button(canvas, rect, state);
            paint.Color = TabletopStyle.ButtonInk(state);
        }

        void Arrow(SKRect r, int direction, bool enabled)
        {
            Button(r, enabled);
            float x = r.MidX, y = r.MidY, u = r.Width / 14;
            float tip = y + direction * 2.2f * u;
            float bar = y + direction * 3.4f * u;
            canvas.DrawLine(x - 3.5f * u, bar, x + 3.5f * u, bar, paint);
            canvas.DrawLine(x, y - direction * 3 * u, x, tip, paint);
            canvas.DrawLine(x - 2 * u, tip - direction * 2 * u, x, tip, paint);
            canvas.DrawLine(x + 2 * u, tip - direction * 2 * u, x, tip, paint);
        }

        bool ready = _flightCard.Pending == null;
        Arrow(FullSpeedButton, -1, ready && speed < maximum);
        Arrow(StopButton, 1, ready && speed > 0);
        var r = FineSpeedButton;
        if (!FineSpeedOpen)
        {
            Button(r, ready);
            canvas.DrawLine(r.MidX - 5, r.MidY, r.MidX + 5, r.MidY, paint);
            canvas.DrawLine(r.MidX, r.MidY - 5, r.MidX, r.MidY + 5, paint);
            return;
        }
        TabletopStyle.Field(canvas, r, focused: _draggingSpeed || r.Contains(_uiMouseX, _uiMouseY), enabled: ready);
        paint.Color = TabletopStyle.Secondary;
        double fraction = _draggingSpeed ? SliderFraction(_uiMouseX) : Math.Clamp(speed / maximum, 0, 1);
        float marker = r.Left + SliderInset + (float)fraction * (r.Width - 2 * SliderInset);
        canvas.DrawLine(r.Left + SliderInset, r.MidY, r.Right - SliderInset, r.MidY, paint);
        using var triangle = new SKPath();
        triangle.MoveTo(marker, r.MidY - 5);
        triangle.LineTo(marker + 5, r.MidY + 4);
        triangle.LineTo(marker - 5, r.MidY + 4);
        triangle.Close();
        paint.Style = SKPaintStyle.Fill;
        paint.Color = TabletopStyle.Gold;
        canvas.DrawPath(triangle, paint);
    }
}
