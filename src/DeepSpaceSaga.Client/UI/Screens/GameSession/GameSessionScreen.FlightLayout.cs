using DeepSpaceSaga.Contracts;
using SkiaSharp;
using DeepSpaceSaga.Client.UI.Screens.GameSession.Controls;

namespace DeepSpaceSaga.Client.UI.Screens.GameSession;

public sealed partial class GameSessionScreen
{
    internal static SKRect FlightToolsAnchor(float width, float top, float w) =>
        SKRect.Create(width - PanelMargin - w, top, w, 0);

    internal static SKRect EditorBounds(float width, int count) =>
        SKRect.Create((width - Math.Min(390, width - 16)) / 2, 5, Math.Min(390, width - 16), 209 + (count <= 1 ? 0 : Math.Min(3, (count + 1) / 2)) * 24);
    internal static SKRect EditorAction(SKRect r, int index, int columns, float y, float height)
    {
        float w = (r.Width - 8) / columns;
        return SKRect.Create(r.Left + 4 + index * w, y, w - 2, height - 1);
    }
    private void FlightLine(SKCanvas canvas, string text, float x, float y, float width)
    {
        canvas.Save();
        canvas.Translate(x, y);
        canvas.Scale(Math.Min(1, width / Math.Max(1, _panelTextPaint.MeasureText(text))), 1);
        canvas.DrawText(text, 0, 0, _panelTextPaint);
        canvas.Restore();
    }

    private bool _pickRoute;
    private Task? _flightSend;
    internal static string OrderTarget(FlightState? order) => order?.TargetId ??
        (order?.X is double x && order.Y is double y ? $"{x:0}, {y:0}" : "");
    internal static string OwnerAction(string action) => action switch
    {
        FlightModes.Route or FlightModes.Intercept or "Escort" or FlightModes.MatchVelocity or FlightModes.SetSpeed => ShipEngineCommandTypes.FlightOrder,
        _ => action
    };
    private static bool IsFlightPicker(string action) => OwnerAction(action) != action || action == NavigationComputerCommandTypes.Dock;

    internal static string[] ContextActions(bool teaching, bool port, bool threat) =>
        teaching ? [.. ContactActions(true), "ObjectInfo"] :
        port ? ["SyncMenu", "AppendPoint", "ObjectInfo"] :
        threat ? ["MeetMenu", FlightModes.KeepDistance, "ObjectInfo"] :
        ["MeetMenu", "Escort", "SyncMenu", "ObjectInfo"];

    internal static string? PickerReason(string action, bool ready, bool observed, bool station, bool docked, bool lesson,
        bool allowStationIntercept = false)
    {
        if (action == NavigationComputerCommandTypes.Dock) return station || docked ? null : "NeedPort";
        if (!ready || docked) return "Unavailable";
        if (action is FlightModes.Route or FlightModes.SetSpeed) return null;
        if (!observed) return "NeedObject";
        if (action == FlightModes.Intercept && (lesson || station && !allowStationIntercept)) return "Unavailable";
        if (action == "Escort" && (station || lesson)) return "Unavailable";
        return null;
    }

    private string? FlightDisabledReason(string action) => FlightDisabledReason(action, allowStationIntercept: false);

    private string? NavigationInterceptDisabledReason => FlightDisabledReason(FlightModes.Intercept, allowStationIntercept: true);

    private string? FlightDisabledReason(string action, bool allowStationIntercept)
    {
        if (!IsFlightPicker(action)) return IsModuleCommandEnabled(action) ? null : FlightText("Unavailable");
        if (_buffer.Presented?.Snapshot is not { } world || FindPlayerShipMotion(world) is not { IsDestroyed: false } ship ||
            _flightCard.Pending != null || world.ActiveDialogue != null || LockedByEncounter(world.DemoCampaign?.WorldEncounter))
            return FlightText("Unavailable");
        var contact = _selectedObjectId == ship.ObjectId || _selectedFieldId != null || _selectedPoiId != null ? null : ObservedContact(world, _selectedObjectId);
        bool dock = action == NavigationComputerCommandTypes.Dock;
        bool station = contact?.ObjectType == "Station";
        var reason = PickerReason(action, ManeuverEngineReady(PanelEngine) && ResolveModuleId(OwnerAction(action)) != null,
            contact != null, station, ship.IsDocked, TeachingDock(world), allowStationIntercept);
        if (reason != null) return FlightText(reason);
        if (dock && !ship.IsDocked)
        {
            if (AiMapPresentation.Base(world, _selectedObjectId) != null || ResolveModuleId(action) == null) return FlightText("PortDenied");
            return PortAction(world, _selectedObjectId) switch
            {
                "PortReady" => null,
                "PortApproach" when ManeuverEngineReady(PanelEngine) => null,
                "FirstManual" => FlightText("FirstManual"),
                "PortWait" => FlightText("PortWait"),
                _ => FlightText("PortDenied")
            };
        }
        return null;
    }

    private void OpenFlightPicker(string action)
    {
        if (FlightDisabledReason(action) != null || _buffer.Presented?.Snapshot is not { } world) return;
        _pickRoute = false;
        if (action == FlightModes.SetSpeed) { EditSpeed(); return; }
        if (action == NavigationComputerCommandTypes.Dock && FindPlayerShipMotion(world)?.IsDocked == true) { _openPort = true; return; }
        var contact = ObservedContact(world, _selectedObjectId);
        if (action == FlightModes.Route)
        {
            _pointGoal = null;
            if (world.Flight is { Status: FlightStatus.Paused, Request.Mode: FlightModes.Route } paused)
                EditRemainingRoute(paused);
            else if (contact == null || contact.ObjectId == world.PlayerShipObjectId || _selectedFieldId != null || _selectedPoiId != null) _pickRoute = true;
            else OpenRoute(new(contact.X, contact.Y), contact.ObjectId);
            return;
        }
        if (contact == null) return;
        if (action == NavigationComputerCommandTypes.Dock)
        {
            if (PortAction(world, contact.ObjectId) is { } port) ChoosePort(port, contact.ObjectId);
            return;
        }
        ShowPointMenu(CommandsPanel.PanelWidth + 16, 72, new(contact.X, contact.Y), contact.ObjectId);
        _escortOpen = action == "Escort"; _meetOpen = action == FlightModes.Intercept; _syncOpen = action == FlightModes.MatchVelocity;
        _pointMenu.Bottom = _pointMenu.Top + PointMenuHeight;
    }
}
