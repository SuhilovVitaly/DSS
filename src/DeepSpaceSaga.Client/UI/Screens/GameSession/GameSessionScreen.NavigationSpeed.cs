using DeepSpaceSaga.Client.UI.Controls;
using DeepSpaceSaga.Client.UI.Screens.GameSession.Controls;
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
    private SKPoint? _navigationPress;

    private bool NavigationPanelHit(float x, float y) =>
        NavigationBounds.Contains(x, y) || NavigationSnapshotButton.Contains(x, y);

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
        PanelEngine?.EngineMotion is { TurnRateDegPerSec: > 0 } && NavigationInterceptDisabledReason == null;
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
        _navigationPress = new SKPoint(x, y);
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
        bool full = FullSpeedButton.Contains(x, y);
        if (!full && !StopButton.Contains(x, y) && !DialHit(SpeedDial, x, y)) return true;
        _speedInput = null;
        if (DialHit(SpeedDial, x, y))
        {
            _navigationDrag = NavigationDrag.Speed;
            _uiMouseX = x;
            _uiMouseY = y;
            return true;
        }
        if (full ? speed < maximum : speed > 0)
            SubmitFlight(SpeedPreset(full ? 4 : 0, maximum));
        return true;
    }

    private void ReleaseNavigationDrag(float x, float y)
    {
        _navigationPress = null;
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

    private ButtonState NavigationButtonState(SKRect rect, bool enabled)
    {
        if (!enabled) return ButtonState.Disabled;
        if (!rect.Contains(_uiMouseX, _uiMouseY)) return ButtonState.Normal;
        return _navigationPress is { } start && rect.Contains(start.X, start.Y)
            ? ButtonState.Pressed : ButtonState.Hovered;
    }

    private void DrawNavigationPanels(SKCanvas canvas, long uiTimeMs)
    {
        if (NavigationBounds.IsEmpty || !TryNavigationSpeed(out var speed, out var maximum))
        {
            NavigationBounds = SKRect.Empty;
            _navigationPress = null;
            _navigationDrag = NavigationDrag.None;
            ClearCoursePanel();
            CancelManeuverButton = ApproachToButton = InterceptButton = RendezvousButton = SKRect.Empty;
            FullSpeedButton = SpeedDial = HoldSpeedButton = SyncSpeedButton = StopButton = SKRect.Empty;
            return;
        }

        DrawDashboard(canvas, speed, maximum, uiTimeMs);
        bool ready = _flightCard.Pending == null && _navigationDrag == NavigationDrag.None;
        var active = ActiveNavigation;
        DashboardButton(canvas, ApproachToButton, NavigationIcon.Approach,
            NavigationButtonState(ApproachToButton, ready && SelectedManeuverContact() != null), "ApproachTo", active == "ApproachTo");
        DashboardButton(canvas, InterceptButton, NavigationIcon.Intercept, InterceptButtonState,
            "NavigationIntercept", active == "NavigationIntercept");
        DashboardButton(canvas, RendezvousButton, NavigationIcon.Rendezvous, RendezvousButtonState,
            "Rendezvous", active == "Rendezvous");
        DashboardButton(canvas, CancelManeuverButton, NavigationIcon.Cancel, CancelManeuverState, "Cancel");
        DashboardButton(canvas, FullSpeedButton, NavigationIcon.FullSpeed,
            NavigationButtonState(FullSpeedButton, ready && speed < maximum), "FullSpeed");
        DashboardButton(canvas, StopButton, NavigationIcon.Stop,
            NavigationButtonState(StopButton, ready && speed > 0), "Stop");
        DashboardButton(canvas, HoldSpeedButton, NavigationIcon.HoldSpeed,
            NavigationButtonState(HoldSpeedButton, ready && HoldSpeedKmS(speed, maximum) != null), "FreezeSpeed");
        DashboardButton(canvas, SyncSpeedButton, NavigationIcon.MatchSpeed,
            NavigationButtonState(SyncSpeedButton, ready && SelectedSpeedKmS(maximum) != null), "MatchTargetSpeed");
        double target = TargetSpeedKmS(speed, maximum);
        CurrentSpeedFraction = Math.Clamp(speed / maximum, 0, 1);
        TargetSpeedFraction = Math.Clamp(target / maximum, 0, 1);
        static double Angle(double fraction) => (2 * fraction - 1) * SpeedHalfArc;
        DrawNavigationDial(canvas, SpeedDial, NavigationDrag.Speed, Angle(CurrentSpeedFraction), Angle(TargetSpeedFraction),
            SpeedNumber(speed), SpeedNumber(target));
        DrawCoursePanel(canvas, ready);
    }
}
