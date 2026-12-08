namespace DeepSpaceSaga.Contracts;

public sealed record OpenDemoEventCommand(string CommandId, long ExpectedRevision, string EventId) : DemoCampaignCommand(CommandId, ExpectedRevision);
public sealed record ChooseDemoEventCommand(string CommandId, long ExpectedRevision, string EventId, string ChoiceId) : DemoCampaignCommand(CommandId, ExpectedRevision);
public sealed record DemoEventChoice(string Id, string LabelKey, string ConsequenceKey);
public sealed record OptionalEventSnapshot(string Id, string DialogueId, string MessageKey, string OriginStationId, string? DestinationStationId,
    long RewardTokens, System.Collections.Immutable.ImmutableArray<DemoEventChoice> Choices, string? ChosenId, string? ReceiptId,
    string BindingId, string? UnavailableReason = null)
{
    public bool Consumed => ChosenId is not null;
}
public sealed partial record DemoStorySnapshot
{
    public System.Collections.Immutable.ImmutableArray<OptionalEventSnapshot> OptionalEvents { get; init; } = [];
}
