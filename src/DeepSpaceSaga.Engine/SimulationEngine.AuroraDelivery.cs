using System.Collections.Immutable;
using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Engine.Scenario;

namespace DeepSpaceSaga.Engine;

public sealed partial class SimulationEngine
{
    private void UpdateLedger(AuroraLedger ledger)
    {
        _demoCampaign = _demoCampaign with
        {
            Ledger = ledger,
            Revision = checked(_demoCampaign.Revision + 1),
            CommitSequence = checked(_demoCampaign.CommitSequence + 1)
        };
    }

    private AuroraTarget? FlightObjective(string? id)
    {
        if (id == null) return null;
        if (ChapterServices && _demoCampaign.Knowledge?.Beacon is { } beacon && beacon.Id == id &&
            _demoDefinitions.Store!.Offers.Single(i => i.Id == "wreck").RadiusKm is double radius)
            return new(id, "beacon", "", beacon.X, beacon.Y, radius);
        return _demoCampaign.Ledger?.Contracts
        .FirstOrDefault(j => j.Status == "active" && j.ObjectiveId == id && j.Target != null)?.Target;
    }

    private static bool InRange(SpaceObjectRuntime ship, AuroraTarget target, long time)
    {
        var position = RuntimeMotion.At(ship, time);
        return DistanceKm(position.X - target.X, position.Y - target.Y) <= target.RadiusKm + 1e-9;
    }

    private static bool ValidChapterContact(JobObligation job, SpaceObjectData ship, long now)
    {
        bool delivery = job.Type is "cargo" or "passenger";
        if (job.ReturnRequired && (!delivery || ship.IsDocked || job.Status is "active" or "completed")) return false;
        if (job.FirstContactMs is { } first && (!delivery || first < job.AcceptedAtGameTimeMs || first > now)) return false;
        if (job.ContactAtMs is not { } contact)
            return job.Status != "active" || now <= job.DeadlineGameTimeMs;
        return delivery && job.Status == "active" && !ship.IsDocked && job.FirstContactMs <= contact &&
            contact <= job.DeadlineGameTimeMs && contact <= now && job.Target is { } target &&
            DistanceKm(ship.PositionX - target.X, ship.PositionY - target.Y) <= target.RadiusKm + 1e-9;
    }

    private void ObserveDeliveryContacts(long until, Func<long, long> calendar)
    {
        if (_demoCampaign.Ledger is not { } ledger || ChapterShip.IsDocked) return;
        var ship = ChapterShip;
        var jobs = ledger.Contracts;
        foreach (var job in ledger.Contracts)
        {
            if (job.Status != "active" || job.Type is not ("cargo" or "passenger") || job.Target is not { } target) continue;
            double Gap(long at)
            {
                var pose = PredictMotion(ship, at - ship.StartGameTimeMs);
                return DistanceKm(pose.X - target.X, pose.Y - target.Y) - target.RadiusKm;
            }
            var visit = Visit(_appliedMotionTimeMs, until, Gap, calendar, job.DeadlineGameTimeMs, job.ContactAtMs);
            var updated = job with { FirstContactMs = job.FirstContactMs ?? visit.First, ContactAtMs = visit.Current };
            if (updated != job) jobs = jobs.Replace(job, updated);
        }
        if (jobs != ledger.Contracts) UpdateLedger(ledger with { Contracts = jobs });
    }

    private static SpaceObjectRuntime Disembark(SpaceObjectRuntime ship, string contractId) =>
        ship.Passengers.IsDefaultOrEmpty ? ship :
            ship with { Passengers = ship.Passengers.RemoveAll(p => p.PassengerId == PassengerIdFor(contractId, 1)) };

    private void PrepareHandoff(HandoffCommand command, ref DemoCampaignData candidate, ref string? reason, ref Action? commit)
    {
        var job = Ledger.Contracts.SingleOrDefault(j => j.ContractId == command.ContractId);
        if (!ChapterServices || _dialogue.Active != null || job is not { Status: "active", Type: "cargo" or "passenger", ContactAtMs: not null } ||
            job.ObjectiveId != command.ObjectiveId || ChapterShip.IsDocked || !InRange(ChapterShip, job.Target!, _processedSimulationTimeMs))
        { reason = "no_contact"; return; }
        PayChapterOrder(job, ref candidate, ref reason, ref commit);
    }

