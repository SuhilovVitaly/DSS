using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Motion;
using DeepSpaceSaga.Client.UI.Controls;
using SkiaSharp;

namespace DeepSpaceSaga.Client.UI.Screens.GameSession;

public sealed partial class GameSessionScreen
{
    private static string GuidanceReason(string reason) => reason switch
    {
        "need_speed" => FlightText("NeedSpeed"),
        "orbit_impossible" => FlightText("OrbitSpeed"),
        "braking_distance" => FlightText("BrakingDistance"),
        _ => Localization.FlightError(reason)
    };

    private sealed record Proposal(FlightRequest Request, string Target);
    private Proposal? _proposal;
    private SKRect _proposalRect;
    private readonly NavigationTrajectoryProjector.ForecastCache _liveForecast = new(), _draftForecast = new();
    private readonly ManeuverForecastCache _maneuverForecast = new();

    private static ObjectMotionSnapshot PreviewShip(ObjectMotionSnapshot ship) => ship with
    { TurnHoldRateDegPerSec = null, SpeedHoldAccelerationKmS2 = null, SpeedHoldLatched = false };

    private NavigationTrajectoryProjector.RouteLine Forecast(AuthoritativeSnapshot world, FlightFrame frame)
    {
        bool draft = _flightCard.Draft != null || _proposal != null;
        if (frame.State.Request.PilotSpeed || frame.State.Request.InterceptKind == FlightRequest.CoastIntercept)
        {
            bool pilot = frame.State.Request.PilotSpeed;
            if (pilot && draft)
            {
                frame = frame with { State = frame.State with
                {
                    PilotTargetMps = PilotNavigation.InheritedThrottle(world.Flight, frame.State)
                } };
            }
            long elapsed = ReferenceEquals(_mapPresentationSnapshot, world)
                ? Math.Max(0, _travelEstimateMotionTimeMs - world.MotionTimeMs) : 0;
            var ship = elapsed > 0 ? FindRenderStateById(frame.Ship.ObjectId)?.Predicted ?? frame.Ship : frame.Ship;
            // A draft starts at the observed pose. It was not in force during
            // the elapsed portion of the current snapshot.
            if (!draft && elapsed > 0 && frame.State.Status == FlightStatus.Running &&
                pilot && FindPlayerShipMotion(world) is { } player && _prediction.At(world, player, elapsed) is { } step)
            {
                if (step.State.Status != FlightStatus.Running || step.State.Request.Mode == FlightModes.SetSpeed)
                    return new([new(step.Ship.X, step.Ship.Y)], null, step.State);
                frame = frame with { State = step.State };
                ship = step.Ship;
            }
            var target = frame.Target;
            if (target != null && elapsed > 0)
                target = _predictor.Predict(target, elapsed);
            double? preset = pilot ? frame.State.PilotTargetMps : null;
            if (pilot && ship.SpeedHoldAccelerationKmS2 is double thrust)
                preset = thrust > 0 ? frame.MaxSpeedKmS * 1000 : 0;
            frame = frame with
            {
                Ship = PreviewShip(ship), Target = target, MotionTimeMs = world.MotionTimeMs + elapsed,
                State = frame.State with { PilotTargetMps = preset, Reason = null,
                    HorizonMs = _proposal == null && !PilotNavigation.UsesInterceptCourse(frame.State.Request)
                        ? Math.Max(0, frame.State.HorizonMs - elapsed) : frame.State.HorizonMs }
            };
        }
        if (ManeuverThrottleForecast.Applies(frame)) return _maneuverForecast.Get(frame);
        _maneuverForecast.Clear();
        var line = (draft ? _draftForecast : _liveForecast).Get(
            CruiseLimit.FixedPass(frame.State.Request) && frame.State.Phase != "Cycle"
                ? frame with { Ship = frame.Ship with { TurnStepDegrees = PanelEngine?.EngineMotion?.TurnStepDegrees ?? 1 } }
                : frame, world.FlightFuel, world.SnapshotSequence,
            ObservedContact(world, world.FlightFuel?.BoundaryId));
        // A waiting order still moves. Show the drift without inventing an arrival or a contact.
        if (!draft && frame.State.Request.PilotSpeed && frame.Ship.SpeedKmS > 0 &&
            line is { Points.Count: 1, Final.Reason: not null, Final.Status: FlightStatus.Running })
        {
            var end = HoldMotion.Sample(frame.Ship, NavigationTrajectoryProjector.FutureTrajectoryHorizonMs);
            return line with { Points = [line.Points[0], new(end.X, end.Y)] };
        }
        return line;
    }

