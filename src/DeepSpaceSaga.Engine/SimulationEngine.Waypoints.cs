using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Motion;

namespace DeepSpaceSaga.Engine;

public sealed partial class SimulationEngine
{
    private CommandStartOutcome ToggleRoute(int index, int slot, long time, PlayerCommand command, FlightRequest request, FlightState? candidate)
    {
        bool pause = request.Mode == FlightModes.Pause;
        if (candidate is not { Request.Mode: FlightModes.Route } active || active.ModuleId != command.ModuleId ||
           active.Id != request.ExpectedId || active.Status != (pause ? FlightStatus.Running : FlightStatus.Paused))
            return CommandStartOutcome.Rejected("stale_flight");
        if (!pause)
        {
            if (TutorialSyncBlocked(active.Request, active.TargetId)) return CommandStartOutcome.Rejected("tutorial_sync");
            if (active.Request.Points[^1].ObjectId is { } id)
            {
                if (FlightTarget(id, time) is not { } target) return CommandStartOutcome.Rejected("target_lost");
                var motor = _registry.ModuleTypes.GetDefinition(_objects[index].Modules[slot].ModuleTypeIndex);
                if (!PilotNavigation.IsApproachTo(active.Request) && target.SpeedKmS > CruiseLimit.Resolve(active.Request, motor.MaxSpeedMps!.Value / 1000d))
                    return CommandStartOutcome.Rejected("target_fast");
            }
            if (CruiseLimit.FixedPass(active.Request)) return StartPass(command, time, active.Request, active);
            if (PilotNavigation.IsApproachTo(active.Request) && active.TargetId != null) active = active with { PassRoute = null };
            return BeginFlight(index, slot, time, command, active with { Status = FlightStatus.Running, Axes = FlightAxes.Both, Phase = "Leg", Reason = null });
        }
        ReleaseSteering(index, slot, time);
        _flight = active with { Status = FlightStatus.Paused, Axes = FlightAxes.None, Phase = "Paused" };
        RecordCommandResult(command, CommandResultStatus.Executed, time);
        return CommandStartOutcome.Started;
    }

    private CommandStartOutcome StartPass(PlayerCommand command, long time, FlightRequest request, FlightState? resume = null)
    {
        var point = request.Points[0];
        var pass = command with { CommandId = resume?.Id ?? command.CommandId, CommandType = ShipEngineCommandTypes.Orbit, TargetWorldX = point.X, TargetWorldY = point.Y, Flight = null };
        var result = TryStartManualCommand(pass, time);
        if (result.Disposition == CommandStartDisposition.Started)
        {
            TrackManualOrder(pass);
            if (_flight is { Phase: "Cycle" } cycle)
                _flight = resume == null ? cycle with { Request = request } :
                    resume with { Status = FlightStatus.Running, Phase = "Cycle", Axes = FlightAxes.Heading, Reason = null };
            if (resume != null) RecordCommandResult(command, CommandResultStatus.Executed, time);
        }
        return result;
    }

    private CommandStartOutcome StartRoute(int index, int slot, long time, PlayerCommand command, FlightRequest request, double cap)
    {
        var pose = RuntimeMotion.At(_objects[index], time);
        foreach (var p in request.Points)
            if (p.IsCoordinate && !double.IsFinite(ArrivalPlan.Range(pose, p.X!.Value, p.Y!.Value))) return CommandStartOutcome.Rejected("flight_route");
        if (CruiseLimit.FixedPass(request)) return StartPass(command, time, request);
        request = request with { FinalMode = request.FinalMode ?? FlightFinal.Stop };
        var last = request.Points[^1];
        double radius = DefaultDockRangeKm;
        if (request.FinalMode == FlightFinal.Dock)
        {
            var access = PortAccess(command.CommandId, last.ObjectId, time, out radius);
            if (access.Disposition != CommandStartDisposition.Started) return access;
        }
        if (last.IsObject)
        {
            if (FlightTarget(last.ObjectId, time) is not { } target) return CommandStartOutcome.Rejected("target_lost");
            if (!PilotNavigation.IsApproachTo(request) && target.SpeedKmS > cap) return CommandStartOutcome.Rejected("target_fast");
            if (request.FinalMode == FlightFinal.Follow && target.SpeedKmS == 0) return CommandStartOutcome.Rejected("no_heading");
        }
        if (request.FinalMode == FlightFinal.Near && request.RadiusSource == "Objective")
        {
            if (FlightObjective(request.ObjectiveId) is not { } goal || goal.X != last.X || goal.Y != last.Y) return CommandStartOutcome.Rejected("objective_lost");
            request = request with { DistanceKm = goal.RadiusKm };
        }
        var state = RoutePlan.Select(new(command.CommandId, command.ObjectId, command.ModuleId, request, DockRangeKm: radius), 0);
        return BeginFlight(index, slot, time, command, state);
    }

    private FlightStep StepRoute(FlightFrame frame)
    {
        var request = frame.State.Request;
        if (request.FinalMode == FlightFinal.Near && request.RadiusSource == "Objective" &&
            (FlightObjective(request.ObjectiveId) is not { } goal || goal.X != request.Points[^1].X || goal.Y != request.Points[^1].Y || goal.RadiusKm != request.DistanceKm))
            return new(HoldMotion.Sample(frame.Ship, frame.DeltaMs), frame.State with { Status = FlightStatus.Cancelled, Axes = FlightAxes.None, Phase = "Cancelled", Reason = "objective_lost" },
                frame.DeltaMs * frame.Ship.SpeedKmS / 1000, frame.DeltaMs);
        return request.PilotSpeed ? PilotNavigation.Step(frame) : RoutePlan.Step(frame);
    }
}
