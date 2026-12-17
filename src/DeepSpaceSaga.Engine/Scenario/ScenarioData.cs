using DeepSpaceSaga.Engine.Dialogue;
using DeepSpaceSaga.Contracts;
using System.Text.Json.Serialization;

namespace DeepSpaceSaga.Engine.Scenario;

/// <summary>Save file format version constants.</summary>
public static class SaveFormat
{
    /// <summary>
    /// Current save format version written by <see cref="SimulationEngine.CaptureSaveState"/>.
    /// Bump when the save schema changes incompatibly (see requirements §3891 migration policy —
    /// not implemented yet, only the version field is laid down in this iteration).
    /// Bumped to 2 when module placement moved from platformIndex+occupiedCells(0..3) to a
    /// hull-grid coordinate model (requirements §57); to 3 when the player's starting
    /// balance field was renamed playerCredits → playerTokens (an old save loads with 0
    /// Tokens, since no migration of old saves is provided).
    /// Version 4 preserves fractional motion values and the recent command journal.
    /// Version 5 adds versioned economic time state and durable travel receipts.
    /// Version 6 separates calendar time from motion/cycle time; older saves retain their baselines.
    /// Version 7 binds saves to catalog/rules versions and an economic catalog fingerprint.
    /// Version 8 persists a station market profile id and its economic fingerprint.
    /// Version 9 adds a station's bounded trading budget and producing modules' pending output
    /// remainder (US-0002 TK-0002); both are optional and absent for every earlier save.
    /// Version 10 preserves captured combat parameters, active flights, guidance, history and identity counters.
    /// Version 11 preserves countermeasure defenses and combat operator assignments.
    /// Version 12 preserves resolved solar-system geography and absolute orbital motion.
    /// Version 13 requires cargo acquisition basis/provenance; versions 1-12 migrate missing history as unknown.
    /// Version 14 requires last-observed coarse station market knowledge; older saves omit unknown observations.
    /// Version 15 requires a versioned trading continuation manifest and complete voyage finance history.
    /// Version 16 requires phase-three combat continuation; earlier files are rejected by the save entrypoint.
    /// Version 17 requires module-combat continuation (defense 3, combat 2, hostile 2); older saves are rejected.
    /// Version 18 adds point flights, scatter/dodge RNG, evasion and encounter continuation; Save17 is rejected.
    /// Version20 keeps only world state; versions 18 and 19 are validated and migrated on load.
    /// </summary>
    /// <summary>
    /// Current save format version written by <see cref="SimulationEngine.CaptureSaveState"/>.
    /// Bump when the save schema changes incompatibly (see requirements §3891 migration policy).
    /// Version 21 adds the persisted carrier surface (hull + owned wing) on the player ship.
    /// </summary>
    public const int CurrentSaveFormatVersion = 22;
}

/// <summary>Root of the scenario JSON file. Also used as the save-file format.</summary>
public sealed record ScenarioFile(
    [property: JsonPropertyName("scenarioMetadata")] ScenarioMetadata Metadata,
    [property: JsonPropertyName("gameState")] GameStateData GameState,
    [property: JsonPropertyName("saveFormatVersion")] int SaveFormatVersion = 0)
{
    // Derived only on the legacy load path; never written under an older on-disk version.
    [JsonIgnore]
    internal TradingEconomyContinuationData? MigratedTradingEconomyContinuation { get; init; }
}

