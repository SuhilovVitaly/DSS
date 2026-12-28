using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Motion;
using DeepSpaceSaga.Client.UI.Controls;
using SkiaSharp;

namespace DeepSpaceSaga.Client.UI.Screens.GameSession;

public sealed partial class GameSessionScreen
{
    private readonly Dictionary<FlightPoint, GameSessionHandle.Course> _journalStops = [];
    private bool _returnToJournal;
    private int _routeRow, _dragRoute = -1;

    internal bool ConsumeJournalReturn()
    {
        bool show = _returnToJournal;
        _returnToJournal = false;
        return show;
    }

    internal static bool CurrentCourse(GameSessionHandle.Course course, AuthoritativeSnapshot world)
    {
        if (course.World != world.WorldRevision || course.Ship != world.PlayerShipObjectId ||
            !world.Objects.Any(o => o.ObjectId == course.Ship && !o.IsDocked && !o.IsDestroyed)) return false;

        var campaign = world.DemoCampaign;
        var goal = course.Goal;
        if (course.ContractId is { } id)
            return campaign?.Transport?.StationJobs is { DockedStationId: null } board &&
                board.Obligations.Any(j => j.ContractId == id && j.Status == "active" && j.Target == goal &&
                    j.ObjectiveId == goal.Id && j.Reason is null or "distance");
        if (goal.Kind != "beacon") return false;
        return campaign?.WreckScan is { ChapterComplete: false, ModuleId: not null, Blocker: "distance" } scan &&
            campaign.Survey?.LocalBeacon is { } beacon && scan.BeaconId == beacon.Id && goal.Id == beacon.Id &&
            goal.X == beacon.X && goal.Y == beacon.Y && goal.RadiusKm == scan.RadiusKm;
    }

    private void ClearDraft()
    {
        _flightCard.Draft = null;
        _routeGoal = null;
        _numberInput = null;
        _journalStops.Clear();
        _dragRoute = -1;
        _routeActions.Clear();
        _flightCard.ClearError();
    }

    private bool ValidateJournalDraft()
    {
        if (_journalStops.Count == 0 || _buffer.Latest?.Snapshot is { } latest &&
            _journalStops.Values.All(stop => CurrentCourse(stop, latest)))
            return true;
        ClearDraft();
        _returnToJournal = true;
        return false;
    }

    private void UpdateJournalDraft()
    {
        if (_flightCard.Pending != null) return;
        if (_handle?.JournalCourse is not { } course)
        {
            if (ValidateJournalDraft() && _flightCard.Draft == null) _journalStops.Clear();
            return;
        }
        _handle.JournalCourse = null;
        _mapPoint = null;
        _pointGoal = null;
        _pickRoute = false;
        _returnToJournal = false;
        ClearDraft();
        OpenRoute(new(course.Goal.X, course.Goal.Y), null, course);
        ValidateJournalDraft();
    }

    private string? _routeObject;
    private AuroraTarget? _routeGoal;
    private FlightPoint _routeCoordinate;
    private string? _routeIssue;
    private readonly List<(SKRect Rect, Action Click)> _routeActions = [];

    internal static FlightRequest? EditRoute(FlightRequest route, int index, string edit, FlightPoint point = default)
    {
        var points = route.Points;
        if (edit == "clear") return null;
        if (edit == "add")
        {
            if (points.Length >= 16 || !point.IsCoordinate || points[^1].IsObject) return route;
            points = points.Add(point);
        }
        else
        {
            if (index < 0 || index >= points.Length) return route;
            int destination = index + (edit == "up" ? -1 : 1);
            if (edit == "remove") points = points.RemoveAt(index);
            else if (edit == "drag" && point.IsCoordinate && points[index].IsCoordinate) points = points.SetItem(index, point);
            else if (edit is "up" or "down" && destination >= 0 && destination < points.Length)
                points = points.SetItem(index, points[destination]).SetItem(destination, points[index]);
            else return route;
        }
        if (points.IsEmpty) return null;
        var result = route with { Points = points };
        if (points[^1] != route.Points[^1] && points[^1].IsCoordinate)
            result = result with { FinalMode = FlightFinal.Stop, DistanceKm = null, RadiusSource = null, ObjectiveId = null };
        return result.HasValidRoute() ? result : route;
    }

