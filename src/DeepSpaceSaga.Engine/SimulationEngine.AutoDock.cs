using DeepSpaceSaga.Contracts;

namespace DeepSpaceSaga.Engine;

public sealed partial class SimulationEngine
{
    private PlayerCommand? PortCommand(string id, string? target)
    {
        var ship = _objects.FirstOrDefault(o => o.InitialMotion.ObjectId == PlayerShipObjectId);
        var module = ship?.Modules.FirstOrDefault(m => IsNavigationCommandType(_registry.ModuleTypes.GetDefinition(m.ModuleTypeIndex), NavigationComputerCommandTypes.Dock));
        return module == null ? null : new("port/" + id, 0, PlayerShipObjectId!, module.ModuleId, NavigationComputerCommandTypes.Dock, TargetObjectId: target);
    }

    private CommandStartOutcome PortAccess(string id, string? target, long time, out double radius)
    {
        radius = 0;
        if (_scenarioContext is { FirstDocked: false } && _demoDefinitions.ChapterOne) return CommandStartOutcome.Rejected("first_manual");
        if (PortCommand(id, target) is not { } port) return CommandStartOutcome.Rejected(CommandReasonCodes.ModuleUnavailable);
        var access = TryStartNavigationCommand(port, time, validateOnly: true, accessOnly: true);
        if (access.Disposition != CommandStartDisposition.Started) return access;
        var station = _objects.Single(o => o.InitialMotion.ObjectId == target);
        if (StationDockingRangeKm(station) is not double km) return CommandStartOutcome.Rejected("station_access_denied");
        radius = km;
        return access;
    }

    private CommandStartOutcome StartPort(int index, int slot, long time, PlayerCommand command, FlightRequest request, double cap)
    {
        if (!request.Points.IsDefaultOrEmpty || command.TargetWorldX != null || command.TargetWorldY != null) return CommandStartOutcome.Rejected("flight_payload");
        var access = PortAccess(command.CommandId, command.TargetObjectId, time, out double radius);
        if (access.Disposition != CommandStartDisposition.Started) return access;
        if (FlightTarget(command.TargetObjectId, time) is not { } target) return CommandStartOutcome.Rejected("target_lost");
        if (target.SpeedKmS > cap) return CommandStartOutcome.Rejected("target_fast");
        return BeginFlight(index, slot, time, command, new(command.CommandId, command.ObjectId, command.ModuleId, request, target.ObjectId, DockRangeKm: radius));
    }

    private long LimitPortStep(long until)
    {
        if (!HasFlight || (_flight?.Request.Mode != FlightModes.AutoDock && _flight?.Request.FinalMode != FlightFinal.Dock)) return until;
        var ship = _objects.FirstOrDefault(o => o.InitialMotion.ObjectId == PlayerShipObjectId);
        return ship != null && PreviewFlight(ship, until) is { State.Phase: "PortReady" } result ?
            _appliedMotionTimeMs + result.UsedMs : until;
    }

    private void RequestPermit(long time)
    {
        if (_flight is not { Status: FlightStatus.Running, Phase: "PortReady", DockRequestId: null } order) return;
        var command = PortCommand(order.Id, order.TargetId);
        _flight = order with { Phase = "Permit", Axes = FlightAxes.None, DockRequestId = command?.CommandId };
        var result = command == null ? CommandStartOutcome.Rejected(CommandReasonCodes.ModuleUnavailable) : TryStartNavigationCommand(command, time);
        if (result.Disposition != CommandStartDisposition.Started || _dialogue.Active == null)
            _flight = _flight with { Status = FlightStatus.Failed, Phase = "Failed", Reason = result.ReasonCode ?? "port_declined" };
    }

    private void ResolvePermit()
    {
        if (ChapterServices && _scenarioContext is { } context)
        {
            bool approaching = HasFlight && _flight?.Request.Mode == FlightModes.AutoDock && _flight.TargetId == AuroraRoute.StationId;
            if (context.AutoDock != approaching) _scenarioContext = context with { AutoDock = approaching };
        }
        if (_flight is not { Status: FlightStatus.Running, Phase: "Permit" } order || _dialogue.Active != null) return;
        bool docked = _objects.Any(o => o.InitialMotion.ObjectId == order.ObjectId && o.IsDocked && o.DockedStationObjectId == order.TargetId);
        _flight = order with { Status = docked ? FlightStatus.Completed : FlightStatus.Cancelled, Phase = docked ? "Completed" : "Cancelled", Reason = docked ? null : "port_declined" };
    }
}
