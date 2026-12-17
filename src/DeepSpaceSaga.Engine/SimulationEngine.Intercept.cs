using DeepSpaceSaga.Contracts;

namespace DeepSpaceSaga.Engine;

public sealed partial class SimulationEngine
{
    private ObjectMotionSnapshot? _observedAtStepStart;

    private CommandStartOutcome StartIntercept(int index, int slot, long time, PlayerCommand command, FlightRequest request)
    {
        if (request.DistanceKm != null || request.InterceptKind is not (null or "Fast" or FlightRequest.CoastIntercept) || !request.Points.IsDefaultOrEmpty ||
            command.TargetWorldX != null || command.TargetWorldY != null) return CommandStartOutcome.Rejected("flight_payload");
        if (FlightTarget(command.TargetObjectId, time) is not { } target)
            return CommandStartOutcome.Rejected("target_lost");
        return BeginFlight(index, slot, time, command, new(command.CommandId, command.ObjectId, command.ModuleId,
            request with { InterceptKind = request.InterceptKind ?? "Fast" }, target.ObjectId));
    }

    private ObjectMotionSnapshot? ObservedGroup(string id, long time)
    {
        if (_observedAtStepStart?.ObjectId == id && time == _appliedMotionTimeMs) return _observedAtStepStart;
        if (_demoCampaign.PirateWorld is not { } world) return null;
        var player = _objects.FirstOrDefault(o => o.InitialMotion.ObjectId == PlayerShipObjectId);
        var group = world.Groups.FirstOrDefault(g => !g.Retired && g.GroupId == id);
        if (player == null || group == null || CaptainWaiting(id, player.IsDocked)) return null;
        var current = RuntimeMotion.At(player, time);
        if (!SensorCovers(EvaluateCarrierSensor(player)?.RadiusWorldUnits ?? 0, current.X, current.Y, group.X, group.Y)) return null;
        return new(id, group.X, group.Y, group.SpeedKmS, group.Direction);
    }

    private void InterruptCapturedFlight()
    {
        if (_flight is not { } order) return;
        _flight = order with
        {
            Status = FlightStatus.Cancelled,
            Phase = "Cancelled",
            Axes = FlightAxes.None,
            Reason = "encounter_captured",
            MeetingX = null,
            MeetingY = null,
            MeetingMs = null
        };
    }
}
