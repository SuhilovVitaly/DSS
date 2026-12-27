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

    internal static (int Days, long Fraction, long Shortage) UsePersonDays(int days, long fraction, int people, long elapsed)
    {
        long usage = checked(fraction + people * elapsed);
        long whole = usage / GameCalendar.DayMs;
        return ((int)Math.Max(0, days - whole), days > whole ? usage % GameCalendar.DayMs : 0, Math.Max(0, whole - days));
    }

    private void ConsumeChapterRations(long time)
    {
        int index = _objects.FindIndex(o => o.InitialMotion.ObjectId == PlayerShipObjectId && !o.IsDestroyed);
        if (index < 0) return;
        var ship = _objects[index];
        if (ship.EmergencyRations is not int days)
        {
            if (time % MealIntervalMs == 0) ConsumeScheduledRations(time);
            return;
        }
        int people = ship.Crew.Length + (ship.Passengers.IsDefault ? 0 : ship.Passengers.Length);
        var used = UsePersonDays(days, _demoCampaign.RationUsageMs, people, time - _processedWorldTimeMs);
        if (used.Days == 0 && days > 0)
            RecordShipEvent(ship.InitialMotion.ObjectId, "", ShipEventTypes.RationsShortage, "insufficient_rations", time);
        _objects[index] = ship with { EmergencyRations = used.Days };
        _demoCampaign = _demoCampaign with { RationUsageMs = used.Fraction };
        _economyTime = _economyTime with { MissingRations = used.Days == 0 ? people : 0 };
    }

    private RescueShuttleSnapshot? BuildRescueProjection()
    {
        var ship = _objects.FirstOrDefault(o => o.InitialMotion.ObjectId == PlayerShipObjectId && o.ShipClassId is RescueClass or LightCarrierClass);
        if (ship?.EmergencyRations is not int meals) return null;
        var motor = ship.Modules.Single(m => m.ModuleId == "rescue-engine");
        decimal kg = motor.FuelAmountKg - ship.RescueFuelUsedFraction!.Value;
        return new(ship.InitialMotion.ObjectId, meals, kg, kg * RescueEfficiency, kg > 0);
    }

    private long RescueEfficiency => _registry.ModuleTypes.GetDefinition(
        ChapterShip.Modules.Single(m => m.ModuleId == "rescue-engine").ModuleTypeIndex).FuelEfficiencyKmPerKg!.Value;

    private bool HasRescueFuelReservation => _voyageState?.FuelReservationParts is { Count: > 0 };

    private int FreeFlyingRescue() => HasRescueFuelReservation ? -1 :
        _objects.FindIndex(o => o.ShipClassId is RescueClass or LightCarrierClass && !o.IsDocked && !o.IsDestroyed);

    private decimal RescueDistance(SpaceObjectRuntime ship, long until)
    {
        if (PreviewFlight(ship, until) is { } step) return (decimal)step.DistanceKm;
        long start = Math.Max(0, _appliedMotionTimeMs - ship.StartGameTimeMs);
        long end = Math.Max(start, until - ship.StartGameTimeMs);
        return FlightPathLength.Kilometres(ship.InitialMotion, end) - FlightPathLength.Kilometres(ship.InitialMotion, start);
    }

    private const string OutOfRescueFuel = "rescue_out_of_fuel";
    private bool RescueDry(SpaceObjectRuntime ship) => ship.ShipClassId is RescueClass or LightCarrierClass &&
        _voyageState?.FuelReservationParts is not { Count: > 0 } &&
        ship.Modules.Any(m => m.ModuleId == "rescue-engine" && m.FuelAmountKg == 0);

    private long LimitRescueStep(int index, long end)
    {
        var ship = _objects[index];
        var motor = ship.Modules.Single(m => m.ModuleId == "rescue-engine");
        decimal range = (motor.FuelAmountKg - ship.RescueFuelUsedFraction!.Value) * RescueEfficiency;
        if (range <= 0 || RescueDistance(ship, end) < range) return end;
        long low = _appliedMotionTimeMs + 1;
        while (low < end)
        {
            long middle = low + (end - low) / 2;
            if (RescueDistance(ship, middle) >= range) end = middle;
            else low = middle + 1;
        }
        return end;
    }

    private void DebitRescueFuel(int index, long until)
    {
        var ship = _objects[index];
        var motor = ship.Modules.Single(m => m.ModuleId == "rescue-engine");
        if (motor.FuelAmountKg == 0) return;
        decimal used = ship.RescueFuelUsedFraction!.Value + RescueDistance(ship, until) / RescueEfficiency;
        long whole = (long)Math.Min(decimal.Floor(used), motor.FuelAmountKg);
        long remaining = motor.FuelAmountKg - whole;
        // Round at whole kilogram boundaries, independent of snapshot or save frequency.
        long basis = motor.FuelCostBasisCredits;
        for (long kg = motor.FuelAmountKg; kg > remaining; kg--)
            basis -= AllocateFuelCostBasis(kg, basis, 1);
        var changed = motor with
        {
            FuelAmountKg = remaining,
            FuelCostBasisCredits = basis
        };
        _objects[index] = ship with { RescueFuelUsedFraction = remaining == 0 ? 0 : used - whole, Modules = ship.Modules.Replace(motor, changed) };
        if (remaining != 0) return;
        var drift = ClearSteeringControls(PreviewFlight(ship, until)?.Ship ?? RuntimeMotion.At(ship, until));
        var stopped = _objects[index];
        var modules = stopped.Modules.ToBuilder();
        for (int i = 0; i < modules.Count; i++)
        {
            if (modules[i].ActiveCycle is not { } cycle) continue;
            RecordCommandResultFromCycle(cycle, CommandResultStatus.Cancelled, until, OutOfRescueFuel);
            modules[i] = modules[i] with { ActiveCycle = null };
        }
        _objects[index] = stopped with { InitialMotion = drift, StartGameTimeMs = until, Modules = modules.ToImmutable() };
        RecordShipEvent(ship.InitialMotion.ObjectId, motor.ModuleId, ShipEventTypes.CycleInterrupted, OutOfRescueFuel, until);
    }

    private void ValidateRescueShip(GameStateData gs)
    {
        if (gs.DemoCampaign?.RationUsageMs is long usage && (usage < 0 || usage >= GameCalendar.DayMs ||
            usage > 0 && (!_demoDefinitions.ChapterOne || !gs.SpaceObjects.Any(o => o.EmergencyRations > 0))))
            throw new ScenarioException("Invalid person-day remainder.");
        if (gs.SpaceObjects.Any(o => o.ShipClassId is RescueClass or LightCarrierClass ?
            o.RescueFuelUsedFraction is null or < 0 or >= 1 || o.RescueFuelUsedFraction > 0 && o.Modules?.Any(m => m.ModuleId == "rescue-engine" && m.FuelAmountKg == 0) == true :
            o.RescueFuelUsedFraction != null))
            throw new ScenarioException("Invalid fractional fuel.");
        if (gs.SpaceObjects.Any(o => o.ShipClassId is RescueClass or LightCarrierClass ? o.EmergencyRations is null or < 0 or > 12 : o.EmergencyRations != null))
            throw new ScenarioException("Invalid emergency ration supply.");
        foreach (var ship in gs.SpaceObjects.Where(o => o.ShipClassId == RescueClass))
        {
            if (ship.ObjectId != gs.PlayerShipObjectId || ship.ObjectType != "PlayerShip" || gs.SpaceObjects.Count(o => o.ObjectType == "PlayerShip") != 1 ||
                ship.Crew is not [{ Role: "Captain" } captain] || ship.Modules == null)
                throw new ScenarioException("Invalid rescue owner.");
            if (ship.Modules.Any(m => m.ModuleId == "rescue-engine" && m.FuelAmountKg == 0) &&
                ship.Modules.Any(m => m.ActiveCycle != null) && gs.VoyageState?.FuelReservationParts is not { Count: > 0 })
                throw new ScenarioException("Empty rescue ship cannot have active thrust.");
            var expected = CreateRescueShuttle(ship.ObjectId, captain, ship.PositionX, ship.PositionY, ship.DirectionDegrees, 0);
            if (!double.IsFinite(ship.SpeedMps) || ship.SpeedMps < 0 || ship.SpeedMps > RescueModule(RescueEngine).MaxSpeedMps!.Value)
                throw new ScenarioException("Speed outside rescue propulsion profile.");
            if (!ship.Modules.Any(m => m.ModuleId == "rescue-engine" && m.FuelAmountKg != null) || ship.Modules.Count != expected.Modules!.Count || expected.Modules.Any(m => ship.Modules.Count(o => o.ModuleId == m.ModuleId && o.ModuleTypeId == m.ModuleTypeId &&
                o.OccupiedCells.SequenceEqual(m.OccupiedCells) && o.OperatorCrewId == null) != 1))
                throw new ScenarioException("Invalid rescue equipment.");
        }
    }
}
