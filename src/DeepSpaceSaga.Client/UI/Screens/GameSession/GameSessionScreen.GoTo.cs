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

    internal static string DraftHint(FlightRequest draft, ObjectMotionSnapshot? ship, EngineMotionLimitsSnapshot? limits) =>
        ship != null && ArrivalFrame(draft, ship, limits) is { } frame && ArrivalPlan.GoAround(frame)
            ? draft.PilotSpeed ? "BrakingDistance" : "GoAroundWarning" : "RouteHint";

    internal static FlightFrame? ArrivalFrame(FlightRequest? request, ObjectMotionSnapshot ship, EngineMotionLimitsSnapshot? limits)
    {
        if (request is not { Mode: FlightModes.Route, FinalMode: FlightFinal.Stop, Points.Length: 1 } ||
            !request.Points[0].IsCoordinate || limits is not { AccelerationKmS2: > 0, MaxSpeedKmS: > 0, TurnRateDegPerSec: > 0 }) return null;
        var point = request.Points[0];
        var order = new FlightState("preview", ship.ObjectId, "", request, X: point.X, Y: point.Y, SpeedLimitKmS: CruiseLimit.Resolve(request, limits.MaxSpeedKmS));
        return new(order, ship with { TurnHoldRateDegPerSec = null, SpeedHoldAccelerationKmS2 = null, SpeedHoldLatched = false },
            null, limits.AccelerationKmS2, limits.AccelerationKmS2, limits.MaxSpeedKmS, limits.TurnRateDegPerSec, 0, 0);
    }

}
