using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Motion;

namespace DeepSpaceSaga.Engine;

public sealed partial class SimulationEngine
{
    private CommandStartOutcome StartMeeting(int index, int slot, long time, PlayerCommand command, FlightRequest request, double cap)
    {
        bool route = request.Mode == FlightModes.Route;
        if (!route && (!request.Points.IsDefaultOrEmpty || command.TargetWorldX != null || command.TargetWorldY != null ||
            request.RadiusSource != null || request.DistanceKm is <= 0 or >= double.PositiveInfinity || double.IsNaN(request.DistanceKm ?? 0)))
            return CommandStartOutcome.Rejected("flight_payload");
        var point = route ? request.Points[^1] : new FlightPoint(null, null, command.TargetObjectId);
        if (request.RadiusSource == "Objective")
        {
            if (FlightObjective(request.ObjectiveId) is not { } goal || !point.IsCoordinate || point.X != goal.X || point.Y != goal.Y)
                return CommandStartOutcome.Rejected("objective_lost");
            request = request with { DistanceKm = goal.RadiusKm };
        }
        if (!point.IsCoordinate)
        {
            if (FlightTarget(point.ObjectId, time) is not { } target) return CommandStartOutcome.Rejected("target_lost");
            if (!PilotNavigation.IsDynamicMeeting(request) && target.Orbit == null && target.SpeedKmS > cap)
                return CommandStartOutcome.Rejected("unreachable");
        }
        return BeginFlight(index, slot, time, command, new(command.CommandId, command.ObjectId, command.ModuleId, request, point.ObjectId, point.X, point.Y));
    }

    private FlightStep StepNear(FlightFrame f)
    {
        if (f.State.Request.RadiusSource == "Objective" &&
            (FlightObjective(f.State.Request.ObjectiveId) is not { } goal || goal.X != f.State.X || goal.Y != f.State.Y || goal.RadiusKm != f.State.Request.DistanceKm))
            return new(HoldMotion.Sample(f.Ship, f.DeltaMs), f.State with { Status = FlightStatus.Cancelled, Axes = FlightAxes.None, Phase = "Cancelled", Reason = "objective_lost" },
                f.DeltaMs * f.Ship.SpeedKmS / 1000, f.DeltaMs);
        return RendezvousPlan.Step(f);
    }
}
