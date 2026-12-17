using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Motion;

namespace DeepSpaceSaga.Engine;

public sealed partial class SimulationEngine
{
    private CommandStartOutcome StartSpeed(int index, int slot, long time, PlayerCommand command,
        FlightRequest request, double maximum)
    {
        if (!SpeedPlan.Valid(request.SpeedMps, maximum))
            return CommandStartOutcome.Rejected("speed_range");
        var order = new FlightState(command.CommandId, command.ObjectId, command.ModuleId, request, Axes: FlightAxes.Speed);
        return BeginFlight(index, slot, time, command, order);
    }
}
