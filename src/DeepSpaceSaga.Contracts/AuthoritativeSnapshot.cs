using System.Collections.Immutable;
using System.Text.Json.Serialization;

namespace DeepSpaceSaga.Contracts;

/// <summary>
/// Authoritative world snapshot produced by the engine.
/// Immutable — safe to share between threads and over the network.
/// SnapshotSequence is monotonically increasing.
/// </summary>
public sealed record AuthoritativeSnapshot(
    ulong SnapshotSequence,
    long GameTimeMs,
    SimulationSpeed CurrentSpeed,
    ImmutableArray<ObjectMotionSnapshot> Objects,
    string? PlayerShipObjectId = null,
    [property: JsonConverter(typeof(ImmutableArrayDefaultJsonConverter<CommandResult>))]
    ImmutableArray<CommandResult> CommandResults = default,
    [property: JsonConverter(typeof(ImmutableArrayDefaultJsonConverter<ShipEvent>))]
    ImmutableArray<ShipEvent> ShipEvents = default,
    [property: JsonConverter(typeof(ImmutableArrayDefaultJsonConverter<InstalledModuleSnapshot>))]
    ImmutableArray<InstalledModuleSnapshot> InstalledModules = default,
    string? ActiveObjectId = null,
    string? SelectedObjectId = null,
    /// <summary>
    /// Current player Credits balance (DB\Documentation\02-FirstRelease\Mechanics\Money.md). Always
    /// present.
    /// </summary>
    long PlayerCredits = 0,
    /// <summary>
    /// The docked station's tradeable inventory. Non-null only while the player ship is
    /// actually docked to a station; null otherwise.
    /// </summary>
    StationTradeSnapshot? DockedStationTrade = null,
    /// <summary>
    /// Number of crew members aboard the player ship (story-20260901-112254, "Crew and
    /// cabin occupancy"). Always present; 0 when there is no player ship or it carries no
    /// crew (the common case for every scenario/save predating this field).
    /// </summary>
    int PlayerCrewCount = 0,
    DialogueState? ActiveDialogue = null,
    [property: JsonConverter(typeof(ImmutableArrayDefaultJsonConverter<DialogueEvent>))]
    ImmutableArray<DialogueEvent> DialogueEvents = default,
    PlayerCharacterState? PlayerCharacter = null,
    [property: JsonConverter(typeof(ImmutableArrayDefaultJsonConverter<QuestState>))]
    ImmutableArray<QuestState> Quests = default,
    StationDistrict CurrentStationDistrict = StationDistrict.Dock,
    PortFeeSnapshot? PortFees = null,
    long MissingRations = 0,
    [property: JsonConverter(typeof(ImmutableArrayDefaultJsonConverter<TimedContractState>))]
    ImmutableArray<TimedContractState> ActiveContracts = default,
    long? RouteArrivalGameTimeMs = null,
    long? SimulationTimeMs = null,
    VoyageSnapshot? Voyage = null,
    [property: JsonPropertyName("solarSystemMap")] SolarSystemMapSnapshot? SolarSystemMap = null,
    [property: JsonConverter(typeof(ImmutableArrayDefaultJsonConverter<TradingRouteSnapshot>))]
    ImmutableArray<TradingRouteSnapshot> TradingRoutes = default,
    VoyageFuelSettlementSnapshot? LastVoyageFuelSettlement = null,
    /// <summary>Recent voyage reports, oldest-first/newest-last, maximum fifty; legacy snapshots have none.</summary>
    [property: JsonConverter(typeof(ImmutableArrayDefaultJsonConverter<VoyageFinanceSnapshot>))]
    ImmutableArray<VoyageFinanceSnapshot> VoyageFinances = default,
    /// <summary>Last observed coarse markets; legacy snapshots have no observations.</summary>
    [property: JsonConverter(typeof(ImmutableArrayDefaultJsonConverter<StationMarketKnowledgeSnapshot>))]
    ImmutableArray<StationMarketKnowledgeSnapshot> StationMarketKnowledge = default,
    [property: JsonPropertyName("clusterMap")] StationClusterMapSnapshot? ClusterMap = null,
    [property: JsonPropertyName("aiMap")] AiMapEnvironmentSnapshot? AiMap = null,
    /// <summary>Confirmed debug overlay; omitted from compact frames when its revision is unchanged.</summary>
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    DebugTuningSnapshot? DebugTuning = null,
    /// <summary>Transient sandbox battle; false for legacy producers. Battle state is never part of a world save.</summary>
    bool IsTacticalBattleActive = false,
    /// <summary>
    /// Player ship carrier surface (hull, hangar slots, habitation). Null for legacy
    /// producers and for snapshots where there is no player ship — the absence means
    /// "carrier surface unsupported", never "player owns a free ship".
    /// </summary>
    CarrierOperationsSnapshot? CarrierOperations = null,
    DemoCampaignSnapshot? DemoCampaign = null,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    FlightState? Flight = null,
    FlightFuelBasis? FlightFuel = null,
    ulong WorldRevision = 0)
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public ScenarioView? Scenario { get; init; }
    public RescueShuttleSnapshot? RescueShuttle { get; init; }

    /// <summary>Motion/cycle timestamp; legacy snapshots use GameTimeMs for both domains.</summary>
    [JsonIgnore]
    public long MotionTimeMs => SimulationTimeMs ?? GameTimeMs;

    /// <summary>The active leg, if any; docked snapshots expose route options through Voyage.</summary>
    [JsonIgnore]
    public VoyageSnapshot? ActiveVoyage => Voyage is { Phase: not VoyagePhases.Docked } ? Voyage : null;
}

public sealed record PortFeeSnapshot(long FirstPortFeeGameTimeMs, long NextPortFeeDueGameTimeMs, long Debt);

public sealed record RescueShuttleSnapshot(string ShipId, int EmergencyRations, decimal FuelKg, decimal RangeKm, bool HasThrust);
