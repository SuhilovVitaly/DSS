using System.Text.Json;
using DeepSpaceSaga.Contracts;

namespace DeepSpaceSaga.Client.UI.Demo;

internal sealed record CampaignHintDefinition(string StepId, string Trigger, string TextKey, string TargetScreen);
internal sealed record CampaignHintCatalog(int SchemaVersion, CampaignHintDefinition[] Steps)
{
    internal static CampaignHintCatalog Read(string file)
    {
        string path = Path.Combine(AppContext.BaseDirectory, "Data", "Demo", file + ".json");
        if (!File.Exists(path)) return new(1, []);
        var catalog = JsonSerializer.Deserialize<CampaignHintCatalog>(File.ReadAllText(path), new JsonSerializerOptions(JsonSerializerDefaults.Web));
        if (catalog is not { SchemaVersion: 1, Steps: { Length: > 0 } } || catalog.Steps.Any(s => s is null ||
            string.IsNullOrWhiteSpace(s.Trigger) || string.IsNullOrWhiteSpace(s.StepId) ||
            string.IsNullOrWhiteSpace(s.TextKey) || string.IsNullOrWhiteSpace(s.TargetScreen)) ||
            catalog.Steps.Select(s => s.StepId).Distinct().Count() != catalog.Steps.Length ||
            catalog.Steps.Select(s => s.Trigger).Distinct().Count() != catalog.Steps.Length)
            throw new InvalidDataException("Invalid campaign guidance catalog: " + file);
        return catalog;
    }

    internal string Text(string trigger, params object[] values) =>
        string.Format(Localization.Get(Steps.Single(s => s.Trigger == trigger).TextKey), values);
}

internal sealed record VoyageGuidanceStep(string Profile, ulong Seed, string Binding, string Trigger, string Destination,
    int Cabins, long FuelKg, long? Deadline, string? Blocker);

internal static class FirstVoyageGuidance
{
    private static readonly Lazy<CampaignHintCatalog> Catalog = new(() => CampaignHintCatalog.Read("FirstVoyageGuidance"));

    // No UI cursor survives a session swap. The campaign identity and confirmed binding describe the current step.
    internal static VoyageGuidanceStep? Select(DemoCampaignSnapshot? campaign, bool enabled)
    {
        if (!enabled || campaign?.Start is not { } start || campaign.Transport?.StationJobs is not { } jobs ||
            campaign.Story?.Finale is not null || campaign.Story?.Captain is not null || campaign.Story?.DangerousJob?.ContractId is not null)
            return null;
        var first = campaign.Story?.FirstJob;
        var order = first is null
            ? jobs.Obligations.Where(o => StationJobTypes.CarriesPassengers(o.Type))
                .OrderByDescending(o => o.AcceptedAtGameTimeMs).ThenBy(o => o.ContractId, StringComparer.Ordinal).FirstOrDefault()
            : jobs.Obligations.FirstOrDefault(o => o.ContractId == first.ContractId);
        var offer = first is null
            ? jobs.Offers.FirstOrDefault(o => o.OriginStationId == jobs.DockedStationId && StationJobTypes.CarriesPassengers(o.Type))
            : jobs.Offers.FirstOrDefault(o => o.Id == first.OfferId);
        if (order is null && offer is null) return null;
        var readiness = campaign.VoyageReadiness;
        string destination = order?.DestinationStationId ?? offer!.DestinationStationId;
        string? blocker = order is null ? StationJobReasons.AcceptBlocker(jobs, offer!.Id) : null;
        string step = order?.Status switch
        {
            StationJobStatuses.Active when jobs.DockedStationId == destination => "dock",
            StationJobStatuses.Active when jobs.DockedStationId is null => "approach",
            StationJobStatuses.Active => "preflight",
            StationJobStatuses.Completed when first is { QualifyingTradeReceiptId: null } => "sell",
            StationJobStatuses.Completed => "finance",
            StationJobStatuses.Cancelled or StationJobStatuses.Failed => "retry",
            _ => "offer"
        };
        return new(start.ProfileId, start.Seed, order?.ContractId ?? offer!.Id, step, destination,
            readiness?.FreeCabins ?? 0, readiness?.FuelAboardKg ?? 0, order?.DeadlineGameTimeMs, blocker);
    }

    internal static IEnumerable<string> Lines(DemoCampaignSnapshot? campaign, bool enabled, Func<string, string> stationName)
    {
        if (Select(campaign, enabled) is not { } hint || Catalog.Value.Steps.Length == 0) yield break;
        yield return Catalog.Value.Text(hint.Trigger, stationName(hint.Destination), hint.Cabins, hint.FuelKg,
            hint.Deadline.HasValue ? StationJobsPresentation.Time(hint.Deadline.Value) : "");
        if (hint.Blocker is not null) yield return StationJobsPresentation.Reason(hint.Blocker);
        if (hint.Trigger is "offer" or "sell") yield return Catalog.Value.Text("market");
    }
}
