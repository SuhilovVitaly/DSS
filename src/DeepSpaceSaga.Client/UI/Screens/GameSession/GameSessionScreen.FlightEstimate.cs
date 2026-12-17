using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Motion;
using SkiaSharp;

namespace DeepSpaceSaga.Client.UI.Screens.GameSession;

public sealed partial class GameSessionScreen
{
    internal sealed record EstimateCard(ulong Revision, FlightRequest? Request, string Label, FlightEstimate Quote)
    {
        internal bool Matches(AuthoritativeSnapshot world, FlightRequest? request) =>
            Revision == world.SnapshotSequence && (Request == request ||
            Request != null && request != null && Request with { Points = request.Points } == request &&
            Request.Points.AsSpan().SequenceEqual(request.Points.AsSpan()));
    }

    private EstimateCard? _estimate;
    private AuthoritativeSnapshot? _estimatedWorld;

    internal static FlightEstimate EstimateVoyage(FlightFuelBasis basis)
    {
        if (basis is not { CoveredKm: >= 0, VoyageId: not null }) return new(Reason: "unknown_coverage");
        // A reservation establishes the remaining cost, never an arrival time.
        return FlightEstimatePlan.Quote(basis, new FlightEstimatePlan.Leg((double)basis.CoveredKm.Value, 0, basis.VoyageId))
            with
        { MotionMs = null, CalendarMs = null };
    }

    internal static FlightEstimate QuoteLeg(AuthoritativeSnapshot world, FlightRequest request, string? targetId,
        FlightEstimatePlan.Leg leg)
    {
        var basis = world.FlightFuel;
        if (basis is not { VoyageId: { } voyage, DestinationId: { } destination } || leg.VoyageId != null)
            return FlightEstimatePlan.Quote(basis, leg);
        var station = ObservedContact(world, destination);
        bool dock = request.Mode == FlightModes.AutoDock && targetId == destination;
        if (request.Mode == FlightModes.Route && !request.Points.IsDefaultOrEmpty)
        {
            var end = request.Points[^1];
            dock = end.ObjectId == destination && request.FinalMode == FlightFinal.Dock;
            bool center = station != null && end.X == station.X && end.Y == station.Y &&
                request.FinalMode is null or FlightFinal.Stop;
            if (!dock && !center) return FlightEstimatePlan.Quote(basis, leg);
        }
        else if (!dock) return FlightEstimatePlan.Quote(basis, leg);

        // The reservation uses the voyage edge, not the measured distance to the station sprite.
        // Charge only an explicit detour in excess of a direct course to the same destination.
        if (basis.CoveredKm is not >= 0 || station == null || FindPlayerShipMotion(world) is not { } ship)
            return new(leg.Km, leg.Ms, leg.Ms * 300, Reason: "unknown_coverage");
        double extra = !request.Points.IsDefaultOrEmpty && request.Points.Length > 1
            ? Math.Max(0, leg.Km - ArrivalPlan.Range(ship, station.X, station.Y)) : 0;
        var quote = FlightEstimatePlan.Quote(basis, new((double)basis.CoveredKm.Value, leg.Ms, voyage), new(extra, 0));
        return quote with { DistanceKm = leg.Km };
    }

    internal static EstimateCard EstimateRoute(AuthoritativeSnapshot world, FlightFrame frame, NavigationTrajectoryProjector.RouteLine? cached = null)
    {
        var b = world.FlightFuel;
        var port = ObservedContact(world, b?.BoundaryId);
        var line = cached ?? NavigationTrajectoryProjector.ProjectRoute(frame, port, b?.BoundaryKm ?? 0);
        var quote = line.Leg is { } leg ? QuoteLeg(world, frame.State.Request, frame.State.TargetId, leg) : new FlightEstimate(Reason: "unknown_end");
        return new(world.SnapshotSequence, frame.State.Request, line.Zone ? "EstimateZone" : "EstimateEnd", quote);
    }

