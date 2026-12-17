using DeepSpaceSaga.Client.UI.Controls;
using DeepSpaceSaga.Contracts;
using SkiaSharp;

namespace DeepSpaceSaga.Client.UI.Screens.GameSession;

public sealed partial class GameSessionScreen
{
    internal SKRect FullSpeedButton { get; private set; }
    internal SKRect SpeedDial { get; private set; }
    internal SKRect HoldSpeedButton { get; private set; }
    internal SKRect SyncSpeedButton { get; private set; }
    internal SKRect StopButton { get; private set; }
    internal SKRect CancelManeuverButton { get; private set; }
    internal SKRect NavigationSnapshotButton { get; private set; }
    internal SKRect ApproachToButton { get; private set; }
    internal SKRect InterceptButton { get; private set; }
    internal SKRect RendezvousButton { get; private set; }
    internal double TargetSpeedFraction { get; private set; }
    internal double CurrentSpeedFraction { get; private set; }
    private enum NavigationDrag { None, Speed, Course }
    private NavigationDrag _navigationDrag;

    private bool NavigationPanelHit(float x, float y) =>
        CancelManeuverButton.Contains(x, y) || NavigationSnapshotButton.Contains(x, y) ||
        ApproachToButton.Contains(x, y) || InterceptButton.Contains(x, y) || RendezvousButton.Contains(x, y) ||
        CoursePanelHit(x, y) || FullSpeedButton.Contains(x, y) || DialHit(SpeedDial, x, y) ||
        HoldSpeedButton.Contains(x, y) || SyncSpeedButton.Contains(x, y) || StopButton.Contains(x, y);

    private double? SpeedDialFraction(float x, float y)
    {
        if (DialAngle(SpeedDial, x, y) is not double angle) return null;
        if (angle > 180) angle -= 360;
        if (Math.Abs(angle) > SpeedHalfArc) return 1;
        return Math.Clamp((angle + SpeedHalfArc) / (2 * SpeedHalfArc), 0, 1);
    }

    // A new snapshot can finish or replace the displayed order between render and click.
    private string? LatestCancellableId => FlightCard.CancellableId(_buffer.Latest?.Snapshot.Flight);
    internal ButtonState CancelManeuverState => NavigationButtonState(CancelManeuverButton,
        _navigationDrag == NavigationDrag.None && _flightCard.CanCancel(LatestCancellableId));

    private bool CanIntercept => _navigationDrag == NavigationDrag.None &&
        PanelEngine?.EngineMotion is { TurnRateDegPerSec: > 0 } && FlightDisabledReason(FlightModes.Intercept) == null;
    internal ButtonState InterceptButtonState => NavigationButtonState(InterceptButton, CanIntercept);
    internal ButtonState RendezvousButtonState => NavigationButtonState(RendezvousButton, CanIntercept);

