using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Engine.Scenario;

namespace DeepSpaceSaga.Engine;

public sealed partial class SimulationEngine
{
    private ChapterTripEstimate? EstimateAcceptedTrip(SpaceObjectRuntime ship, AuroraLedger ledger)
    {
        if (!ship.IsDocked || ship.DockedStationObjectId != AuroraRoute.StationId) return null;
        var active = ledger.Contracts.Where(j => j.Status == StationJobStatuses.Active).ToArray();
        if (active.Length == 0) return null;
        if (active[0].Target is not { } target ||
            active.Any(j => j.Type is not (StationJobTypes.Passenger or StationJobTypes.Cargo) || j.ObjectiveId != target.Id))
            return new(null, null, null, null, null, null, null, "mixed");

        var system = _auroraSystem!;
        decimal distance = (decimal)DistanceKm(target.X - system.StationX, target.Y - system.StationY);
        var engine = ship.Modules.Single(m => m.ModuleId == "rescue-engine");
        decimal speed = _registry.ModuleTypes.GetDefinition(engine.ModuleTypeIndex).MaxSpeedMps!.Value / 1000m;
        int aboard = ship.Crew.Length + (ship.Passengers.IsDefault ? 0 : ship.Passengers.Length);
        int leaving = active.Where(j => j.Type == StationJobTypes.Passenger).Sum(j => j.Count);
        decimal days = (distance / speed + 15) * 300 * (2 * aboard - leaving) / 86400;
        var offers = _demoDefinitions.Store!.Offers;
        return QuoteTrip(target.Id, active.Sum(j => j.Payout), ledger.Debt, 2 * distance / RescueEfficiency, days,
            offers.Single(i => i.Category == "fuel").Price, offers.Single(i => i.Category == "food").Price,
            engine.FuelAmountKg - ship.RescueFuelUsedFraction!.Value, RemainingChapterDays(ship));
    }

    internal static ChapterTripEstimate QuoteTrip(string target, long gross, long debt, decimal kg, decimal days,
        long fuelPrice, long foodPrice, decimal availableKg, decimal availableDays)
    {
        long refill = checked((long)decimal.Ceiling(kg) * fuelPrice + (long)decimal.Ceiling(days) * foodPrice);
        long withheld = Math.Min(gross, debt);
        string? risk = kg > availableKg ? "fuel" : days > availableDays ? "food" : null;
        return new(target, gross, withheld, kg, days, refill, gross - withheld - refill, risk);
    }
}
