using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Motion;

namespace DeepSpaceSaga.Engine;

public sealed partial class SimulationEngine
{
    private FlightState? _flight;

    private FlightFuelBasis? ProjectFlightFuel()
    {
        var ship = _objects.FirstOrDefault(o => o.InitialMotion.ObjectId == PlayerShipObjectId && !o.IsDestroyed);
        if (ship == null) return null;
        if (_voyageState is { VoyageId: not null, Phase: not VoyagePhases.Docked } trip)
            return VoyageBasis(ship, trip);
        return RescueBasis() ?? new FlightFuelBasis(Reason: "unknown_fuel");
    }

    private bool UsesFlightOrders(PlayerCommand command)
    {
        var ship = _objects.FirstOrDefault(o => o.InitialMotion.ObjectId == command.ObjectId);
        var module = ship?.Modules.FirstOrDefault(m => m.ModuleId == command.ModuleId);
        return module != null && _registry.ModuleTypes.GetDefinition(module.ModuleTypeIndex)
            .CommandTypeIds.Contains(ShipEngineCommandTypes.FlightOrder, StringComparer.Ordinal);
    }

    // The same shape must survive persistence. Mode-specific ranges are checked
    // separately so the caller still receives the precise rejection reason.
    private static bool CompatibleFields(FlightRequest r)
    {
        bool route = r.Mode == FlightModes.Route;
        bool near = route && r.FinalMode == FlightFinal.Near;
        bool distance = near || route && r.FinalMode == FlightFinal.Follow ||
            r.Mode is FlightModes.KeepDistance or FlightModes.Follow or FlightModes.OrbitObject ||
            r.Mode == FlightModes.Intercept && r.InterceptKind == "Match";
        bool edit = r.Mode is FlightModes.Cancel or FlightModes.Pause or FlightModes.Resume or FlightModes.EditLimit;
        return (!r.PilotSpeed || PilotNavigation.Supports(r)) &&
            (route || r.Mode == FlightModes.Resume || r.ContractIds.IsDefaultOrEmpty) &&
            (route || r.Points.IsDefaultOrEmpty && r.FinalMode == null) &&
            (r.Mode == FlightModes.SetSpeed || r.SpeedMps == null) &&
            (r.Mode == FlightModes.AlignTo || r.HeadingDeg == null || PilotNavigation.IsApproachTo(r)) &&
            (r.Mode == FlightModes.OrbitObject || r.Clockwise == null) &&
            (r.Mode == FlightModes.Intercept || r.InterceptKind == null) &&
            (near || r.RadiusSource == null) && (r.RadiusSource == "Objective" || r.ObjectiveId == null) &&
            (r.DistanceKm == null || distance && double.IsFinite(r.DistanceKm.Value)) &&
            (edit ? !string.IsNullOrWhiteSpace(r.ExpectedId) : r.ExpectedId == null) &&
            (!edit || !r.SlowOnArrival && !r.PauseInZone &&
                (r.Mode == FlightModes.EditLimit || r.LimitMps == null && r.LimitPercent == null));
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
        if (command.Flight is not { } request || !CompatibleFields(request) ||
            request.Mode is FlightModes.Cancel or FlightModes.Pause or FlightModes.Resume or FlightModes.EditLimit or FlightModes.SetSpeed &&
            (command.TargetWorldX != null || command.TargetWorldY != null || command.TargetObjectId != null))
            return CommandStartOutcome.Rejected("flight_payload");
        var candidate = _flight;
        if (request.Mode is FlightModes.Resume or FlightModes.Cancel && _flight is { Status: not FlightStatus.Running, SuspendedRoute: { } pending }
            && pending.Id == request.ExpectedId && pending.ModuleId == command.ModuleId && !HasCapturedEncounter)
            candidate = pending;
        if (request.Mode == FlightModes.Cancel)
        {
            if (candidate is not { Status: FlightStatus.Running or FlightStatus.Paused } order ||
                order.Id != request.ExpectedId || order.ModuleId != module.ModuleId)
                return CommandStartOutcome.Rejected("stale_flight");
            if (order.Status == FlightStatus.Running) ReleaseSteering(index, slot, time, order.Axes);
            _flight = order with { Status = FlightStatus.Cancelled, Axes = FlightAxes.None, Phase = "Cancelled" };
            RecordCommandResult(command, CommandResultStatus.Executed, time);
            return CommandStartOutcome.Started;
        }
        if (TutorialSyncBlocked(request, command.TargetObjectId))
            return CommandStartOutcome.Rejected("tutorial_sync");
        if (ship.IsDocked || !CanExecuteEngineCommand(module, type))
            return CommandStartOutcome.Rejected(CommandReasonCodes.EngineDisabled);
        if (RescueDry(ship)) return CommandStartOutcome.Rejected(OutOfRescueFuel);
        if (!request.ContractIds.IsDefaultOrEmpty && request.ContractIds.Any(id =>
            !Ledger.Contracts.Any(job => job.ContractId == id && job.Status == StationJobStatuses.Active)))
            return CommandStartOutcome.Rejected(CommandReasonCodes.InactiveRouteContract);
        if (request.Mode is FlightModes.Pause or FlightModes.Resume) return ToggleRoute(index, slot, time, command, request, candidate);
        if (request.Mode == FlightModes.Route && (!request.HasValidRoute() || command.TargetWorldX != null ||
            command.TargetWorldY != null || command.TargetObjectId != null))
            return CommandStartOutcome.Rejected("flight_route");

        double maximum = type.MaxSpeedMps!.Value / 1000d;
        if (request.Mode == FlightModes.EditLimit) return ChangeLimit(command, request, maximum, time);
        if (CruiseLimit.Resolve(request, maximum) is not double cap)
            return CommandStartOutcome.Rejected(CruiseLimit.FixedPass(request) ? "fixed_pass" : "bad_limit");
        if (request.Mode == FlightModes.Escape) return StartEscape(index, slot, time, command, request);
        if (request.Mode == FlightModes.AutoDock) return StartPort(index, slot, time, command, request, cap);
        if (request.Mode == FlightModes.OrbitObject) return StartCircle(index, slot, time, command, request, cap);
        if (request.Mode == FlightModes.Follow) return StartFollow(index, slot, time, command, request, cap);
        if (request.Mode == FlightModes.KeepDistance) return StartEscort(index, slot, time, command, request);
        if (request.Mode == FlightModes.Intercept && request.InterceptKind == "Match" ||
            request.Mode == FlightModes.Route && request.FinalMode == FlightFinal.Near && request.Points.Length == 1)
            return StartMeeting(index, slot, time, command, request, cap);
        if (request.Mode == FlightModes.Intercept)
            return StartIntercept(index, slot, time, command, request);

        if (request.Mode == FlightModes.MatchVelocity)
            return StartMatch(index, slot, time, command, request, cap);

        if (request.Mode == FlightModes.AlignTo)
            return StartAlign(index, slot, time, command, request);

        if (request.Mode == FlightModes.Route && request.Points.Length == 1 &&
            request.FinalMode is null or FlightFinal.Stop)
            return StartArrival(index, slot, time, command, request);

        if (request.Mode == FlightModes.Route) return StartRoute(index, slot, time, command, request, cap);
        if (request.Mode == FlightModes.SetSpeed) return StartSpeed(index, slot, time, command, request, maximum);
        return CommandStartOutcome.Rejected(CommandReasonCodes.UnknownCommandType);
    }

