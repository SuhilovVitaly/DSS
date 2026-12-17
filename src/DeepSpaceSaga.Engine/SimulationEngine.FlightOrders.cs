using DeepSpaceSaga.Contracts;

namespace DeepSpaceSaga.Engine;

public sealed partial class SimulationEngine
{
    private FlightState? _flight;

    private bool UsesFlightOrders(PlayerCommand command)
    {
        var ship = _objects.FirstOrDefault(o => o.InitialMotion.ObjectId == command.ObjectId);
        var module = ship?.Modules.FirstOrDefault(m => m.ModuleId == command.ModuleId);
        return module != null && _registry.ModuleTypes.GetDefinition(module.ModuleTypeIndex)
            .CommandTypeIds.Contains(ShipEngineCommandTypes.FlightOrder, StringComparer.Ordinal);
    }

    private CommandStartOutcome TryStartFlight(PlayerCommand command, long time)
    {
        int index = _objects.FindIndex(o => o.InitialMotion.ObjectId == command.ObjectId &&
            command.ObjectId == PlayerShipObjectId && !o.IsDestroyed);
        if (index < 0) return CommandStartOutcome.Rejected(CommandReasonCodes.UnknownObject);
        var ship = _objects[index];
        int slot = FindModuleIndex(ship.Modules, command.ModuleId);
        if (slot < 0) return CommandStartOutcome.Rejected(CommandReasonCodes.UnknownModule);
        var module = ship.Modules[slot];
        var type = _registry.ModuleTypes.GetDefinition(module.ModuleTypeIndex);
        if (!IsEngineCategory(type) || !UsesFlightOrders(command))
            return CommandStartOutcome.Rejected(CommandReasonCodes.UnknownCommandType);
        if (command.Flight is not { } request) return CommandStartOutcome.Rejected("flight_payload");
        if (request.Mode == FlightModes.Cancel)
        {
            if (_flight is not { Status: FlightStatus.Running or FlightStatus.Paused } order ||
                order.Id != request.ExpectedId || order.ModuleId != module.ModuleId)
                return CommandStartOutcome.Rejected("stale_flight");
            if (order.Status == FlightStatus.Running) ReleaseSteering(index, slot, time);
            _flight = order with { Status = FlightStatus.Cancelled, Axes = FlightAxes.None, Phase = "Cancelled" };
            RecordCommandResult(command, CommandResultStatus.Executed, time);
            return CommandStartOutcome.Started;
        }
        if (ship.IsDocked || !CanExecuteEngineCommand(module, type))
            return CommandStartOutcome.Rejected(CommandReasonCodes.EngineDisabled);
        if (RescueDry(ship)) return CommandStartOutcome.Rejected(OutOfRescueFuel);
        if (request.Mode == FlightModes.Route && (!request.HasValidRoute() || command.TargetWorldX != null ||
            command.TargetWorldY != null || command.TargetObjectId != null))
            return CommandStartOutcome.Rejected("flight_route");

        return CommandStartOutcome.Rejected(CommandReasonCodes.UnknownCommandType);
    }

    private void ReleaseSteering(int index, int slot, long time)
    {
        var ship = _objects[index];
        var module = ship.Modules[slot];
        if (module.ActiveCycle is { } cycle)
            RecordCommandResultFromCycle(cycle, CommandResultStatus.Cancelled, time, ShipEventReasonCodes.CancelledByCommand);
        _objects[index] = ship with
        {
            InitialMotion = ClearSteeringControls(RuntimeMotion.At(ship, time)),
            StartGameTimeMs = time,
            Modules = ship.Modules.SetItem(slot, module with { ActiveCycle = null })
        };
    }

    private static FlightAxes ManualAxis(string command) => command switch
    {
        ShipEngineCommandTypes.TurnHold or ShipEngineCommandTypes.MaintainCourse or
        ShipEngineCommandTypes.TurnLeftStep or ShipEngineCommandTypes.TurnRightStep or
        ShipEngineCommandTypes.TurnLeftUntilCancel or ShipEngineCommandTypes.TurnRightUntilCancel => FlightAxes.Heading,
        ShipEngineCommandTypes.SpeedHold or ShipEngineCommandTypes.MaintainSpeed or
        ShipEngineCommandTypes.Accelerate or ShipEngineCommandTypes.Brake => FlightAxes.Speed,
        _ => FlightAxes.Both
    };

    private void TrackManualOrder(PlayerCommand command)
    {
        if (command.ObjectId != PlayerShipObjectId || !UsesFlightOrders(command)) return;
        if (command.CommandType == ShipEngineCommandTypes.Orbit)
        {
            var point = new FlightPoint(command.TargetWorldX, command.TargetWorldY);
            _flight = new(command.CommandId, command.ObjectId, command.ModuleId,
                new(FlightModes.Route, Points: [point], FinalMode: FlightFinal.Pass),
                X: point.X, Y: point.Y, Phase: "Cycle", Axes: FlightAxes.Heading);
        }
        else if (_flight is { Status: FlightStatus.Running } active)
        {
            if ((active.Axes & ManualAxis(command.CommandType)) == 0 && active.Phase != "Cycle") return;
            bool pause = active.Request.Mode == FlightModes.Route && command.CommandType != ShipEngineCommandTypes.CancelAll;
            _flight = active with
            {
                Status = pause ? FlightStatus.Paused : FlightStatus.Cancelled,
                Axes = FlightAxes.None,
                Phase = "Manual"
            };
        }
    }

    private void RefreshCycleOrder()
    {
        if (_flight is not { Status: FlightStatus.Running, Phase: "Cycle" } active) return;
        var ship = _objects.FirstOrDefault(o => o.InitialMotion.ObjectId == active.ObjectId);
        if (ship?.Modules.Any(m => m.ActiveCycle?.CommandId == active.Id) == true) return;
        bool arrived = _commandReceipts.TryGetValue(active.Id, out var receipt) && receipt.Status == CommandResultStatus.Executed;
        _flight = active with
        {
            Status = arrived ? FlightStatus.Completed : FlightStatus.Cancelled,
            Phase = arrived ? "Completed" : "Cancelled",
            Axes = FlightAxes.None
        };
    }

    private FlightState? ProjectFlight()
    {
        RefreshCycleOrder();
        return _flight?.ObjectId == PlayerShipObjectId ? _flight : null;
    }
}
