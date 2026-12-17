using DeepSpaceSaga.Contracts;

namespace DeepSpaceSaga.Motion;

public static class FlightEstimatePlan
{
    // A personal detour cannot spend a voyage reservation, even if both end at the same port.
    public readonly record struct Leg(double Km, long Ms, string? VoyageId = null);

    public static FlightEstimate Quote(FlightFuelBasis? basis, params Leg[] legs)
    {
        if (legs.Length == 0) return new(Reason: "unknown_end");
        double distance = 0;
        long ms = 0;
        try
        {
            decimal personal = 0, covered = 0;
            foreach (var leg in legs)
            {
                if (!double.IsFinite(leg.Km) || leg.Km < 0 || leg.Ms < 0)
                    return new(Reason: "unknown_end");
                distance += leg.Km;
                ms = checked(ms + leg.Ms);
                if (leg.VoyageId == null) personal += (decimal)leg.Km;
                else if (leg.VoyageId == basis?.VoyageId) covered += (decimal)leg.Km;
                else return new(Reason: "unknown_coverage");
            }
            var result = new FlightEstimate(distance, ms, checked(ms * 300));
            if (basis is not { FreeKg: >= 0, KmPerKg: > 0, ReservedKg: >= 0, Reason: null })
                return result with { Reason = basis?.Reason ?? "unknown_fuel" };
            decimal reserve = basis.ReservedKg.Value, used = 0;
            if (covered > 0)
            {
                if (basis.CoveredKm is not > 0 || covered > basis.CoveredKm + .000001m)
                    return result with { Reason = "unknown_coverage" };
                used = reserve * Math.Min(1m, covered / basis.CoveredKm.Value);
            }
            decimal charge = personal / basis.KmPerKg.Value, net = basis.FreeKg.Value - charge;
            return result with
            {
                CostKg = charge + used,
                FreeAfterKg = Math.Max(0, net),
                ReservedAfterKg = reserve - used,
                MissingKg = Math.Max(0, -net)
            };
        }
        catch (OverflowException) { return new(Reason: "estimate_overflow"); }
    }
}
