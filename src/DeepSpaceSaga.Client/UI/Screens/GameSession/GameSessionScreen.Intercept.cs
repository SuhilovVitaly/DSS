using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Motion;
using SkiaSharp;

namespace DeepSpaceSaga.Client.UI.Screens.GameSession;

public sealed partial class GameSessionScreen
{
    private AuthoritativeSnapshot? _warningSnapshot;
    private long? _earlyMs;
    private string[] MapActions(bool lesson)
    {
        if (_pointObject == null) return _pointGoal == null ? ["PickDistance", "AppendPoint"] : ["Objective", "PickDistance", "AppendPoint"];
        if (_buffer.Latest?.Snapshot is not { } world || ObservedContact(world, _pointObject) is not { } contact)
            return ["AppendPoint"];
        if (!lesson && _meetOpen) return ["Fast", "Rendezvous", "PickDistance"];
        if (!lesson && _sideOpen) return ["Clockwise", "Counterclockwise"];
        if (!lesson && _escortOpen) return EscortOptions;
        if (_syncOpen) return ContactActions(lesson);
        string[] actions = ContextActions(lesson, contact.ObjectType == "Station", ThreatVisible(_buffer.Latest?.Snapshot, _pointObject));
        if (!lesson && ThreatVisible(_buffer.Latest?.Snapshot, _pointObject)) actions = [.. actions, "Escape"];
        return PortAction(_buffer.Latest?.Snapshot, _pointObject) is { } port ? [.. actions, port] : actions;
    }

    internal static string InterceptReason(string code) => FlightText(code switch
    {
        "horizon" => "Horizon",
        "unreachable" => "Unreachable",
        _ => "Captured"
    });

    private PirateGroupSnapshot? GroupAt(float x, float y)
    {
        if (_buffer.Latest?.Snapshot.DemoCampaign?.Encounters is not { } data) return null;
        foreach (var group in data.Groups)
        {
            if (!group.IsDetected) continue;
            var (sx, sy) = _camera.WorldToScreen(group.X, group.Y, _viewportW, _viewportH);
            if (Math.Abs(x - sx) < 18 && Math.Abs(y - sy) < 18) return group;
        }
        return null;
    }

    internal static ObjectMotionSnapshot? ObservedContact(AuthoritativeSnapshot world, string? id)
    {
        if (id == null || id == world.PlayerShipObjectId) return null;
        var ship = world.Objects.FirstOrDefault(o => o.ObjectId == id && !o.IsMapOnly && !o.IsDestroyed && o.RenderObjectType != SpaceObjectType.UnknownSpaceObject);
        if (ship != null) return ship;
        var group = world.DemoCampaign?.Encounters?.Groups.FirstOrDefault(g => g.IsDetected && g.ObservationAgeMotionMs == 0 && g.Id == id);
        if (group == null) return null;
        double vx = group.VelocityXWorldUnitsPerSecond, vy = group.VelocityYWorldUnitsPerSecond;
        return new(id, group.X, group.Y, Math.Sqrt(vx * vx + vy * vy) / 10, ArrivalPlan.Bearing(vx, vy));
    }

    // Overlays share the rendered contact, including visual reconciliation
    // and paused anchors. Never promote a stale pose to a visible contact.
    private ObjectMotionSnapshot? DrawnContact(string? id)
    {
        if (_mapPresentationSnapshot is not { } world || ObservedContact(world, id) is not { } observed) return null;
        if (FindRenderStateById(id) is { } state) return state.Predicted;
        long elapsed = _travelEstimateMotionTimeMs - world.MotionTimeMs;
        return elapsed > 0 ? _predictor.Predict(observed, elapsed) : observed;
    }

    internal static MeetingPlan.Contact? MeetingMarker(AuthoritativeSnapshot world) =>
        world.Flight is
        {
            Status: FlightStatus.Running, Request.Mode: FlightModes.Intercept, Request.InterceptKind: not "Match",
            MeetingX: double x, MeetingY: double y, MeetingMs: long ms
        } order &&
            ObservedContact(world, order.TargetId) != null ? new(x, y, ms) : null;

    private void DrawMeeting(SKCanvas canvas, int width, int height)
    {
        if (_mapPresentationSnapshot is not { Flight: { } order } world) return;
        var contact = MeetingMarker(world);
        bool dynamicIntercept = PilotNavigation.IsDynamicIntercept(order.Request);
        if (dynamicIntercept)
        {
            // The engine's current tangent can end far from the projected powered intercept.
            if (_dashboardLine is not { Leg: { } leg, Final: { MeetingX: double mx, MeetingY: double my } end } ||
                end.Id != order.Id || end.TargetId != order.TargetId || order.Status != FlightStatus.Running) return;
            contact = new(mx, my, leg.Ms);
        }
        if (contact is not { } marker) return;
        DrawNavigationTargetMarker(canvas, marker.X, marker.Y, width, height);
        var (x, y) = _camera.WorldToScreen(marker.X, marker.Y, width, height);
        canvas.DrawText(string.Format(FlightText("ExitSpeed"), marker.Ms / 1000d), (float)x + 10, (float)y - 10, _panelTextPaint);
        if (dynamicIntercept && (order.PilotTargetMps != null || FindPlayerShipMotion(world)?.SpeedHoldAccelerationKmS2 != null)) return;
        if (!ReferenceEquals(world, _warningSnapshot))
        {
            _warningSnapshot = world;
            _earlyMs = null;
            if (world.DemoCampaign?.Encounters?.Groups.Any(g => g.Id == order.TargetId && g.IsDetected) == true &&
                PanelEngine?.EngineMotion is { } limits && FindPlayerShipMotion(world) is { } player)
            {
                var result = NavigationTrajectoryProjector.PredictMeeting(new(order, player, ObservedContact(world, order.TargetId),
                    limits.AccelerationKmS2, limits.AccelerationKmS2, limits.MaxSpeedKmS, limits.TurnRateDegPerSec, 0, 0), true);
                _earlyMs = result.Warning?.Ms;
            }
        }
        if (_earlyMs < marker.Ms) canvas.DrawText(string.Format(FlightText("Early"), _earlyMs / 1000d), (float)x + 10, (float)y + 14, _panelTextPaint);
    }
}
