using DeepSpaceSaga.Contracts;

namespace DeepSpaceSaga.Engine;

public sealed partial class SimulationEngine
{
    private CommandStartOutcome StartEscape(int index, int slot, long time, PlayerCommand command, FlightRequest request)
    {
        if (HasCapturedEncounter) return CommandStartOutcome.Rejected("encounter_captured");
        if (!request.Points.IsDefaultOrEmpty || command.TargetWorldX != null || command.TargetWorldY != null)
            return CommandStartOutcome.Rejected("flight_payload");
        if (FlightTarget(command.TargetObjectId, time) is not { } threat) return CommandStartOutcome.Rejected("threat_lost");
        var paused = _flight is { Request.Mode: FlightModes.Route, Status: FlightStatus.Running or FlightStatus.Paused } route ?
            route with { Status = FlightStatus.Paused, Axes = FlightAxes.None, Phase = "Paused" } : _flight?.SuspendedRoute;
        return BeginFlight(index, slot, time, command, new(command.CommandId, command.ObjectId, command.ModuleId, request, threat.ObjectId, SuspendedRoute: paused));
    }
}
