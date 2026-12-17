using DeepSpaceSaga.Client.UI.Controls;
using DeepSpaceSaga.Contracts;
using SkiaSharp;

namespace DeepSpaceSaga.Client.UI.Screens.GameSession;

public sealed partial class GameSessionScreen
{
    internal SKRect FullSpeedButton { get; private set; }
    internal SKRect SpeedSlider { get; private set; }
    internal SKRect HoldSpeedButton { get; private set; }
    internal SKRect SyncSpeedButton { get; private set; }
    internal SKRect StopButton { get; private set; }
    internal float TargetSpeedX { get; private set; }
    internal float CurrentSpeedX { get; private set; }
    private enum NavigationDrag { None, Speed, Course }
    private NavigationDrag _navigationDrag;
    private const float SliderInset = 9;

    private bool NavigationPanelHit(float x, float y) =>
        CoursePanelHit(x, y) || FullSpeedButton.Contains(x, y) || SpeedSlider.Contains(x, y) ||
        HoldSpeedButton.Contains(x, y) || SyncSpeedButton.Contains(x, y) || StopButton.Contains(x, y);

    private static double SliderFraction(SKRect slider, float x) =>
        Math.Clamp((x - slider.Left - SliderInset) / (slider.Width - 2 * SliderInset), 0, 1);

    private bool NavigationPanelDown(float x, float y)
    {
        if (_navigationDrag != NavigationDrag.None) return true;
        if (!NavigationPanelHit(x, y)) return false;
        if (!TryNavigationSpeed(out var speed, out var maximum) || _flightCard.Pending != null) return true;
        if (CoursePanelHit(x, y))
        {
            CoursePanelDown(x, y);
            return true;
        }
        bool sync = SyncSpeedButton.Contains(x, y);
        if (sync || HoldSpeedButton.Contains(x, y))
        {
            double? target = sync ? SelectedSpeedKmS(maximum) : HoldSpeedKmS(speed, maximum);
            if (target == null) return true;
            _angleInput = _speedInput = null;
            ClearManualSpeedInput();
            // Capture the displayed speed once. The pilot's throttle leaves guidance intact.
            SubmitFlight(new(FlightModes.SetSpeed, SpeedMps: target.Value * 1000));
            return true;
        }
        _angleInput = _speedInput = null;
        if (SpeedSlider.Contains(x, y))
        {
            _navigationDrag = NavigationDrag.Speed;
            _uiMouseX = x;
            return true;
        }
        bool full = FullSpeedButton.Contains(x, y);
        if (full ? speed < maximum : speed > 0)
            SubmitFlight(SpeedPreset(full ? 4 : 0, maximum));
        return true;
    }

    private void ReleaseNavigationDrag(float x, float y)
    {
        var drag = _navigationDrag;
        _navigationDrag = NavigationDrag.None;
        if (drag == NavigationDrag.None || !TryNavigationSpeed(out _, out var maximum) || _flightCard.Pending != null) return;
        if (drag == NavigationDrag.Course)
        {
            if (DialHeading(x, y) is double angle) SetCourse(angle);
        }
        else SubmitFlight(new(FlightModes.SetSpeed, SpeedMps: maximum * 1000 * SliderFraction(SpeedSlider, x)));
    }

    private bool TryNavigationSpeed(out double speed, out double maximum)
    {
        speed = maximum = 0;
        if (_speedStrip.IsEmpty || _buffer.Presented?.Snapshot is not { ActiveDialogue: null } world ||
            PanelEngine?.EngineMotion is not { MaxSpeedKmS: > 0 } motor || !ManeuverEngineReady(PanelEngine) ||
            FindPlayerShipMotion(world) is not { IsDocked: false, IsDestroyed: false } ship) return false;
        // Use the map's frame prediction unless a newer snapshot arrived since rendering.
        speed = FindPlayerShip(_renderStates) is { } player && ReferenceEquals(player.Source, ship)
            ? player.Pose.SpeedKmS : ship.SpeedKmS;
        maximum = motor.MaxSpeedKmS;
        return true;
    }

