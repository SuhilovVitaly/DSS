using System.Collections.Immutable;

namespace DeepSpaceSaga.Engine.Content;

internal sealed record PointArguments(string? DialogueId = null, string? ChoiceId = null, int? Hull = null,
 ImmutableArray<int> Ammo = default, long? MovingMs = null, string? StationId = null,
 string? OfferId = null, string? TargetId = null, string? ModuleId = null, string? ProfileId = null);
internal sealed record PointOperation(string Op, PointArguments Args);
internal sealed record ScenarioPoint(int Number, string NodeId, string When, string TitleKey, string DescriptionKey, ImmutableArray<PointOperation> Recipe);
internal sealed record ScenarioPointCatalog(int Version, string ScenarioId, int StoryVersion, int Seed, ImmutableArray<ScenarioPoint> Points)
{
    internal static readonly ScenarioPointCatalog Empty = new(1, "", 0, 0, []);
    internal string Revision { get; init; } = "";
}
