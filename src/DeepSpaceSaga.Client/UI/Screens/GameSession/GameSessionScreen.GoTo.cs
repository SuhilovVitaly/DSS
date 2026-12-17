using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Client.UI.Controls;
using DeepSpaceSaga.Motion;
using SkiaSharp;

namespace DeepSpaceSaga.Client.UI.Screens.GameSession;

public sealed partial class GameSessionScreen
{
    private SKRect _draftBounds;
    internal static FlightRequest FreezePoint(FlightPoint point) =>
        new(FlightModes.Route, Points: [new(point.X, point.Y)], FinalMode: FlightFinal.Stop);

    internal static FlightFrame? ArrivalFrame(FlightRequest? request, ObjectMotionSnapshot ship, EngineMotionLimitsSnapshot? limits)
    {
        if (request is not { Mode: FlightModes.Route, FinalMode: FlightFinal.Stop, Points.Length: 1 } ||
            !request.Points[0].IsCoordinate || limits is not { AccelerationKmS2: > 0, MaxSpeedKmS: > 0, TurnRateDegPerSec: > 0 }) return null;
        var point = request.Points[0];
        var order = new FlightState("preview", ship.ObjectId, "", request, X: point.X, Y: point.Y, SpeedLimitKmS: CruiseLimit.Resolve(request, limits.MaxSpeedKmS));
        return new(order, ship with { TurnHoldRateDegPerSec = null, SpeedHoldAccelerationKmS2 = null, SpeedHoldLatched = false },
            null, limits.AccelerationKmS2, limits.AccelerationKmS2, limits.MaxSpeedKmS, limits.TurnRateDegPerSec, 0, 0);
    }

    private void DrawArrivalProjection(SKCanvas canvas, ObjectMotionSnapshot ship, int width, int height)
    {
        var current = _buffer.Latest?.Snapshot.Flight;
        var request = _flightCard.Draft ?? (current?.Status == FlightStatus.Running ? current.Request : null);
        if (ArrivalFrame(request, ship, PanelEngine?.EngineMotion) is not { } frame) return;
        var path = NavigationTrajectoryProjector.StopPath(frame);
        _depthRenderer.DrawNavigationTrajectory(canvas, path, _camera, width, height);
        DrawNavigationTargetMarker(canvas, frame.State.X!.Value, frame.State.Y!.Value, width, height);
    }
}
