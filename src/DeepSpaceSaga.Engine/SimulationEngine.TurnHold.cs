using DeepSpaceSaga.Contracts;

namespace DeepSpaceSaga.Engine;

public sealed partial class SimulationEngine
{
    private ulong _turnSequence;

    private CommandStartOutcome TryTurnHold(PlayerCommand command, long time)
    {
        if (command.TurnDirection is not { } direction || !Enum.IsDefined(direction) || command.Active is null)
            return CommandStartOutcome.Rejected(CommandReasonCodes.InvalidTurnPayload);
        int index = _objects.FindIndex(o => o.InitialMotion.ObjectId == command.ObjectId &&
            o.InitialMotion.ObjectId == PlayerShipObjectId && !o.IsDestroyed);
        if (index < 0) return CommandStartOutcome.Rejected(CommandReasonCodes.UnknownObject);
        var owner = _objects[index];
        var module = owner.Modules.FirstOrDefault(m => m.ModuleId == command.ModuleId);
        if (module is null) return CommandStartOutcome.Rejected(CommandReasonCodes.UnknownModule);
        var type = _registry.ModuleTypes.GetDefinition(module.ModuleTypeIndex);
        if (!IsEngineCategory(type)) return CommandStartOutcome.Rejected(CommandReasonCodes.UnknownCommandType);
        if (command.Active == false)
        {
            if (command.ClientSequence != 0 && command.ClientSequence < _turnSequence)
            {
                RecordCommandResult(command, CommandResultStatus.Executed, time);
                return CommandStartOutcome.Started;
            }
            // A delayed release of the other key must not cancel the current direction.
            if (owner.InitialMotion.TurnHoldRateDegPerSec is { } held &&
                (held < 0) == (direction == TurnDirection.Left)) StopTurnHold(index, time);
        }
        else
        {
            if (RescueDry(owner)) return CommandStartOutcome.Rejected(OutOfRescueFuel);
            if (owner.IsDocked || !CanExecuteEngineCommand(module, type) || type.AngularInertiaDegPerSec is not > 0)
                return CommandStartOutcome.Rejected(CommandReasonCodes.EngineDisabled);
            var sampled = RuntimeMotion.At(owner, time);
            var pose = ClearSteeringControls(sampled) with
            {
                SpeedHoldAccelerationKmS2 = sampled.SpeedHoldAccelerationKmS2,
                SpeedHoldLatched = sampled.SpeedHoldLatched
            };
            _turnSequence = command.ClientSequence;
            var modules = owner.Modules;
            for (int i = 0; i < modules.Length; i++)
            {
                var current = modules[i];
                if (current.ActiveCycle is not { } cycle) continue;
                var definition = _registry.ModuleTypes.GetDefinition(current.ModuleTypeIndex);
                if (!IsEngineCategory(definition) && cycle.CommandType != NavigationComputerCommandTypes.Approach) continue;
                RecordCommandResultFromCycle(cycle, CommandResultStatus.Cancelled, time);
                modules = modules.SetItem(i, current with { ActiveCycle = null });
            }
            _objects[index] = owner with
            {
                InitialMotion = pose with
                {
                    TurnHoldRateDegPerSec =
                    type.AngularInertiaDegPerSec.Value * (direction == TurnDirection.Left ? -1 : 1)
                },
                StartGameTimeMs = time,
                Modules = modules
            };
        }
        RecordCommandResult(command, CommandResultStatus.Executed, time);
        return CommandStartOutcome.Started;
    }

    private void StopTurnHold(int index, long time)
    {
        var owner = _objects[index];
        _objects[index] = owner with
        {
            InitialMotion = RuntimeMotion.At(owner, time) with { TurnHoldRateDegPerSec = null },
            StartGameTimeMs = time
        };
    }

    private void StopAllTurnHolds()
    {
        for (int i = 0; i < _objects.Count; i++)
            if (HasManualHolds(_objects[i].InitialMotion)) StopManualHolds(i, _appliedMotionTimeMs);
    }

    private CommandStartOutcome ExecuteTurnHoldOverride(PlayerCommand command, long time, Func<CommandStartOutcome> execute)
    {
        int index = _objects.FindIndex(o => o.InitialMotion.ObjectId == command.ObjectId);
        if (index < 0 || !HasManualHolds(_objects[index].InitialMotion)) return execute();
        var original = _objects[index];
        var pose = RuntimeMotion.At(original, time);
        var axis = ManualAxis(command.CommandType);
        if (axis == FlightAxes.Both) StopManualHolds(index, time);
        else
        {
            var retained = axis == FlightAxes.Speed
                ? pose with { SpeedHoldAccelerationKmS2 = null, SpeedHoldLatched = false }
                : pose with { TurnHoldRateDegPerSec = null };
            _objects[index] = original with { InitialMotion = retained, StartGameTimeMs = time };
        }
        var result = execute();
        // Rejecting a replacement must leave both manual axes and their original epoch intact.
        if (result.Disposition != CommandStartDisposition.Started)
            _objects[index] = original;
        return result;
    }

    private static ObjectMotionSnapshot ClearSteeringControls(ObjectMotionSnapshot pose) => pose with
    {
        TurnHoldRateDegPerSec = null,
        SpeedHoldAccelerationKmS2 = null,
        SpeedHoldLatched = false,
        EngineManeuver = null,
        Orbit = null,
        OrbitSampleSimulationTimeMs = null,
        ActiveEngineCommandType = null,
        TurnStepDegrees = 0,
        TurnStepRemainingMs = 0,
        TurnStepIntervalMs = 0,
        NavigationTargetX = null,
        NavigationTargetY = null,
        NavigationAngularInertiaDegPerSec = 0,
        NavigationLockedCourseDegrees = null,
        NavigationPhase = null,
        NavigationEscapeCourseDegrees = null,
        NavigationRequiredDepartureDistance = null,
        NavigationTargetSpeedKmS = null,
        NavigationTargetDirectionDegrees = null,
        NavigationApproachTrailDistanceWorldUnits = null,
        ApproachRoute = null,
        NavigationTargetObjectId = null
    };

}
