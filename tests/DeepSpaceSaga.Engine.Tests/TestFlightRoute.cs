using DeepSpaceSaga.Contracts;

namespace DeepSpaceSaga.Engine.Tests;

internal static class TestFlightRoute
{
    internal static PlayerCommand To(AuthoritativeSnapshot view, string target, string id = "course", double? cap = null)
    {
        var port = view.Objects.Single(o => o.ObjectId == target);
        var drive = view.InstalledModules.Where(m => m.CommandTypeIds.Contains(ShipEngineCommandTypes.FlightOrder)).MinBy(m => m.Position)!;
        return new(id, 1, view.PlayerShipObjectId!, drive.ModuleId, ShipEngineCommandTypes.FlightOrder,
            Flight: new(FlightModes.Route, Points: [new(port.X, port.Y)], FinalMode: FlightFinal.Stop, LimitMps: cap * 1000));
    }
}
