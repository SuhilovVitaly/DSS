using System.Collections.Immutable;
using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Engine.Scenario;

namespace DeepSpaceSaga.Engine;

public sealed partial class SimulationEngine
{
    private bool ChapterServices => _demoDefinitions.ChapterOne && _scenarioContext?.FreeportSection != null;
    private AuroraLedger Ledger => _demoCampaign.Ledger ?? new();
    private SpaceObjectRuntime ChapterShip => _objects.Single(o => o.InitialMotion.ObjectId == PlayerShipObjectId);

    private StationJobsSnapshot? ChapterBoard()
    {
        if (!ChapterServices || _demoDefinitions.ChapterJobs is not { } catalog) return null;
        var ship = ChapterShip;
        var ledger = Ledger;
        long now = _processedWorldTimeMs;
        long bucket = now / catalog.PeriodMs;
        long published = bucket * catalog.PeriodMs;
        var rng = new SolarSystemGenerator.GeneratorRng(_auroraSystem!.Seed, $"chapter/jobs/{bucket}", 0);
        var offers = ImmutableArray.CreateBuilder<JobOffer>();
        foreach (var terms in catalog.Offers)
        {
            string id = $"{bucket}/{terms.Id}";
            int bonus = rng.NextInt(0, 6);
            if (ledger.Contracts.Any(c => c.OfferId == id)) continue;
            var target = catalog.Targets.Single(t => t.Id == terms.ObjectiveId);
            double distance = DistanceKm(target.X - 10000, target.Y - 9360);
            int payout = checked(terms.Payout + bonus);
            string? reason = !ship.IsDocked || ship.DockedStationObjectId != AuroraRoute.StationId ? "port" :
                _dialogue.Active != null ? "busy" : OrderBlocker(terms.Type, terms.MassKg, ship);
            offers.Add(new(id, terms.Type, AuroraRoute.StationId, "", 1, terms.MassKg, payout,
                terms.DeadlineMs, published, checked(published + catalog.PeriodMs), terms.Type == "base" ? "elevated" : "normal",
                (long)Math.Ceiling(distance), new(payout, 0, 0, 1000, 1000))
            {
                ObjectiveId = target.Id,
                Target = target,
                TargetKind = target.Kind,
                LoyaltyDelta = terms.Loyalty,
                Requirements = terms.Requirements,
                Reason = reason,
                Budget = new((decimal)distance, (decimal)distance * 2, (decimal)distance * 2 / RescueEfficiency, null, null, "quote")
            });
        }
        return new(offers.ToImmutable(), ledger.Contracts, now, ship.DockedStationObjectId,
            [.. offers.Select(o => new JobOfferAvailability(o.Id, o.Reason))]);
    }

    private string? OrderBlocker(string type, long mass, SpaceObjectRuntime ship) => type switch
    {
        "passenger" => ship.Crew.Length >= 2 ? "cabin" : null,
        "cargo" => mass > PlayerFreeHoldKg(ship) ? "hold" : null,
        "inspection" => null,
        _ => "wing"
    };

    private void AcceptChapterOrder(AcceptJobOfferCommand command, ref DemoCampaignData candidate,
        ref string? reason, ref Action? commit)
    {
        var offer = ChapterBoard()?.Offers.FirstOrDefault(o => o.Id == command.OfferId);
        if (offer == null) { reason = StationJobReasons.OfferNotFound; return; }
        if (offer.Reason != null) { reason = offer.Reason; return; }
        long now = _processedWorldTimeMs;
        var job = new JobObligation("aurora/" + offer.Id, offer.Id, offer.Type, offer.OriginStationId, "",
            offer.Count, offer.MassKg, offer.Payout, now, checked(now + offer.DeadlineDurationMs), "active", offer.RiskBand)
        {
            Target = offer.Target,
            ObjectiveId = offer.ObjectiveId,
            TargetKind = offer.TargetKind,
            Requirements = offer.Requirements,
            LoyaltyDelta = offer.LoyaltyDelta
        };
        reason = DemoCampaignReasons.Unavailable;
        PrepareChapterLoad(job, ref candidate, ref reason, ref commit);
    }

    partial void PrepareChapterLoad(JobObligation job, ref DemoCampaignData candidate, ref string? reason, ref Action? commit);
}
