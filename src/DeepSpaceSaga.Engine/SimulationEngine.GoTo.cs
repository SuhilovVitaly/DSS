using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Motion;

namespace DeepSpaceSaga.Engine;

public sealed partial class SimulationEngine
{
    private CommandStartOutcome StartArrival(int index, int slot, long time, PlayerCommand command, FlightRequest request)
    {
        var point = request.Points[0];
        var ship = RuntimeMotion.At(_objects[index], time);
        if (!point.IsCoordinate || !double.IsFinite(ArrivalPlan.Range(ship, point.X!.Value, point.Y!.Value)))
            return CommandStartOutcome.Rejected(CommandReasonCodes.InvalidTargetCoordinates);
        var order = new FlightState(command.CommandId, command.ObjectId, command.ModuleId,
            request with { FinalMode = FlightFinal.Stop }, X: point.X, Y: point.Y);
        return BeginFlight(index, slot, time, command, order);
    }
}
