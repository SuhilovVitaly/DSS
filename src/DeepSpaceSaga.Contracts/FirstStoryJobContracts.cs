namespace DeepSpaceSaga.Contracts;

public sealed record AcceptStoryJobCommand(string CommandId, long ExpectedRevision, string OfferId, string ObjectiveId)
    : AcceptJobOfferCommand(CommandId, ExpectedRevision, OfferId);

public sealed record FirstStoryJobSnapshot(string OriginStationId, string DestinationStationId, string TradeItemId,
    string? OfferId, string? ContractId, string? QualifyingTradeReceiptId, bool Delivered, string? UnavailableReason, string? BriefingTextKey = null);

public sealed partial record DemoStorySnapshot
{
    public FirstStoryJobSnapshot? FirstJob { get; init; }
}
