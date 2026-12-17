using DeepSpaceSaga.Contracts;

namespace DeepSpaceSaga.Engine;

public sealed partial class SimulationEngine
{
    private CommandStartOutcome StartFollow(int index, int slot, long time, PlayerCommand command, FlightRequest request, double cap)
    {
        var target = FlightTarget(command.TargetObjectId, time);
        if (target == null) return CommandStartOutcome.Rejected("target_lost");
        if (target.SpeedKmS > cap) return CommandStartOutcome.Rejected("target_fast");
        if (target.SpeedKmS > 0) return StartEscort(index, slot, time, command, request);
        if (_flight is not { Status: FlightStatus.Running, Request.Mode: FlightModes.Follow, LeaderHeading: double heading } old ||
            old.TargetId != target.ObjectId) return CommandStartOutcome.Rejected("no_heading");
        if (request.DistanceKm is not (> 0 and < double.PositiveInfinity) || !request.Points.IsDefaultOrEmpty ||
            command.TargetWorldX != null || command.TargetWorldY != null) return CommandStartOutcome.Rejected("flight_payload");
        return BeginFlight(index, slot, time, command, new(command.CommandId, command.ObjectId, command.ModuleId, request, target.ObjectId, LeaderHeading: heading));
    }
}
