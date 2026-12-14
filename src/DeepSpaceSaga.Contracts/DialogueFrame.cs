using System.Collections.Immutable;

namespace DeepSpaceSaga.Contracts;

public sealed record DialogueFrame(
    string SceneId,
    string NodeId,
    string? SpeakerId,
    string? SpeakerRole,
    string ParticipantId,
    string Caption,
    string? Portrait,
    string Background,
    string TextKey,
    ImmutableArray<DialogueChoiceSnapshot> Choices);
