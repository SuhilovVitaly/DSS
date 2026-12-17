namespace DeepSpaceSaga.Contracts;

public sealed record DialogueChoiceSnapshot(string ChoiceId, string TextKey, bool Enabled, string? DisabledReasonKey = null)
{
    public string? NextNodeId { get; init; }
    public bool EndsScene { get; init; }
}