/// <summary>Scenario identification.</summary>
/// <param name="Description">
/// Player-facing summary shown in the client's New Game scenario picker. Optional (null)
/// for backward compatibility with scenario/save files predating it — a save's metadata
/// is never shown in that picker, so it never needs one.
/// </param>
/// <param name="Hidden">
/// True keeps the scenario out of the New Game picker (the Tutorial is started directly by the
/// client). Optional and omitted from JSON when null, so existing scenario and save files keep
/// their exact shape.
/// </param>
/// <param name="StarterCarrierManifest">
/// Relative path (under the content root) to the one shared starter carrier manifest materialized
/// into the world player ship by the New Game path (EP-0029 US-0011). Only a version-0 New Game
/// scenario may reference it; the loader expands the carrier before validation and strips the
/// reference, so neither the materialized scenario nor a save ever carries a live grant. Null for
/// every other scenario/save and omitted from JSON.
/// </param>
public sealed record ScenarioMetadata(
    [property: JsonPropertyName("scenarioId")] string ScenarioId,
    [property: JsonPropertyName("name")] string Name,
    [property: JsonPropertyName("description")] string? Description = null,
    [property: JsonPropertyName("hidden"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    bool? Hidden = null,
    [property: JsonPropertyName("starterCarrierManifest"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    string? StarterCarrierManifest = null);

/// <summary>Initial game state.</summary>
/// <param name="MasterSeed">
/// One per session, immutable for its lifetime. Absent (null) in New Game scenario files —
/// SimulationEngine.LoadScenario generates a fresh random value whenever this is null,
/// which covers both New Game (expected) and a legacy save missing it (unexpected — the
/// caller is expected to warn; see SimulationEngine.MasterSeedWasMissingOnLoad). Present
/// and reused as-is when continuing/restoring a save.
/// </param>
public sealed record GameStateData(
    [property: JsonPropertyName("gameTimeMs")] long GameTimeMs,
    [property: JsonPropertyName("currentSpeed")] string CurrentSpeed,
    [property: JsonPropertyName("playerShipObjectId")] string PlayerShipObjectId,
    [property: JsonPropertyName("focus")] FocusData? Focus,
    [property: JsonPropertyName("spaceObjects")] IReadOnlyList<SpaceObjectData> SpaceObjects,
    [property: JsonPropertyName("masterSeed")] ulong? MasterSeed = null,
    /// <summary>
    /// Player's Tokens balance (DB\Documentation\02-FirstRelease\Mechanics\Money.md). The player-facing
    /// term for the currency is "tokens"; the engine keeps the value in
    /// <c>SimulationEngine.PlayerCredits</c>. Null means "not yet resolved" —
    /// SimulationEngine.LoadScenario treats a missing value as 0 (a scenario/save predating
    /// the field; every scenario the game ships sets this explicitly — currently 2000).
    /// A plain default, never randomized.
    /// </summary>
    [property: JsonPropertyName("playerTokens")] long? PlayerTokens = null,
    [property: JsonPropertyName("dialogueState")] DialogueSaveState? DialogueState = null,
    [property: JsonPropertyName("commandReceipts")] IReadOnlyList<DeepSpaceSaga.Contracts.CommandResult>? CommandReceipts = null,
    [property: JsonPropertyName("pendingCommands")] IReadOnlyList<DeepSpaceSaga.Contracts.PlayerCommand>? PendingCommands = null,
    [property: JsonPropertyName("economyTime")] EconomyTimeData? EconomyTime = null,
    [property: JsonPropertyName("simulationTimeMs")] long? SimulationTimeMs = null,
    [property: JsonPropertyName("catalogCompatibility")] CatalogCompatibilityData? CatalogCompatibility = null,
    [property: JsonPropertyName("tradingMapGeneration")] TradingMapGenerationData? TradingMapGeneration = null,
    [property: JsonPropertyName("tradingMap")] TradingMapStateData? TradingMap = null,
    [property: JsonPropertyName("stationResourceFields")] StationResourceFieldsState? StationResourceFields = null,
    [property: JsonPropertyName("voyageState")] VoyageStateData? VoyageState = null,
    [property: JsonPropertyName("solarSystem")] DeepSpaceSaga.Contracts.SolarSystemMapSnapshot? SolarSystem = null,
    [property: JsonPropertyName("marketEventCatalogFingerprint")] string? MarketEventCatalogFingerprint = null,
    [property: JsonPropertyName("lastVoyageFuelSettlement")] DeepSpaceSaga.Contracts.VoyageFuelSettlementSnapshot? LastVoyageFuelSettlement = null,
    [property: JsonPropertyName("marketKnowledge")] IReadOnlyList<StationMarketKnowledgeData>? MarketKnowledge = null,
    [property: JsonPropertyName("tradingEconomyContinuation")] TradingEconomyContinuationData? TradingEconomyContinuation = null,
    [property: JsonPropertyName("voyageLedgers")] IReadOnlyList<VoyageLedgerData>? VoyageLedgers = null,
    [property: JsonPropertyName("voyageFuelSettlements")] IReadOnlyList<DeepSpaceSaga.Contracts.VoyageFuelSettlementSnapshot>? VoyageFuelSettlements = null,
    [property: JsonPropertyName("engineIdentityCounters")] EngineIdentityCountersData? EngineIdentityCounters = null,
    [property: JsonPropertyName("clusterMap")] DeepSpaceSaga.Contracts.StationClusterMapSnapshot? ClusterMap = null,
    [property: JsonPropertyName("aiMap")] DeepSpaceSaga.Contracts.AiMapEnvironmentSnapshot? AiMap = null,
    /// <summary>Fractional physical milliseconds, in quarters. Absent in older saves (zero).</summary>
    [property: JsonPropertyName("motionQuarterRemainder")] int MotionQuarterRemainder = 0,
    [property: JsonPropertyName("debugTuning"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    IReadOnlyList<DeepSpaceSaga.Contracts.DebugTuningValue>? DebugTuning = null,
    [property: JsonPropertyName("demoCampaign"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    DemoCampaignData? DemoCampaign = null,
    [property: JsonPropertyName("flight"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    DeepSpaceSaga.Contracts.FlightState? Flight = null)
{
    [JsonPropertyName("auroraSystem"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public AuroraSystem? AuroraSystem { get; init; }

    [JsonPropertyName("scenarioContext"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public ScenarioContext? ScenarioContext { get; init; }

    /// <summary>Absent in legacy saves, whose motion baselines used GameTimeMs.</summary>
    [JsonIgnore]
    public long MotionTimeMs => SimulationTimeMs ?? GameTimeMs;
}

/// <summary>
/// Cross-cutting continuation identity, not a second copy of subsystem state. Revision high-water
/// mark is an integrity fact for per-station counters (MaxValue denotes exhaustion). Events use
/// deterministic station/hour IDs; the event cursor is the next calendar hour, not a new allocator.
/// </summary>
public sealed record TradingEconomyContinuationData(
    [property: JsonPropertyName("schemaVersion")] int SchemaVersion,
    [property: JsonPropertyName("configurationFingerprint")] string ConfigurationFingerprint,
    [property: JsonPropertyName("lastProcessedMarketGameTimeMs")] long LastProcessedMarketGameTimeMs,
    [property: JsonPropertyName("nextMarketRevision")] long NextMarketRevision,
    [property: JsonPropertyName("nextMarketEventSequence")] long NextMarketEventSequence,
    [property: JsonPropertyName("durableTerminalReceiptIds")] IReadOnlyList<string>? DurableTerminalReceiptIds = null);

/// <summary>Existing cycle/event allocators, preserved after completed cycles disappear.</summary>
public sealed record EngineIdentityCountersData(
    [property: JsonPropertyName("engineCycle")] ulong EngineCycle,
    [property: JsonPropertyName("shipEvent")] ulong ShipEvent);

/// <summary>Persisted authoritative ledger and its stable monetary postings; no recalculation on load.</summary>
public sealed record VoyageLedgerData(
    [property: JsonPropertyName("finance")] DeepSpaceSaga.Contracts.VoyageFinanceSnapshot Finance,
    [property: JsonPropertyName("postings")] IReadOnlyList<VoyageLedgerPostingData> Postings,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] VoyageProfitWindowData? ProfitWindow = null);

/// <summary>Immutable boundaries into append-only company receipts and the actual wallet.</summary>
public sealed record VoyageProfitMarkData(long Cash, int ServiceCount, int BountyCount, long WagesAccrued, long Debt, long Receivables);
public sealed record VoyageProfitWindowData(VoyageProfitMarkData Opening, VoyageProfitMarkData? Closing = null);

public sealed record VoyageLedgerPostingData(
    string PostingId, long GrossSalesCredits = 0, long CostOfGoodsSoldCredits = 0,
    bool UnknownCostOfGoodsSold = false, long RouteFuelCostCredits = 0,
    long PortFeesAssessedCredits = 0, long PortFeesPaidCredits = 0, long OutstandingPortFeeDebtCredits = 0,
    long EventCostsCredits = 0, long PassengerPayoutCredits = 0, long PassengerPenaltyCredits = 0);

/// <summary>Persisted last observation; stale is derived from the current market at publication.</summary>
public sealed record StationMarketKnowledgeData(
    [property: JsonPropertyName("stationObjectId")] string StationObjectId,
    [property: JsonPropertyName("stationRole")] string StationRole,
    [property: JsonPropertyName("isAvailable")] bool IsAvailable,
    [property: JsonPropertyName("observedAtGameTimeMs")] long ObservedAtGameTimeMs,
    [property: JsonPropertyName("observedMarketRevision")] ulong ObservedMarketRevision,
    [property: JsonPropertyName("stockBands")] IReadOnlyList<StationMarketStockBandData> StockBands);

public sealed record StationMarketStockBandData(
    [property: JsonPropertyName("itemTypeId")] string ItemTypeId,
    [property: JsonPropertyName("stockState")] DeepSpaceSaga.Contracts.StationMarketStockState StockState);

public sealed record VoyageStateData(
    [property: JsonPropertyName("phase")] string Phase,
    [property: JsonPropertyName("voyageId")] string? VoyageId = null,
    [property: JsonPropertyName("originStationObjectId")] string? OriginStationObjectId = null,
    [property: JsonPropertyName("destinationStationObjectId")] string? DestinationStationObjectId = null,
    [property: JsonPropertyName("startedMotionTimeMs")] long StartedMotionTimeMs = 0,
    [property: JsonPropertyName("initialDistanceWorldUnits")] double InitialDistanceWorldUnits = 0,
    [property: JsonPropertyName("progressPermille")] int ProgressPermille = 0,
    [property: JsonPropertyName("blockReasonCode")] string? BlockReasonCode = null,
    [property: JsonPropertyName("travelEstimateGameTimeMs")] long? TravelEstimateGameTimeMs = null,
    [property: JsonPropertyName("fuelMultiplierPermille")] int? FuelMultiplierPermille = null,
    [property: JsonPropertyName("riskProfileId")] string? RiskProfileId = null,
    [property: JsonPropertyName("activeEventIds")] IReadOnlyList<string>? ActiveEventIds = null,
    [property: JsonPropertyName("startedGameTimeMs")] long? StartedGameTimeMs = null,
    [property: JsonPropertyName("arrivalGameTimeMs")] long? ArrivalGameTimeMs = null,
    [property: JsonPropertyName("fuelReservationParts")] IReadOnlyList<VoyageFuelReservationPartData>? FuelReservationParts = null,
    [property: JsonPropertyName("fuelDistanceKm")] decimal? FuelDistanceKm = null,
    [property: JsonPropertyName("fuelEfficiencyKmPerKg")] long? FuelEfficiencyKmPerKg = null,
    ThreatRouteSelectionData? ThreatRoute = null);

public sealed record ThreatRouteSelectionData(ThreatRouteOption Option, double OriginX, double OriginY,
    int NextWaypoint = 0, bool NavigationStarted = false, bool Suspended = false, double? DepartureCruiseKmS = null);

public sealed record VoyageFuelReservationPartData(
    [property: JsonPropertyName("moduleId")] string ModuleId,
    [property: JsonPropertyName("reservedFuelKg")] long ReservedFuelKg,
    [property: JsonPropertyName("reservedFuelCostBasisCredits")] long ReservedFuelCostBasisCredits);

/// <summary>Camera focus configuration.</summary>
public sealed record FocusData(
    [property: JsonPropertyName("mode")] string Mode,
    [property: JsonPropertyName("objectId")] string ObjectId);

/// <summary>A single space object from the scenario.</summary>
public sealed record SpaceObjectData(
    [property: JsonPropertyName("objectId")] string ObjectId,
    [property: JsonPropertyName("objectType")] string ObjectType,
    [property: JsonPropertyName("persistenceType")] string PersistenceType,
    [property: JsonPropertyName("name")] string? Name,
    [property: JsonPropertyName("positionX")] double PositionX,
    [property: JsonPropertyName("positionY")] double PositionY,
    [property: JsonPropertyName("speedMps")] double SpeedMps,
    [property: JsonPropertyName("directionDegrees")] double DirectionDegrees,
    [property: JsonPropertyName("movementType")] string MovementType,
    [property: JsonPropertyName("massKg")] long? MassKg,
    [property: JsonPropertyName("compositionType")] string? CompositionType,
    [property: JsonPropertyName("modules")] IReadOnlyList<ShipModuleData>? Modules,
    [property: JsonPropertyName("isKnown")] bool IsKnown = false,
    /// <summary>
    /// Path to this object's graphical representation (e.g. a sprite/texture file), for
    /// client rendering. Null means no image is assigned yet.
    /// </summary>
    [property: JsonPropertyName("image")] string? Image = null,
    /// <summary>
    /// Hull grid geometry (width/height + structural cells) for any ship-like object that
    /// carries modules (requirements §57 — replaces the platformIndex/occupiedCells(0..3)
    /// model). Nullable at the DTO level; the domain requires it whenever Modules is
    /// non-empty (see SimulationEngine.ValidateModulePlacement).
    /// </summary>
    [property: JsonPropertyName("hullLayout")] HullLayoutData? HullLayout = null,
    /// <summary>
    /// True when this object (the player ship) is docked to a station
    /// (navigation.dock). Persisted across save/load. Absent/false for every
    /// scenario/save file predating docking and for every non-ship object.
    /// </summary>
    [property: JsonPropertyName("isDocked")] bool IsDocked = false,
    /// <summary>ObjectId of the station this object is docked to. Null unless <see cref="IsDocked"/>.</summary>
    [property: JsonPropertyName("dockedStationObjectId")] string? DockedStationObjectId = null,
    /// <summary>
    /// Station's Credits balance (DB\Documentation\02-FirstRelease\Mechanics\Money.md). Only meaningful for
    /// ObjectType == Station. Null means "not yet resolved" — SimulationEngine.LoadScenario
    /// generates a deterministic value from masterSeed the first time; a subsequent save
    /// always carries the resolved value explicitly, so it is never regenerated again.
    /// </summary>
    [property: JsonPropertyName("credits")] long? Credits = null,
    /// <summary>
    /// Station's price coefficient, fixed-point where 1000 == 1.0x (DB\Documentation\02-FirstRelease\
    /// Mechanics\StationInventory.md's 0.5..2.0 range == 500..2000 here — the project
    /// forbids float/double for authoritative values). Same "null == not yet resolved,
    /// resolved once and then always explicit" rule as <see cref="Credits"/>.
    /// </summary>
    [property: JsonPropertyName("priceCoefficient")] int? PriceCoefficient = null,
    /// <summary>
    /// Station's tradeable stock, one entry per sellable item type. Same "null == not yet
    /// resolved" rule as <see cref="Credits"/>.
    /// </summary>
    [property: JsonPropertyName("inventory")] IReadOnlyList<StationInventoryItemData>? Inventory = null,
    /// <summary>Item ids whose explicit scenario inventory overrides profile fallback stock.</summary>
    [property: JsonPropertyName("explicitInventoryItemTypeIds")] IReadOnlyList<string>? ExplicitInventoryItemTypeIds = null,
    /// <summary>
    /// Station's size classification (requirements §59, DB\Documentation\02-FirstRelease\TechnicalTasks\
    /// StationEconomyProductionAndSizing.md "Размеры станции") — one of "Huge"/"Large"/
    /// "Medium"/"Outpost" (case-insensitive). Only meaningful for ObjectType == Station. Null
    /// means "not yet resolved": unlike <see cref="Credits"/>/<see cref="PriceCoefficient"/>/
    /// <see cref="Inventory"/>, this is never RNG-generated — SimulationEngine.LoadScenario
    /// resolves a fixed fallback the first time and persists it explicitly from then on (see
    /// SimulationEngine.ResolveStationSize).
    /// </summary>
    [property: JsonPropertyName("stationSize")] string? StationSize = null,
    /// <summary>
    /// Station's producing-module instances (requirements §59 "Производящие модули станции").
    /// Fully explicit — never RNG-generated. Null/empty means the station has no producing
    /// modules (the common case; every existing scenario/save predates this field).
    /// </summary>
    [property: JsonPropertyName("producingModules")] IReadOnlyList<StationProducingModuleData>? ProducingModules = null,
    /// <summary>
    /// Station's active events/buffs/debuffs (requirements §59 "События, бафы и дебафы
    /// станции") — schema + persistence only (story-20260825-084409 CP-3): no triggering
    /// engine exists yet, so this is always empty for every scenario file the game ships, but
    /// round-trips through save/load and participates in the price formula when present.
    /// </summary>
    [property: JsonPropertyName("events")] IReadOnlyList<StationEventData>? Events = null,
    /// <summary>
    /// Ship's crew members (story-20260901-112254, "Crew and cabin occupancy"). Only
    /// meaningful for ObjectType == PlayerShip or NpcShip. Null/empty means the ship has no crew (the
    /// common case; every existing scenario/save predates this field).
    /// </summary>
    [property: JsonPropertyName("crew")] IReadOnlyList<ShipCrewMemberData>? Crew = null,
    /// <summary>
    /// Station's named crew members (director/dock operator etc.) — cosmetic/narrative
    /// only, a separate DTO from <see cref="Crew"/>/<see cref="ShipCrewMemberData"/> (which
    /// is PlayerShip-specific and drives cabin-occupancy accounting). Only meaningful for
    /// ObjectType == Station. Null/empty means the station has no named crew (the common
    /// case; every existing scenario/save predates this field).
    /// </summary>
    [property: JsonPropertyName("stationCrew")] IReadOnlyList<StationCrewMemberData>? StationCrew = null,
    /// <summary>
    /// Ship's captain display name — an independent named fact, not derived from
    /// <see cref="Crew"/>[0] (story batch adding captain + dock operator client fields). Only
    /// meaningful for ObjectType == PlayerShip or NpcShip. Explicit scenario/save value used as-is,
    /// otherwise deterministically generated once from masterSeed and persisted on save (same
    /// explicit-else-generate convention as <see cref="StationCrewMemberData.DisplayName"/>).
    /// Null/absent for every other object type and for every scenario/save predating this
    /// field.
    /// </summary>
    [property: JsonPropertyName("captainDisplayName")] string? CaptainDisplayName = null,
    /// <summary>Ship's captain portrait image path; see <see cref="CaptainDisplayName"/>.</summary>
    [property: JsonPropertyName("captainPortraitImage")] string? CaptainPortraitImage = null,
    [property: JsonPropertyName("portFeeCreditsPerDay")] long? PortFeeCreditsPerDay = null,
    [property: JsonPropertyName("securityZoneRadiusKm")] int? SecurityZoneRadiusKm = null,
    [property: JsonPropertyName("piracyWarningGracePeriodMs")] long? PiracyWarningGracePeriodMs = null,
    [property: JsonPropertyName("isDestroyed")] bool IsDestroyed = false,
    [property: JsonPropertyName("passengers")] IReadOnlyList<ShipPassengerData>? Passengers = null,
    [property: JsonPropertyName("firstPortFeeGameTimeMs")] long? FirstPortFeeGameTimeMs = null,
    [property: JsonPropertyName("nextPortFeeDueGameTimeMs")] long? NextPortFeeDueGameTimeMs = null,
    [property: JsonPropertyName("portFeeDebt")] long PortFeeDebt = 0,
    [property: JsonPropertyName("marketProfileId")] string? MarketProfileId = null,
    [property: JsonPropertyName("marketProfileFingerprint")] string? MarketProfileFingerprint = null,
    /// <summary>
    /// Station's bounded trading budget — the portion of <see cref="Credits"/> currently
    /// available for the Engine to spend on the player's behalf (US-0002 AC-05). Null means
    /// "no bounded economy configured for this station's profile / not yet resolved"; runtime
    /// interpretation, the maxBudget cap and the daily regeneration schedule belong to TK-0003.
    /// Only meaningful for ObjectType == Station.
    /// </summary>
    [property: JsonPropertyName("marketBudgetCredits")] long? MarketBudgetCredits = null,
    /// <summary>
    /// Market revision of a station with a market profile (EP-0001-US-0015-TK-0003): advanced once by every
    /// effective market transaction and bound into every trade quote. Written for profile stations only and
    /// null everywhere else — a profile-less station keeps its revision in memory only. Load resumes at
    /// max(saved value, newest trade receipt), or max(1, newest receipt) when the field is missing;
    /// an explicit value below 1, or any value on an object without a market profile, is rejected.
    /// </summary>
    [property: JsonPropertyName("marketRevision")] long? MarketRevision = null,
    /// <summary>NPC ship allegiance; omitted values default to neutral. Persisted on save.</summary>
    [property: JsonPropertyName("relationToPlayer")] string? RelationToPlayer = null,
    /// <summary>Explicit ship class identity; never inferred from image, name or hull geometry.</summary>
    [property: JsonPropertyName("shipClassId")] string? ShipClassId = null,
    /// <summary>Persisted carrier surface (hull + owned wing + reserved cabins); null for legacy ships.</summary>
    [property: JsonPropertyName("carrierState")] CarrierStateData? CarrierState = null,
    [property: JsonPropertyName("orbit")] DeepSpaceSaga.Contracts.OrbitalElements? Orbit = null,
    [property: JsonPropertyName("worldOffsetX")] double WorldOffsetX = 0,
    [property: JsonPropertyName("worldOffsetY")] double WorldOffsetY = 0,
    [property: JsonPropertyName("emergencyRations"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] int? EmergencyRations = null,
    [property: JsonPropertyName("rescueFuelUsedFraction"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] decimal? RescueFuelUsedFraction = null);

/// <summary>Well-known <see cref="StationCrewMemberData.Role"/> values used by engine logic (not just content).</summary>
public static class StationCrewRoles
{
    /// <summary>The station crew member whose name/portrait are exposed to the docked player as the dock operator.</summary>
    public const string DockOperator = "Dock Operator";
}

/// <summary>
/// One crew member aboard a ship (story-20260901-112254). Flat list, no roles/skills/
/// dialogue — only enough to count crew and pair them with cabins in the station toolbar.
/// </summary>
/// <param name="CrewId">Stable id, unique per ship (e.g. "CHR-0001").</param>
/// <param name="DisplayName">UI display name.</param>
public sealed record ShipCrewMemberData(
    [property: JsonPropertyName("crewId")] string CrewId,
    [property: JsonPropertyName("displayName")] string DisplayName,
    [property: JsonPropertyName("accuracySkill")] int AccuracySkill = 0,
    [property: JsonPropertyName("maneuverabilitySkill")] int ManeuverabilitySkill = 0,
    [property: JsonPropertyName("gender")] string? Gender = null,
    [property: JsonPropertyName("portraitAssetId")] string? PortraitAssetId = null,
    [property: JsonPropertyName("role")] string? Role = null,
    [property: JsonPropertyName("initiative")] int Initiative = 0,
    [property: JsonPropertyName("sensorRangeBonusPercent")] int SensorRangeBonusPercent = 0,
    [property: JsonPropertyName("salvageBonusPercentagePoints")] int? SalvageBonusPercentagePoints = null,
    [property: JsonPropertyName("dialogueDuty")] string? DialogueDuty = null);

/// <summary>
/// One crew member displayed on a station (director/dock operator etc.), cosmetic/narrative
/// only — unrelated to ShipCrewMemberData's cabin-occupancy accounting. Only meaningful for
/// ObjectType == Station. DisplayName/PortraitImage: explicit scenario/save value used as-is,
/// otherwise deterministically generated once from masterSeed and persisted on save (same
/// explicit-else-generate convention as ResolveStationCredits/ResolveObjectImage).
/// </summary>
public sealed record StationCrewMemberData(
    [property: JsonPropertyName("crewId")] string CrewId,
    [property: JsonPropertyName("role")] string Role,
    [property: JsonPropertyName("displayName")] string? DisplayName = null,
    [property: JsonPropertyName("portraitImage")] string? PortraitImage = null);

/// <summary>
/// One producing-module instance installed on a station (requirements §59 "Производящие
/// модули станции"). <see cref="ProducingModuleTypeId"/> refers to a
/// <c>FactoryTypeDefinition.TypeId</c> in the content registry.
/// </summary>
public sealed record StationProducingModuleData(
    [property: JsonPropertyName("producingModuleTypeId")] string ProducingModuleTypeId,
    /// <summary>
    /// Whether this producing module is currently active/available. Only active producing
    /// modules make their input Resources "ConsumedResource" for price-factor selection (§59
    /// "Минимальное правило для торговли"). Defaults to true — an explicitly-listed producing
    /// module is assumed active unless a scenario/save says otherwise.
    /// </summary>
    [property: JsonPropertyName("active")] bool Active = true,
    [property: JsonPropertyName("nextProductionDueGameTimeMs")] long? NextProductionDueGameTimeMs = null,
    /// <summary>
    /// Completed recipe output that did not fit in station cargo when the production cycle
    /// finished (requirements §3844–3868, US-0002 TK-0002). Persisted so it survives save/load
    /// and is unloaded exactly once — never re-issued or dropped — as soon as free capacity
    /// appears; runtime handling belongs to TK-0003. Null/empty means there is no pending
    /// remainder for this module.
    /// </summary>
    [property: JsonPropertyName("pendingOutput")] IReadOnlyList<StationInventoryItemData>? PendingOutput = null);

/// <summary>
/// One station event/buff/debuff (requirements §59 "События, бафы и дебафы станции"),
/// schema + persistence only — story-20260825-084409 CP-3. No triggering/lifecycle engine
/// exists; an event present in scenario/save data simply participates in the price formula
/// for as long as it is present.
/// </summary>
/// <param name="EventId">Stable id, unique per station.</param>
/// <param name="DisplayName">UI display name.</param>
/// <param name="Description">Optional UI description.</param>
/// <param name="StartedGameTimeMs">
/// GameTimeMs the event started — together with <see cref="EventId"/>, defines the
/// deterministic application order the requirement calls for when two events share the same
/// start time (ordered by (StartedGameTimeMs, EventId), StringComparer.Ordinal).
/// </param>
/// <param name="DurationMs">
/// Null means a permanent scenario-authored effect (§59 "время действия или флаг
/// постоянного сценарного эффекта"); a non-null value is the event's duration in ms. Neither
/// value is interpreted by any engine lifecycle in this iteration — schema-only.
/// </param>
/// <param name="PriceFactors">
/// The multiplicative <c>StationPriceFactor</c>s this event contributes. See
/// <see cref="StationEventPriceFactorData"/>.
/// </param>
public sealed record StationEventData(
    [property: JsonPropertyName("eventId")] string EventId,
    [property: JsonPropertyName("displayName")] string DisplayName,
    [property: JsonPropertyName("description")] string? Description,
    [property: JsonPropertyName("startedGameTimeMs")] long StartedGameTimeMs,
    [property: JsonPropertyName("durationMs")] long? DurationMs,
    [property: JsonPropertyName("priceFactors")] IReadOnlyList<StationEventPriceFactorData> PriceFactors,
    [property: JsonPropertyName("definitionId")] string? DefinitionId = null,
    [property: JsonPropertyName("displayNameKey")] string? DisplayNameKey = null,
    [property: JsonPropertyName("descriptionKey")] string? DescriptionKey = null,
    [property: JsonPropertyName("effectSummaryKey")] string? EffectSummaryKey = null,
    [property: JsonPropertyName("itemEffects")] IReadOnlyList<StationMarketEventItemEffectData>? ItemEffects = null,
    [property: JsonPropertyName("routeEffect")] StationMarketEventRouteEffectData? RouteEffect = null,
    [property: JsonPropertyName("activationStockDeltaApplied")] bool ActivationStockDeltaApplied = false);

public sealed record StationMarketEventItemEffectData(
    [property: JsonPropertyName("itemTypeId")] string ItemTypeId,
    [property: JsonPropertyName("productionMultiplierPermille")] int ProductionMultiplierPermille,
    [property: JsonPropertyName("demandMultiplierPermille")] int DemandMultiplierPermille,
    [property: JsonPropertyName("priceMultiplierPermille")] int PriceMultiplierPermille,
    [property: JsonPropertyName("activationStockDelta")] long ActivationStockDelta = 0);

public sealed record StationMarketEventRouteEffectData(
    [property: JsonPropertyName("availability")] string Availability,
    [property: JsonPropertyName("maxAffectedIncidentEdges")] int MaxAffectedIncidentEdges,
    [property: JsonPropertyName("travelTimeMultiplierPermille")] int TravelTimeMultiplierPermille,
    [property: JsonPropertyName("fuelMultiplierPermille")] int FuelMultiplierPermille,
    [property: JsonPropertyName("riskProfileId")] string? RiskProfileId = null,
    [property: JsonPropertyName("fromStationObjectId")] string? FromStationObjectId = null,
    [property: JsonPropertyName("toStationObjectId")] string? ToStationObjectId = null);

/// <summary>
/// One multiplicative price factor contributed by a <see cref="StationEventData"/>. Addresses
/// either a whole <see cref="ItemTypeId"/>+null case is the specific-item addressing mode,
/// <see cref="Category"/>+null <see cref="ItemTypeId"/> is the category-wide mode, and both
/// null applies the factor to every tradeable item on the station (§59: "список price factors
/// по категории или конкретному TradeItem").
/// </summary>
/// <param name="Category">"Resource" or "Good" (case-insensitive), or null.</param>
/// <param name="ItemTypeId">A specific <c>ItemTypeDefinition.TypeId</c>, or null.</param>
/// <param name="Factor">Fixed-point multiplier, 1000 == 1.0x.</param>
public sealed record StationEventPriceFactorData(
    [property: JsonPropertyName("category")] string? Category,
    [property: JsonPropertyName("itemTypeId")] string? ItemTypeId,
    [property: JsonPropertyName("factor")] int Factor);

/// <summary>A ship module declared in a scenario.</summary>
public sealed record ShipModuleData(
    [property: JsonPropertyName("moduleId")] string ModuleId,
    [property: JsonPropertyName("moduleTypeId")] string ModuleTypeId,
    [property: JsonPropertyName("occupiedCells")] IReadOnlyList<HullCellCoordinate> OccupiedCells,
    [property: JsonPropertyName("structurePoints")] int StructurePoints,
    [property: JsonPropertyName("powerState")] string PowerState,
    [property: JsonPropertyName("operationalState")] string OperationalState,
    [property: JsonPropertyName("activeCycle")] ActiveCycleData? ActiveCycle,
    [property: JsonPropertyName("cargo")] IReadOnlyList<CargoStackData>? Cargo,
    [property: JsonPropertyName("fuelAmountKg")] long? FuelAmountKg = null,
    [property: JsonPropertyName("lastTurnGameTimeMs")] long? LastTurnGameTimeMs = null,
    [property: JsonPropertyName("operatorCrewId")] string? OperatorCrewId = null,
    [property: JsonPropertyName("fuelCostBasisCredits")] long? FuelCostBasisCredits = null,
    [property: JsonPropertyName("destroyed")] bool Destroyed = false);

/// <summary>A single structural cell coordinate on a ship's hull grid (requirements §57).</summary>
public sealed record HullCellCoordinate(
    [property: JsonPropertyName("x")] int X,
    [property: JsonPropertyName("y")] int Y);

/// <summary>
/// Hull grid geometry for a ship-like object: overall bounding size plus the set of
/// structural cells modules may occupy (requirements §57).
/// </summary>
public sealed record HullLayoutData(
    [property: JsonPropertyName("width")] int Width,
    [property: JsonPropertyName("height")] int Height,
    [property: JsonPropertyName("cells")] IReadOnlyList<HullCellCoordinate> Cells);

/// <summary>
/// Runtime progress for an active module cycle.
/// </summary>
/// <param name="TargetObjectId">
/// ObjectId of the target for match commands (engine.speedSynchronization /
/// engine.directionSynchronization, requirements §56.9). Filled when a match cycle starts;
/// always set for match cycles (diagnostics + §1253-1298 restore), null otherwise.
/// </param>
/// <param name="CapturedTargetSpeedKmS">
/// Target scalar speed captured at cycle start (km/s). Filled only for
/// engine.speedSynchronization. Cycle completion applies only this captured value —
/// later target changes or the target disappearing do not affect the result.
/// Persisted in save and restored on load.
/// </param>
/// <param name="CapturedTargetCourseDegrees">
/// Target course captured at cycle start (degrees). Filled only for
/// engine.directionSynchronization. Cycle completion applies only this captured value —
/// later target changes or the target disappearing do not affect the result.
/// Persisted in save and restored on load.
/// </param>
/// <param name="CommandId">
/// PlayerCommand.CommandId that started this cycle. Stored so completion, cancellation,
/// or interruption can publish a final <see cref="DeepSpaceSaga.Contracts.CommandResult"/>
/// (§56.5: complete → roll → apply → write CommandResult → write ShipEvent). Null for
/// cycles loaded from a save written before this field existed, and for auto-repeat
/// renewal cycles (which inherit the original CommandId via CreateEngineCycle).
/// </param>
/// <param name="ObjectId">
/// ObjectId of the module that owns this cycle. Stored together with CommandId so
/// completion can reconstruct a full CommandResult without threading extra state.
/// </param>
/// <param name="ModuleId">
/// ModuleId of the module that owns this cycle. Same rationale as ObjectId.
/// </param>
public sealed record ActiveCycleData(
    [property: JsonPropertyName("cycleId")] string CycleId,
    [property: JsonPropertyName("startedGameTimeMs")] long StartedGameTimeMs,
    [property: JsonPropertyName("durationMs")] long DurationMs,
    [property: JsonPropertyName("commandType")] string CommandType,
    [property: JsonPropertyName("isAutoRepeat")] bool IsAutoRepeat,
    [property: JsonPropertyName("targetObjectId")] string? TargetObjectId = null,
    [property: JsonPropertyName("capturedTargetSpeedKmS")] double? CapturedTargetSpeedKmS = null,
    [property: JsonPropertyName("capturedTargetCourseDegrees")] double? CapturedTargetCourseDegrees = null,
    [property: JsonPropertyName("commandId")] string? CommandId = null,
    [property: JsonPropertyName("objectId")] string? ObjectId = null,
    [property: JsonPropertyName("moduleId")] string? ModuleId = null,
    /// <summary>
    /// World-coordinate target of a navigation cycle, world units. Always set for
    /// navigation cycles; null for every other command type. Persisted in save and
    /// restored on load. Dual meaning depending on <see cref="CommandType"/>:
    /// for <see cref="DeepSpaceSaga.Contracts.ShipEngineCommandTypes.Orbit"/> this is a
    /// fixed locked point set once and never overwritten while the maneuver runs (AC9 —
    /// a loaded navigation cycle keeps heading for the same point); for
    /// <see cref="DeepSpaceSaga.Contracts.NavigationComputerCommandTypes.Approach"/> this
    /// holds the *last recomputed* aim point instead, overwritten every completed cycle
    /// as the target moves. Null targets are tolerated as a no-op (legacy-save guard).
    /// </summary>
    [property: JsonPropertyName("targetWorldX")] double? TargetWorldX = null,
    /// <summary>World-coordinate target of a navigation cycle; see <see cref="TargetWorldX"/>.</summary>
    [property: JsonPropertyName("targetWorldY")] double? TargetWorldY = null,
    /// <summary>
    /// Locked course for navigation (pure-pursuit avoidance), degrees. Null when not yet
    /// locked. Dual meaning depending on <see cref="CommandType"/>, same convention as
    /// <see cref="TargetWorldX"/>: for <see cref="DeepSpaceSaga.Contracts.ShipEngineCommandTypes.Orbit"/>
    /// this is a permanent lock, set once and held until arrival. For
    /// <see cref="DeepSpaceSaga.Contracts.NavigationComputerCommandTypes.Approach"/>
    /// (story-20260827-083137.md, Post-implementation bug fix #2) this is instead
    /// cycle-scoped and NOT permanent — <see cref="DeepSpaceSaga.Motion.ApproachPursuitMath.Step"/>
    /// itself drops and re-derives it whenever the live aim point drifts meaningfully,
    /// since (unlike Orbit's fixed point) the aim point genuinely keeps moving as the
    /// target moves. Threaded from cycle to auto-repeat cycle every completed cycle.
    /// </summary>
    [property: JsonPropertyName("navLockedCourseDegrees")] double? NavigationLockedCourseDegrees = null,
    /// <summary>Current phase of a staged navigation maneuver.</summary>
    [property: JsonPropertyName("navPhase")] string? NavigationPhase = null,
    /// <summary>Escape course for the EscapeTurn phase: bearing from target to ship.</summary>
    [property: JsonPropertyName("navEscapeCourseDegrees")] double? NavigationEscapeCourseDegrees = null,
    /// <summary>Required departure distance before turning back (world units).</summary>
    [property: JsonPropertyName("navRequiredDepartureDistance")] double? NavigationRequiredDepartureDistance = null,
    /// <summary>
    /// Target's live speed (km/s), baked in on the most recently completed cycle of a
    /// <see cref="DeepSpaceSaga.Contracts.NavigationComputerCommandTypes.Approach"/> cycle
    /// only. Unlike <see cref="TargetWorldX"/>/<see cref="TargetWorldY"/> (dual meaning,
    /// see above), this field is Approach-specific and always null for every other
    /// command type. Overwritten every completed cycle with the target's freshly re-read
    /// value. Persisted in save and restored on load.
    /// </summary>
    [property: JsonPropertyName("navTargetSpeedKmS")] double? NavigationTargetSpeedKmS = null,
    /// <summary>
    /// Target's live heading (degrees), baked in on the most recently completed cycle of a
    /// <see cref="DeepSpaceSaga.Contracts.NavigationComputerCommandTypes.Approach"/> cycle
    /// only; see <see cref="NavigationTargetSpeedKmS"/>.
    /// </summary>
    [property: JsonPropertyName("navTargetDirectionDegrees")] double? NavigationTargetDirectionDegrees = null,
    /// <summary>Effective behind-target staging distance for Approach, in world units.</summary>
    [property: JsonPropertyName("navApproachTrailDistanceWorldUnits")] double? NavigationApproachTrailDistanceWorldUnits = null,
    [property: JsonPropertyName("approachRoute")] DeepSpaceSaga.Contracts.ApproachRoute? ApproachRoute = null);

/// <summary>A stack of cargo stored inside a ship module.</summary>
public sealed record CargoStackData(
    [property: JsonPropertyName("itemTypeId")] string ItemTypeId,
    [property: JsonPropertyName("quantity")] long Quantity,
    [property: JsonPropertyName("costBasisCredits")] long? CostBasisCredits = null,
    [property: JsonPropertyName("acquisitionSources")] IReadOnlyList<string>? AcquisitionSources = null,
    [property: JsonPropertyName("expensedAmmoCredits"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)] long ExpensedAmmoCredits = 0);

internal static class CargoAcquisitionSources
{
    internal const string LegacyUnknown = "legacy-unknown";
    internal static bool IsKnown(string source) => source is "bootstrap" or "purchased" or "produced" or "mined" or "dialogue-grant" or "salvaged";
}

/// <summary>One tradeable item's stock on a station (see StationInventoryItemRuntime).</summary>
public sealed record StationInventoryItemData(
    [property: JsonPropertyName("itemTypeId")] string ItemTypeId,
    [property: JsonPropertyName("quantity")] long Quantity);

/// <summary>People currently aboard; boarding/disembarkation changes this list at authoritative time.</summary>
public sealed record ShipPassengerData(
    [property: JsonPropertyName("passengerId")] string PassengerId,
    [property: JsonPropertyName("displayName")] string DisplayName);
