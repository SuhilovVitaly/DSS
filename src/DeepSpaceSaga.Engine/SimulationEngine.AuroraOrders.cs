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
            if (ledger.Contracts.Any(c => c.OfferId == id) || terms.Type == "base" && ledger.BaseDestroyed) continue;
            var target = _auroraSystem.Place(catalog.Targets.Single(t => t.Id == terms.ObjectiveId));
            double distance = DistanceKm(target.X - _auroraSystem.StationX, target.Y - _auroraSystem.StationY);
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
                Budget = EstimateChapterRoute(ship, terms, (decimal)distance, payout)
            });
        }
        return new(offers.ToImmutable(), [.. ledger.Contracts.Select(ProjectOrder)], now, ship.DockedStationObjectId,
            [.. offers.Select(o => new JobOfferAvailability(o.Id, o.Reason))])
        {
            FreeHoldKg = PlayerFreeHoldKg(ship),
            Cancellations = [.. ledger.Contracts.Where(j => j.Status == StationJobStatuses.Active).Select(CancellationFor)],
            TripEstimate = EstimateAcceptedTrip(ship, ledger),
            Debt = ledger.Debt,
            CompletedOrders = ledger.Contracts.Count(c => c.Status == "completed"),
            CompletedTrips = ledger.Trips,
            PaidThisTrip = ledger.PaidThisTrip,
            Loyalty = ledger.Contracts.Where(c => c.Status == "completed").Sum(c => c.LoyaltyDelta),
            EarnedTokens = ledger.Contracts.Where(c => c.Status == "completed").Sum(c => c.Payout)
        };
    }

    private string? OrderBlocker(string type, long mass, SpaceObjectRuntime ship) => type switch
    {
        "passenger" => CanBoardChapterPassenger(ship) ? null : "cabin",
        "cargo" => mass > PlayerFreeHoldKg(ship) ? "hold" : null,
        "inspection" => HasChapterOptics(ship) ? null : "optics",
        "base" when ChapterWingReady() && !Ledger.Contracts.Any(j => j.Type == "base" && j.Status is "completed" or "active") => null,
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
        if (job.Type == "base") reason = ChapterWingReady() ? null : "wing";
        else PrepareChapterLoad(job, ref candidate, ref reason, ref commit);
        if (reason == null)
        {
            var ledger = candidate.Ledger ?? new();
            candidate = candidate with { Ledger = ledger with { Contracts = ledger.Contracts.Add(job) } };
        }
    }

    partial void PrepareChapterLoad(JobObligation job, ref DemoCampaignData candidate, ref string? reason, ref Action? commit);

    // Settle the gross reward and its debt deduction together, including base contracts.
    internal static (AuroraLedger Ledger, long Payment) SettleOrder(AuroraLedger ledger, string id, long time)
    {
        var job = ledger.Contracts.SingleOrDefault(j => j.ContractId == id && j.Status == "active");
        if (job == null || (job.ContactAtMs ?? time) > job.DeadlineGameTimeMs || time < job.AcceptedAtGameTimeMs)
            return (ledger, 0);
        long paid = Math.Min(job.Payout, ledger.Debt);
        var closed = job with
        {
            Status = "completed",
            ClosedAtGameTimeMs = time,
            ContactAtMs = null,
            Payment = new(id, paid, job.Payout - paid)
        };
        return (ledger with { Contracts = ledger.Contracts.Replace(job, closed), PaidThisTrip = true, Debt = ledger.Debt - paid }, job.Payout);
    }

    private void ValidateChapterOrders(DemoCampaignData data, GameStateData world)
    {
        if (data.Ledger is not { } ledger)
        {
            if (_demoDefinitions.ChapterOne && world.SpaceObjects.Any(o => o.ObjectId == world.PlayerShipObjectId && o.Passengers is { Count: > 0 }))
                throw new ScenarioException("Passengers without an Aurora ledger.");
            return;
        }
        if (!_demoDefinitions.ChapterOne || world.ScenarioContext?.FreeportSection == null ||
            _demoDefinitions.ChapterJobs is not { } catalog || ledger.Contracts.IsDefault || ledger.Trips < 0 || ledger.Debt < 0 ||
            ledger.Contracts.Any(j => j == null) || ledger.Contracts.DistinctBy(j => j.ContractId).Count() != ledger.Contracts.Length)
            throw new ScenarioException("Invalid Aurora ledger.");
        var expected = ledger.Contracts.Where(j => j.Type == "passenger" && (j.Status == "active" || j.ReturnRequired))
            .Select(j => PassengerIdFor(j.ContractId, 1)).Order();
        var ship = world.SpaceObjects.Single(o => o.ObjectId == world.PlayerShipObjectId);
        if (ledger.Seals.IsDefault || ledger.Seals.Any(s => s == null || s.MassKg <= 0 ||
            !ledger.Contracts.Any(j => j.ContractId == s.ContractId && j.Type == "cargo" && (j.Status == "active" || j.ReturnRequired))) ||
            ledger.Seals.GroupBy(s => s.ModuleId).Any(g => ship.Modules?.SingleOrDefault(m => m.ModuleId == g.Key) is not { } module ||
                RescueModule(module.ModuleTypeId).CargoCapacityKg is not long capacity || g.Sum(s => s.MassKg) > capacity) ||
            ledger.Contracts.Any(j => j.Type == "cargo" && (j.Status == "active" || j.ReturnRequired) &&
                ledger.Seals.Where(s => s.ContractId == j.ContractId).Sum(s => s.MassKg) != j.MassKg))
            throw new ScenarioException("Invalid cargo seals.");
        if (!expected.SequenceEqual((ship.Passengers ?? []).Select(p => p.PassengerId).Order()))
            throw new ScenarioException("Passenger manifest disagrees with orders.");
        if (ledger.BaseDestroyed != ledger.Contracts.Any(j => j.Type == "base" && j.Status == "completed") ||
            ledger.LastBaseBattle != null && (ship.CarrierState?.LastSettlement?.BattleId != ledger.LastBaseBattle ||
                !ledger.Contracts.Any(j => j.Type == "base" && BaseBattleId(j) == ledger.LastBaseBattle &&
                    j.Status == (ledger.BaseDestroyed ? "completed" : "failed"))) ||
            ledger.LastBaseBattle == null && ledger.BaseDestroyed)
            throw new ScenarioException("Invalid base settlement.");
        if (ledger.Contracts.Count(c => c.Type == "base" && c.Status is "active" or "completed") > 1)
            throw new ScenarioException("Duplicate base objective.");
        foreach (var job in ledger.Contracts)
        {
            long bucket = job.AcceptedAtGameTimeMs / catalog.PeriodMs;
            var terms = catalog.Offers.SingleOrDefault(o => job.OfferId == $"{bucket}/{o.Id}");
            if (terms == null || job.ContractId != "aurora/" + job.OfferId || job.Type != terms.Type ||
                job.Target == null || job.ObjectiveId != terms.ObjectiveId || job.Target.Id != job.ObjectiveId ||
                !catalog.Targets.Select(world.AuroraSystem!.Place).Contains(job.Target) || job.MassKg != terms.MassKg || job.LoyaltyDelta != terms.Loyalty ||
                job.AcceptedAtGameTimeMs < 0 || job.AcceptedAtGameTimeMs > world.GameTimeMs ||
                job.DeadlineGameTimeMs - job.AcceptedAtGameTimeMs != terms.DeadlineMs ||
                !StationJobStatuses.IsKnown(job.Status) || (job.Status == "active") != (job.ClosedAtGameTimeMs == null) ||
                job.ClosedAtGameTimeMs < job.AcceptedAtGameTimeMs || job.ClosedAtGameTimeMs > world.GameTimeMs ||
                job.Count != 1 || job.OriginStationId != AuroraRoute.StationId || job.DestinationStationId != "" ||
                job.TargetKind != job.Target.Kind || job.Requirements != terms.Requirements ||
                job.Payment is { } payment && (job.Status != "completed" || payment.ContractId != job.ContractId ||
                    payment.DebtPaid < 0 || payment.DebtPaid > job.Payout || payment.Credited != job.Payout - payment.DebtPaid) ||
                !ValidChapterContact(job, ship, world.GameTimeMs))
                throw new ScenarioException("Invalid Aurora obligation.");
            var random = new SolarSystemGenerator.GeneratorRng(world.AuroraSystem!.Seed, $"chapter/jobs/{bucket}", 0);
            for (int i = 0; i < catalog.Offers.IndexOf(terms); i++) random.NextInt(0, 6);
            if (job.Payout != terms.Payout + random.NextInt(0, 6))
                throw new ScenarioException("Invalid Aurora payout.");
        }
    }

    private RouteBudget EstimateChapterRoute(SpaceObjectRuntime ship, Content.AuroraTerms offer, decimal outbound, int payout)
    {
        // Quote a complete out-and-back route with a turnaround and a docking allowance.
        // A pair of contracts can share these costs. Only actual purchases debit the balance.
        var store = _demoDefinitions.Store!;
        decimal roundTrip = 2 * outbound;
        decimal kg = roundTrip / RescueEfficiency;
        var engine = ship.Modules.Single(m => m.ModuleId == "rescue-engine");
        decimal speed = _registry.ModuleTypes.GetDefinition(engine.ModuleTypeIndex).MaxSpeedMps!.Value / 1000m;
        decimal duration = (roundTrip / speed + 30) * 300;
        int people = ship.Crew.Length + (ship.Passengers.IsDefault ? 0 : ship.Passengers.Length);
        decimal days = (duration * people + (offer.Type == "passenger" ? duration / 2 : 0)) / 86400;
        long refill = checked((long)decimal.Ceiling(kg) * store.Offers.Single(i => i.Category == "fuel").Price +
            (long)decimal.Ceiling(days) * store.Offers.Single(i => i.Category == "food").Price);
        string? risk = engine.FuelAmountKg - ship.RescueFuelUsedFraction < kg ? "fuel" :
            RemainingChapterDays(ship) < days ? "food" : null;
        return new(outbound, roundTrip, kg, refill, payout - refill, risk);
    }
}