    // Keep the pilot's selection visible while the command is in flight, then use the
    // accepted target for either a standalone speed order or an ongoing manoeuvre.
    private double TargetSpeedKmS(double speed, double maximum)
    {
        if (_navigationDrag == NavigationDrag.Speed) return SliderFraction(SpeedSlider, _uiMouseX) * maximum;
        double? targetMps = _flightCard.PendingSpeedMps ?? (_flightCard.Active switch
        {
            { Status: FlightStatus.Running, PilotTargetMps: double pilot } => pilot,
            { Status: FlightStatus.Running, Request.Mode: FlightModes.SetSpeed } order => order.Request.SpeedMps,
            _ => null
        });
        if (targetMps is double target) return Math.Clamp(target / 1000, 0, maximum);
        // Manual thrust has an implicit target even without a flight order.
        return FindPlayerShip(_renderStates)?.Source.SpeedHoldAccelerationKmS2 switch
        {
            > 0 => maximum,
            < 0 => 0,
            _ => speed
        };
    }

    private double? HoldSpeedKmS(double speed, double maximum) =>
        Math.Abs(TargetSpeedKmS(speed, maximum) - speed) > 1e-9 ? speed : null;

    private RenderMotion? SelectedNavigationMotion()
    {
        if (_selectedFieldId != null || _selectedPoiId != null || _buffer.Presented?.Snapshot is not { } world ||
            ObservedContact(world, _selectedObjectId) is not { } contact) return null;
        return FindRenderStateById(contact.ObjectId) is { } state && ReferenceEquals(state.Source, contact)
            ? state.Pose : new RenderMotion(contact);
    }

    private double? SelectedSpeedKmS(double maximum) =>
        SelectedNavigationMotion() is { SpeedKmS: >= 0 } motion && motion.SpeedKmS <= maximum ? motion.SpeedKmS : null;

    private ButtonState NavigationButtonState(SKRect rect, bool enabled) => !enabled ? ButtonState.Disabled :
        rect.Contains(_uiMouseX, _uiMouseY) ? ButtonState.Hovered : ButtonState.Normal;

    private void DrawNavigationPanels(SKCanvas canvas)
    {
        if (!TryNavigationSpeed(out var speed, out var maximum))
        {
            _navigationDrag = NavigationDrag.None;
            ClearCoursePanel();
            FullSpeedButton = SpeedSlider = HoldSpeedButton = SyncSpeedButton = StopButton = SKRect.Empty;
            return;
        }

        // Use two label rows when the map toolbar leaves a narrow gap.
        const float size = 52, gap = 6, actionHeight = 30;
        float left = _panelVisible ? _lastPanelRect.Right + PanelMargin : PanelMargin;
        float right = Math.Min(_mapToolbarRect.Left, _lastScalePanelRect.Left) - PanelMargin;
        float bottom = _uiViewportH - PanelMargin;
        float commandsRight = _commandsPanel.BodyRect.Right + PanelMargin;
        if (right - commandsRight >= 2 * 48 + gap)
            left = Math.Max(left, commandsRight);
        float width = Math.Clamp((right - left - gap) / 2, 48, 182);
        bool narrow = width < 130;
        float sliderHeight = narrow ? 58 : 44;
        float button = Math.Min(size, width);
        float middle = Math.Min(_uiViewportW / 2, right - width * 1.5f - gap);
        if (middle - width / 2 < commandsRight)
            button = Math.Clamp((bottom - _commandsPanel.BodyRect.Bottom - sliderHeight - 2 * actionHeight - 4 * gap - PanelMargin) / 2, 22, button);
        StopButton = SKRect.Create(middle - button / 2, bottom - button, button, button);
        SyncSpeedButton = SKRect.Create(middle - width / 2, StopButton.Top - gap - actionHeight, width, actionHeight);
        HoldSpeedButton = SKRect.Create(SyncSpeedButton.Left, SyncSpeedButton.Top - gap - actionHeight, width, actionHeight);
        SpeedSlider = SKRect.Create(HoldSpeedButton.Left, HoldSpeedButton.Top - gap - sliderHeight, width, sliderHeight);
        FullSpeedButton = SKRect.Create(StopButton.Left, SpeedSlider.Top - gap - button, button, button);

        using var paint = new SKPaint
        {
            IsAntialias = true, StrokeCap = SKStrokeCap.Round,
            Style = SKPaintStyle.Stroke, StrokeWidth = 2
        };
        void Arrow(SKRect r, int direction, bool enabled)
        {
            var state = NavigationButtonState(r, enabled);
            TabletopStyle.Button(canvas, r, state);
            paint.Color = TabletopStyle.ButtonInk(state);
            float x = r.MidX, y = r.MidY, u = r.Width / 14;
            float tip = y + direction * 2.2f * u;
            float bar = y + direction * 3.4f * u;
            canvas.DrawLine(x - 3.5f * u, bar, x + 3.5f * u, bar, paint);
            canvas.DrawLine(x, y - direction * 3 * u, x, tip, paint);
            canvas.DrawLine(x - 2 * u, tip - direction * 2 * u, x, tip, paint);
            canvas.DrawLine(x + 2 * u, tip - direction * 2 * u, x, tip, paint);
        }

        bool ready = _flightCard.Pending == null && _navigationDrag == NavigationDrag.None;
        Arrow(FullSpeedButton, -1, ready && speed < maximum);
        Arrow(StopButton, 1, ready && speed > 0);
        MenuStyle.DrawButton(canvas, HoldSpeedButton, narrow ? "=" : FlightText("FreezeSpeed"),
            NavigationButtonState(HoldSpeedButton, ready && HoldSpeedKmS(speed, maximum) != null));
        MenuStyle.DrawButton(canvas, SyncSpeedButton, FlightText(narrow ? "SyncCompact" : "MatchTargetSpeed"),
            NavigationButtonState(SyncSpeedButton, ready && SelectedSpeedKmS(maximum) != null));
        (TargetSpeedX, CurrentSpeedX) = DrawNavigationScale(canvas, SpeedSlider, NavigationDrag.Speed,
            TargetSpeedKmS(speed, maximum) / maximum, speed / maximum,
            FlightText("SliderMin"), FlightText("SliderMax"), $"{speed * 1000:0} {FlightText("Mps")}");
        DrawCoursePanel(canvas, gap, ready);
    }

