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

    private static bool InRange(SpaceObjectRuntime ship, AuroraTarget target, long time)
    {
        var position = RuntimeMotion.At(ship, time);
        return DistanceKm(position.X - target.X, position.Y - target.Y) <= target.RadiusKm + 1e-9;
    }

    private void ObserveDeliveryContacts(long until, Func<long, long> calendar)
    {
        if (_demoCampaign.Ledger is not { } ledger || ChapterShip.IsDocked) return;
        var ship = ChapterShip;
        var jobs = ledger.Contracts;
        foreach (var job in ledger.Contracts)
        {
            if (job.Status != "active" || job.Type is not ("cargo" or "passenger") || job.Target is not { } target) continue;
            // A live contact only lasts until departure. Find the first millisecond of this visit.
            long? contact = null;
            if (InRange(ship, target, until))
            {
                long low = _appliedMotionTimeMs, high = until;
                if (InRange(ship, target, low)) contact = job.ContactAtMs ?? calendar(low);
                else
                {
                    while (low < high)
                    {
                        long mid = low + (high - low) / 2;
                        if (InRange(ship, target, mid)) high = mid; else low = mid + 1;
                    }
                    contact = calendar(low);
                }
                if (contact > job.DeadlineGameTimeMs) contact = null;
            }
            if (contact != job.ContactAtMs) jobs = jobs.Replace(job, job with { ContactAtMs = contact });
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
        var paid = Math.Min(payment, ledger.Debt);
        var balance = checked(PlayerCredits + (payment - paid));
        int index = _objects.IndexOf(ChapterShip);
        var ship = Disembark(ChapterShip, job.ContractId);
        ledger = ledger with { Debt = ledger.Debt - paid, Seals = ledger.Seals.RemoveAll(s => s.ContractId == job.ContractId) };
        candidate = candidate with { Ledger = ledger };
        commit = () => { PlayerCredits = balance; _objects[index] = ship; };
    }
}