    internal static FlightRequest? FinishRoute(FlightRequest r, string mode, FlightPoint end, double? distance = null, AuroraTarget? objective = null)
    {
        if (r.Points.IsDefaultOrEmpty) return null;
        var changed = r with
        {
            FinalMode = mode,
            Points = r.Points.SetItem(r.Points.Length - 1, end),
            DistanceKm = objective?.RadiusKm ?? distance,
            ObjectiveId = objective?.Id,
            RadiusSource = mode == FlightFinal.Near ? objective == null ? "Manual" : "Objective" : null
        };
        if (mode == FlightFinal.Pass && changed.Points.Length == 1) changed = changed with { LimitMps = null, LimitPercent = null };
        return changed.HasValidRoute() ? changed : null;
    }

    private (string Id, FlightRequest Draft)? _pausedDraft;

    private void EditRemainingRoute(FlightState route)
    {
        _proposal = null;
        var draft = route.Request with { Points = route.Request.Points.RemoveRange(0, route.Index) };
        _flightCard.Draft = draft;
        _journalStops.Clear();
        if (!draft.ContractIds.IsDefaultOrEmpty)
        {
            var world = _buffer.Latest!.Snapshot;
            var board = world.DemoCampaign?.Transport?.StationJobs;
            foreach (var id in draft.ContractIds)
            {
                var job = board?.Obligations.FirstOrDefault(j => j.ContractId == id);
                if (job?.Target is not { } goal)
                {
                    ClearDraft();
                    _returnToJournal = true;
                    return;
                }
                var point = new FlightPoint(goal.X, goal.Y);
                if (draft.Points.Contains(point))
                    _journalStops[point] = new(world.WorldRevision, route.ObjectId, goal, id);
            }
        }
        _pausedDraft = route.Status == FlightStatus.Paused ? (route.Id, draft) : null;
        _routeRow = 0;
        _dragRoute = -1;
        _routeCoordinate = draft.Points[^1];
        _routeObject = _routeCoordinate.ObjectId;
        _routeIssue = null;
        _routeGoal = _journalStops.GetValueOrDefault(_routeCoordinate)?.Goal;
    }

    internal void StartDraft(FlightRequest draft)
    {
        if (!ReferenceEquals(draft, _flightCard.Draft) || !ValidateJournalDraft()) return;
        if (!ManeuverEngineReady(PanelEngine) || !draft.HasValidRoute()) { _routeIssue = "ArriveDenied"; return; }
        var request = _pausedDraft is { } paused && ReferenceEquals(draft, paused.Draft)
            ? new FlightRequest(FlightModes.Resume, ExpectedId: paused.Id) : draft;
        var ids = draft.Points.Select(p => _journalStops.GetValueOrDefault(p)?.ContractId)
            .OfType<string>().Distinct(StringComparer.Ordinal).ToArray();
        SubmitFlight(request with { ContractIds = ids.Length == 0 ? default : [.. ids] });
    }

    private void OpenRoute(FlightPoint point, string? id, GameSessionHandle.Course? course = null)
    {
        _journalStops.Clear();
        if (course != null) _journalStops[point] = course;
        _proposal = null;
        _pausedDraft = null;
        _flightCard.Draft = FreezePoint(point) with { PilotSpeed = true }; _routeRow = 0; _dragRoute = -1;
        _routeCoordinate = point; _routeGoal = course?.Goal ?? _pointGoal; _routeObject = id; _routeIssue = null;
    }

