using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Client.UI.Controls;
using SkiaSharp;

namespace DeepSpaceSaga.Client.UI.Screens.GameSession;

public sealed partial class GameSessionScreen
{
    private bool _syncOpen;
    private float PointMenuHeight => 188 + (36 * MapActions(TeachingDock(_buffer.Latest?.Snapshot)).Length);

    internal static string[] ContactActions(bool lesson) => lesson
        ? ["SyncHeading", "SyncSpeed"]
        : ["SyncBoth", "SyncHeading", "SyncSpeed"];

    internal static string SyncCommand(string action) => action switch
    {
        "SyncHeading" => ShipEngineCommandTypes.DirectionSynchronization,
        "SyncSpeed" => ShipEngineCommandTypes.SpeedSynchronization,
        "SyncBoth" => ShipEngineCommandTypes.FlightOrder,
        _ => throw new ArgumentException(nameof(action))
    };

    private void SendContactAction(string action, string id)
    {
        if (_handle == null || _buffer.Latest?.Snapshot.PlayerShipObjectId is not { } ship) return;
        if (action == "Escape") { if (ThreatVisible(_buffer.Latest?.Snapshot, id)) SubmitFlight(new(FlightModes.Escape), id); return; }
        if (ChoosePort(action, id)) return;
        if (EscortOptions.Contains(action)) EditEscort(action, id);
        else if (action == "Fast") SubmitFlight(new(FlightModes.Intercept, InterceptKind: FlightRequest.CoastIntercept), id);
        else if (action == "SyncBoth") SubmitFlight(new(FlightModes.MatchVelocity), id);
        else if (TeachingDock(_buffer.Latest?.Snapshot))
            _ = _handle.SendCommandAsync(ship, PlayerEngineModuleId, SyncCommand(action), id);
        else if (_buffer.Latest?.Snapshot is { } world && ObservedContact(world, id) is { } target)
        {
            if (action == "SyncHeading")
            {
                _speedInput = null;
                SetCourse(target.Direction);
            }
            else if (action == "SyncSpeed" && TryNavigationSpeed(out _, out var maximum) && target.SpeedKmS <= maximum)
            {
                _speedInput = null;
                ClearManualSpeedInput();
                SubmitFlight(new(FlightModes.SetSpeed, SpeedMps: target.SpeedKmS * 1000));
            }
        }
    }

    internal static double? ResidualMps(FlightState? order) => order?.RelativeKmS * 1000;

    private void DrawContactActions(SKCanvas canvas, AuthoritativeSnapshot world)
    {
        int i = 0;
        foreach (var key in MapActions(TeachingDock(world)))
        {
            var rect = SKRect.Create(_pointMenu.Left, _pointMenu.Top + 150 + i++ * 36, 210, 34);
            MenuStyle.DrawButton(canvas, rect, key == "Objective" ? string.Format(FlightText(key), _pointGoal?.RadiusKm) : FlightText(key), rect.Contains(_uiMouseX, _uiMouseY) ? ButtonState.Hovered : ButtonState.Normal);
        }
    }
}