    private (float Target, float Current) DrawNavigationScale(SKCanvas canvas, SKRect r, NavigationDrag axis,
        double targetFraction, double currentFraction, string low, string high, string current)
    {
        float width = r.Width;
        bool narrow = width < 130;
        TabletopStyle.Field(canvas, r, focused: _navigationDrag == axis || r.Contains(_uiMouseX, _uiMouseY),
            enabled: _flightCard.Pending == null);
        using var paint = new SKPaint { IsAntialias = true, StrokeCap = SKStrokeCap.Round, StrokeWidth = 2 };
        float trackY = r.Top + (narrow ? 28 : 14);
        float start = r.Left + SliderInset, length = r.Width - 2 * SliderInset;
        float targetX = start + (float)Math.Clamp(targetFraction, 0, 1) * length;
        float currentX = start + (float)Math.Clamp(currentFraction, 0, 1) * length;
        paint.Color = TabletopStyle.Secondary;
        canvas.DrawLine(start, trackY, start + length, trackY, paint);

        // Opposite sides of the track keep both marks visible at the same speed.
        paint.Style = SKPaintStyle.Fill;
        using var triangle = new SKPath();
        void Mark(float x, int side, SKColor color)
        {
            triangle.Reset();
            triangle.MoveTo(x, trackY + side * 2);
            triangle.LineTo(x + 5, trackY + side * 9);
            triangle.LineTo(x - 5, trackY + side * 9);
            triangle.Close();
            paint.Color = color;
            canvas.DrawPath(triangle, paint);
        }
        Mark(targetX, -1, TabletopStyle.Gold);
        Mark(currentX, 1, TabletopStyle.Ink);

        paint.Typeface = _panelTextPaint.Typeface;
        paint.TextSize = PanelFontSize;
        float endsY = narrow ? r.Top + 13 : r.Bottom - 6;
        paint.Color = TabletopStyle.Secondary;
        float pad = narrow ? 3 : 8;
        paint.TextScaleX = Math.Min(1, (width - 2 * pad - 4) / (paint.MeasureText(low) + paint.MeasureText(high)));
        canvas.DrawText(low, r.Left + pad, endsY, paint);
        paint.TextAlign = SKTextAlign.Right;
        canvas.DrawText(high, r.Right - pad, endsY, paint);
        paint.Color = TabletopStyle.Ink;
        paint.TextAlign = SKTextAlign.Center;
        paint.TextScaleX = 1;
        paint.TextScaleX = Math.Min(1, (width - (narrow ? 6 : 76)) / paint.MeasureText(current));
        canvas.DrawText(current, r.MidX, r.Bottom - 6, paint);
        return (targetX, currentX);
    }
}
