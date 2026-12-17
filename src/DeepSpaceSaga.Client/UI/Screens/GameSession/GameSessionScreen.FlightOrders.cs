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
    internal void ShowPointMenu(float x, float y, FlightPoint point, string? objectId = null)
    {
        _pointGoal = null; _meetOpen = false;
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
                    if (_flightCard.Draft != null) ChangeRoute("add", point);
                    else if (_flightCard.Active is { Request.Mode: FlightModes.Route, Status: FlightStatus.Running or FlightStatus.Paused } route)
                    {
                        _flightCard.Draft = route.Request with { Points = route.Request.Points.RemoveRange(0, route.Index) };
                        _routeRow = 0; _routeCoordinate = _flightCard.Draft.Points[^1]; _routeObject = _routeCoordinate.ObjectId; _routeGoal = null;
                        ChangeRoute("add", point);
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
    private SKRect _flightBounds;
    private SKRect _cancelFlight;

    internal sealed class FlightCard
    {
        public FlightState? Active { get; private set; }
        public FlightRequest? Draft { get; set; }
        public string? Pending { get; private set; }
        public string? Error { get; private set; }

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

        public FlightRequest? Cancel(string? displayedId) =>
            Pending == null && Active?.Phase != "Permit" && Active?.Id == displayedId && Active?.Status is FlightStatus.Running or FlightStatus.Paused
                ? new(FlightModes.Cancel, ExpectedId: displayedId) : null;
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

    private SKRect _keepHeading, _keepSpeed;

    private bool HandleFlightClick(float x, float y)
    {
        if (_offerBounds.Contains(x, y) && _fallback is { } old && Fallback(_flightCard.Error, old.Request) is { } free)
        {
            SubmitFlight(free, old.Target);
            return true;
        }
        if (ReturnClick(x, y)) return true;
        if (ToggleRouteClick(x, y)) return true;
        if (!_flightBounds.Contains(x, y)) return false;
        if (_keepHeading.Contains(x, y)) FreezeAxis(true);
        if (_keepSpeed.Contains(x, y)) FreezeAxis(false);
        if (_cancelFlight.Contains(x, y) && _flightCard.Cancel(_buffer.Latest?.Snapshot.Flight?.Id) is { } cancel)
            SubmitFlight(cancel);
        return true;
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
        float extra = world?.Flight?.Request.PilotSpeed == true && world.Flight.SuspendedRoute == null ? 36 : 72;
        float height = MechanicsPanelBottom - FlightPanelBottom + SpeedStripHeight;
        var player = world == null ? null : FindPlayerShipMotion(world);
        if (world?.Flight != null || _flightCard.Pending != null || _flightCard.Error != null ||
            player?.TurnHoldRateDegPerSec != null || player?.SpeedHoldAccelerationKmS2 != null || player?.ApproachRoute != null)
        {
            height += FlightGap + 114 + extra;
        }
        float scale = Math.Clamp((MechanicsPanelBottom - reserved) / height, .4f, 1);
        _shipControlsTransform = SKMatrix.CreateScale(scale, scale, _uiViewportW - PanelMargin, MechanicsPanelBottom);
        canvas.Save();
        canvas.Concat(ref _shipControlsTransform);
        DrawMechanicsPanel(canvas);
        DrawFlightStatus(canvas, world);
        _routeEdit = _routeToggle = _returnRect = _offerBounds = _limitRect = SKRect.Empty;
        if (world != null && _flightCard.Draft == null)
        {
            DrawRouteToggle(canvas);
            DrawReturn(canvas, world);
            DrawLimit(canvas);
            DrawEscortSummary(canvas, world);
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
            _speedStrip = ShipControlRect(_speedStrip);
            _speedField = ShipControlRect(_speedField);
            _headingField = ShipControlRect(_headingField);
            for (int i = 0; i < _presets.Length; i++) _presets[i] = ShipControlRect(_presets[i]);
            _flightBounds = ShipControlRect(_flightBounds);
            _cancelFlight = ShipControlRect(_cancelFlight);
            _keepHeading = ShipControlRect(_keepHeading);
            _keepSpeed = ShipControlRect(_keepSpeed);
            _routeToggle = ShipControlRect(_routeToggle);
            _routeEdit = ShipControlRect(_routeEdit);
            _limitRect = ShipControlRect(_limitRect);
            _returnRect = ShipControlRect(_returnRect);
            _offerBounds = ShipControlRect(_offerBounds);
        }
        if (!_flightBounds.IsEmpty) return _flightBounds.Top - extra * scale;
        return _speedStrip.IsEmpty ? _lastMechanicsPanelRect.Top : _speedStrip.Top;
    }

    private void DrawFlightOverlays(SKCanvas canvas, AuthoritativeSnapshot? world)
    {
        _draftBounds = SKRect.Empty;
        if (world != null)
        {
            DrawDraft(canvas, world);
            if (_flightCard.Draft != null) DrawLimit(canvas);
            _quoteBounds = SKRect.Empty;
            DrawEstimate(canvas, world);
            DrawArrivalHelp(canvas, world);
            DrawProposal(canvas, world);
            DrawPointMenu(canvas, world);
            DrawNumberPrompt(canvas);
        }
    }

    private void DrawFlightStatus(SKCanvas canvas, AuthoritativeSnapshot? world)
    {
        _keepSpeed = _keepHeading = _flightBounds = _cancelFlight = SKRect.Empty;
        _speedStrip = SKRect.Empty;
        if (world == null) return;
        var failed = _flightSend is { IsFaulted: true } or { IsCanceled: true };
        if (failed) _ = _flightSend?.Exception;
        _flightCard.Observe(world, _flightCard.Pending is { } pending ? _buffer.FindCommandResult(pending) : null, failed);
        if (_flightCard.Pending == null) _flightSend = null;
        if (_pickRoute) canvas.DrawText(FlightText("PickRoute"), _uiViewportW / 2 - 90, 64, _panelTextPaint);
        if (_flightCard.Draft != null) { _headingField = SKRect.Empty; return; }
        DrawSpeedStrip(canvas, world);
        DrawHeading(canvas, world);
        var active = _flightCard.Active;
        var player = FindPlayerShipMotion(world);
        bool manual = player?.TurnHoldRateDegPerSec != null || player?.SpeedHoldAccelerationKmS2 != null;
        bool controls = manual || active?.Status == FlightStatus.Running;
        bool legacy = player?.ApproachRoute != null && active == null;
        if (!legacy && !controls && active == null && _flightCard.Pending == null && _flightCard.Error == null) return;
        float width = FlightPanelWidth;
        if (width < 160) return;
        _flightBounds = CardBounds(_uiViewportW, FlightPanelBottom, width, controls);
        float left = _flightBounds.Left, top = _flightBounds.Top;
        using var background = new SKPaint { Color = new SKColor(9, 22, 32, 234) };
        canvas.DrawRoundRect(_flightBounds, 5, 5, background);
        if (controls)
        {
            _keepHeading = SKRect.Create(left + 4, top + 58, width / 2 - 6, 30);
            _keepSpeed = SKRect.Create(left + width / 2 + 2, top + 58, width / 2 - 6, 30);
            MenuStyle.DrawButton(canvas, _keepHeading, FlightText("FreezeCourse"), ButtonState.Normal);
            MenuStyle.DrawButton(canvas, _keepSpeed, FlightText("FreezeSpeed"), ButtonState.Normal);
            if (active is { Status: FlightStatus.Running, Request.PilotSpeed: true })
                canvas.DrawText(FlightText(active.Reason == null ? "PilotSpeed" : "PilotWait"), left + 8, top + 106, _panelTextPaint);
            else if (active is { Status: FlightStatus.Running } && (active.Axes == FlightAxes.Both || active.Request.Mode == FlightModes.Route))
                canvas.DrawText(FlightText(active.Request.Mode == FlightModes.Route ? "ManualPause" : "ManualCancel"), left + 8, top + 106, _panelTextPaint);
        }
        bool canCancel = _flightCard.Cancel(active?.Id) != null;
        if (canCancel)
        {
            _cancelFlight = SKRect.Create(_flightBounds.Right - 100, top + 7, 94, 42);
            MenuStyle.DrawButton(canvas, _cancelFlight, FlightText("Cancel"),
                ShipControlRect(_cancelFlight).Contains(_uiMouseX, _uiMouseY) ? ButtonState.Hovered : ButtonState.Normal);
        }
        canvas.Save();
        canvas.ClipRect(SKRect.Create(left, top, width - (canCancel ? 104 : 0), 56));
        var mode = active?.Request.Mode;
        var title = active != null && PilotNavigation.IsApproachTo(active.Request) ? $"ApproachTo · {active.Request.HeadingDeg:0.#}°" :
            legacy ? FlightText("LegacyApproach") : active?.Request.InterceptKind == "Match" ? FlightText("Rendezvous") : active?.Request.FinalMode == FlightFinal.Near ? FlightText("Near") : active?.Request.FinalMode == FlightFinal.Pass ? FlightText("FlyThrough") : mode == null ? FlightText("Both") : FlightText(mode);
        var status = _flightCard.Pending != null ? FlightText("Pending") :
            active == null ? "" : FlightText(active.Status.ToString());
        float lineWidth = width - (canCancel ? 118 : 16);
        FlightLine(canvas, $"{title} · {status}  {OrderTarget(active)}", left + 8, top + 21, lineWidth);
        string detail = (_flightCard.Error ?? active?.Reason) is { } reason ?
            reason == "escape_timeout" ? FlightText("EscapeEnd") : reason == "escape_manual" ? FlightText("EscapeManual") :
            reason == "threat_lost" ? FlightText("EscapeLost") : reason == "encounter_captured" ? FlightText("EscapeCaptured") :
            reason == "objective_lost" ? FlightText("ObjectiveLost") :
            reason == "first_manual" ? FlightText("FirstManual") : reason == "port_declined" ? FlightText("PortDeclined") :
            reason == "station_access_denied" ? FlightText("PortDenied") : reason == CommandReasonCodes.VoyageWrongDestination ? FlightText("PortWrong") :
            reason == "orbit_impossible" ? FlightText(active?.Request.PilotSpeed == true ? "OrbitSpeed" : "OrbitImpossible") : reason == "orbit_thrust" ? FlightText("OrbitThrust") :
            reason == "no_heading" ? FlightText("NoHeading") :
            reason == "target_fast" && (mode == FlightModes.Follow || _fallback != null) ? FlightText("LeaderFast") :
            reason is "horizon" or "unreachable" or "encounter_captured" ? InterceptReason(reason) :
            reason == "bad_limit" ? FlightText("BadLimit") : reason == "fixed_pass" ? FlightText("FixedPass") : reason == "stale_flight" ? FlightText("Stale") :
            reason == "target_fast" ? FlightText("TargetFast") : reason == "tutorial_sync" ? FlightText("TutorialSync") :
            reason == "no_bearing" ? FlightText("NoBearing") : reason == "target_lost" ? FlightText("TargetLost") :
            reason == "rescue_out_of_fuel" ? FlightText("OutOfFuel") :
            reason == "braking_distance" ? FlightText("BrakingDistance") :
            reason == "need_speed" ? FlightText("NeedSpeed") :
            reason == "speed_range" ? string.Format(FlightText("SpeedRange"), PanelEngine?.EngineMotion?.MaxSpeedKmS * 1000) :
            string.Format(FlightText("Error"), Localization.FlightError(reason)) :
            active?.Request.Mode == FlightModes.Route && active.Request.Points.Length > 1 ? $"{FlightText(active.Phase)} · {active.Index + 1}/{active.Request.Points.Length} · {FlightText(active.Request.FinalMode ?? FlightFinal.Stop)}" :
            active?.Request.FinalMode == FlightFinal.Stop ? $"{FlightText(active.Phase)} · {active.X:0}, {active.Y:0} · {FlightText("Frozen")}" :
            active?.Request.InterceptKind == "Match" || active?.Request.FinalMode == FlightFinal.Near ? FlightText(active.Phase) + " · " + string.Format(FlightText("ReachOnce"), ResidualMps(active)) :
            mode == FlightModes.Escape ? string.Format(FlightText(active!.Phase), active.EscapeRemainingMs / 1000d) :
            mode == FlightModes.AutoDock ? FlightText(active!.Phase) :
            mode == FlightModes.OrbitObject ? CircleDetail(world, active!) :
            mode == FlightModes.Follow ? FormationDetail(active!) :
            mode == FlightModes.KeepDistance ? EscortDetail(active!) :
            mode == FlightModes.Intercept && active?.MeetingMs != null ? string.Format(FlightText("ExitSpeed"), active.MeetingMs / 1000d) :
            mode == FlightModes.MatchVelocity ? string.Format(FlightText("Relative"), ResidualMps(active)) :
            mode == FlightModes.AlignTo ? $"{FlightText("Once")} · {active?.Request.HeadingDeg ?? active?.LeaderHeading:0.#}°" :
            mode == FlightModes.SetSpeed ? $"{active!.Request.SpeedMps:0} {FlightText("Mps")} · {FlightText(active.Phase)}" :
            active == null ? status : $"{FlightText(active.Phase)} · {FlightText(active.Axes.ToString())}";
        if (active?.Request.Mode == FlightModes.KeepDistance && active.Reason == "target_fast") detail = FlightText("RangeLost") + " · " + RangeText(active);
        if (legacy) detail = player?.NavigationTargetObjectId ?? FlightText("Running");
        FlightLine(canvas, detail, left + 8, top + 44, lineWidth);
        canvas.Restore();
    }
}