    private void ChangeRoute(string edit, FlightPoint p = default)
    {
        if (_flightCard.Draft is not { } draft || _flightCard.Pending != null) return;
        var next = EditRoute(draft, _routeRow, edit, p);
        _routeIssue = next == draft && edit == "add" ? "RouteFull" : null;
        if (next == draft) return;
        _flightCard.Draft = next;
        if (next == null) { ClearDraft(); return; }
        if (_journalStops.Count > 0)
            foreach (var key in _journalStops.Keys.Where(k => !next.Points.Contains(k)).ToArray())
                _journalStops.Remove(key);
        if (next.Points[^1] != draft.Points[^1])
        {
            _routeCoordinate = next.Points[^1]; _routeGoal = _journalStops.GetValueOrDefault(_routeCoordinate)?.Goal; _routeObject = null;
        }
        _routeRow = Math.Clamp(edit == "add" ? next.Points.Length - 1 : _routeRow + (edit == "up" ? -1 : edit == "down" ? 1 : 0), 0, next.Points.Length - 1);
    }

    private bool ChooseDraft(float x, float y)
    {
        if (_flightCard.Draft == null || !_draftBounds.Contains(x, y)) return false;
        if (_flightCard.Pending == null)
            foreach (var action in _routeActions) if (action.Rect.Contains(x, y)) { action.Click(); break; }
        return true;
    }

    private bool RouteMouseDown(float x, float y, float ux, float uy)
    {
        if (ChooseDraft(ux, uy)) return true;
        if (IsClickOnUiPanel(ux, uy) || _flightCard.Draft is not { } draft) return false;
        if (_flightCard.Pending != null) return true;
        for (int i = draft.Points.Length - 1; i >= 0; i--)
        {
            var p = draft.Points[i];
            if (!p.IsCoordinate) continue;
            var (sx, sy) = _camera.WorldToScreen(p.X!.Value, p.Y!.Value, _viewportW, _viewportH);
            if (double.Hypot(x - sx, y - sy) < 10) { _dragRoute = _routeRow = i; return true; }
        }
        var (wx, wy) = _camera.ScreenToWorld(x, y, _viewportW, _viewportH);
        var goal = ObjectiveAt(x, y);
        var id = GroupAt(x, y)?.Id ?? PickMapItem(x, y).Id;
        var contact = ObservedContact(_buffer.Latest!.Snapshot, id);
        var point = goal != null ? new FlightPoint(goal.X, goal.Y) : contact == null ? new FlightPoint(wx, wy) : new FlightPoint(contact.X, contact.Y);
        AppendWaypoint(point, goal, contact?.ObjectId);
        return true;
    }

    internal void AppendWaypoint(FlightPoint point, AuroraTarget? goal, string? contact)
    {
        var draft = _flightCard.Draft;
        ChangeRoute("add", point);
        if (_flightCard.Draft == draft) return;
        _routeObject = goal != null ? null : contact;
        _routeGoal = goal;
        if (goal == null || _buffer.Latest?.Snapshot is not { } world) return;
        var job = world.DemoCampaign?.Transport?.StationJobs?.Obligations
            .FirstOrDefault(j => j.Status == "active" && j.Target == goal);
        if (job == null && goal.Kind != "beacon") return;
        _journalStops.TryAdd(point, new(world.WorldRevision, world.PlayerShipObjectId!, goal, job?.ContractId));
        ValidateJournalDraft();
    }

    private bool DragRoute(float x, float y)
    {
        if (_dragRoute < 0 || _flightCard.Draft == null) return false;
        var (wx, wy) = _camera.ScreenToWorld(x, y, _viewportW, _viewportH);
        _routeRow = _dragRoute;
        ChangeRoute("drag", new(wx, wy)); return true;
    }

    internal static string PreviewHint(string key, bool journal) =>
        journal && key == "RouteHint" ? Station.ChapterAction.Text("confirm") : FlightText(key);

