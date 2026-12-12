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
    [JsonPropertyName("arrivalReached")] public bool ArrivalReached { get; init; }
    [JsonPropertyName("arrivalMotionMs")] public long? ArrivalMotionMs { get; init; }
    [JsonPropertyName("arrivalCalendarMs")] public long? ArrivalCalendarMs { get; init; }
    [JsonPropertyName("arrivalFuelKg")] public decimal? ArrivalFuelKg { get; init; }

    internal ScenarioView View => new(ScenarioId, StoryVersion, CampaignRunId);

    internal static ScenarioContext? Prepare(ScenarioContent? scope, ScenarioFile world, bool saved)
    {
        var existing = world.GameState.ScenarioContext;
        if (existing != null)
        {
            if (!saved || scope == null || existing.ScenarioId != scope.Manifest.ScenarioId ||
                existing.StoryVersion != scope.Manifest.StoryVersion ||
                !Guid.TryParseExact(existing.CampaignRunId, "N", out var run) || run == Guid.Empty ||
                existing.Revision < 0 || existing.AppliedEventIds.IsDefault ||
                existing.Revision != existing.AppliedEventIds.Length ||
                existing.NodeId != null && string.IsNullOrWhiteSpace(existing.NodeId) ||
                existing.ParticipantId != null && string.IsNullOrWhiteSpace(existing.ParticipantId))
                throw new ScenarioException("Invalid scenarioContext or incompatible package.");
            if (existing.ArrivalReached ?
                existing.ScenarioId != "aurora" || existing.ArrivalMotionMs is not >= 0 || existing.ArrivalMotionMs > world.GameState.MotionTimeMs ||
                existing.ArrivalCalendarMs is not >= 0 || existing.ArrivalCalendarMs > world.GameState.GameTimeMs ||
                existing.ArrivalFuelKg is not (>= 0 and <= 150) ||
                !world.GameState.SpaceObjects.Any(o => o.ObjectId == world.GameState.PlayerShipObjectId && o.ShipClassId == SimulationEngine.RescueClass)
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
        if (scope == null) return null;
        if (!saved && world.Metadata.ScenarioId != scope.Manifest.ScenarioId)
            throw new ScenarioException("Wrong registry for scenario.");
        return new(scope.Manifest.ScenarioId, scope.Manifest.StoryVersion, Guid.NewGuid().ToString("N"),
            scope.Graph?.Entry, null, 0, []);
    }
}
