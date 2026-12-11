namespace DeepSpaceSaga.Contracts;

public sealed record DangerousStoryJobSnapshot(string QuestId, string OriginStationId, string DestinationStationId,
    string? OfferId, string? ContractId, string Status, string DirectRouteId, string DetourRouteId,
    long Payout, long DeadlineGameTimeMs, string BriefingTextKey, string? UnavailableReason = null);

public sealed partial record DemoStorySnapshot
{
    public DangerousStoryJobSnapshot? DangerousJob { get; init; }
}