    private void PayChapterOrder(JobObligation job, ref DemoCampaignData candidate, ref string? reason, ref Action? commit)
    {
        var (ledger, payment) = SettleOrder(Ledger, job.ContractId, _processedWorldTimeMs);
        if (payment <= 0) { reason = "expired"; return; }
        var paid = Ledger.Debt - ledger.Debt;
        var balance = checked(PlayerCredits + (payment - paid));
        int index = _objects.IndexOf(ChapterShip);
        var ship = Disembark(ChapterShip, job.ContractId);
        ledger = ledger with { Seals = ledger.Seals.RemoveAll(s => s.ContractId == job.ContractId) };
        candidate = candidate with { Ledger = ledger };
        commit = () => { PlayerCredits = balance; _objects[index] = ship; };
    }

    // Sample along the actual maneuver, discarding intervals whose endpoints cannot reach the
    // boundary even at 10 km/s. Retain a historical arrival separately from permission to unload.
    internal static (long? First, long? Current) Visit(long from, long to, Func<long, double> gap,
        Func<long, long> calendar, long deadline, long? previous)
    {
        const double epsilon = 1e-9;
        long? first = previous, current = previous;
        void Sample(long time, double distance)
        {
            if (distance > epsilon) { current = null; return; }
            if (current != null) return;
            long at = calendar(time);
            first ??= at;
            if (at <= deadline) current = at;
        }
        void Walk(long a, long b, double left, double right)
        {
            double reach = (b - a) * .01 + epsilon;
            if (b - a <= 1 || Math.Max(left, right) > reach || Math.Min(left, right) < -reach)
            {
                Sample(b, right);
                return;
            }
            long mid = a + (b - a) / 2;
            double centre = gap(mid);
            Walk(a, mid, left, centre);
            Walk(mid, b, centre, right);
        }
        double start = gap(from);
        Sample(from, start);
        Walk(from, to, start, gap(to));
        return (first, current);
    }

    private static (AuroraLedger Ledger, SpaceObjectRuntime Ship) ReleaseLoad(AuroraLedger ledger, SpaceObjectRuntime ship, JobObligation job)
    {
        return (ledger with
        {
            Contracts = ledger.Contracts.Replace(job, job with { ReturnRequired = false }),
            Seals = ledger.Seals.RemoveAll(s => s.ContractId == job.ContractId)
        }, Disembark(ship, job.ContractId));
    }

    private ChapterCancellation CancellationFor(JobObligation job)
    {
        var catalog = _demoDefinitions.ChapterJobs!;
        long bucket = job.AcceptedAtGameTimeMs / catalog.PeriodMs;
        int penalty = catalog.Offers.Single(o => job.OfferId == $"{bucket}/{o.Id}").Penalty;
        long debit = Math.Min(PlayerCredits, penalty);
        return new(job.ContractId, debit, penalty - debit, !ChapterShip.IsDocked && job.Type is ("cargo" or "passenger"));
    }

    private (AuroraLedger Ledger, SpaceObjectRuntime Ship, long Money) FailOrder(JobObligation job, string status, long time)
    {
        var ship = ChapterShip;
        var cost = CancellationFor(job);
        var failed = job with
        {
            Status = status,
            ClosedAtGameTimeMs = time,
            ReturnRequired = cost.ReturnRequired,
            ContactAtMs = null
        };
        var ledger = Ledger with
        {
            Contracts = Ledger.Contracts.Replace(job, failed),
            Debt = checked(Ledger.Debt + cost.AddedDebt)
        };
        if (ship.IsDocked) (ledger, ship) = ReleaseLoad(ledger, ship, failed);
        return (ledger, ship, PlayerCredits - cost.Debit);
    }

    private void ExpireChapterOrders(long time)
    {
        if (_demoCampaign.Ledger == null) return;
        foreach (var job in Ledger.Contracts)
        {
            if (job.Status != "active" || job.ContactAtMs != null || job.DeadlineGameTimeMs >= time) continue;
            var (ledger, ship, balance) = FailOrder(job, "failed", job.DeadlineGameTimeMs + 1);
            PlayerCredits = balance;
            _objects[_objects.IndexOf(ChapterShip)] = ship;
            UpdateLedger(ledger);
        }
    }

    private void ReturnChapterLoads()
    {
        var ledger = Ledger;
        var ship = ChapterShip;
        foreach (var job in ledger.Contracts.Where(j => j.ReturnRequired))
            (ledger, ship) = ReleaseLoad(ledger, ship, job);
        _objects[_objects.IndexOf(ChapterShip)] = ship;
        if (ledger.PaidThisTrip) ledger = ledger with { Trips = ledger.Trips + 1, PaidThisTrip = false };
        UpdateLedger(ledger with { Visits = checked(ledger.Visits + 1) });
    }
}