    private bool NavigationPanelDown(float x, float y)
    {
        if (_navigationDrag != NavigationDrag.None) return true;
        if (!NavigationPanelHit(x, y)) return false;
        if (NavigationSnapshotButton.Contains(x, y))
        {
            RequestTacticalMapSnapshot();
            return true;
        }
        if (!TryNavigationSpeed(out var speed, out var maximum) || _flightCard.Pending != null) return true;
        if (CancelManeuverButton.Contains(x, y))
        {
            if (_flightCard.Cancel(LatestCancellableId) is { } cancel)
                SubmitFlight(cancel);
            return true;
        }
        bool rendezvous = RendezvousButton.Contains(x, y);
        bool intercept = rendezvous || InterceptButton.Contains(x, y);
        if (intercept || ApproachToButton.Contains(x, y))
        {
            if (SelectedManeuverContact() is not { } contact || intercept && !CanIntercept)
                return true;
            _mapPoint = null;
            _pickRoute = false;
            _speedInput = null;
            _flightCard.Draft = null;
            if (intercept)
            {
                // The navigation panel issues the order immediately, without the map menu's proposal.
                _proposal = null;
                var request = rendezvous ? MeetingRequest() :
                    new FlightRequest(FlightModes.Intercept, InterceptKind: FlightRequest.CoastIntercept);
                DispatchFlight(request with { PilotSpeed = true }, contact.ObjectId);
            }
            else
                SubmitFlight(new(FlightModes.Route, Points: [new(null, null, contact.ObjectId)],
                    FinalMode: FlightFinal.Pass));
            return true;
        }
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
            _speedInput = null;
            ClearManualSpeedInput();
            // Capture the displayed speed once. The pilot's throttle leaves guidance intact.
            SubmitFlight(new(FlightModes.SetSpeed, SpeedMps: target.Value * 1000));
            return true;
        }
        _speedInput = null;
        if (DialHit(SpeedDial, x, y))
        {
            _navigationDrag = NavigationDrag.Speed;
            _uiMouseX = x;
            _uiMouseY = y;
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
            if (DialAngle(CourseDial, x, y) is double angle) SetCourse(angle);
        }
        else if (SpeedDialFraction(x, y) is double fraction)
            SubmitFlight(new(FlightModes.SetSpeed, SpeedMps: maximum * 1000 * fraction));
    }

    private bool TryNavigationSpeed(out double speed, out double maximum)
    {
        speed = maximum = 0;
        if (_flightCard.Draft != null || _buffer.Presented?.Snapshot is not { ActiveDialogue: null } world ||
            PanelEngine?.EngineMotion is not { AccelerationKmS2: > 0, MaxSpeedKmS: > 0 } motor || !ManeuverEngineReady(PanelEngine) ||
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
        if (_navigationDrag == NavigationDrag.Speed && SpeedDialFraction(_uiMouseX, _uiMouseY) is double fraction)
            return fraction * maximum;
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

    private ObjectMotionSnapshot? SelectedManeuverContact()
    {
        if (_selectedFieldId != null || _selectedPoiId != null ||
            PanelEngine?.EngineMotion is not { TurnRateDegPerSec: > 0 } ||
            _buffer.Presented?.Snapshot is not { } world ||
            ObservedContact(world, _selectedObjectId) is not { } contact) return null;
        return contact;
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
            CancelManeuverButton = ApproachToButton = InterceptButton = RendezvousButton = SKRect.Empty;
            FullSpeedButton = SpeedDial = HoldSpeedButton = SyncSpeedButton = StopButton = SKRect.Empty;
            return;
        }

        const float size = 52, gap = 6, actionHeight = 30;
        float left = _panelVisible ? _lastPanelRect.Right + PanelMargin : PanelMargin;
        float right = Math.Min(_mapToolbarRect.Left, _lastScalePanelRect.Left) - PanelMargin;
        float bottom = _uiViewportH - PanelMargin;
        float commandsRight = _commandsPanel.BodyRect.Right + PanelMargin;
        if (right - commandsRight >= 2 * 48 + gap)
            left = Math.Max(left, commandsRight);
        float width = Math.Clamp((right - left - gap) / 2, 48, 182);
        bool narrow = width < 130;
        float middle = Math.Min(_uiViewportW / 2, right - width * 1.5f - gap);
        float button = Math.Min(size, MathF.Floor((width - 2 * gap) / 3));
        float diameter = Math.Min(164, width);
        RendezvousButton = SKRect.Create(middle - width / 2, bottom - actionHeight, 2 * width + gap, actionHeight);
        InterceptButton = SKRect.Create(RendezvousButton.Left, RendezvousButton.Top - gap - actionHeight, width, actionHeight);
        CancelManeuverButton = SKRect.Create(InterceptButton.Right + gap, InterceptButton.Top, width, actionHeight);
        ApproachToButton = SKRect.Create(InterceptButton.Left, InterceptButton.Top - gap - actionHeight, RendezvousButton.Width, actionHeight);
        HoldSpeedButton = SKRect.Create(ApproachToButton.Left, ApproachToButton.Top - gap - actionHeight, width, actionHeight);
        SpeedDial = SKRect.Create(middle - diameter / 2, HoldSpeedButton.Top - gap - diameter, diameter, diameter);
        float y = SpeedDial.Top - gap - button;
        SyncSpeedButton = SKRect.Create(middle - button / 2, y, button, button);
        StopButton = SKRect.Create(SyncSpeedButton.Left - gap - button, y, button, button);
        FullSpeedButton = SKRect.Create(SyncSpeedButton.Right + gap, y, button, button);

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
        MenuStyle.DrawButton(canvas, ApproachToButton, "ApproachTo",
            NavigationButtonState(ApproachToButton, ready && SelectedManeuverContact() != null));
        MenuStyle.DrawButton(canvas, InterceptButton, FlightText("NavigationIntercept"), InterceptButtonState);
        MenuStyle.DrawButton(canvas, RendezvousButton, FlightText("Rendezvous"), RendezvousButtonState);
        MenuStyle.DrawButton(canvas, CancelManeuverButton, FlightText("Cancel"), CancelManeuverState);
        Arrow(FullSpeedButton, -1, ready && speed < maximum);
        Arrow(StopButton, 1, ready && speed > 0);
        MenuStyle.DrawButton(canvas, HoldSpeedButton, narrow ? "=" : FlightText("FreezeSpeed"),
            NavigationButtonState(HoldSpeedButton, ready && HoldSpeedKmS(speed, maximum) != null));
        var sync = NavigationButtonState(SyncSpeedButton, ready && SelectedSpeedKmS(maximum) != null);
        TabletopStyle.Button(canvas, SyncSpeedButton, sync);
        paint.Color = TabletopStyle.ButtonInk(sync);
        float u = button / 14, cy = SyncSpeedButton.MidY;
        paint.StrokeWidth = Math.Min(2, u);
        canvas.DrawArc(new(middle - 4 * u, cy - 4 * u, middle + 4 * u, cy + 4 * u), 170, 200, false, paint);
        canvas.DrawLine(middle, cy, middle + 2 * u, cy - 2 * u, paint);
        canvas.DrawCircle(middle, cy, .45f * u, paint);
        canvas.DrawLine(middle - 2 * u, cy + 2 * u, middle + 2 * u, cy + 2 * u, paint);
        canvas.DrawLine(middle - 2 * u, cy + 3.5f * u, middle + 2 * u, cy + 3.5f * u, paint);
        double target = TargetSpeedKmS(speed, maximum);
        CurrentSpeedFraction = Math.Clamp(speed / maximum, 0, 1);
        TargetSpeedFraction = Math.Clamp(target / maximum, 0, 1);
        static double Angle(double fraction) => (2 * fraction - 1) * SpeedHalfArc;
        DrawNavigationDial(canvas, SpeedDial, NavigationDrag.Speed, Angle(CurrentSpeedFraction), Angle(TargetSpeedFraction),
            $"{speed * 1000:0}", $"{target * 1000:0}");
        DrawCoursePanel(canvas, gap, ready);
    }
}
