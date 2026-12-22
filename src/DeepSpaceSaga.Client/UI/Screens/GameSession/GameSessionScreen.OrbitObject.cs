using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Motion;
using SkiaSharp;

namespace DeepSpaceSaga.Client.UI.Screens.GameSession;

public sealed partial class GameSessionScreen
{
    private bool _sideOpen;
    private AuthoritativeSnapshot? _orbitSnapshot;
    private List<FutureTrajectoryPoint>? _orbitPath;

    internal static FlightRequest? CircleRequest(double radius, bool clockwise) => radius is > 0 and < double.PositiveInfinity ?
        new(FlightModes.OrbitObject, DistanceKm: radius, Clockwise: clockwise) : null;

    private void EditCircle(string target, bool clockwise)
    {
        NumberEdit(value =>
        {
            if (CircleRequest(value, clockwise) is not { } request || _flightCard.Pending != null) return false;
            SubmitFlight(request, target);
            return true;
        }, FlightText(clockwise ? "Clockwise" : "Counterclockwise") + " · " + FlightText("RadiusInput"));
    }

    private FlightFrame? OrbitFrame(AuthoritativeSnapshot world) =>
        world.Flight is { Status: FlightStatus.Running, Request.Mode: FlightModes.OrbitObject } order &&
        PanelEngine?.EngineMotion is { } l && FindPlayerShipMotion(world) is { } p && ObservedContact(world, order.TargetId) is { } t ?
        new(order, p, t, l.AccelerationKmS2, l.AccelerationKmS2, l.MaxSpeedKmS, l.TurnRateDegPerSec, world.MotionTimeMs, 0) : null;

    private string CircleDetail(AuthoritativeSnapshot world, FlightState order)
    {
        string side = order.Request.Clockwise == true ? "↻" : "↺";
        string label = $"{side} {order.Request.DistanceKm:0.##} · {FlightText(order.Phase)}";
        if (order.Request.PilotSpeed || OrbitFrame(world) is not { } frame) return label;
        return label + " · " + string.Format(FlightText("OrbitRate"), ResidualMps(order), OrbitSpeedLimit.Solve(frame).SpeedKmS * 1000);
    }

    private void DrawOrbitPath(SKCanvas canvas, int w, int h)
    {
        if (_mapPresentationSnapshot is not { } world || OrbitFrame(world) is not { } frame) return;
        if (!ReferenceEquals(world, _orbitSnapshot))
        {
            _orbitSnapshot = world;
            _orbitPath = NavigationTrajectoryProjector.OrbitPath(frame);
        }
        if (_orbitPath is { Count: > 1 }) _depthRenderer.DrawNavigationTrajectory(canvas, _orbitPath, _camera, w, h);
    }
}
