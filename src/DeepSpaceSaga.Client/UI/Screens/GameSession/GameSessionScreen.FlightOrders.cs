using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Motion;
using DeepSpaceSaga.Client.UI.Controls;
using SkiaSharp;

namespace DeepSpaceSaga.Client.UI.Screens.GameSession;

public sealed partial class GameSessionScreen
{
    private FlightPoint? _mapPoint;
    private SKRect _pointMenu;
    internal string? _passNotice;

    private string? _pointObject;
    internal void ShowPointMenu(float x, float y, FlightPoint point, string? objectId = null, AuroraTarget? goal = null)
    {
        _pointGoal = goal; _meetOpen = false;
        _syncOpen = _sideOpen = _escortOpen = false;
        _mapPoint = point;
        _pointObject = _buffer.Latest?.Snapshot is { } snapshot ? ObservedContact(snapshot, objectId)?.ObjectId : null;
        _pointMenu = SKRect.Create(Math.Clamp(x, 4, Math.Max(4, _uiViewportW - 214)),
            Math.Clamp(y, 4, Math.Max(4, _uiViewportH - PointMenuHeight - 4)), 210, PointMenuHeight);
    }

    internal bool ChoosePoint(float x, float y)
    {
        if (_mapPoint is not { } point) return ChooseDraft(x, y);
        _mapPoint = null;
        if (!_pointMenu.Contains(x, y)) return false;
        if (y < _pointMenu.Top + 40 && point.IsCoordinate) SendNavigationCommand(point.X!.Value, point.Y!.Value);
        else if (y < _pointMenu.Top + 80 && point.IsCoordinate) OpenRoute(point, _pointObject);
        else if (y < _pointMenu.Top + 120 && point.IsCoordinate)
        {
            if (_pointObject != null) SubmitFlight(new(FlightModes.AlignTo), _pointObject);
            else SubmitFlight(new(FlightModes.AlignTo), x: point.X, y: point.Y);
        }
        else if (y >= _pointMenu.Top + 150)
        {
            var actions = MapActions(TeachingDock(_buffer.Latest?.Snapshot));
            int row = (int)((y - _pointMenu.Top - 150) / 36);
            if (row < actions.Length)
            {
                if (actions[row] == "AppendPoint")
                {
                    if (_flightCard.Draft != null) AppendWaypoint(point, _pointGoal, _pointObject);
                    else if (_flightCard.Active is { Request.Mode: FlightModes.Route, Status: FlightStatus.Running or FlightStatus.Paused } route)
                    {
                        EditRemainingRoute(route);
                        AppendWaypoint(point, _pointGoal, _pointObject);
                    }
                    else OpenRoute(point, _pointObject);
                    return true;
                }
                if (actions[row] == "ObjectInfo") { SetSelectedObjectId(_pointObject); return true; }
                if (actions[row] == "SyncMenu") { _mapPoint = point; _syncOpen = true; _pointMenu.Bottom = _pointMenu.Top + PointMenuHeight; return true; }
                if (ChooseMeeting(actions[row], point)) return true;
                if (_pointObject == null) return true;
                if (actions[row] == "Escort") { _mapPoint = point; _escortOpen = true; _pointMenu.Bottom = _pointMenu.Top + PointMenuHeight; }
                else if (actions[row] == FlightModes.OrbitObject) { _mapPoint = point; _sideOpen = true; _pointMenu.Bottom = _pointMenu.Top + PointMenuHeight; }
                else if (actions[row] is "Clockwise" or "Counterclockwise") EditCircle(_pointObject, actions[row] == "Clockwise");
                else SendContactAction(actions[row], _pointObject);
            }
        }
        return true;
    }

    private void DrawPointMenu(SKCanvas canvas, AuthoritativeSnapshot world)
    {
        if (_passNotice != null && FindPlayerShipMotion(world)?.SpeedKmS > 0) _passNotice = null;
        if (_passNotice != null) canvas.DrawText(_passNotice, _uiViewportW / 2 - 90, 90, _panelTextPaint);
        if (_mapPoint == null) return;
        _pointMenu = SKRect.Create(Math.Clamp(_pointMenu.Left, 4, Math.Max(4, _uiViewportW - 214)),
            Math.Clamp(_pointMenu.Top, 4, Math.Max(4, _uiViewportH - PointMenuHeight - 4)), 210, PointMenuHeight);
        using var bg = new SKPaint { Color = new SKColor(9, 22, 32, 248) };
        canvas.DrawRect(_pointMenu, bg);
        MenuStyle.DrawButton(canvas, SKRect.Create(_pointMenu.Left, _pointMenu.Top, 210, 40), FlightText("FlyThrough"), ButtonState.Normal);
        MenuStyle.DrawButton(canvas, SKRect.Create(_pointMenu.Left, _pointMenu.Top + 40, 210, 40),
            FlightText(_pointObject == null ? "GoTo" : "Centre"), ButtonState.Normal);
        DrawBearingMenu(canvas, world);
        DrawContactActions(canvas, world);
        canvas.DrawText(FlightText("PassHint"), _pointMenu.Left + 5, _pointMenu.Bottom - 10, _panelTextPaint);
    }