    private CommandStartOutcome BeginFlight(int index, int slot, long time, PlayerCommand command, FlightState order)
    {
        bool preserveThrottle = order.Request.PilotSpeed;
        order = order with { PilotTargetMps = PilotNavigation.InheritedThrottle(_flight, order) };
        if (order.Request.Mode is FlightModes.SetSpeed or FlightModes.AlignTo)
            order = order with { SuspendedRoute = _flight?.SuspendedRoute };
        if (_flight is { Status: FlightStatus.Running or FlightStatus.Paused } || _objects[index].Modules[slot].ActiveCycle != null)
        {
            var preview = PreviewFlight(_objects[index], time, order);
            if (preview is { State.Status: FlightStatus.Failed or FlightStatus.Cancelled })
                return CommandStartOutcome.Rejected(preview.State.Reason ?? "flight_payload");
            if (preview is { UsedMs: 0 } && PilotNavigation.IsDynamicMeeting(order.Request) &&
                (preview.State.PassRoute != null || preview.State.Phase == "Matching"))
                order = preview.State;
            else if (preview?.State.PassRoute is { ElapsedMs: 0 } pass)
                order = order with { PassRoute = pass };
        }
        ReleaseSteering(index, slot, time, preserveThrottle ? FlightAxes.Heading : order.Axes);
        HandleThreatManualOverride(CommandStartOutcome.Started);
        _flight = order;
        AdvanceFlight(time);
        if (_flight?.Phase == "PortReady") RequestPermit(time);
        RecordCommandResult(command, CommandResultStatus.Executed, time);
        return CommandStartOutcome.Started;
    }

    private bool HasFlight => _flight is { Status: FlightStatus.Running, Phase: not ("Cycle" or "Permit") };