    private NavigationTrajectoryProjector.RouteLine? ContactLine(AuthoritativeSnapshot world, FlightState? active)
    {
        var request = _proposal?.Request ?? active?.Request;
        var target = _proposal?.Target ?? active?.TargetId;
        var observed = ObservedContact(world, target);
        if (request == null || request.Mode is not (FlightModes.Intercept or FlightModes.AutoDock or FlightModes.Follow or FlightModes.KeepDistance
            or FlightModes.OrbitObject or FlightModes.MatchVelocity or FlightModes.Escape or FlightModes.AlignTo) || active?.Phase == "Permit" && _proposal == null ||
            request.Mode == FlightModes.Escape && !ThreatVisible(world, target) ||
            observed == null && !(request is { PilotSpeed: true, Mode: FlightModes.AlignTo } && target == null) ||
            FindPlayerShipMotion(world) is not { } ship ||
            PanelEngine?.EngineMotion is not { AccelerationKmS2: > 0, MaxSpeedKmS: > 0, TurnRateDegPerSec: > 0 } motor) return null;
        var state = _proposal == null ? active! : new FlightState("preview", ship.ObjectId, PlayerEngineModuleId, request, target,
            DockRangeKm: observed?.DockingRangeKm ?? 200, SpeedLimitKmS: CruiseLimit.Resolve(request, motor.MaxSpeedKmS));
        var start = request.PilotSpeed ? ship : PreviewShip(ship);
        return Forecast(world, new(state, start, observed, motor.AccelerationKmS2, motor.AccelerationKmS2,
            motor.MaxSpeedKmS, motor.TurnRateDegPerSec, world.MotionTimeMs, 0));
    }

    private bool ShowingNavigation => _proposal?.Request.PilotSpeed == true || _flightCard.Draft?.PilotSpeed == true ||
        _proposal?.Request.Mode == FlightModes.Intercept ||
        _proposal == null && _flightCard.Draft == null && _mapPresentationSnapshot?.Flight is
            { Status: FlightStatus.Running, Phase: not "Permit" } active &&
        (active.Request.PilotSpeed || active.Request.Mode == FlightModes.Intercept);

    internal static bool CanStartProposal(NavigationTrajectoryProjector.RouteLine? line) =>
        line != null && (line.Final.Request.InterceptKind != FlightRequest.CoastIntercept || line.Leg != null);

    internal static List<FutureTrajectoryPoint> AnchorLine(List<FutureTrajectoryPoint> points, RenderMotion ship, double scale)
    {
        // The forecast belongs to the physical pose. Only the drawn copy
        // may move with the ship's screen-space correction.
        if (points.Count < 2 || double.Hypot(points[0].X - ship.X, points[0].Y - ship.Y) * scale < .25)
            return points;
        var anchored = new List<FutureTrajectoryPoint>(points) { [0] = new(ship.X, ship.Y) };
        return anchored;
    }

    private void DrawProjectedLine(SKCanvas canvas, NavigationTrajectoryProjector.RouteLine line, int w, int h)
    {
        _dashboardLine = line;
        if (line.Points.Count < 2) return;
        var points = FindPlayerShip(_renderStates) is { } ship
            ? AnchorLine(line.Points, ship.Pose, _camera.PixelsPerWorldUnit) : line.Points;
        CaptureDrawnTrajectory(line.Final.ObjectId, "navigation", points, isPlayer: true);
        DisplayedPlayerTrajectoryEnd = points[^1];
        _depthRenderer.DrawNavigationTrajectory(canvas, points, _camera, w, h);
    }

    private void DrawProposalLine(SKCanvas canvas, int width, int height)
    {
        if (_mapPresentationSnapshot is not { } world) return;
        var order = world.Flight is { Status: FlightStatus.Running } running ? running : null;
        if (_proposal == null && order?.Request.PilotSpeed != true && order?.Request.Mode is not (FlightModes.Intercept or FlightModes.MatchVelocity or FlightModes.KeepDistance or FlightModes.Follow)) return;
        if (ContactLine(world, order) is not { } line) return;
        DrawProjectedLine(canvas, line, width, height);
        if (_proposal == null) return;
        var end = line.Points[^1];
        if (line.Leg != null || line.JoinMs != null)
            DrawNavigationTargetMarker(canvas, line.Final.MeetingX ?? end.X, line.Final.MeetingY ?? end.Y, width, height);
        if (_proposal.Request.DistanceKm is double radius && DrawnContact(_proposal.Target) is { } target)
        {
            var (x, y) = _camera.WorldToScreen(target.X, target.Y, width, height);
            using var ring = new SKPaint { Style = SKPaintStyle.Stroke, Color = SKColors.Turquoise, IsAntialias = true };
            canvas.DrawCircle((float)x, (float)y, (float)(10 * radius * _camera.PixelsPerWorldUnit), ring);
        }
    }