    private FlightCard _flightCard = new();
    internal FlightCard CurrentFlightCard => _flightCard;

    internal sealed class FlightCard
    {
        public FlightState? Active { get; private set; }
        public FlightRequest? Draft { get; set; }
        public string? Pending { get; private set; }
        public string? Error { get; private set; }
        internal void ClearError()
        {
            if (Pending == null) Error = null;
        }

        public double? PendingSpeedMps { get; private set; }
        public double? PendingHeadingDeg { get; private set; }

        public void Sent(string id, double? speedMps = null, double? headingDeg = null)
        {
            Pending = id;
            PendingSpeedMps = speedMps;
            PendingHeadingDeg = headingDeg;
            Error = null;
        }

        public void Observe(AuthoritativeSnapshot world, CommandResult? recent = null, bool sendFailed = false)
        {
            Active = world.Flight;
            if (Pending == null) return;
            var receipt = world.CommandResults.IsDefaultOrEmpty ? null :
                world.CommandResults.FirstOrDefault(x => x.CommandId == Pending);
            if (recent != null && recent.CommandId == Pending) receipt ??= recent;
            if (sendFailed && receipt == null && Active?.Id != Pending) Error = "send_failed";
            else if (receipt?.Status is CommandResultStatus.Rejected or CommandResultStatus.Failed)
                Error = receipt.ReasonCode ?? "flight_payload";
            else if (Active?.Id == Pending || receipt?.Status is CommandResultStatus.Executed or CommandResultStatus.Cancelled)
                Draft = null;
            else return;
            Pending = null;
            PendingSpeedMps = null;
            PendingHeadingDeg = null;
        }

        public static string? CancellableId(FlightState? order) =>
            order is { Status: FlightStatus.Running or FlightStatus.Paused, Phase: not "Permit" } ? order.Id : null;

        public bool CanCancel(string? displayedId) =>
            Pending == null && displayedId != null && CancellableId(Active) == displayedId;

        public FlightRequest? Cancel(string? displayedId) =>
            CanCancel(displayedId) ? new(FlightModes.Cancel, ExpectedId: displayedId) : null;
    }

    internal static bool NeedsProposal(FlightRequest request) => request.Mode is FlightModes.Intercept or
        FlightModes.Follow or FlightModes.KeepDistance or FlightModes.OrbitObject or FlightModes.AutoDock or
        FlightModes.MatchVelocity or FlightModes.Escape;

    private void SubmitFlight(FlightRequest request, string? target = null, double? x = null, double? y = null)
    {
        if (_flightCard.Pending != null) return;
        if (PilotNavigation.Supports(request)) request = request with { PilotSpeed = true };
        if (target != null && NeedsProposal(request))
        {
            _flightCard.Draft = null;
            _proposal = new(request, target);
            return;
        }
        _proposal = null;
        DispatchFlight(request, target, x, y);
    }

    private void DispatchFlight(FlightRequest request, string? target, double? x = null, double? y = null)
    {
        if (_handle == null || _buffer.Latest?.Snapshot.PlayerShipObjectId is not { } ship ||
            _flightCard.Pending != null) return;
        _flightSend = _handle.SendFlightAsync(ship, PlayerEngineModuleId, request, out string id, target, x, y).AsTask();
        _fallback = request.Mode == FlightModes.Follow && target != null ? (target, request) : null;
        _flightCard.Sent(id, request.SpeedMps, request.Mode == FlightModes.AlignTo ? request.HeadingDeg : null);
    }

    private bool HandleFlightClick(float x, float y)
    {
        if (_offerBounds.Contains(x, y) && _fallback is { } old && Fallback(_flightCard.Error, old.Request) is { } free)
        {
            SubmitFlight(free, old.Target);
            return true;
        }
        return ReturnClick(x, y);
    }

    private static string FlightText(string key) => Localization.Get("Flight." + key);

