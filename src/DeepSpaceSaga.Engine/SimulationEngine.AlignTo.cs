using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Motion;

namespace DeepSpaceSaga.Engine;

public sealed partial class SimulationEngine
{
    private CommandStartOutcome StartAlign(int index, int slot, long time, PlayerCommand command, FlightRequest request)
    {
        bool coordinates = command.TargetWorldX != null || command.TargetWorldY != null;
        int sources = (coordinates ? 1 : 0) + (command.TargetObjectId != null ? 1 : 0) + (request.HeadingDeg != null ? 1 : 0);
        if (sources != 1 || !request.Points.IsDefaultOrEmpty) return CommandStartOutcome.Rejected("bearing_source");
        var point = new FlightPoint(command.TargetWorldX, command.TargetWorldY);
        if (request.HeadingDeg is double value)
        {
            if (BearingPlan.Angle(value) is not double angle) return CommandStartOutcome.Rejected("angle_range");
            request = request with { HeadingDeg = angle };
        }
        else
        {
            if (command.TargetObjectId != null)
            {
                if (FlightTarget(command.TargetObjectId, time) is not { } target)
                    return CommandStartOutcome.Rejected("target_lost");
                point = new(target.X, target.Y);
            }
            if (!point.IsCoordinate || BearingPlan.Toward(RuntimeMotion.At(_objects[index], time), point.X!.Value, point.Y!.Value) == null)
                return CommandStartOutcome.Rejected("no_bearing");
        }
        return BeginFlight(index, slot, time, command, new(command.CommandId, command.ObjectId, command.ModuleId, request,
            command.TargetObjectId, command.TargetWorldX, command.TargetWorldY, FlightAxes.Heading));
    }
}