    private bool ProposalClick(float x, float y)
    {
        if (_proposal is not { } proposal || _mapPoint != null || !_proposalRect.Contains(x, y)) return false;
        if (HasProposalHelp(proposal.Request) && ProposalHelpBounds(_proposalRect).Contains(x, y))
        {
            _proposal = proposal with { Request = ToggleHelp(proposal.Request, x < _proposalRect.MidX) };
            return true;
        }
        if (y < _proposalRect.Bottom - 38) return true;
        if (x >= _proposalRect.MidX) { _proposal = null; return true; }
        if (_buffer.Latest?.Snapshot is { } world && CanStartProposal(ContactLine(world, null)) && _flightCard.Pending == null)
        {
            _proposal = null; DispatchFlight(proposal.Request, proposal.Target);
        }
        return true;
    }

    internal static bool HasProposalHelp(FlightRequest request) =>
        request.Mode is FlightModes.Intercept or FlightModes.AutoDock;

    internal static SKRect ProposalHelpBounds(SKRect r) => SKRect.Create(r.Left, r.Bottom - 74, r.Width, 34);

    private void DrawProposal(SKCanvas canvas, AuthoritativeSnapshot world)
    {
        _proposalRect = SKRect.Empty;
        if (_proposal is not { } proposal) return;
        var line = ContactLine(world, null);
        var request = proposal.Request;
        var mode = request.InterceptKind == "Match" ? "Rendezvous" : request.Mode;
        float w = Math.Min(410, _uiViewportW - 16);
        var r = _proposalRect = SKRect.Create((_uiViewportW - w) / 2, 6, w, HasProposalHelp(request) ? 198 : 140);
        using var bg = new SKPaint { Color = new SKColor(10, 28, 39, 246) };
        canvas.DrawRoundRect(r, 5, 5, bg);
        var rows = new List<string> { FlightText("EstimateDraft") + " · " + FlightText(mode) + " · " + proposal.Target };
        if (request.Mode == FlightModes.Escape && line?.Final is { LeaderHeading: double heading } choice)
        {
            rows.Add(string.Format(FlightText("EscapeHeading"), heading, choice.ErrorKm));
            rows.Add(string.Format(FlightText(choice.Phase), choice.EscapeRemainingMs / 1000d));
        }
        else if (line?.Leg is { } leg)
        {
            var q = QuoteLeg(world, request, proposal.Target, leg);
            rows.Add(string.Format(FlightText("EstimateTime"), leg.Km, leg.Ms / 1000d, leg.Ms / 12000d));
            rows.Add(q.CostKg is decimal cost ? string.Format(FlightText("EstimateCost"), cost, q.FreeAfterKg) : FlightText("EstimateFuelUnknown"));
            if (world.FlightFuel?.ReservedKg is > 0 and decimal reserved && q.ReservedAfterKg is decimal after)
                rows.Add(string.Format(FlightText("EstimateReserve"), reserved, after));
            if (q.MissingKg > 0) rows.Add(string.Format(FlightText("EstimateShort"), q.MissingKg));
        }
        else if (request.PilotSpeed && line?.Final.Reason is { } reason)
            rows.Add(GuidanceReason(reason));
        else rows.Add(line == null ? FlightText("TargetLost") : line.JoinMs is long join ? string.Format(FlightText("JoinTime"), join / 1000d) : FlightText("EstimateUnknown"));
        if (request.DistanceKm is double km && rows.Count < 4) rows.Add(FlightText("RangeInput") + " " + km.ToString("0.###"));
        canvas.Save(); canvas.ClipRect(r);
        for (int i = 0; i < rows.Count; i++) FlightLine(canvas, rows[i], r.Left + 6, r.Top + 21 + 22 * i, w - 12);
        canvas.Restore();
        if (HasProposalHelp(request)) DrawTimeToggles(canvas, request, ProposalHelpBounds(r));
        bool available = CanStartProposal(line);
        MenuStyle.DrawButton(canvas, SKRect.Create(r.Left + 3, r.Bottom - 38, w / 2 - 5, 35),
            FlightText(available ? "Start" : "Unavailable"), available ? ButtonState.Normal : ButtonState.Disabled);
        MenuStyle.DrawButton(canvas, SKRect.Create(r.MidX + 2, r.Bottom - 38, w / 2 - 5, 35), FlightText("Cancel"), ButtonState.Normal);
    }
}
