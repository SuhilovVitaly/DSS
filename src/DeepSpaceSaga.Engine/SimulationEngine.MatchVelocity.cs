using DeepSpaceSaga.Contracts;

namespace DeepSpaceSaga.Engine;

public sealed partial class SimulationEngine
{
    private bool TutorialSyncBlocked(FlightRequest request, string? targetId) =>
        _demoDefinitions.ChapterOne && _scenarioContext is { FirstDocked: false } &&
        (request.Mode == FlightModes.Route
            ? request.FinalMode is FlightFinal.Near or FlightFinal.Follow && !request.Points.IsDefaultOrEmpty &&
                request.Points[^1].ObjectId == AuroraRoute.StationId
            : targetId == AuroraRoute.StationId && (request.Mode is FlightModes.MatchVelocity or FlightModes.Follow or
                FlightModes.KeepDistance || request is { Mode: FlightModes.Intercept, InterceptKind: "Match" }));

    private CommandStartOutcome StartMatch(int index, int slot, long time, PlayerCommand command, FlightRequest request, double maximum)
    {
        if (command.TargetWorldX != null || command.TargetWorldY != null || !request.Points.IsDefaultOrEmpty ||
            FlightTarget(command.TargetObjectId, time) is not { } target)
            return CommandStartOutcome.Rejected("target_lost");
        if (target.SpeedKmS > maximum) return CommandStartOutcome.Rejected("target_fast");
        return BeginFlight(index, slot, time, command, new(command.CommandId, command.ObjectId, command.ModuleId, request, target.ObjectId));
    }
}
