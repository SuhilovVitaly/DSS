using DeepSpaceSaga.Contracts;

namespace DeepSpaceSaga.Engine.Tests;

internal static class TestFlightRoute
{
    internal static void Fly(SimulationEngine engine, Func<AuthoritativeSnapshot> capture, ref long motion,
        string destination, string id, double cap)
    {
        var course = To(capture(), destination, id, cap);
        engine.ReceiveCommand(course);
        var state = capture();
        Assert.Equal(id, state.Flight?.Id);
        for (int step = 0; step < 5000 && state.Flight?.Status == FlightStatus.Running; step++)
        {
            motion += 10000;
            state = capture();
        }
        Assert.Equal(FlightStatus.Completed, state.Flight?.Status);
    }

    internal static PlayerCommand To(AuthoritativeSnapshot view, string target, string id = "course", double? cap = null)
    {
        var port = view.Objects.Single(o => o.ObjectId == target);
        var drive = view.InstalledModules.Where(m => m.CommandTypeIds.Contains(ShipEngineCommandTypes.FlightOrder)).MinBy(m => m.Position)!;
        return new(id, 1, view.PlayerShipObjectId!, drive.ModuleId, ShipEngineCommandTypes.FlightOrder,
            Flight: new(FlightModes.Route, Points: [new(port.X, port.Y)], FinalMode: FlightFinal.Stop, LimitMps: cap * 1000));
    }
}