    private EstimateCard? PreviewCost(AuthoritativeSnapshot world, FlightRequest? request, FlightState? active)
    {
        var fuel = world.FlightFuel;
        if (request == null && fuel?.VoyageId != null)
            return new(world.SnapshotSequence, null, "EstimateTrip", EstimateVoyage(fuel));
        if (FindPlayerShipMotion(world) is not { } ship || PanelEngine?.EngineMotion is not { } motor) return null;
        if (request == null)
        {
            if (fuel?.BoundaryKm is not double radius || ObservedContact(world, fuel.BoundaryId) is not { } port ||
                ship.SpeedKmS <= 0 || ship.TurnHoldRateDegPerSec != null || ship.SpeedHoldAccelerationKmS2 != null ||
                Math.Abs(ArrivalPlan.Delta(ship.Direction, ArrivalPlan.Bearing(port.X - ship.X, port.Y - ship.Y))) > .001) return null;
            double km = Math.Max(0, ArrivalPlan.Range(ship, port.X, port.Y) - radius);
            long ms = (long)Math.Ceiling(km * 1000 / ship.SpeedKmS - 1e-6);
            return new(world.SnapshotSequence, null, "EstimateZone", FlightEstimatePlan.Quote(fuel, new FlightEstimatePlan.Leg(km, ms)));
        }
        var empty = new EstimateCard(world.SnapshotSequence, request, "EstimateEnd", new(Reason: "unknown_end"));
        if (active != null && request.Mode != FlightModes.Route && ContactLine(world, active) is { Leg: { } leg })
            return new(world.SnapshotSequence, request, "EstimateEnd", QuoteLeg(world, request, active.TargetId, leg));
        if (request.Mode != FlightModes.Route || !request.HasValidRoute() ||
            CruiseLimit.Resolve(request, motor.MaxSpeedKmS) is not double cap || motor.AccelerationKmS2 <= 0 ||
            motor.TurnRateDegPerSec <= 0 || CruiseLimit.FixedPass(request) && ship.SpeedKmS == 0) return empty;
        var target = ObservedContact(world, request.Points[^1].ObjectId);
        if (request.Points[^1].IsObject && target == null) return empty;
        var state = active ?? RoutePlan.Select(new("preview", ship.ObjectId, "", request, SpeedLimitKmS: cap, DockRangeKm: target?.DockingRangeKm ?? 200), 0);
        var frame = new FlightFrame(state, PreviewShip(ship), target, motor.AccelerationKmS2, motor.AccelerationKmS2, motor.MaxSpeedKmS,
            motor.TurnRateDegPerSec, world.MotionTimeMs, 0);
        return EstimateRoute(world, frame, Forecast(world, frame));
    }

    private void DrawEstimate(SKCanvas canvas, AuthoritativeSnapshot world)
    {
        if (_proposal != null) return;
        var active = _flightCard.Draft == null && world.Flight is { Status: FlightStatus.Running } order ? order : null;
        var request = _flightCard.Draft ?? active?.Request;
        if (request == null && world.FlightFuel is not ({ VoyageId: not null } or { BoundaryId: not null })) return;
        if (!ReferenceEquals(world, _estimatedWorld) || _estimate?.Matches(world, request) != true)
        {
            _estimatedWorld = world;
            _estimate = PreviewCost(world, request, active);
        }
        if (_estimate is not { } card || !card.Matches(world, request)) return;
        var q = card.Quote;
        var b = world.FlightFuel;
        string Fmt(string key, params object[] args) => string.Format(FlightText(key), args);
        var rows = new List<string> { FlightText(_flightCard.Draft == null ? "EstimateActive" : "EstimateDraft") + " · " + FlightText(card.Label) };
        if (q.MotionMs is long ms && q.CalendarMs is long calendar && q.DistanceKm is double km)
            rows.Add(Fmt("EstimateTime", km, ms / 1000d, calendar / 3600000d));
        else if (card.Label != "EstimateTrip") rows.Add(FlightText("EstimateUnknown"));
        if (b?.FreeKg is decimal free) rows.Add(Fmt("EstimateFree", free));
        if (q.CostKg is decimal cost && q.FreeAfterKg is decimal left)
            rows.Add(Fmt("EstimateCost", cost, left));
        else if (q.Reason != "unknown_end") rows.Add(FlightText(q.Reason == "unknown_coverage" ? "EstimateCoverage" : "EstimateFuelUnknown"));
        if (b?.ReservedKg is > 0 && q.ReservedAfterKg is decimal after) rows.Add(Fmt("EstimateReserve", b.ReservedKg.Value, after));
        if (q.MissingKg is > 0) rows.Add(FlightText("TimeDeficit") + " · " + Fmt("EstimateShort", q.MissingKg.Value));
        float w = Math.Min(390, _uiViewportW - 16), top = _draftBounds.IsEmpty ? 6 : _draftBounds.Bottom + 74;
        int stride = rows.Count > 5 ? 16 : 20;
        var r = SKRect.Create((_uiViewportW - w) / 2, top, w, rows.Count * stride + 10);
        using var bg = new SKPaint { Color = new SKColor(9, 22, 32, 239) };
        _quoteBounds = r;
        canvas.DrawRoundRect(r, 5, 5, bg);
        foreach (var row in rows)
        {
            canvas.Save();
            canvas.Translate(r.Left + 8, top + 20);
            canvas.Scale(Math.Min(1, (w - 16) / Math.Max(1, _panelTextPaint.MeasureText(row))), 1);
            canvas.DrawText(row, 0, 0, _panelTextPaint);
            canvas.Restore();
            top += stride;
        }
    }
}
