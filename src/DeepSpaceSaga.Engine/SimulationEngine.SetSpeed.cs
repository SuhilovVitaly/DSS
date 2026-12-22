using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Motion;

namespace DeepSpaceSaga.Engine;

public sealed partial class SimulationEngine
{
    private CommandStartOutcome StartSpeed(int index, int slot, long time, PlayerCommand command,
        FlightRequest request, double maximum)
    {
        if (!SpeedPlan.Valid(request.SpeedMps, maximum))
            return CommandStartOutcome.Rejected("speed_range");
        if (_flight is { Status: FlightStatus.Running, Request.PilotSpeed: true, Phase: not "Permit" } active &&
            active.ObjectId == command.ObjectId && active.ModuleId == command.ModuleId)
        {
            var owner = _objects[index];
            var pose = RuntimeMotion.At(owner, time);
            _objects[index] = owner with
            {
                InitialMotion = pose with { SpeedHoldAccelerationKmS2 = null, SpeedHoldLatched = false },
                StartGameTimeMs = time
            };
            if (PilotNavigation.IsApproachTo(active.Request) && active.PilotTargetMps != request.SpeedMps)
                active = active with { LeaderHeading = null, RemainingMs = 0 };
            _flight = active with { PilotTargetMps = request.SpeedMps, HorizonMs = 600000 };
            AdvanceFlight(time);
            RecordCommandResult(command, CommandResultStatus.Executed, time);
            return CommandStartOutcome.Started;
        }
        var order = new FlightState(command.CommandId, command.ObjectId, command.ModuleId, request, Axes: FlightAxes.Speed);
        return BeginFlight(index, slot, time, command, order);
    }
}
