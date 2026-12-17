using DeepSpaceSaga.Contracts;

namespace DeepSpaceSaga.Engine;

public sealed partial class SimulationEngine
{
    private CommandStartOutcome StartMatch(int index, int slot, long time, PlayerCommand command, FlightRequest request, double maximum)
    {
        if (command.TargetWorldX != null || command.TargetWorldY != null || !request.Points.IsDefaultOrEmpty ||
            FlightTarget(command.TargetObjectId, time) is not { } target)
            return CommandStartOutcome.Rejected("target_lost");
        if (_scenarioContext is { ArrivalReached: true, FirstDocked: false } && command.TargetObjectId == AuroraRoute.StationId)
            return CommandStartOutcome.Rejected("tutorial_sync");
        if (target.SpeedKmS > maximum) return CommandStartOutcome.Rejected("target_fast");
        return BeginFlight(index, slot, time, command, new(command.CommandId, command.ObjectId, command.ModuleId, request, target.ObjectId));
    }
}