    private FlightStep? PreviewFlight(SpaceObjectRuntime ship, long until, FlightState? candidate = null)
    {
        if (candidate == null && !HasFlight || (candidate ?? _flight) is not { } order || order.ObjectId != ship.InitialMotion.ObjectId ||
            ship.StartGameTimeMs > _appliedMotionTimeMs || until < _appliedMotionTimeMs) return null;
        var module = ship.Modules.FirstOrDefault(m => m.ModuleId == order.ModuleId);
        var type = module == null ? null : _registry.ModuleTypes.GetDefinition(module.ModuleTypeIndex);
        var pose = RuntimeMotion.At(ship, _appliedMotionTimeMs);
        long delta = until - _appliedMotionTimeMs;
        if (TutorialSyncBlocked(order.Request, order.TargetId))
            return new(HoldMotion.Sample(pose, delta), order with
            {
                Status = FlightStatus.Cancelled, Axes = FlightAxes.None, Phase = "Cancelled", Reason = "tutorial_sync"
            }, pose.SpeedKmS * delta / 1000, delta);
        if (ship.IsDestroyed || ship.IsDocked || module == null || type == null || !CanExecuteEngineCommand(module, type) ||
            RescueDry(ship) || order.Request.SpeedMps > type.MaxSpeedMps)
        {
            var coast = RuntimeMotion.At(ship, until);
            return new(coast, order with
            {
                Status = FlightStatus.Failed,
                Axes = FlightAxes.None,
                Phase = "Failed",
                Reason = RescueDry(ship) ? OutOfRescueFuel : CommandReasonCodes.EngineDisabled
            }, pose.SpeedKmS * delta / 1000, delta);
        }
        double thrust = type.LinearInertiaMps2!.Value / 1000d;
        if (CruiseLimit.Automatic(order.Request))
            order = order with { SpeedLimitKmS = CruiseLimit.Resolve(order.Request, type.MaxSpeedMps!.Value / 1000d) };
        var target = FlightTarget(order.Request.Mode == FlightModes.Route ? order.Request.Points[^1].ObjectId : order.TargetId, _appliedMotionTimeMs);
        FlightFrame frame = new(order, pose, target, thrust, thrust, type.MaxSpeedMps!.Value / 1000d,
            type.AngularInertiaDegPerSec!.Value, _appliedMotionTimeMs, delta);
        if (order.Request.Mode == FlightModes.Route && order.Request.PilotSpeed) return StepRoute(frame);
        if (order.Request.Mode == FlightModes.Route)
            return order.Request.Points.Length == 1 && order.Request.FinalMode == FlightFinal.Near
                ? StepNear(frame) : StepRoute(frame);
        return FlightMotion.Step(frame);
    }

    private void AdvanceFlight(long until)
    {
        if (!HasFlight || _flight is not { } order) return;
        int index = _objects.FindIndex(o => o.InitialMotion.ObjectId == order.ObjectId);
        if (index < 0 || PlayerShipObjectId != order.ObjectId)
        {
            _flight = order with { Status = FlightStatus.Failed, Axes = FlightAxes.None, Phase = "Failed", Reason = CommandReasonCodes.UnknownObject };
            return;
        }
        var ship = _objects[index];
        if (RescueDry(ship))
        {
            _flight = order with { Status = FlightStatus.Failed, Axes = FlightAxes.None, Phase = "Failed", Reason = OutOfRescueFuel };
            return;
        }
        if (PreviewFlight(ship, until) is not { } step) return;
        _objects[index] = ship with { InitialMotion = step.Ship, StartGameTimeMs = until };
        _flight = step.State with { TravelledKm = order.TravelledKm + step.DistanceKm };
    }

    private void ReleaseSteering(int index, int slot, long time, FlightAxes axes = FlightAxes.Both)
    {
        var ship = _objects[index];
        var module = ship.Modules[slot];
        if (module.ActiveCycle is { } cycle)
            RecordCommandResultFromCycle(cycle, CommandResultStatus.Cancelled, time, ShipEventReasonCodes.CancelledByCommand);
        var pose = RuntimeMotion.At(ship, time);
        var cleared = ClearSteeringControls(pose);
        if (axes == FlightAxes.Speed) cleared = cleared with { TurnHoldRateDegPerSec = pose.TurnHoldRateDegPerSec };
        if (axes == FlightAxes.Heading) cleared = cleared with
        {
            SpeedHoldAccelerationKmS2 = pose.SpeedHoldAccelerationKmS2,
            SpeedHoldLatched = pose.SpeedHoldLatched
        };
        _objects[index] = ship with
        {
            InitialMotion = cleared,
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
            // Idempotent repeats must keep the original active cycle's id.
            var pass = RestorePass();
            if (_flight is not { Status: FlightStatus.Running, Phase: "Cycle" } current || current.Id != pass?.Id)
                _flight = pass;
        }
        else if (_flight is { Status: FlightStatus.Running } active)
        {
            if (active.Request.PilotSpeed && ManualAxis(command.CommandType) == FlightAxes.Speed)
            {
                if (PilotNavigation.IsApproachTo(active.Request))
                    active = active with { LeaderHeading = null, RemainingMs = 0 };
                _flight = active with { PilotTargetMps = null, HorizonMs = 600000 };
                return;
            }
            if ((active.Axes & ManualAxis(command.CommandType)) == 0 && active.Phase != "Cycle") return;
            bool pause = active.Request.Mode == FlightModes.Route && command.CommandType != ShipEngineCommandTypes.CancelAll;
            _flight = active with
            {
                Status = pause ? FlightStatus.Paused : FlightStatus.Cancelled,
                Axes = FlightAxes.None,
                Phase = "Manual",
                Reason = active.Request.Mode == FlightModes.Escape ? "escape_manual" : null
            };
        }
    }

    private void RefreshCycleOrder()
    {
        if (_flight is not { Status: FlightStatus.Running, Phase: "Cycle" } active) return;
        var ship = _objects.FirstOrDefault(o => o.InitialMotion.ObjectId == active.ObjectId);
        if (ship?.Modules.Any(m => (m.ActiveCycle?.CommandId ?? m.ActiveCycle?.CycleId) == active.Id) == true) return;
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
