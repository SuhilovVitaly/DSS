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

    private bool ChooseDraft(float x, float y)
    {
        if (_flightCard.Draft is not { } draft || !_draftBounds.Contains(x, y)) return false;
        if (y < _draftBounds.Bottom - 40 || _flightCard.Pending != null) return true;
        if (x >= _draftBounds.MidX) _flightCard.Draft = null;
        else if (ManeuverEngineReady(PanelEngine)) SubmitFlight(draft);
        return true;
    }

    private void DrawDraft(SKCanvas canvas, AuthoritativeSnapshot world)
    {
        if (_flightCard.Draft is not { } draft || FindPlayerShipMotion(world) is not { } player) return;
        var frame = ArrivalFrame(draft, player, PanelEngine?.EngineMotion);
        var hint = frame == null || !ManeuverEngineReady(PanelEngine) ? FlightText("ArriveDenied") :
            ArrivalPlan.GoAround(frame) ? FlightText("GoAround") : FlightText("Frozen");
        float w = Math.Min(_uiViewportW - 16, 390);
        _draftBounds = SKRect.Create((_uiViewportW - w) / 2, 96, w, 104);
        var r = _draftBounds;
        using var paint = new SKPaint { Color = new SKColor(9, 22, 32, 248) };
        canvas.DrawRoundRect(r, 4, 4, paint);
        canvas.DrawText($"{FlightText("GoTo")} · {frame?.State.X:0}, {frame?.State.Y:0}", r.Left + 8, r.Top + 23, _panelTextPaint);
        canvas.DrawText(hint, r.Left + 8, r.Top + 49, _panelTextPaint);
        MenuStyle.DrawButton(canvas, SKRect.Create(r.Left + 4, r.Bottom - 40, w / 2 - 6, 36), FlightText("Start"), ButtonState.Normal);
        MenuStyle.DrawButton(canvas, SKRect.Create(r.MidX + 2, r.Bottom - 40, w / 2 - 6, 36), FlightText("Cancel"), ButtonState.Normal);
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
