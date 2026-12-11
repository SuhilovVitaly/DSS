using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Engine.Scenario;

namespace DeepSpaceSaga.Engine;

public sealed partial class SimulationEngine
{
    private void TickDangerousStoryJob(long now)
    {
        const string objective = CampaignStoryIds.DangerousJob;
        if (_demoCampaign.StationJobs is not { } jobs || StoryRule(objective) is not { } rule) return;
        var row = _demoCampaign.StoryJobs.GetValueOrDefault(objective);
        var obligation = jobs.Obligations.FirstOrDefault(o => o.ContractId == row?.ContractId);
        if (obligation?.Status == StationJobStatuses.Completed) { CompleteStoryObjective(objective); return; }
        if (obligation?.Status == StationJobStatuses.Active || row is { ContractId: null } &&
            jobs.Offers.Any(o => o.Id == row.OfferId && o.ExpiresAtGameTimeMs > now)) return;

        var map = CurrentVoyageMap();
        var ship = _objects.FirstOrDefault(o => o.InitialMotion.ObjectId == PlayerShipObjectId && !o.IsDestroyed);
        if (ship?.DockedStationObjectId != rule.OriginStationId || map is null || _demoDefinitions.Jobs is not { } rules) return;
        var edge = map.Edges.FirstOrDefault(e => e.FromStationObjectId == rule.OriginStationId && e.ToStationObjectId == rule.DestinationStationId ||
            e.ToStationObjectId == rule.OriginStationId && e.FromStationObjectId == rule.DestinationStationId);
        var detour = BuildThreatRoutes()?.Options.FirstOrDefault(o => o.DestinationStationId == rule.DestinationStationId && o.IsDetour);
        if (edge is null || detour is null) return;
        int attempt = checked((row?.Attempt ?? 0) + 1);
        var normal = BuildStationJobOffer(rules, rule.OriginStationId, jobs.PublishedBucket, 0, rule.Type, rule.DestinationStationId,
            edge, new Random(attempt), 0, 0, rules.Limits.CargoTonnesMin, GetMaxSpeedKmS(ship) ?? map.Rules.ReferenceSpeedMps / 1000, now);
        var risk = rules.Risk.MaxBy(r => r.Permille)!;
        var terms = normal.Terms with { RiskPermille = risk.Permille };
        var offer = normal with
        {
            Id = $"story:{objective}:{attempt}", Terms = terms, RiskBand = risk.Band, Payout = StationJobPayout(terms),
            DeadlineDurationMs = Math.Max(normal.DeadlineDurationMs, checked(detour.EtaGameTimeMs - _processedWorldTimeMs + rule.DetourGraceGameTimeMs))
        };
        CommitStoryChange(_demoCampaign with
        {
            StationJobs = jobs with { Offers = jobs.Offers.Add(offer) },
            StoryJobs = _demoCampaign.StoryJobs.SetItem(objective, new(attempt, offer.Id))
        });
    }

    private DangerousStoryJobSnapshot? BuildDangerousStoryJob()
    {
        const string id = CampaignStoryIds.DangerousJob;
        if (_demoCampaign.StoryJobs.GetValueOrDefault(id) is not { } row || StoryRule(id) is not { } rule ||
            _demoCampaign.StationJobs is not { } jobs) return null;
        var offer = jobs.Offers.FirstOrDefault(o => o.Id == row.OfferId);
        var obligation = jobs.Obligations.FirstOrDefault(o => o.ContractId == row.ContractId);
        if (obligation is null && offer is null) return null;
        return new(CampaignStoryIds.MainQuest, rule.OriginStationId, rule.DestinationStationId, offer?.Id, row.ContractId,
            obligation?.Status ?? "offer", "direct:" + rule.DestinationStationId, "detour:" + rule.DestinationStationId,
            obligation?.Payout ?? offer!.Payout, obligation?.DeadlineGameTimeMs ?? checked(StationJobsNow + offer!.DeadlineDurationMs),
            StoryBriefingKey(rule)!, offer is null ? null : StationJobBlocker(offer, jobs, StationJobsNow));
    }
}