    private float FlightPanelWidth => Math.Min(460, _uiViewportW - Controls.CommandsPanel.PanelWidth - 3 * PanelMargin);
    private SKMatrix _shipControlsTransform = SKMatrix.CreateIdentity();
    private SKRect ShipControlRect(SKRect rect) => rect.IsEmpty ? SKRect.Empty : _shipControlsTransform.MapRect(rect);

    // Keep the dock anchored above the clock even when the map toolbar wraps.
    // On short viewports fit it below the object panel's three caption rows.
    private float DrawShipControls(SKCanvas canvas, AuthoritativeSnapshot? world, float infoTop)
    {
        float reserved = infoTop + Controls.ObjectInfoPanel.CaptionHeight + 2 * Controls.ObjectInfoPanel.RowCaptionHeight +
            Controls.CommandsPanel.MainCaptionToPanelsGap + 2 * PanelMargin;
        ObserveFlight(world);
        bool extras = world?.Flight?.SuspendedRoute != null || _fallback != null ||
            world?.Flight?.Request.Mode is FlightModes.Follow or FlightModes.KeepDistance or FlightModes.OrbitObject ||
            world?.Flight is { Request.PilotSpeed: false };
        float height = MechanicsPanelBottom - FlightPanelBottom + (extras ? 108 : 0) + (_speedInput == null ? 0 : 36);
        float scale = Math.Clamp((MechanicsPanelBottom - reserved) / height, .4f, 1);
        _shipControlsTransform = SKMatrix.CreateScale(scale, scale, _uiViewportW - PanelMargin, MechanicsPanelBottom);
        canvas.Save();
        canvas.Concat(ref _shipControlsTransform);
        DrawMechanicsPanel(canvas);
        _speedField = _returnRect = _offerBounds = _limitRect = SKRect.Empty;
        float top = _lastMechanicsPanelRect.Top;
        if (world != null && _flightCard.Draft == null)
        {
            DrawSpeedInput(canvas);
            if (!_speedField.IsEmpty) top = _speedField.Top;
            var anchor = FlightToolsAnchor(_uiViewportW, top, FlightPanelWidth);
            var suspended = DrawReturn(canvas, world, anchor);
            DrawLimit(canvas, anchor);
            var escort = DrawEscortSummary(canvas, world, anchor, suspended);
            if (!escort.IsEmpty) top = Math.Min(top, escort.Top);
            if (!_limitRect.IsEmpty) top = Math.Min(top, _limitRect.Top);
            if (!suspended.IsEmpty) top = Math.Min(top, suspended.Top);
        }
        canvas.Restore();

        // The rest of the UI, including hit testing and map occlusion, uses logical coordinates.
        if (scale < 1)
        {
            _lastMechanicsPanelRect = ShipControlRect(_lastMechanicsPanelRect);
            _lastFinanceButtonRect = ShipControlRect(_lastFinanceButtonRect);
            _lastShipButtonRect = ShipControlRect(_lastShipButtonRect);
            _lastJournalButtonRect = ShipControlRect(_lastJournalButtonRect);
            _lastTempCharacterImageButtonRect = ShipControlRect(_lastTempCharacterImageButtonRect);
            _speedField = ShipControlRect(_speedField);
            _limitRect = ShipControlRect(_limitRect);
            _returnRect = ShipControlRect(_returnRect);
            _offerBounds = ShipControlRect(_offerBounds);
        }
        return MechanicsPanelBottom - (MechanicsPanelBottom - top) * scale;
    }

    private void DrawFlightOverlays(SKCanvas canvas, AuthoritativeSnapshot? world)
    {
        _draftBounds = SKRect.Empty;
        if (world != null)
        {
            if (_pickRoute) canvas.DrawText(FlightText("PickRoute"), _uiViewportW / 2 - 90, 64, _panelTextPaint);
            DrawDraft(canvas, world);
            if (_flightCard.Draft != null) DrawLimit(canvas);
            _quoteBounds = SKRect.Empty;
            DrawEstimate(canvas, world);
            DrawArrivalHelp(canvas, world);
        }
    }

    private void ObserveFlight(AuthoritativeSnapshot? world)
    {
        if (world == null) return;
        var failed = _flightSend is { IsFaulted: true } or { IsCanceled: true };
        if (failed) _ = _flightSend?.Exception;
        _flightCard.Observe(world, _flightCard.Pending is { } pending ? _buffer.FindCommandResult(pending) : null, failed);
        if (_flightCard.Pending == null) _flightSend = null;
    }
}
