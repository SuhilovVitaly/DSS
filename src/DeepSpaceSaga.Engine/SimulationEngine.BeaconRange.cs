using DeepSpaceSaga.Contracts;

namespace DeepSpaceSaga.Engine;

public sealed partial class SimulationEngine
{
    private ChapterBeaconRange? ProjectBeaconRange(SpaceObjectRuntime ship, decimal fuel)
    {
        if (ship.ShipClassId != LightCarrierClass || ship.IsDestroyed || ship.RescueFuelUsedFraction == null ||
            _demoCampaign.Knowledge is not { Beacon: { } beacon, Freeport: { } port }) return null;
        var pose = RuntimeMotion.At(ship, _processedSimulationTimeMs);
        return EstimateBeaconRange(DistanceKm(pose.X - beacon.X, pose.Y - beacon.Y),
            DistanceKm(beacon.X - port.X, beacon.Y - port.Y), RescueEfficiency, fuel, HasRescueFuelReservation);
    }

    internal static ChapterBeaconRange? EstimateBeaconRange(double toCenter, double toPort, long efficiency,
        decimal available, bool reserved)
    {
        if (reserved || efficiency <= 0 || available < 0 || !double.IsFinite(toCenter) ||
            !double.IsFinite(toPort) || toCenter < 0 || toPort < 0) return null;
        decimal first, total;
        try
        {
            first = (decimal)toCenter;
            total = first + (decimal)toPort;
        }
        catch (OverflowException)
        {
            return null;
        }
        return new(first / efficiency, total / efficiency, available);
    }
}
