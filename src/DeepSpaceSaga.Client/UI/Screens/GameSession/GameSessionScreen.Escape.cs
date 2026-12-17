using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Client.UI.Controls;
using SkiaSharp;

namespace DeepSpaceSaga.Client.UI.Screens.GameSession;

public sealed partial class GameSessionScreen
{
    private SKRect _returnRect;
    private AuthoritativeSnapshot? _escapeSnapshot;
    private List<FutureTrajectoryPoint>? _escapePath;
    internal static bool LockedByEncounter(WorldEncounterSnapshot? encounter) => encounter is { Phase: not WorldEncounterPhases.Finished };

    internal static bool ThreatVisible(AuthoritativeSnapshot? world, string? id) => world != null && id != null &&
        !LockedByEncounter(world.DemoCampaign?.WorldEncounter) && (world.Objects.Any(o => o.ObjectId == id && o.RelationToPlayer == PlayerRelation.Enemy && !o.IsDestroyed)
            || world.DemoCampaign?.Encounters?.Groups.Any(g => g.Id == id && g.IsDetected && g.ObservationAgeMotionMs == 0) == true);

    internal static FlightRequest? ReturnAction(FlightState? state, bool resume) => state is
    { Status: not FlightStatus.Running, SuspendedRoute: { Status: FlightStatus.Paused } route } ?
        new(resume ? FlightModes.Resume : FlightModes.Cancel, ExpectedId: route.Id) : null;

    private bool ReturnClick(float x, float y)
    {
        if (!_returnRect.Contains(x, y)) return false;
        if (!LockedByEncounter(_buffer.Latest?.Snapshot.DemoCampaign?.WorldEncounter) && ReturnAction(_flightCard.Active, x < _returnRect.MidX) is { } action)
            SubmitFlight(action);
        return true;
    }

    private void DrawReturn(SKCanvas canvas, AuthoritativeSnapshot world)
    {
        _returnRect = SKRect.Empty;
        if (world.Flight?.SuspendedRoute == null || _flightBounds.IsEmpty || _flightCard.Draft != null ||
            LockedByEncounter(world.DemoCampaign?.WorldEncounter)) return;
        var r = SKRect.Create(_flightBounds.Left, _flightBounds.Top - 72, _flightBounds.Width, 34);
        if (world.Flight.Status == FlightStatus.Running)
        {
            canvas.DrawText(FlightText("RouteOnHold"), r.Left + 5, r.Top + 23, _panelTextPaint);
            return;
        }
        _returnRect = r;
        MenuStyle.DrawButton(canvas, SKRect.Create(r.Left, r.Top, r.Width / 2, 34), FlightText("Resume"), ButtonState.Normal);
        MenuStyle.DrawButton(canvas, SKRect.Create(r.MidX, r.Top, r.Width / 2, 34), FlightText("Cancel"), ButtonState.Normal);
    }

    private void DrawEscapePath(SKCanvas canvas, int w, int h)
    {
        if (_buffer.Latest?.Snapshot is not { Flight: { Status: FlightStatus.Running, Request.Mode: FlightModes.Escape } s } world ||
            !ThreatVisible(world, s.TargetId) || FindPlayerShipMotion(world) is not { } p || PanelEngine?.EngineMotion is not { } l) return;
        if (!ReferenceEquals(_escapeSnapshot, world))
        {
            _escapeSnapshot = world;
            _escapePath = NavigationTrajectoryProjector.EscapePath(new(s, p, ObservedContact(world, s.TargetId), l.AccelerationKmS2, l.AccelerationKmS2,
                l.MaxSpeedKmS, l.TurnRateDegPerSec, world.MotionTimeMs, 0));
        }
        if (_escapePath is { Count: > 1 }) _depthRenderer.DrawNavigationTrajectory(canvas, _escapePath, _camera, w, h);
    }
}