    internal static (SKRect Bounds, int PageSize) DraftLayout(float width, float height, int count, bool viaBeacon)
    {
        var bounds = EditorBounds(width, count);
        if (!viaBeacon) return (bounds, 6);

        // Allow for the speed and arrival controls, then up to 110 px of route estimates.
        if (bounds.Bottom + 80 + 74 + 110 <= height)
        {
            bounds.Bottom += 80;
            return (bounds, 6);
        }
        bounds = EditorBounds(width, Math.Min(2, count));
        bounds.Bottom += 56;
        return (bounds, 2);
    }

    private void DrawDraft(SKCanvas canvas, AuthoritativeSnapshot world)
    {
        _routeActions.Clear();
        if (_flightCard.Draft is not { } draft) return;
        int n = draft.Points.Length;
        var beacon = world.DemoCampaign?.Survey?.LocalBeacon;
        bool viaBeacon = beacon != null && draft.Points.Any(p => p.ObjectId == beacon.Id ||
            p.X == beacon.X && p.Y == beacon.Y);
        var (r, pageSize) = DraftLayout(_uiViewportW, _uiViewportH, n, viaBeacon);
        _draftBounds = r;
        float width = r.Width, top = r.Top;
        int rows = n <= 1 ? 0 : Math.Min(pageSize / 2, (n + 1) / 2);
        using var fill = new SKPaint { Color = new SKColor(9, 22, 32, 248) };
        canvas.DrawRoundRect(r, 5, 5, fill);
        void Button(string label, int i, int count, float y, Action click, bool selected = false, float height = 32)
        {
            var rect = EditorAction(r, i, count, y, height);
            _routeActions.Add((rect, click));
            bool arrow = label is "↑" or "↓";
            MenuStyle.DrawButton(canvas, rect, arrow ? "" : label, selected || rect.Contains(_uiMouseX, _uiMouseY) ? ButtonState.Hovered : ButtonState.Normal);
            if (arrow)
            {
                using var pen = new SKPaint { Color = SKColors.White, StrokeWidth = 2, IsAntialias = true };
                float x = rect.MidX, tip = rect.MidY + (label == "↑" ? -7 : 7);
                canvas.DrawLine(x, tip, x, 2 * rect.MidY - tip, pen);
                canvas.DrawLine(x, tip, x - 6, rect.MidY, pen);
                canvas.DrawLine(x, tip, x + 6, rect.MidY, pen);
            }
        }
        string finish = draft.FinalMode ?? FlightFinal.Stop;
        var journal = _journalStops.GetValueOrDefault(draft.Points[^1])?.Goal;
        string title = journal == null ? $"{FlightText("Route")} {n}/16 · {FlightText(finish)}"
            : $"{FlightText(finish)} · {Station.ChapterAction.Text("range")} {journal.RadiusKm:0.#} {Localization.Get("Aurora.Job.km")} · {(journal.Kind == "beacon" ? Station.ChapterAction.Text("beacon") : Localization.Get(journal.NameKey))}";
        FlightLine(canvas, title, r.Left + 8, top + 20, width - (n > pageSize ? 100 : 16));
        string key = _flightCard.Pending == null
            ? _routeIssue ?? DraftHint(draft, FindPlayerShipMotion(world), PanelEngine?.EngineMotion) : "Pending";
        var hint = _flightCard.Error is { } error ? Localization.FlightError(error) : PreviewHint(key, journal != null);
        FlightLine(canvas, hint, r.Left + 8, top + 43, width - 16);
        int first = (_routeRow / pageSize) * pageSize;
        if (n > pageSize)
        {
            var pager = SKRect.Create(r.Right - 88, top + 1, 84, 23);
            _routeActions.Add((pager, () => _routeRow = first + pageSize < n ? first + pageSize : 0));
            MenuStyle.DrawButton(canvas, pager, $"{first / pageSize + 1}/{(n + pageSize - 1) / pageSize}  >", ButtonState.Normal);
        }
        float y = top + 50;
        if (rows > 0) for (int k = first; k < Math.Min(first + pageSize, n); k++)
        {
            int i = k; var p = draft.Points[i];
            Button($"{i + 1} · " + (p.ObjectId ?? $"{p.X:0}, {p.Y:0}"), i % 2, 2, y + (i - first) / 2 * 24, () => _routeRow = i, i == _routeRow, 24);
        }
        y += rows * 24;
        Button("↑", 0, 4, y, () => ChangeRoute("up")); Button("↓", 1, 4, y, () => ChangeRoute("down"));
        Button(FlightText("Remove"), 2, 4, y, () => ChangeRoute("remove")); Button(FlightText("Clear"), 3, 4, y, () => ChangeRoute("clear"));
        void Finish(string mode)
        {
            bool live = mode is FlightFinal.Follow or FlightFinal.Dock || mode == FlightFinal.Near && _routeObject != null;
            var p = live ? new FlightPoint(null, null, _routeObject) : _routeCoordinate;
            bool Apply(double? km)
            {
                if (_flightCard.Draft != draft || FinishRoute(draft, mode, p, km) is not { } next) return false;
                _flightCard.Draft = next; _routeIssue = null; return true;
            }
            if (live && _routeObject == null) { _routeIssue = "NeedObject"; return; }
            if (mode is FlightFinal.Follow or FlightFinal.Near) NumberEdit(km => Apply(km), FlightText("RangeInput"));
            else Apply(null);
        }
        y += 34;
        Button(FlightText("Stop"), 0, 3, y, () => Finish(FlightFinal.Stop));
        Button(FlightText("PassThrough"), 1, 3, y, () => Finish(FlightFinal.Pass));
        Button(FlightText("Near"), 2, 3, y, () => Finish(FlightFinal.Near));
        y += 34;
        Button(FlightText("Dock"), 0, 3, y, () => Finish(FlightFinal.Dock));
        Button(FlightText("Follow"), 1, 3, y, () => Finish(FlightFinal.Follow));
        if (_routeGoal is { } goal) Button(string.Format(FlightText("Objective"), goal.RadiusKm), 2, 3, y,
            () => _flightCard.Draft = FinishRoute(draft, FlightFinal.Near, _routeCoordinate, objective: goal), draft.RadiusSource == "Objective");
        y += 36;
        Button(FlightText("Start"), 0, 2, y, () => StartDraft(draft), height: 42);
        Button(journal == null ? FlightText("Cancel") : Station.ChapterAction.Text("clear"), 1, 2, y, ClearDraft, height: 42);
        if (viaBeacon)
        {
            var reserve = Station.BeaconReserveView.Create(world.DemoCampaign?.Shop?.BeaconRange, Localization.Get);
            reserve.Draw(canvas, r.Left + 8, r.Bottom - (pageSize == 2 ? 44 : 68), width - 16, pageSize == 2);
        }
    }

