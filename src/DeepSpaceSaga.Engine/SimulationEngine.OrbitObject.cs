using DeepSpaceSaga.Contracts;

namespace DeepSpaceSaga.Engine;

public sealed partial class SimulationEngine
{
    private CommandStartOutcome StartCircle(int index, int slot, long time, PlayerCommand command, FlightRequest request, double cap)
    {
        if (request.Clockwise == null) return CommandStartOutcome.Rejected("flight_payload");
        if (FlightTarget(command.TargetObjectId, time) is not { } target) return CommandStartOutcome.Rejected("target_lost");
        if (target.SpeedKmS >= cap) return CommandStartOutcome.Rejected("orbit_impossible");
        return StartEscort(index, slot, time, command, request);
    }
}
