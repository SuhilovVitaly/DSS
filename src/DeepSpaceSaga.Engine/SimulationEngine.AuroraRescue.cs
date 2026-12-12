using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Engine.Content;
using DeepSpaceSaga.Engine.Scenario;

namespace DeepSpaceSaga.Engine;

public sealed partial class SimulationEngine
{
    private RescueRoute AuroraRoute => _registry.Scope?.Manifest.Rescue is { StationId: "SPC-0002", FuelKg: 125 } route && _demoDefinitions.OpeningOnly
        ? route : throw new ScenarioException("Missing or invalid Aurora rescue route.");

    private double ArrivalKm => _registry.CommandDefinitions.GetDefinition(
        _registry.CommandDefinitions.GetIndex(NavigationComputerCommandTypes.Dock)).RangeKm
        ?? throw new ScenarioException("Missing docking radius.");

    private static double DistanceKm(double x, double y) => Math.Sqrt(x * x + y * y) / WorldUnitsPerKm;

    private void ValidateAuroraRoute(GameStateData world, bool fresh)
    {
        var route = AuroraRoute;
        if (ArrivalKm != 200) throw new ScenarioException("Invalid Aurora docking radius.");
        if (!fresh) return;
        var ship = world.SpaceObjects.Single(o => o.ObjectId == world.PlayerShipObjectId);
        var port = world.SpaceObjects.Single(o => o.ObjectId == route.StationId);
        double vmax = RescueModule("module.engine.basic").MaxSpeedMps ?? 0;
        double initial = DistanceKm(ship.PositionX - port.PositionX, ship.PositionY - port.PositionY);
        if (vmax <= 0 || initial + 2.5 * vmax / 1000 - ArrivalKm > route.FuelKg * RescueEfficiency)
            throw new ScenarioException("The shuttle cannot reach Aurora after the evacuation interval.");
    }

    internal SpaceObjectData BuildAuroraRescue(string shipId, ShipCrewMemberData captain, double x, double y)
    {
        var route = AuroraRoute;
        var port = _objects.Single(o => o.InitialMotion.ObjectId == route.StationId).InitialMotion;
        double dx = port.X - x, dy = port.Y - y;
        if (DistanceKm(dx, dy) - ArrivalKm > route.FuelKg * RescueEfficiency)
            throw new ScenarioException("Aurora is outside the emergency fuel range.");
        double course = (Math.Atan2(dx, -dy) * 180 / Math.PI + 360) % 360;
        return CreateRescueShuttle(shipId, captain, x, y, course, route.FuelKg);
    }
}
