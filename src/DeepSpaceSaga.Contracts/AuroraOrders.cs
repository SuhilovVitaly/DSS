namespace DeepSpaceSaga.Contracts;

public static class AuroraOrders
{
    public const string Inspection = "inspection";
    public const string Base = "base";
}

public sealed record AuroraTarget(string Id, string Kind, string NameKey, double X, double Y, double RadiusKm);
public sealed record RouteBudget(decimal OutboundKm, decimal RoundTripKm, decimal FuelKg, long? RefillTokens,
    long? NetTokens, string? UnavailableReason);
public sealed record HandoffCommand(string CommandId, long ExpectedRevision, string ContractId, string ObjectiveId)
    : DemoCampaignCommand(CommandId, ExpectedRevision);
public sealed record InspectPointCommand(string CommandId, long ExpectedRevision, string ContractId, string ObjectiveId)
    : DemoCampaignCommand(CommandId, ExpectedRevision);

/// <summary>One shared out-and-back estimate. Mixed destinations expose only the reason.</summary>
public sealed record ChapterTripEstimate(string? ObjectiveId, long? Gross, long? Withheld,
    decimal? FuelKg, decimal? PersonDays, long? Refill, long? Net, string? Reason);

public sealed record ChapterCancellation(string ContractId, long Debit, long AddedDebt, bool ReturnRequired);
