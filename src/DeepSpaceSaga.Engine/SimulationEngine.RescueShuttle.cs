using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Motion;
using DeepSpaceSaga.Engine.Content;
using DeepSpaceSaga.Engine.Scenario;
namespace DeepSpaceSaga.Engine;

public sealed partial class SimulationEngine
{
    internal const string RescueClass = "ship.rescue-shuttle";
    private const string RescueEngine = "module.engine.rescue";
    private ModuleTypeDefinition RescueModule(string id)
    {
        if (!_registry.ModuleTypes.Contains(id)) throw new ScenarioException($"Missing shuttle module {id}.");
        return _registry.ModuleTypes.GetDefinition(_registry.ModuleTypes.GetIndex(id));
    }

    internal SpaceObjectData CreateRescueShuttle(string shipId, ShipCrewMemberData captain, double x, double y, double courseDegrees, long fuelKg)
    {
        if (string.IsNullOrWhiteSpace(shipId) || captain is not { Role: "Captain" } || string.IsNullOrWhiteSpace(captain.CrewId) ||
            string.IsNullOrWhiteSpace(captain.DisplayName) || !double.IsFinite(x) || !double.IsFinite(y) || !double.IsFinite(courseDegrees) ||
            courseDegrees is < 0 or >= 360 || fuelKg is < 0 or > 150) throw new ScenarioException("Invalid rescue parameters.");
        var motor = RescueModule(RescueEngine);
        if (!_registry.ShipClasses.Contains(RescueClass) ||
           _registry.ShipClasses.GetDefinition(_registry.ShipClasses.GetIndex(RescueClass)) is not { HullMax: 60, TacticalManeuver: null, AppearanceId: "rescue-shuttle" } ||
           motor is not { MaxSpeedMps: 1000, LinearInertiaMps2: 250, AngularInertiaDegPerSec: 12, FuelCapacityKg: 150, FuelEfficiencyKmPerKg: 10 } ||
           RescueModule("module.container.rescue").CargoCapacityKg != 500 || RescueModule("living.quarters.mk1").CabinesCount != 2)
            throw new ScenarioException("Invalid rescue profile.");
        ShipModuleData Module(string id, string type, int col, int row, long? fuel = null) =>
            new(id, type, [new(col, row)], RescueModule(type).StructurePointsMax, "On", "Ready", null, [], fuel);
        return new(shipId, "PlayerShip", "Permanent", "Rescue", x, y, 1000, courseDegrees, "Linear", null, null, [
            Module("rescue-bridge","module.bridge.navigation.computer.basic",0,0),
            Module("rescue-seats","living.quarters.mk1",1,0),
            Module("rescue-a","module.container.rescue",0,1),
            Module("rescue-b","module.container.rescue",1,1),
            Module("rescue-engine",RescueEngine,0,2,fuelKg)
        ], IsKnown: true, HullLayout: new(2, 3, [new(0, 0), new(1, 0), new(0, 1), new(1, 1), new(0, 2), new(1, 2)]),
        Crew: [captain], CaptainDisplayName: captain.DisplayName, CaptainPortraitImage: captain.PortraitAssetId, ShipClassId: RescueClass, EmergencyRations: 12, RescueFuelUsedFraction: 0);
    }

    private RescueShuttleSnapshot? BuildRescueProjection()
    {
        var ship = _objects.FirstOrDefault(o => o.InitialMotion.ObjectId == PlayerShipObjectId && o.ShipClassId == RescueClass);
        if (ship?.EmergencyRations is not int meals) return null;
        var motor = ship.Modules.Single(m => m.ModuleId == "rescue-engine");
        decimal kg = motor.FuelAmountKg - ship.RescueFuelUsedFraction!.Value;
        return new(ship.InitialMotion.ObjectId, meals, kg, kg * RescueEfficiency, kg > 0);
    }

    private long RescueEfficiency => RescueModule(RescueEngine).FuelEfficiencyKmPerKg!.Value;

    private int FreeFlyingRescue() => _voyageState?.FuelReservationParts is { Count: > 0 } ? -1 :
        _objects.FindIndex(o => o.ShipClassId == RescueClass && !o.IsDocked && !o.IsDestroyed);

    private decimal RescueDistance(SpaceObjectRuntime ship, long until)
    {
        long start = Math.Max(0, _appliedMotionTimeMs - ship.StartGameTimeMs);
        long end = Math.Max(start, until - ship.StartGameTimeMs);
        return FlightPathLength.Kilometres(ship.InitialMotion, end) - FlightPathLength.Kilometres(ship.InitialMotion, start);
    }

    private void DebitRescueFuel(int index, long until)
    {
        var ship = _objects[index];
        var motor = ship.Modules.Single(m => m.ModuleId == "rescue-engine");
        if (motor.FuelAmountKg == 0) return;
        decimal used = ship.RescueFuelUsedFraction!.Value + RescueDistance(ship, until) / RescueEfficiency;
        long whole = (long)Math.Min(decimal.Floor(used), motor.FuelAmountKg);
        long remaining = motor.FuelAmountKg - whole;
        var changed = motor with
        {
            FuelAmountKg = remaining,
            FuelCostBasisCredits = motor.FuelCostBasisCredits -
            AllocateFuelCostBasis(motor.FuelAmountKg, motor.FuelCostBasisCredits, whole)
        };
        _objects[index] = ship with { RescueFuelUsedFraction = remaining == 0 ? 0 : used - whole, Modules = ship.Modules.Replace(motor, changed) };
    }

    private void ValidateRescueShip(GameStateData gs)
    {
        if (gs.SpaceObjects.Any(o => o.ShipClassId == RescueClass ?
            o.RescueFuelUsedFraction is null or < 0 or >= 1 || o.RescueFuelUsedFraction > 0 && o.Modules?.Any(m => m.ModuleId == "rescue-engine" && m.FuelAmountKg == 0) == true :
            o.RescueFuelUsedFraction != null))
            throw new ScenarioException("Invalid fractional fuel.");
        if (gs.SpaceObjects.Any(o => o.ShipClassId == RescueClass ? o.EmergencyRations is null or < 0 or > 12 : o.EmergencyRations != null))
            throw new ScenarioException("Invalid emergency ration supply.");
        foreach (var ship in gs.SpaceObjects.Where(o => o.ShipClassId == RescueClass))
        {
            if (ship.ObjectId != gs.PlayerShipObjectId || ship.ObjectType != "PlayerShip" || gs.SpaceObjects.Count(o => o.ObjectType == "PlayerShip") != 1 ||
                ship.Crew is not [{ Role: "Captain" } captain] || ship.Modules == null)
                throw new ScenarioException("Invalid rescue owner.");
            var expected = CreateRescueShuttle(ship.ObjectId, captain, ship.PositionX, ship.PositionY, ship.DirectionDegrees, 0);
            if (!ship.Modules.Any(m => m.ModuleId == "rescue-engine" && m.FuelAmountKg != null) || ship.Modules.Count != expected.Modules!.Count || expected.Modules.Any(m => ship.Modules.Count(o => o.ModuleId == m.ModuleId && o.ModuleTypeId == m.ModuleTypeId &&
                o.OccupiedCells.SequenceEqual(m.OccupiedCells) && o.OperatorCrewId == null) != 1))
                throw new ScenarioException("Invalid rescue equipment.");
        }
    }
}
