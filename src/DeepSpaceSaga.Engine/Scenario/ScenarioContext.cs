using System.Collections.Immutable;
using System.Text.Json.Serialization;
using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Engine.Content;

namespace DeepSpaceSaga.Engine.Scenario;

public sealed record ScenarioEventReceipt(
    [property: JsonPropertyName("id")] string Id,
    [property: JsonPropertyName("fingerprint")] string Fingerprint);

public sealed record ScenarioContext(
    [property: JsonPropertyName("scenarioId")] string ScenarioId,
    [property: JsonPropertyName("storyVersion")] int StoryVersion,
    [property: JsonPropertyName("campaignRunId")] string CampaignRunId,
    [property: JsonPropertyName("nodeId")] string? NodeId,
    [property: JsonPropertyName("participantId")] string? ParticipantId,
    [property: JsonPropertyName("revision")] long Revision,
    [property: JsonPropertyName("appliedEventIds")] ImmutableArray<ScenarioEventReceipt> AppliedEventIds)
{
    [JsonIgnore]
    public string? AmbushLoss => ScenarioId == "aurora" && !AppliedEventIds.IsDefaultOrEmpty &&
AppliedEventIds[^1]?.Id?.StartsWith("ambushLost/", StringComparison.Ordinal) == true ? AppliedEventIds[^1].Id["ambushLost/".Length..] : null;

    [JsonPropertyName("debugGeneration"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? DebugGeneration { get; init; }
    [JsonPropertyName("pointRevision"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? PointRevision { get; init; }
    [JsonPropertyName("branchKind")] public string BranchKind { get; init; } = "normal";
    [JsonPropertyName("freeportSection"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? FreeportSection { get; init; }
    [JsonPropertyName("firstDocked")] public bool FirstDocked { get; init; }
    [JsonPropertyName("autoDock"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
    public bool AutoDock { get; init; }
    [JsonPropertyName("arrivalReached")] public bool ArrivalReached { get; init; }
    [JsonPropertyName("arrivalMotionMs")] public long? ArrivalMotionMs { get; init; }
    [JsonPropertyName("arrivalCalendarMs")] public long? ArrivalCalendarMs { get; init; }
    [JsonPropertyName("arrivalFuelKg")] public decimal? ArrivalFuelKg { get; init; }

    // Initial separation is 1201.75 km. At most 15 km can be covered before
    // evacuation, and the shuttle cannot exceed 1 km/s or start with over 125 kg.
    private static bool ReachableArrival(ScenarioContext saved)
    {
        if (saved is not { ArrivalMotionMs: long motion, ArrivalCalendarMs: long calendar, ArrivalFuelKg: decimal fuel } ||
            fuel is < 0 or > 125 || motion < 2500 || calendar < 750000) return false;
        decimal metres = (125 - fuel) * 10000;
        if (saved.StoryVersion == 2)
            return metres >= 864000 - 0.001m && metres <= motion + 0.001m && calendar >= metres * 300 - 300;
        return metres >= 986750 - 0.001m && metres <= motion - 2500 + 0.001m && calendar >= 750000 + metres * 300 - 300;
    }

    internal ScenarioView View => new(ScenarioId, StoryVersion, CampaignRunId);

    internal static ScenarioContext? Prepare(ScenarioContent? scope, ScenarioFile world, bool saved)
    {
        var existing = world.GameState.ScenarioContext;
        if (existing != null)
        {
            if (existing.BranchKind == "normal" && (existing.DebugGeneration != null || existing.PointRevision != null)) throw new ScenarioException("Invalid debug metadata.");
            if (existing.BranchKind is not ("normal" or "debug") || !saved || scope == null || existing.ScenarioId != scope.Manifest.ScenarioId ||
                            existing.StoryVersion != scope.Manifest.StoryVersion ||
                            !Guid.TryParseExact(existing.CampaignRunId, "N", out var run) || run == Guid.Empty ||
                            existing.Revision < 0 || existing.AppliedEventIds.IsDefault ||
                            existing.Revision != existing.AppliedEventIds.Length ||
                            existing.NodeId != null && string.IsNullOrWhiteSpace(existing.NodeId) ||
                            existing.ParticipantId != null && string.IsNullOrWhiteSpace(existing.ParticipantId))
                throw new ScenarioException("Invalid scenarioContext or incompatible package.");
            if (existing.FirstDocked && (existing.StoryVersion != 2 || !existing.ArrivalReached))
                throw new ScenarioException("Invalid first freeport visit.");
            if (existing.ArrivalReached ?
                existing.ScenarioId != "aurora" || existing.ArrivalMotionMs is not >= 0 || existing.ArrivalMotionMs > world.GameState.MotionTimeMs ||
                existing.ArrivalCalendarMs is not >= 0 || existing.ArrivalCalendarMs > world.GameState.GameTimeMs ||
                !ReachableArrival(existing) ||
                !existing.FirstDocked && !world.GameState.SpaceObjects.Any(o => o.ObjectId == world.GameState.PlayerShipObjectId && o.ShipClassId == SimulationEngine.RescueClass)
                : existing.ArrivalFuelKg != null || existing.ArrivalMotionMs != null || existing.ArrivalCalendarMs != null)
                throw new ScenarioException("Invalid Aurora arrival.");
            var ids = new HashSet<string>(StringComparer.Ordinal);
            foreach (var receipt in existing.AppliedEventIds)
                if (receipt == null || string.IsNullOrWhiteSpace(receipt.Id) ||
                    string.IsNullOrWhiteSpace(receipt.Fingerprint) || !ids.Add(receipt.Id))
                    throw new ScenarioException("Invalid scenarioContext.appliedEventIds.");
            if (existing.NodeId != null && scope.Graph?.Nodes.Any(n => n.Id == existing.NodeId) != true)
                throw new ScenarioException("Unknown scenarioContext.nodeId.");
            return existing;
        }
        if (saved && scope?.Manifest is { ScenarioId: "aurora", StoryVersion: 2 })
            throw new ScenarioException("Missing chapter owner.");
        if (scope == null) return null;
        if (!saved && world.Metadata.ScenarioId != scope.Manifest.ScenarioId)
            throw new ScenarioException("Wrong registry for scenario.");
        return new(scope.Manifest.ScenarioId, scope.Manifest.StoryVersion, Guid.NewGuid().ToString("N"),
            scope.Graph?.Entry, null, 0, []);
    }
}
