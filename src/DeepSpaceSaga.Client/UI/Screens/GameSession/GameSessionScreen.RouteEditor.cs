using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Motion;
using DeepSpaceSaga.Client.UI.Controls;
using SkiaSharp;

namespace DeepSpaceSaga.Client.UI.Screens.GameSession;

public sealed partial class GameSessionScreen
{
    private int _routeRow, _dragRoute = -1;
    private string? _routeObject;
    private AuroraTarget? _routeGoal;
    private FlightPoint _routeCoordinate;
    private SKRect _routeToggle, _routeEdit;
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

    private void OpenRoute(FlightPoint point, string? id)
    {
        _proposal = null;
        _flightCard.Draft = FreezePoint(point) with { PilotSpeed = true }; _routeRow = 0; _dragRoute = -1;
        _routeCoordinate = point; _routeGoal = _pointGoal; _routeObject = id; _routeIssue = null;
    }

    private void ChangeRoute(string edit, FlightPoint p = default)
    {
        if (_flightCard.Draft is not { } draft || _flightCard.Pending != null) return;
        var next = EditRoute(draft, _routeRow, edit, p);
        _routeIssue = next == draft && edit == "add" ? "RouteFull" : null;
        if (next == draft) return;
        _flightCard.Draft = next;
        if (next == null) return;
        if (next.Points[^1] != draft.Points[^1])
        {
            _routeCoordinate = next.Points[^1]; _routeGoal = null; _routeObject = null;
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
        ChangeRoute("add", point);
        if (_flightCard.Draft != draft) { _routeObject = goal != null ? null : contact?.ObjectId; _routeGoal = goal; }
        return true;
    }

    private bool DragRoute(float x, float y)
    {
        if (_dragRoute < 0 || _flightCard.Draft == null) return false;
        var (wx, wy) = _camera.ScreenToWorld(x, y, _viewportW, _viewportH);
        _routeRow = _dragRoute;
        ChangeRoute("drag", new(wx, wy)); return true;
    }

    private void DrawDraft(SKCanvas canvas, AuthoritativeSnapshot world)
    {
        _routeActions.Clear();
        if (_flightCard.Draft is not { } draft) return;
        int n = draft.Points.Length;
        var r = _draftBounds = EditorBounds(_uiViewportW, n);
        float width = r.Width, top = r.Top;
        int rows = n <= 1 ? 0 : Math.Min(3, (n + 1) / 2);
        using var fill = new SKPaint { Color = new SKColor(9, 22, 32, 248) };
        canvas.DrawRoundRect(r, 5, 5, fill);
        void Button(string label, int i, int count, float y, Action click, bool selected = false, float height = 32)
        {
            var rect = EditorAction(r, i, count, y, height);
            _routeActions.Add((rect, click));
            MenuStyle.DrawButton(canvas, rect, label, selected || rect.Contains(_uiMouseX, _uiMouseY) ? ButtonState.Hovered : ButtonState.Normal);
        }
        string finish = draft.FinalMode ?? FlightFinal.Stop;
        canvas.DrawText($"{FlightText("Route")} {n}/16 · {FlightText(finish)}", r.Left + 8, top + 20, _panelTextPaint);
        var hint = _flightCard.Error is { } error ? Localization.FlightError(error) : FlightText(_flightCard.Pending == null ? _routeIssue ?? DraftHint(draft, FindPlayerShipMotion(world), PanelEngine?.EngineMotion) : "Pending");
        FlightLine(canvas, hint, r.Left + 8, top + 43, width - 16);
        int first = (_routeRow / 6) * 6;
        if (n > 6)
        {
            var pager = SKRect.Create(r.Right - 88, top + 1, 84, 23);
            _routeActions.Add((pager, () => _routeRow = first + 6 < n ? first + 6 : 0));
            MenuStyle.DrawButton(canvas, pager, $"{first / 6 + 1}/{(n + 5) / 6}  →", ButtonState.Normal);
        }
        float y = top + 50;
        if (rows > 0) for (int k = first; k < Math.Min(first + 6, n); k++)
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
        Button(FlightText("Start"), 0, 2, y, () => { if (ManeuverEngineReady(PanelEngine) && draft.HasValidRoute()) SubmitFlight(draft); else _routeIssue = "ArriveDenied"; }, height: 42);
        Button(FlightText("Cancel"), 1, 2, y, () => _flightCard.Draft = null, height: 42);
    }

    private AuthoritativeSnapshot? _routeSnapshot;
    private FlightRequest? _routePreview;
    private NavigationTrajectoryProjector.RouteLine? _routeLine;
    internal static IEnumerable<(int Number, FlightPoint Point)> Numbered(FlightRequest r) =>
        PilotNavigation.IsApproachTo(r) ? [] : r.Points.Select((p, i) => (i + 1, p));

    private void DrawRoutePath(SKCanvas canvas, int width, int height)
    {
        if (_buffer.Latest?.Snapshot is not { } world || FindPlayerShipMotion(world) is not { } player ||
            PanelEngine?.EngineMotion is not { } limits) return;
        var running = world.Flight is { Request.Mode: FlightModes.Route, Status: FlightStatus.Running or FlightStatus.Paused } a ? a : null;
        var request = _flightCard.Draft ?? running?.Request;
        if (request == null || !request.HasValidRoute()) return;
        int current = _flightCard.Draft == null ? running!.Index : 0;
        var target = ObservedContact(world, request.Points[^1].ObjectId);
        if (request.Points[^1].IsObject && target == null) return;
        using var label = new SKPaint { TextSize = 16, IsAntialias = true, Color = SKColors.White };
        using var fill = new SKPaint { Color = new SKColor(20, 57, 76) };
        foreach (var (number, point) in Numbered(request))
        {
            var (x, y) = _camera.WorldToScreen(point.X ?? target!.X, point.Y ?? target!.Y, width, height);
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
        if (_flightCard.Draft == null && CruiseLimit.FixedPass(request)) return;
        if (request.PilotSpeed || !ReferenceEquals(world, _routeSnapshot) || _routePreview != request)
        {
            _routeSnapshot = world; _routePreview = request;
            var state = RoutePlan.Select(new("preview", player.ObjectId, "", request, SpeedLimitKmS: CruiseLimit.Resolve(request, limits.MaxSpeedKmS),
                DockRangeKm: target?.DockingRangeKm ?? 200), current);
            _routeLine = Forecast(world, new(_flightCard.Draft == null ? running! : state, PreviewShip(player), target, limits.AccelerationKmS2, limits.AccelerationKmS2,
                limits.MaxSpeedKmS, limits.TurnRateDegPerSec, world.MotionTimeMs, 0));
        }
        if (_routeLine is not { } line) return;
        bool approachTo = PilotNavigation.IsApproachTo(request);
        if (!approachTo && request.Points.Length == 1 && request.Points[0].IsCoordinate) DrawNavigationTargetMarker(canvas, request.Points[0].X!.Value, request.Points[0].Y!.Value, width, height);
        if (line.Points.Count > 1)
        {
            CaptureDrawnTrajectory(player.ObjectId, "navigation", line.Points, isPlayer: true);
            DisplayedPlayerTrajectoryEnd = line.Points[^1];
            _depthRenderer.DrawNavigationTrajectory(canvas, line.Points, _camera, width, height);
        }
        if (approachTo || (request.PilotSpeed && line.Final.Reason != null)) return;
        var end = line.Points[^1];
        var (sx, sy) = _camera.WorldToScreen(end.X, end.Y, width, height);
        canvas.DrawText(line.JoinMs is long ms ? string.Format(FlightText("JoinTime"), ms / 1000d) : FlightText(request.FinalMode ?? FlightFinal.Stop),
            (float)sx + 14, (float)sy - 10, label);
    }

    private void DrawRouteToggle(SKCanvas canvas)
    {
        _routeEdit = _routeToggle = SKRect.Empty;
        if (_flightCard.Draft != null || _flightCard.Active is not { Request.Mode: FlightModes.Route, Status: FlightStatus.Running or FlightStatus.Paused } s || _flightBounds.IsEmpty) return;
        _routeToggle = SKRect.Create(_flightBounds.Left, _flightBounds.Top - (s.Request.PilotSpeed ? 36 : 70), _flightBounds.Width / 2 - 1, 32);
        if (!PilotNavigation.IsApproachTo(s.Request))
        {
            _routeEdit = SKRect.Create(_flightBounds.MidX + 1, _routeToggle.Top, _routeToggle.Width, 32);
            MenuStyle.DrawButton(canvas, _routeEdit, FlightText("EditRoute"), ButtonState.Normal);
        }
        MenuStyle.DrawButton(canvas, _routeToggle, $"{FlightText(s.Status == FlightStatus.Paused ? "Resume" : "Pause")} · {s.Index + 1}/{s.Request.Points.Length}", ButtonState.Normal);
    }

    private bool ToggleRouteClick(float x, float y)
    {
        if (_flightCard.Active is not { } s || _flightCard.Pending != null) return false;
        if (_routeEdit.Contains(x, y) && s.Request.Mode == FlightModes.Route)
        {
            _proposal = null;
            _flightCard.Draft = s.Request with { Points = s.Request.Points.RemoveRange(0, s.Index) };
            _routeRow = 0; _dragRoute = -1; _routeIssue = null; _routeGoal = null;
            _routeCoordinate = s.Request.Points[^1]; _routeObject = _routeCoordinate.ObjectId;
            if (_routeObject != null && _buffer.Latest?.Snapshot is { } world && ObservedContact(world, _routeObject) is { } p)
                _routeCoordinate = new(p.X, p.Y);
            return true;
        }
        if (!_routeToggle.Contains(x, y)) return false;
        SubmitFlight(new(s.Status == FlightStatus.Paused ? FlightModes.Resume : FlightModes.Pause, ExpectedId: s.Id));
        return true;
    }
}
