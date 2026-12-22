using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Motion;
using SkiaSharp;

namespace DeepSpaceSaga.Client.UI.Screens.GameSession;

public sealed partial class GameSessionScreen
{
    private bool _openPort;
    private AuthoritativeSnapshot? _portSnapshot;
    private List<FutureTrajectoryPoint>? _portPath;

    internal static string? PortAction(AuthoritativeSnapshot? world, string? id)
    {
        if (world == null || id == null || world.ActiveDialogue != null || FindPlayerShipMotion(world) is not { } p ||
            ObservedContact(world, id) is not { } station || station.ObjectType != "Station") return null;
        if (p.IsDocked) return p.DockedStationObjectId == id ? "PortRelease" : null;
        if (world.Flight is { Request.Mode: FlightModes.AutoDock, Status: FlightStatus.Running }) return "PortWait";
        if (station.DockingRangeKm is not double radius || world.InstalledModules.IsDefaultOrEmpty ||
            !ManeuverEngineReady(world.InstalledModules.FirstOrDefault(m => !m.CommandTypeIds.IsDefaultOrEmpty &&
                m.CommandTypeIds.Contains(NavigationComputerCommandTypes.Dock)))) return "PortDenied";
        return PortStep(world.DemoCampaign?.Aurora?.Phase == "rescued",
            ArrivalPlan.Range(p, station.X, station.Y) <= radius && VelocityPlan.Compatible(p, station));
    }

    internal static string PortStep(bool first, bool ready) => ready ? "PortReady" : first ? "FirstManual" : "PortApproach";

    private bool ChoosePort(string action, string id)
    {
        if (action is not ("PortReady" or "PortApproach" or "PortRelease" or "FirstManual" or "PortWait" or "PortDenied")) return false;
        if (action != PortAction(_buffer.Latest?.Snapshot, id) || _flightCard.Pending != null) return true;
        if (action == "PortRelease") _openPort = true;
        if (action == "PortApproach") SubmitFlight(new(FlightModes.AutoDock), id);
        if (action == "PortReady" && ResolveModuleId(NavigationComputerCommandTypes.Dock) is { } module &&
           _buffer.Latest?.Snapshot.PlayerShipObjectId is { } ship && _handle != null)
            _ = _handle.SendCommandAsync(ship, module, NavigationComputerCommandTypes.Dock, id);
        return true;
    }

    private void DrawPortPath(SKCanvas canvas, int w, int h)
    {
        if (_mapPresentationSnapshot is not { ActiveDialogue: null, Flight: { Status: FlightStatus.Running, Request.Mode: FlightModes.AutoDock, Phase: "PortApproach" } s } world ||
            PanelEngine?.EngineMotion is not { } l || FindPlayerShipMotion(world) is not { } p || ObservedContact(world, s.TargetId) is not { } port) return;
        if (!ReferenceEquals(world, _portSnapshot))
        {
            _portSnapshot = world;
            _portPath = NavigationTrajectoryProjector.PortPath(new(s, p, port, l.AccelerationKmS2, l.AccelerationKmS2, l.MaxSpeedKmS, l.TurnRateDegPerSec, world.MotionTimeMs, 0));
        }
        if (_portPath is not { Count: > 1 } path) return;
        _depthRenderer.DrawNavigationTrajectory(canvas, path, _camera, w, h);
        if (ArrivalPlan.Range(p, port.X, port.Y) < s.DockRangeKm + 80 * l.MaxSpeedKmS * 30)
            DrawNavigationTargetMarker(canvas, path[^1].X, path[^1].Y, w, h);
    }
}