    private AuthoritativeSnapshot? _routeSnapshot;
    private FlightRequest? _routePreview;
    private NavigationTrajectoryProjector.RouteLine? _routeLine;
    internal static IEnumerable<(int Number, FlightPoint Point)> Numbered(FlightRequest r) =>
        PilotNavigation.IsApproachTo(r) ? [] : r.Points.Select((p, i) => (i + 1, p));

    private void DrawRoutePath(SKCanvas canvas, int width, int height)
    {
        if (_mapPresentationSnapshot is not { } world || FindPlayerShipMotion(world) is not { } player ||
            PanelEngine?.EngineMotion is not { } limits) return;
        var running = world.Flight is { Request.Mode: FlightModes.Route, Status: FlightStatus.Running or FlightStatus.Paused } a ? a : null;
        var request = _flightCard.Draft ?? running?.Request;
        if (request == null || !request.HasValidRoute()) return;
        int current = _flightCard.Draft == null ? running!.Index : 0;
        var target = ObservedContact(world, request.Points[^1].ObjectId);
        if (request.Points[^1].IsObject && target == null) return;
        using var label = new SKPaint { TextSize = 16, IsAntialias = true, Color = SKColors.White };
        using var fill = new SKPaint { Color = new SKColor(20, 57, 76) };
        var marker = target == null || PilotNavigation.IsApproachTo(request) ? target : DrawnContact(target.ObjectId) ?? target;
        foreach (var (number, point) in Numbered(request))
        {
            var (x, y) = _camera.WorldToScreen(point.X ?? marker!.X, point.Y ?? marker!.Y, width, height);
            fill.Color = number == current + 1 ? new SKColor(10, 130, 120) : new SKColor(20, 57, 76);
            canvas.DrawCircle((float)x, (float)y, 13, fill);
            var text = number.ToString();
            canvas.DrawText(text, (float)x - label.MeasureText(text) / 2, (float)y + 6, label);
            if (number == request.Points.Length && request.DistanceKm is double radius)
            {
                using var ring = new SKPaint { Style = SKPaintStyle.Stroke, Color = SKColors.Turquoise };
                canvas.DrawCircle((float)x, (float)y, (float)(radius * 10 * _camera.PixelsPerWorldUnit), ring);
            }
        }
        if (_flightCard.Draft == null && running?.Status == FlightStatus.Paused)
        {
            // Waypoints describe the suspended plan. Keep the live drift as the only prediction.
            _routeLine = null;
            _routeSnapshot = null;
            using var dash = SKPathEffect.CreateDash([5, 7], 0);
            using var pen = new SKPaint { Color = new SKColor(137, 166, 181, 140), StrokeWidth = 1.5f, PathEffect = dash };
            var origin = FindPlayerShip(_renderStates)?.Pose ?? new RenderMotion(player);
            var from = _camera.WorldToScreen(origin.X, origin.Y, width, height);
            foreach (var point in request.Points.AsSpan(current..))
            {
                var to = _camera.WorldToScreen(point.X ?? marker!.X, point.Y ?? marker!.Y, width, height);
                canvas.DrawLine((float)from.Item1, (float)from.Item2, (float)to.Item1, (float)to.Item2, pen);
                from = to;
            }
            return;
        }
        if (_flightCard.Draft == null && CruiseLimit.FixedPass(request)) return;
        if (_flightCard.Draft == null || request.PilotSpeed || !ReferenceEquals(world, _routeSnapshot) || _routePreview != request)
        {
            _routeSnapshot = world; _routePreview = request;
            var state = RoutePlan.Select(new("preview", player.ObjectId, PlayerEngineModuleId, request, SpeedLimitKmS: CruiseLimit.Resolve(request, limits.MaxSpeedKmS),
                DockRangeKm: target?.DockingRangeKm ?? 200), current);
            var ship = request.PilotSpeed ? player : PreviewShip(player);
            _routeLine = Forecast(world, new(_flightCard.Draft == null ? running! : state, ship, target, limits.AccelerationKmS2, limits.AccelerationKmS2,
                limits.MaxSpeedKmS, limits.TurnRateDegPerSec, world.MotionTimeMs, 0));
        }
        if (_routeLine is not { } line) return;
        DrawProjectedLine(canvas, line, width, height);
        bool approachTo = PilotNavigation.IsApproachTo(request);
        if (!approachTo && request.Points.Length == 1 && request.Points[0].IsCoordinate) DrawNavigationTargetMarker(canvas, request.Points[0].X!.Value, request.Points[0].Y!.Value, width, height);
        if (approachTo || (request.PilotSpeed && line.Final.Reason != null)) return;
        var end = line.Points[^1];
        var (sx, sy) = _camera.WorldToScreen(end.X, end.Y, width, height);
        canvas.DrawText(line.JoinMs is long ms ? string.Format(FlightText("JoinTime"), ms / 1000d) : FlightText(request.FinalMode ?? FlightFinal.Stop),
            (float)sx + 14, (float)sy - 10, label);
    }
}
