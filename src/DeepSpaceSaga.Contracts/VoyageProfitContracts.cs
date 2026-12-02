using System.Collections.Immutable;
using System.Text.Json.Serialization;

namespace DeepSpaceSaga.Contracts;

/// <summary>Selects the route shown in the preflight estimate. No departure or payment is made.</summary>
public sealed record SelectVoyageEstimateCommand(string CommandId, long ExpectedRevision, string DestinationStationId)
    : DemoCampaignCommand(CommandId, ExpectedRevision);

public static class VoyageProfitReasons
{
    public const string RouteUnavailable = "voyage_estimate_route_unavailable";
    public const string NotDocked = "voyage_estimate_not_docked";
}

public sealed record VoyageProfitPosting(string Id, string Kind, long Credits);
public sealed record VoyageProfitSnapshot(string VoyageId,
    [property: JsonConverter(typeof(ImmutableArrayDefaultJsonConverter<VoyageProfitPosting>))]
    ImmutableArray<VoyageProfitPosting> Postings, long CashDelta, long AccruedCosts, long Debt, long Receivables,
    bool UnknownBasis, bool Estimated);

public sealed record VoyageEstimateOption(string StationId, string StationName, long TravelGameTimeMs,
    long? FuelRequiredKg, long? FuelCostCredits, long? EntryFeeCredits, bool CanDepart, string? BlockReason);
public sealed record VoyageReadinessSnapshot(string? SelectedStationId, int FreeCabins, long FuelAboardKg,
    int ReadyDrones, int WingSize, long? NextDeadlineGameTimeMs,
    [property: JsonConverter(typeof(ImmutableArrayDefaultJsonConverter<VoyageEstimateOption>))]
    ImmutableArray<VoyageEstimateOption> Routes)
{
    public bool StrandedAtDryPort { get; init; }
}
