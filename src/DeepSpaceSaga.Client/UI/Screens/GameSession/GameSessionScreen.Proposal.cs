using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Motion;
using DeepSpaceSaga.Client.UI.Controls;
using SkiaSharp;

namespace DeepSpaceSaga.Client.UI.Screens.GameSession;

public sealed partial class GameSessionScreen
{
    private sealed record Proposal(FlightRequest Request, string Target);
    private Proposal? _proposal;
    private SKRect _proposalRect;
    private readonly NavigationTrajectoryProjector.ForecastCache _liveForecast = new(), _draftForecast = new();

    private static ObjectMotionSnapshot PreviewShip(ObjectMotionSnapshot ship) => ship with
    { TurnHoldRateDegPerSec = null, SpeedHoldAccelerationKmS2 = null, SpeedHoldLatched = false };

    private NavigationTrajectoryProjector.RouteLine Forecast(AuthoritativeSnapshot world, FlightFrame frame) =>
        (_flightCard.Draft != null || _proposal != null ? _draftForecast : _liveForecast).Get(frame, world.FlightFuel, world.SnapshotSequence,
            ObservedContact(world, world.FlightFuel?.BoundaryId));

    private NavigationTrajectoryProjector.RouteLine? ContactLine(AuthoritativeSnapshot world, FlightState? active)
    {
        var request = _proposal?.Request ?? active?.Request;
        var target = _proposal?.Target ?? active?.TargetId;
        if (request == null || request.Mode is not (FlightModes.Intercept or FlightModes.AutoDock or FlightModes.Follow or FlightModes.KeepDistance
            or FlightModes.OrbitObject or FlightModes.MatchVelocity) || active?.Phase == "Permit" && _proposal == null ||
            ObservedContact(world, target) is not { } observed || FindPlayerShipMotion(world) is not { } ship ||
            PanelEngine?.EngineMotion is not { AccelerationKmS2: > 0, MaxSpeedKmS: > 0, TurnRateDegPerSec: > 0 } motor) return null;
        var state = _proposal == null ? active! : new FlightState("preview", ship.ObjectId, "", request, target,
            DockRangeKm: observed.DockingRangeKm ?? 200, SpeedLimitKmS: CruiseLimit.Resolve(request, motor.MaxSpeedKmS));
        return Forecast(world, new(state, PreviewShip(ship), observed, motor.AccelerationKmS2, motor.AccelerationKmS2, motor.MaxSpeedKmS, motor.TurnRateDegPerSec, world.MotionTimeMs, 0));
    }

    private void DrawProposalLine(SKCanvas canvas, int width, int height)
    {
        if (_buffer.Latest?.Snapshot is not { } world) return;
        var order = world.Flight is { Status: FlightStatus.Running } running ? running : null;
        if (_proposal == null && order?.Request.Mode is not (FlightModes.Intercept or FlightModes.MatchVelocity or FlightModes.KeepDistance or FlightModes.Follow)) return;
        if (ContactLine(world, order) is not { } line) return;
        if (line.Points.Count > 1) _depthRenderer.DrawNavigationTrajectory(canvas, line.Points, _camera, width, height);
        if (_proposal == null) return;
        var end = line.Points[^1];
        if (line.Leg != null || line.JoinMs != null) DrawNavigationTargetMarker(canvas, end.X, end.Y, width, height);
        if (_proposal.Request.DistanceKm is double radius && ObservedContact(world, _proposal.Target) is { } target)
        {
            var (x, y) = _camera.WorldToScreen(target.X, target.Y, width, height);
            using var ring = new SKPaint { Style = SKPaintStyle.Stroke, Color = SKColors.Turquoise, IsAntialias = true };
            canvas.DrawCircle((float)x, (float)y, (float)(10 * radius * _camera.PixelsPerWorldUnit), ring);
        }
    }

    private bool ProposalClick(float x, float y)
    {
        if (_proposal is not { } proposal || _mapPoint != null || !_proposalRect.Contains(x, y)) return false;
        if (y < _proposalRect.Bottom - 38) return true;
        if (x >= _proposalRect.MidX) { _proposal = null; return true; }
        if (_buffer.Latest?.Snapshot is { } world && ObservedContact(world, proposal.Target) != null && _flightCard.Pending == null)
        {
            _proposal = null; DispatchFlight(proposal.Request, proposal.Target);
        }
        return true;
    }

    private void DrawProposal(SKCanvas canvas, AuthoritativeSnapshot world)
    {
        _proposalRect = SKRect.Empty;
        if (_proposal is not { } proposal) return;
        var line = ContactLine(world, null);
        var request = proposal.Request;
        var mode = request.InterceptKind == "Match" ? "Rendezvous" : request.Mode;
        float w = Math.Min(410, _uiViewportW - 16);
        var r = _proposalRect = SKRect.Create((_uiViewportW - w) / 2, 72, w, 140);
        using var bg = new SKPaint { Color = new SKColor(10, 28, 39, 246) };
        canvas.DrawRoundRect(r, 5, 5, bg);
        var rows = new List<string> { FlightText("EstimateDraft") + " · " + FlightText(mode) + " · " + proposal.Target };
        if (line?.Leg is { } leg)
        {
            var q = FlightEstimatePlan.Quote(world.FlightFuel, leg);
            rows.Add(string.Format(FlightText("EstimateTime"), leg.Km, leg.Ms / 1000d, leg.Ms / 12000d));
            rows.Add(q.CostKg is decimal cost ? string.Format(FlightText("EstimateCost"), cost, q.FreeAfterKg) : FlightText("EstimateFuelUnknown"));
            if (q.MissingKg > 0) rows.Add(string.Format(FlightText("EstimateShort"), q.MissingKg));
        }
        else rows.Add(line == null ? FlightText("TargetLost") : line.JoinMs is long join ? string.Format(FlightText("JoinTime"), join / 1000d) : FlightText("EstimateUnknown"));
        if (request.DistanceKm is double km && rows.Count < 4) rows.Add(FlightText("RangeInput") + " " + km.ToString("0.###"));
        canvas.Save(); canvas.ClipRect(r);
        for (int i = 0; i < rows.Count; i++) canvas.DrawText(rows[i], r.Left + 6, r.Top + 21 + 22 * i, _panelTextPaint);
        canvas.Restore();
        MenuStyle.DrawButton(canvas, SKRect.Create(r.Left + 3, r.Bottom - 38, w / 2 - 5, 35), FlightText(line == null ? "Unavailable" : "Start"), ButtonState.Normal);
        MenuStyle.DrawButton(canvas, SKRect.Create(r.MidX + 2, r.Bottom - 38, w / 2 - 5, 35), FlightText("Cancel"), ButtonState.Normal);
    }
}
