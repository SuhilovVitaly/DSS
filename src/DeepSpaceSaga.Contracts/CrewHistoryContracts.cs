using System.Collections.Immutable;
using System.Text.Json.Serialization;

namespace DeepSpaceSaga.Contracts;

public sealed record CrewHistoryEntry(CrewMemberSnapshot Member, int Experience, int Rank, string? Specialization,
    string? AssignedDroneId = null, string? DeathBattleId = null, long? DeathGameTimeMs = null, string? DeathReason = null);

public sealed record CrewHistorySnapshot(
    [property: JsonConverter(typeof(ImmutableArrayDefaultJsonConverter<CrewHistoryEntry>))] ImmutableArray<CrewHistoryEntry> LiveEntries,
    [property: JsonConverter(typeof(ImmutableArrayDefaultJsonConverter<CrewHistoryEntry>))] ImmutableArray<CrewHistoryEntry> MemorialEntries);

public static class CrewHistoryReasons
{
    public const string DroneDestroyed = "drone_destroyed";
}

public sealed partial record DemoProgressionSnapshot
{
    public CrewHistorySnapshot? History { get; init; }
}
