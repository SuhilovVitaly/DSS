using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Motion;

namespace DeepSpaceSaga.Engine;

public sealed partial class SimulationEngine
{
    private CommandStartOutcome ChangeLimit(PlayerCommand command, FlightRequest edit, double maximum, long time)
    {
        if (_flight is not { Status: FlightStatus.Running or FlightStatus.Paused } order ||
            order.Id != edit.ExpectedId || order.ModuleId != command.ModuleId || order.ObjectId != command.ObjectId)
            return CommandStartOutcome.Rejected("stale_flight");
        if (!CruiseLimit.Automatic(order.Request))
            return CommandStartOutcome.Rejected(CruiseLimit.FixedPass(order.Request) ? "fixed_pass" : "bad_limit");
        var changed = order.Request with { LimitMps = edit.LimitMps, LimitPercent = edit.LimitPercent };
        if (CruiseLimit.Resolve(changed, maximum) is not double cap)
            return CommandStartOutcome.Rejected("bad_limit");
        var proposed = order with { Request = changed, SpeedLimitKmS = cap, InterceptHeading = null, InterceptSpeedKmS = null };
        string? targetId = changed.Mode == FlightModes.Route ? changed.Points[^1].ObjectId : order.TargetId;
        if ((changed.Mode is FlightModes.Route or FlightModes.AutoDock or FlightModes.MatchVelocity or
                FlightModes.KeepDistance or FlightModes.Follow || changed.InterceptKind == "Match") &&
            FlightTarget(targetId, time) is { } target && target.SpeedKmS > cap)
            return CommandStartOutcome.Rejected("target_fast");
        var ship = _objects.First(o => o.InitialMotion.ObjectId == order.ObjectId);
        if (PreviewFlight(ship, time, proposed) is { State.Status: FlightStatus.Failed or FlightStatus.Cancelled } rejected)
            return CommandStartOutcome.Rejected(rejected.State.Reason ?? "bad_limit");
        _flight = proposed;
        if (order.Status == FlightStatus.Running) AdvanceFlight(time);
        RecordCommandResult(command, CommandResultStatus.Executed, time);
        return CommandStartOutcome.Started;
    }
}
