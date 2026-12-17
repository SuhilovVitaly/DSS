using DeepSpaceSaga.Contracts;

namespace DeepSpaceSaga.Engine;

public sealed partial class SimulationEngine
{
    private CommandStartOutcome StartEscort(int index, int slot, long time, PlayerCommand command, FlightRequest request)
    {
        if (request.DistanceKm is not (> 0 and < double.PositiveInfinity) || !request.Points.IsDefaultOrEmpty ||
            command.TargetWorldX != null || command.TargetWorldY != null) return CommandStartOutcome.Rejected("flight_payload");
        if (FlightTarget(command.TargetObjectId, time) is not { } target) return CommandStartOutcome.Rejected("target_lost");
        return BeginFlight(index, slot, time, command, new(command.CommandId, command.ObjectId, command.ModuleId, request, target.ObjectId));
    }
}
