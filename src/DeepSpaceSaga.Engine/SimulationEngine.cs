using System.Collections.Immutable;
using System.Runtime.CompilerServices;
using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Engine.Content;
using DeepSpaceSaga.Engine.Rng;
using DeepSpaceSaga.Engine.Scenario;
using DeepSpaceSaga.Motion;

namespace DeepSpaceSaga.Engine;

/// <summary>
/// Authoritative game simulation.
/// Produces immutable snapshots on a regular interval and when a dialogue changes.
/// Uses DeepSpaceSaga.Motion for deterministic position calculation —
/// the same library the client uses for prediction.
/// </summary>
public sealed partial class SimulationEngine : IDisposable
{
    public const int SnapshotIntervalMs = 1000;
    private readonly SemaphoreSlim _snapshotRequested = new(0, 1);

    private readonly SimulationClock _clock;
    private GameDataRegistry _registry;
    private ScenarioContext? _scenarioContext;
    private readonly GameDataRegistry _catalogRegistry;
    private DebugTuningState _debugTuning;
    private bool _hasLoadedScenario;
    private AuroraSystem? _auroraSystem;
    private readonly ImmutableArray<string> _femaleCrewPortraits;
    private readonly LinearMotionPredictor _motion = new();
    private readonly List<SpaceObjectRuntime> _objects = new();
    private readonly object _commandGate = new();
    private readonly object _worldStateLock = new();
    private readonly List<PlayerCommand> _pendingCommands = new();
    private readonly List<CommandResult> _commandResults = new();
    private readonly List<ShipEvent> _shipEvents = new();
    private int _receivedCommandCount;
    private ulong _nextSequence, _worldRevision;
    private ulong _nextEngineCycleId;
    private ulong _nextShipEventId;
    private TradingMapStateData? _tradingMap;
    private StationClusterMapSnapshot? _clusterMap;
    private AiMapEnvironmentSnapshot? _aiMap;
    private PlacementValidationResult? _aiPlacementValidation;
    internal PlacementValidationResult? CaptureAiPlacementValidation()
    {
        lock (_worldStateLock) return _aiPlacementValidation;
    }
    private StationResourceFieldConfig? _stationResourceFieldConfig;
    private StationResourceFieldsState? _stationResourceFields;
    private ImmutableDictionary<string, ResourceFieldAsteroidData> _resourceAsteroids = ImmutableDictionary<string, ResourceFieldAsteroidData>.Empty;
    private ImmutableDictionary<string, string?> _neutralResourceImages = ImmutableDictionary<string, string?>.Empty;
    private bool _disposed;

    /// <summary>Number of commands received (test seam).</summary>
    internal int ReceivedCommandCount
    {
        get
        {
            lock (_commandGate)
            {
                return _receivedCommandCount;
            }
        }
    }

    /// <summary>Current authoritative simulation speed.</summary>
    public SimulationSpeed CurrentSpeed => _clock.Speed;

    /// <summary>ObjectId of the player ship (set by scenario).</summary>
    public string? PlayerShipObjectId { get; private set; }

    /// <summary>
    /// Client-reported tactical-map ActiveObjectId (hover), authoritative once validated
    /// against the current world (§54). Reset to null by every LoadScenario (New Game,
    /// Quick Load) — it is session-interaction state, never persisted to save files.
    /// </summary>
    public string? ActiveObjectId { get; private set; }

    /// <summary>
    /// Client-reported tactical-map SelectedObjectId (click), authoritative once validated
    /// against the current world (§54). Reset to null by every LoadScenario (New Game,
    /// Quick Load) — it is session-interaction state, never persisted to save files.
    /// </summary>
    public string? SelectedObjectId { get; private set; }

    /// <summary>
    /// One per session, immutable for the session's lifetime (requirements §15). Set by
    /// LoadScenario: reused as-is when the incoming scenario/save already carries one,
    /// otherwise freshly randomly generated (New Game, or a legacy save missing it).
    /// </summary>
    public ulong MasterSeed { get; private set; }

    /// <summary>
    /// True if the most recent LoadScenario call had to generate MasterSeed because the
    /// incoming scenario/save didn't carry one. True for every New Game (expected — the
    /// DefaultScenario never specifies masterSeed) and for a legacy save missing it
    /// (unexpected — callers loading from a save file are expected to surface a warning;
    /// see Program.cs's LocalGameSessionFactory.CreateSessionFromSave).
    /// </summary>
    public bool MasterSeedWasMissingOnLoad { get; private set; }

    /// <summary>
    /// Player's Credits balance (DB\Documentation\02-FirstRelease\Mechanics\Money.md). Never negative.
    /// A New Game player starts at 0 (plain default — never RNG-generated). Set by
    /// LoadScenario and projected back into GameStateData.PlayerCredits by
    /// CaptureSaveStateCore.
    /// </summary>
    public long PlayerCredits { get; private set; }

    public SimulationEngine()
        : this(GameDataRegistry.Empty)
    {
    }

    public static SimulationEngine CreateFromSettingsFile(string settingsPath)
    {
        return EngineContentLoader.CreateEngineFromSettingsFile(settingsPath);
    }

    /// <summary>
    /// Bootstrap a new engine from a save file instead of the settings' defaultScenario.
    /// Mirrors CreateFromSettingsFile but the scenario source is a save (gameTimeMs may be &gt; 0).
    /// </summary>
    public static SimulationEngine CreateFromSaveFile(string settingsPath, string savePath)
    {
        return EngineContentLoader.CreateEngineFromSaveFile(settingsPath, savePath);
    }

    /// <summary>
    /// Bootstrap a new engine from an explicitly chosen scenario file (the New Game -&gt;
    /// scenario picker path) instead of settings' defaultScenario. Mirrors
    /// CreateFromSettingsFile's New Game semantics (gameTimeMs must be 0) but reads the
    /// scenario from an arbitrary path rather than settings.DefaultScenario.
    /// </summary>
    public static SimulationEngine CreateFromScenarioFile(string settingsPath, string scenarioPath)
    {
        return EngineContentLoader.CreateEngineFromScenarioFile(settingsPath, scenarioPath);
    }

    internal SimulationEngine(GameDataRegistry registry, ImmutableArray<string> femaleCrewPortraits = default, SimulationClock? clock = null)
    {
        _registry = registry;
        _catalogRegistry = registry;
        _debugTuning = new(registry);
        _femaleCrewPortraits = femaleCrewPortraits.IsDefaultOrEmpty ? [CharacterPortraits.DefaultFemale] : femaleCrewPortraits;
        _clock = clock ?? new SimulationClock(SimulationSpeed.Speed1);
        ResetQuoteSession();
    }

    public void ReceiveCommand(PlayerCommand command)
    {
        ArgumentNullException.ThrowIfNull(command);
        ArgumentException.ThrowIfNullOrWhiteSpace(command.CommandId);
        // Only _commandGate: sending a command never waits for long world operations.
        lock (_commandGate)
        {
            if (!_knownCommands.Add(command.CommandId))
            {
                if (_commandReceipts.TryGetValue(command.CommandId, out var result)) _replayedResults[command.CommandId] = result;
                return;
            }
            _receivedCommandCount++;
            if (_tacticalBattleCommandBlock) _tacticalBattleRefusedCommands.Add((command, _tacticalBattleCommandTimeMs));
            else _pendingCommands.Add(command);
        }
    }

    /// <summary>Set the authoritative simulation speed (e.g. Speed0 for pause).</summary>
    public void SetSpeed(SimulationSpeed speed) => TrySetSpeed(speed);

    /// <summary>Apply a speed request atomically; null means accepted, otherwise the authoritative rejection reason.</summary>
    public string? TrySetSpeed(SimulationSpeed speed)
    {
        lock (_worldStateLock)
        {
            if ((_demoCampaign.AuroraMotionMs == 2500 || _demoDefinitions.ChapterOne && _dialogue.Active != null) && speed != SimulationSpeed.Speed0) return "aurora_scene";
            if (CampaignEnded && speed != SimulationSpeed.Speed0) return CampaignEndedReason;
            if (CombatOrLootOpen && speed != SimulationSpeed.Speed0) return TacticalBattleActiveReason;
            if (_encounterStoragePending && speed != SimulationSpeed.Speed0) return "encounter_checkpoint_pending";
            if (_demoCampaign.Opening?.Phase is DemoOpeningPhase.Intro or DemoOpeningPhase.ReadyForAmbush && speed != SimulationSpeed.Speed0)
                return "opening_ambush_pending";
            if (HasCapturedEncounter && speed != SimulationSpeed.Speed0) return "encounter_captured";
            if (_demoCampaign.PendingSensorReport is not null && speed != SimulationSpeed.Speed0) return "sensor_report_pending";
            if (IsStoppedByStationSecurity) return StationSecurityStoppedReason;
            if (!Enum.IsDefined(speed)) throw new ArgumentOutOfRangeException(nameof(speed));
            if (_dialogue.Active is not null) { _dialogue.ResumeSpeed = speed; return null; }
            _clock.SetSpeed(speed);
            if (_flight is { TimeReason: not null } current) _flight = current with { TimeReason = null };
            return null;
        }
    }

    /// <summary>
    /// Accept the client's tactical-map ActiveObjectId (hover) and SelectedObjectId
    /// (click) as the new session-interaction state (§54). Each id is validated
    /// independently against the current world under <see cref="_worldStateLock"/> — an
    /// id that doesn't reference an object currently in the world normalizes to null.
    /// Works at any SimulationSpeed, including Speed0: pause stops the simulation, not
    /// UI/transport/session-control. Selection never starts simulation events or affects
    /// object motion.
    /// </summary>
    public void SetObjectInteractionState(string? activeObjectId, string? selectedObjectId)
    {
        lock (_worldStateLock)
        {
            ActiveObjectId = NormalizeObjectId(activeObjectId);
            SelectedObjectId = NormalizeObjectId(selectedObjectId);
        }
    }

    /// <summary>Caller must hold <see cref="_worldStateLock"/>.</summary>
    private string? NormalizeObjectId(string? objectId)
    {
        return !string.IsNullOrEmpty(objectId) && ObjectExists(objectId) ? objectId : null;
    }

    /// <summary>Caller must hold <see cref="_worldStateLock"/>.</summary>
    private bool ObjectExists(string objectId)
    {
        for (int i = 0; i < _objects.Count; i++)
        {
            if (string.Equals(_objects[i].InitialMotion.ObjectId, objectId, StringComparison.Ordinal))
                return true;
        }

        return false;
    }

    /// <summary>Validates and freezes optional resource rules before the initial scenario load.</summary>
    internal void ConfigureStationResourceFields(StationResourceFieldConfig? config) =>
        _stationResourceFieldConfig = config is null ? null : StationResourceFields.ValidateConfig(config, _registry);

    /// <summary>
    /// Load initial state from a scenario file. Replaces any previously added objects.
    /// Sets the clock speed and game time from scenario data.
    /// </summary>
    public void LoadScenario(ScenarioFile scenario, bool isSave = false, SolarSystemGenerationConfig? generation = null)
    {
        if (isSave && scenario.SaveFormatVersion <= SaveMigration20.TargetVersion)
        {
            scenario = SaveMigration20.Upgrade(scenario);
            if (scenario.SaveFormatVersion == SaveMigration21.PreviousVersion)
                scenario = SaveMigration21.Upgrade(scenario);
        }
        if (isSave && scenario.SaveFormatVersion == 21)
        {
            if (scenario.GameState.DemoCampaign is not null)
                throw new ScenarioException("Save21 cannot contain Save22 campaign metadata.");
            scenario = scenario with { SaveFormatVersion = SaveFormat.CurrentSaveFormatVersion };
        }
        if (scenario.GameState is null) throw new ScenarioException("Missing gameState.");
        var tuning = new DebugTuningState(_catalogRegistry);
        if (scenario.GameState.DebugTuning is { } values && !tuning.TryApply(new([.. values]), out tuning, out var reason))
            throw new ScenarioException("Invalid debug tuning save: " + reason);
        lock (_worldStateLock)
        {
            var previous = _registry;
            ThrowIfTacticalBattleActive();
            ThrowIfLootOperationsActive();
            if (HasCapturedEncounter || _encounterStoragePending) throw new InvalidOperationException("encounter_captured");
            try
            {
                _registry = tuning.Registry;
                LoadScenarioCore(scenario, isSave, generation);
                _debugTuning = tuning;
                _debugStartupError = null;
            }
            catch
            {
                _registry = previous;
                throw;
            }
        }
    }

    private void LoadScenarioCore(ScenarioFile scenario, bool isSave, SolarSystemGenerationConfig? generation)
    {
        if (isSave && scenario.SaveFormatVersion != SaveFormat.CurrentSaveFormatVersion)
            throw new ScenarioException("Save was not migrated to the current format.");
        scenario = ScenarioLoader.ValidateAndNormalize(scenario, allowNonZeroGameTime: true);
        var gs = scenario.GameState;
        bool aurora = DemoCampaignDefinitions.IsAurora(_catalogRegistry.Scope);
        if (aurora != _demoDefinitions.OpeningOnly || !aurora && (scenario.Metadata.ScenarioId == "aurora" || gs.ScenarioContext?.ScenarioId == "aurora"))
            throw new ScenarioException("Aurora requires its installed package.");
        if (aurora)
        {
            _demoDefinitions.ValidateAuroraWorld(gs);
            bool fresh = !isSave && scenario.SaveFormatVersion == 0;
            if (_demoDefinitions.ChapterOne)
            {
                if (_catalogRegistry.Scope?.Manifest.Rescue is not { StationId: "SPC-0002", FuelKg: 125 } || ArrivalKm != 200 ||
                    fresh && gs.SpaceObjects.Single(o => o.ObjectId == gs.PlayerShipObjectId) is not { PositionX: AuroraSystem.StartX, PositionY: AuroraSystem.StartY })
                    throw new ScenarioException("Invalid Aurora chapter route.");
            }
            else ValidateAuroraRoute(gs, fresh);
            generation = null;
        }
        ValidateRescueShip(gs);
        if (gs.Flight is { } flightOrder)
        {
            var motor = gs.SpaceObjects.Single(o => o.ObjectId == flightOrder.ObjectId).Modules!.Single(m => m.ModuleId == flightOrder.ModuleId);
            if (!_registry.ModuleTypes.Contains(motor.ModuleTypeId) ||
                !IsEngineCategory(_registry.ModuleTypes.GetDefinition(_registry.ModuleTypes.GetIndex(motor.ModuleTypeId))))
                throw new ScenarioException("Invalid flight engine.");
        }
        var context = ScenarioContext.Prepare(_catalogRegistry.Scope, scenario, isSave || scenario.SaveFormatVersion > 0);
        PlacementValidationResult? aiPlacementValidation = null;
        if ((isSave || scenario.SaveFormatVersion > 0) && gs.MarketEventCatalogFingerprint is { } eventFingerprint && eventFingerprint != _registry.StationMarketEventCatalogFingerprint)
            throw new ScenarioException("Incompatible market event catalog fingerprint. Save was not modified.");
        if (gs.CatalogCompatibility is { } catalog && !CarrierCatalogCompatibility.Accepts(_registry, catalog))
            throw new ScenarioException("Incompatible catalogVersion, rulesVersion or catalog fingerprint. Save was not modified.");
        if ((isSave || scenario.SaveFormatVersion > 0) && gs.CatalogCompatibility is null && _registry.ItemTypes.Count > 0 &&
            !string.Equals(_registry.LegacyCatalogFingerprint, _registry.CatalogCompatibility.Fingerprint, StringComparison.Ordinal))
            throw new ScenarioException("Legacy save has no catalog identity; an exact approved legacyCatalogFingerprint is required. Save was not modified.");

        // masterSeed: reuse whatever the scenario/save already carries (continuing a
        // session must not reshuffle it). A missing value covers two distinct cases the
        // caller tells apart by context, not by this flag alone — New Game's
        // DefaultScenario never specifies one (expected, no warning warranted), while a
        // legacy save missing it is unexpected (callers loading from a save file are
        // expected to check MasterSeedWasMissingOnLoad and warn). Resolved here, before the
        // object-building loop below, because station Credits/PriceCoefficient/Inventory
        // generation (ResolveStation*) needs a masterSeed to deterministically seed from —
        // it must not be deferred until the later lock block.
        ulong resolvedMasterSeed;
        bool resolvedMasterSeedWasMissingOnLoad;
        if (gs.MasterSeed is { } masterSeedFromScenario)
        {
            resolvedMasterSeed = masterSeedFromScenario;
            resolvedMasterSeedWasMissingOnLoad = false;
        }
        else
        {
            resolvedMasterSeed = GenerateRandomMasterSeed();
            resolvedMasterSeedWasMissingOnLoad = true;
        }

        if (!_demoDefinitions.ChapterOne && gs.AuroraSystem != null)
            throw new ScenarioException("Chapter geography outside Aurora v2.");
        var chapterSystem = !_demoDefinitions.ChapterOne ? null :
            isSave || scenario.SaveFormatVersion > 0 ? AuroraSystem.Restore(gs.AuroraSystem, resolvedMasterSeed) :
            AuroraSystem.Create(resolvedMasterSeed);
        bool geographyV2 = !isSave && scenario.SaveFormatVersion == 0 && generation?.GeneratorVersion == 2;
        if (geographyV2)
        {
            SolarSystemGeneration.ValidateConfig(generation!);
            if (gs.TradingMap is not null) gs = MaterializeOrRestoreTradingMap(scenario, gs, isSave, resolvedMasterSeed);
        }
        else gs = MaterializeOrRestoreTradingMap(scenario, gs, isSave, resolvedMasterSeed);
        if (!geographyV2 && gs.StationResourceFields is not null)
            gs = gs with { StationResourceFields = StationResourceFields.ValidateSaved(ScenarioGroupPlacement.InitialGeometry(gs), _registry).StationResourceFields };
        else if (!geographyV2 && !isSave && scenario.SaveFormatVersion == 0 && gs.TradingMap is not null && _stationResourceFieldConfig is not null)
            gs = StationResourceFields.Generate(gs, resolvedMasterSeed, _stationResourceFieldConfig, _registry);
        StationClusterMapSnapshot? clusterMap = gs.ClusterMap;
        if (!isSave && scenario.SaveFormatVersion == 0 && generation is not null)
        {
            gs = SolarSystemGenerator.Generate(scenario with { GameState = gs }, generation, _registry, resolvedMasterSeed).GameState;
            generation = generation.WithScaledDistances();
            if (generation.Clusters is { } clusters)
            {
                var formationRules = generation.DistanceScale > 1 && gs.StationResourceFields is null && _stationResourceFieldConfig is { } rules
                    ? StationResourceFields.WithStationFormation(rules, generation.DistanceScale)
                    : null;
                double formationPadding = (formationRules?.OuterRadiusKm ?? 0) * 20;
                var result = StationClusterGenerator.Generate(scenario with { GameState = gs }, clusters, _registry, resolvedMasterSeed, formationPadding);
                if (geographyV2)
                {
                    result = StationGeographyV2.CompleteBootstrap(scenario, result, generation, _registry, resolvedMasterSeed, formationPadding);
                    result = result with { World = result.World with { GameState = StationResourceFields.RelocateDeclared(scenario.GameState, result.World.GameState) } };
                }
                if ((formationRules ?? (geographyV2 ? result.World.GameState.StationResourceFields?.Rules : null) ?? _stationResourceFieldConfig) is { } resourceConfig)
                {
                    result = result with { World = result.World with { GameState = StationResourceFields.ExtendForClusters(result.World.GameState, resolvedMasterSeed, resourceConfig, _registry) } };
                    result = StationClusterGenerator.BindResources(result);
                }
                gs = result.World.GameState;
                clusterMap = result.Map;
            }
            if (generation.Ai is not null)
                gs = AiBaseGenerator.Generate(gs with { ClusterMap = clusterMap }, generation, _registry, resolvedMasterSeed, out aiPlacementValidation);
            if (generation.Environment is { } environment)
                gs = EnvironmentFieldGenerator.Generate(gs with { ClusterMap = clusterMap }, environment, resolvedMasterSeed);
            if (generation.PoiTemplates is { } templates)
                gs = PointOfInterestGenerator.Generate(gs with { ClusterMap = clusterMap }, templates, resolvedMasterSeed);
            if (geographyV2)
                gs = SolarSystemGenerator.BindScenarioAsteroidOrbits(scenario.GameState, gs, generation, _registry);
        }
        if (geographyV2)
        {
            gs = gs with { ClusterMap = clusterMap };
            if (gs.StationResourceFields is not null)
                gs = gs with { StationResourceFields = StationResourceFields.ValidateSaved(ScenarioGroupPlacement.InitialGeometry(gs), _registry).StationResourceFields };
        }
        var resourceAsteroids = (gs.StationResourceFields?.Asteroids ?? [])
            .ToImmutableDictionary(a => a.ObjectId, StringComparer.Ordinal);
        var neutralResourceImages = gs.SpaceObjects.Where(o => resourceAsteroids.ContainsKey(o.ObjectId))
            .ToImmutableDictionary(o => o.ObjectId,
                o => ResolveObjectImage(o with { Image = null, CompositionType = "Silicate" }, false, true, resolvedMasterSeed), StringComparer.Ordinal);
        bool loadingSave = isSave || scenario.SaveFormatVersion > 0;
        var marketProfiles = ResolveMarketProfiles(gs.SpaceObjects, loadingSave, scenario.SaveFormatVersion);
        var speed = ScenarioLoader.ParseSpeed(gs.CurrentSpeed);
        var runtimeObjects = new List<SpaceObjectRuntime>(gs.SpaceObjects.Count);

        // Build the full runtime world before mutating engine state. A scenario with
        // invalid type references or placement must not destroy the currently loaded world.
        foreach (var obj in gs.SpaceObjects)
        {
            // Convert m/s to km/s for the existing motion system
            double speedKmS = obj.SpeedMps / 1000.0;

            var modules = BuildRuntimeModules(obj, scenario.SaveFormatVersion);

            bool isStation = obj.ObjectType == SpaceObjectType.Station;
            bool isAiStation = gs.AiMap is { } aiMap && aiMap.Bases.Any(b => string.Equals(b.ObjectId, obj.ObjectId, StringComparison.OrdinalIgnoreCase));
            bool isPlayerShip = obj.ObjectType == SpaceObjectType.PlayerShip;
            bool isShip = isPlayerShip || obj.ObjectType == SpaceObjectType.NpcShip;
            bool isAsteroid = obj.ObjectType == SpaceObjectType.Asteroid;
            marketProfiles.TryGetValue(obj.ObjectId, out var marketProfile);
            string? image = obj.ShipClassId is RescueClass or LightCarrierClass ? null : ResolveObjectImage(obj, isShip, isAsteroid, resolvedMasterSeed);
            var stationSize = isStation ? ResolveStationSize(obj) : StationSize.Medium;
            long credits = isStation
                ? marketProfile is null
                    ? ResolveStationCredits(obj, resolvedMasterSeed)
                    : ResolveProfileStationCredits(obj, marketProfile, stationSize)
                : 0;
            int priceCoefficient = isStation ? ResolveStationPriceCoefficient(obj, resolvedMasterSeed) : 1000;
            var inventory = isStation && !isAiStation
                ? marketProfile is null
                    ? ResolveStationInventory(obj, resolvedMasterSeed)
                    : ResolveProfileStationInventory(obj, marketProfile, stationSize)
                : ImmutableArray<StationInventoryItemRuntime>.Empty;
            var producingModules = isStation
                ? ResolveStationProducingModules(obj)
                : ImmutableArray<StationProducingModuleRuntime>.Empty;
            var events = isStation
                ? ResolveMarketEventsForLoad(obj, gs.GameTimeMs, gs.MarketEventCatalogFingerprint, isSave || scenario.SaveFormatVersion > 0)
                : ImmutableArray<StationEventRuntime>.Empty;
            var crew = isShip
                ? ResolveShipCrew(obj, resolvedMasterSeed)
                : ImmutableArray<CrewMemberRuntime>.Empty;
            var stationCrew = isStation
                ? ResolveStationCrew(obj, resolvedMasterSeed, loadingSave)
                : ImmutableArray<StationCrewMemberRuntime>.Empty;
            string? captainDisplayName = isShip
                ? obj.CaptainDisplayName ?? ResolveCaptainDisplayName(obj.ObjectId, resolvedMasterSeed)
                : null;
            string? captainPortraitImage = isShip
                ? ResolveCaptainPortrait(obj.CaptainPortraitImage, isPlayerShip)
                : null;

            runtimeObjects.Add(new SpaceObjectRuntime(
                new ObjectMotionSnapshot(
                ObjectId: obj.ObjectId,
                X: obj.PositionX,
                Y: obj.PositionY,
                SpeedKmS: speedKmS,
                Direction: obj.DirectionDegrees, Orbit: obj.Orbit, OrbitSampleSimulationTimeMs: obj.Orbit is null ? null : gs.MotionTimeMs,
                WorldOffsetX: obj.WorldOffsetX, WorldOffsetY: obj.WorldOffsetY),
                ObjectType: obj.ObjectType,
                // Saved positions and active ship cycles share the motion timestamp.
                // Keep that baseline on load; calendar time has a different pace.
                StartGameTimeMs: gs.MotionTimeMs,
                Modules: modules,
                Name: obj.Name ?? (obj.ObjectType == SpaceObjectType.NpcShip ? ResolveShipName(obj.ObjectId, resolvedMasterSeed) : null),
                PersistenceType: obj.PersistenceType,
                MassKg: obj.MassKg,
                CompositionType: obj.CompositionType,
                IsKnown: obj.IsKnown,
                Image: image,
                HullLayout: obj.HullLayout,
                IsDocked: obj.IsDocked,
                DockedStationObjectId: obj.DockedStationObjectId,
                Credits: credits,
                PriceCoefficient: priceCoefficient,
                Inventory: inventory,
                ExplicitInventoryItemTypeIds: isStation
                    ? (obj.ExplicitInventoryItemTypeIds ?? []).ToImmutableHashSet(StringComparer.Ordinal)
                    : ImmutableHashSet<string>.Empty,
                StationSize: stationSize,
                ProducingModules: producingModules,
                Events: events,
                Crew: crew,
                StationCrew: stationCrew,
                CaptainDisplayName: captainDisplayName,
                CaptainPortraitImage: captainPortraitImage,
                PortFeeCreditsPerDay: obj.PortFeeCreditsPerDay,
                SecurityZoneRadiusKm: obj.SecurityZoneRadiusKm,
                PiracyWarningGracePeriodMs: obj.PiracyWarningGracePeriodMs,
                IsDestroyed: obj.IsDestroyed, Passengers: (obj.Passengers ?? []).ToImmutableArray(),
                FirstPortFeeGameTimeMs: obj.FirstPortFeeGameTimeMs ?? (obj.IsDocked ? gs.GameTimeMs : null),
                NextPortFeeDueGameTimeMs: ResolveNextPortFee(obj, gs.GameTimeMs),
                PortFeeDebt: obj.PortFeeDebt,
                MarketProfileId: marketProfile?.TypeId,
                MarketProfileFingerprint: marketProfile?.Fingerprint,
                MarketBudgetCredits: ResolveMarketBudget(
                    obj, isStation ? marketProfile : null, stationSize, credits, loadingSave, scenario.SaveFormatVersion),
                RelationToPlayer: obj.RelationToPlayer,
                ShipClassId: obj.ShipClassId, RescueFuelUsedFraction: obj.RescueFuelUsedFraction, EmergencyRations: obj.EmergencyRations));
        }

        StationClusterSaveValidation.Validate(gs, _registry);

        // Bounded-market preflight on the candidate world: stock/target coverage, one production
        // source per station and a well-formed pending remainder must all hold before anything is
        // replaced, so an invalid save leaves the running world untouched (AC-07).
        foreach (var candidate in runtimeObjects)
            if (candidate.InitialMotion.Orbit is { } orbit)
                _ = OrbitalMotionMath.At(candidate.InitialMotion, orbit, gs.MotionTimeMs);
        SynchronizeOrbitalBindings(runtimeObjects, gs.MotionTimeMs);
        ValidateMarketWorld(runtimeObjects);
        ValidateSensorRanges(runtimeObjects);
        ValidateRestoredResourceSurveys(gs, runtimeObjects);

        // Market revisions (EP-0001-US-0015-TK-0003): a profile market resumes at its saved revision, a
        // profile-less one (never saved, D-U2) or a save predating the field at 1 — and neither ever falls
        // behind the newest trade receipt the journal still holds for that station. ScenarioLoader has
        // already rejected a saved value below 1 or on an object without a profile.
        var receiptRevisions = new Dictionary<string, long>(StringComparer.Ordinal);
        foreach (var receipt in (gs.CommandReceipts ?? []).Select(r => r.TradeReceipt))
        {
            if (receipt is { StationObjectId: { } receiptStationId, ResultMarketRevision: { } receiptRevision })
                receiptRevisions[receiptStationId] = Math.Max(receiptRevision, receiptRevisions.GetValueOrDefault(receiptStationId));
        }
        var savedRevisions = gs.SpaceObjects
            .Where(o => o.MarketRevision is not null)
            .ToDictionary(o => o.ObjectId, o => o.MarketRevision!.Value, StringComparer.Ordinal);
        for (int i = 0; i < runtimeObjects.Count; i++)
        {
            if (runtimeObjects[i].ObjectType != SpaceObjectType.Station) continue;
            string stationId = runtimeObjects[i].InitialMotion.ObjectId;
            long saved = runtimeObjects[i].MarketProfileId is not null ? savedRevisions.GetValueOrDefault(stationId, 1) : 1;
            runtimeObjects[i] = runtimeObjects[i] with
            {
                MarketRevision = Math.Max(Math.Max(1, saved), receiptRevisions.GetValueOrDefault(stationId)),
            };
        }

        RestoreTradingRouteBindings(BuildClusterVoyageMap(gs.TradingMap, clusterMap, runtimeObjects, gs.MotionTimeMs), runtimeObjects, gs.GameTimeMs, resolvedMasterSeed, clusterMap is not null);
        var voyageMap = BuildClusterVoyageMap(gs.TradingMap, clusterMap, runtimeObjects, gs.MotionTimeMs);
        var restoredVoyage = ValidateVoyageState(gs with { TradingMap = voyageMap }, runtimeObjects);
        ValidateVoyageFuelSave(gs, restoredVoyage, runtimeObjects, clusterMap);
        var restoredTrading = StageTradingContinuation(scenario with { GameState = gs }, runtimeObjects, restoredVoyage);
        var restoredKnowledge = InitializeOrLoadMarketKnowledge(gs, runtimeObjects, scenario.SaveFormatVersion, loadingSave);
        ValidateCarrierStateForLoad(gs, runtimeObjects);
        var restoredDemoCampaign = DemoCampaignData.Validate(gs.DemoCampaign, gs.GameTimeMs);
        if (loadingSave && _demoDefinitions.ChapterOne && gs.DialogueState is { ActiveDialogue: { } active })
        {
            var updated = RestoreOpeningFrame(active, runtimeObjects, gs.PlayerShipObjectId, restoredDemoCampaign)
                ?? RestoreFreeportFrame(active);
            if (updated != null) gs = gs with { DialogueState = gs.DialogueState with { ActiveDialogue = updated } };
        }
        ValidateDialogueState(gs.DialogueState, runtimeObjects, gs.PlayerShipObjectId, restoredDemoCampaign);
        foreach (var rescue in runtimeObjects.Where(o => o.ShipClassId is RescueClass or LightCarrierClass))
        {
            var seats = BuildCabinReservationProjection(rescue, restoredDemoCampaign, gs.PlayerShipObjectId);
            if (seats.OccupiedCabins + seats.ReservedCabins > seats.TotalCabins)
                throw new ScenarioException("Rescue seats exceeded.");
        }
        if (restoredDemoCampaign.Prisoners.Any(p => p.ShipId != gs.PlayerShipObjectId))
            throw new ScenarioException("Prisoner custody must belong to the player carrier.");
        if (scenario.Metadata.ScenarioId != "demo" && restoredDemoCampaign.CatalogFingerprint is null &&
            (restoredDemoCampaign.StoryVersion is not null || restoredDemoCampaign.LegacyBriefingPending ||
            gs.DialogueState?.Progress.Quests.ContainsKey(CampaignStoryIds.MainQuest) == true))
            throw new ScenarioException("Saved campaign story requires a demo world.");
        if (restoredDemoCampaign.StoryVersion is not (null or 1) ||
            restoredDemoCampaign.Story is { } storedStory && (storedStory.Objective is not null || storedStory.Finale is not null ||
            storedStory.FirstJob is not null || storedStory.DangerousJob is not null || storedStory.Captain is not null ||
            !storedStory.OptionalEvents.IsDefaultOrEmpty))
            throw new ScenarioException("Invalid saved campaign story projection or version.");
        ValidatePilotLossForLoad(restoredDemoCampaign, gs);
        ValidateStoryJobsForLoad(restoredDemoCampaign, gs);
        ValidateStoryEnding(restoredDemoCampaign, gs);
        ValidateOptionalRadio(restoredDemoCampaign, gs);
        if (restoredDemoCampaign.GrossMarketSales is null && (restoredDemoCampaign.CatalogFingerprint is not null || scenario.Metadata.ScenarioId == "demo"))
            restoredDemoCampaign = restoredDemoCampaign with { GrossMarketSales = SumStoryIncome(gs.VoyageLedgers?.Select(l => l.Finance.GrossSalesCredits) ?? []) };
        ValidatePilotAwards(restoredDemoCampaign, gs);
        restoredDemoCampaign = RestorePilotRanks(restoredDemoCampaign, runtimeObjects, gs);
        ValidatePassengerContractsForLoad(restoredDemoCampaign, gs); // EP-0034 US-0002
        ValidateTransportFailuresForLoad(restoredDemoCampaign, gs); // EP-0034 US-0003
        ValidateCargoContractsForLoad(restoredDemoCampaign); // EP-0034 US-0004
        _demoDefinitions.ValidateWorld(scenario with { GameState = gs });
        if (aurora || scenario.Metadata.ScenarioId == "demo" || restoredDemoCampaign.CatalogFingerprint is not null)
        {
            bool migrate = !aurora && loadingSave && restoredDemoCampaign.StoryVersion is null && restoredDemoCampaign.Opening is null &&
                gs.DialogueState?.Progress.Quests.ContainsKey(CampaignStoryIds.MainQuest) != true;
            restoredDemoCampaign = restoredDemoCampaign with
            {
                CatalogFingerprint = _demoDefinitions.Fingerprint,
                StoryVersion = 1,
                LegacyBriefingPending = restoredDemoCampaign.LegacyBriefingPending || migrate
            };
        }
        DemoCampaignData.Validate(restoredDemoCampaign, gs.GameTimeMs);
        restoredDemoCampaign = PreparePirateWorldForLoad(restoredDemoCampaign, runtimeObjects, gs, loadingSave, resolvedMasterSeed);
        restoredDemoCampaign = PrepareBountiesForLoad(restoredDemoCampaign);
        ValidateSavedOpening(restoredDemoCampaign, gs);
        if (loadingSave && context != null && _registry.Scope?.Graph is { } installed)
        {
            var expected = RestoreOpeningCursor(installed, context, restoredDemoCampaign, gs);
            if (gs.ScenarioContext == null) context = expected;
            else if (restoredDemoCampaign.Opening is { Phase: not DemoOpeningPhase.Guidance } &&
                (context.NodeId != expected.NodeId || expected.ParticipantId != null && context.ParticipantId != expected.ParticipantId))
                throw new ScenarioException("Saved opening cursor or participant does not match the active phase.");
        }
        ValidateBattleLootForLoad(restoredDemoCampaign);
        var restoredBattleResults = ValidateFrozenBattleResults(restoredDemoCampaign, gs, speed);
        if (restoredDemoCampaign.LootSession?.Phase == LootPhases.Open && gs.DialogueState?.ActiveDialogue is not null)
            throw new ScenarioException("Open loot cannot overlap an active dialogue.");
        StoryPlan? initialStory = null;
        if (!loadingSave && _registry.Scope?.Graph is { } graph)
        {
            var entry = graph.Node(graph.Entry);
            if (entry.When is "start" or "immediate" &&
                PlanStory(context, "start", entry.When, 0, gs.DialogueState?.Progress ?? Dialogue.DialogueProgressState.Empty,
                    runtimeObjects, gs.PlayerShipObjectId, gs.DialogueState?.ActiveDialogue != null,
                    null, null, out initialStory) != "applied")
                throw new ScenarioException($"Cannot apply story entry '{entry.Id}'.");
        }
        if (restoredDemoCampaign.PendingSensorReport != null && !_registry.Dialogues.Contains(SensorReportDialogueId))
            throw new ScenarioException("Sensor report not enabled for this scenario.");
        ValidateSensorDialogueSave(restoredDemoCampaign, scenario with { GameState = gs });
        if (restoredDemoCampaign.WorldEncounter is { Phase: WorldEncounterPhases.PendingBattle } &&
            (restoredDemoCampaign.PendingSensorReport is not null || gs.DialogueState?.ActiveDialogue is not null ||
             speed != SimulationSpeed.Speed0 || _registry.TacticalBattle.Catalog is null))
            throw new ScenarioException("Pending encounter requires paused, acknowledged, available battle content.");
        lock (_worldStateLock)
        {
            _scenarioContext = context;
            PlayerShipObjectId = gs.PlayerShipObjectId;
            _hasLoadedScenario = true;
            // Session-interaction state (§54) — never carried over from the previous
            // world, and never read from scenario/save data. Every New Game and Quick
            // Load starts with both null; the first snapshot of the new session reports
            // null for both.
            ActiveObjectId = null;
            SelectedObjectId = null;
            _clock.Reset(gs.GameTimeMs, speed, gs.MotionTimeMs, gs.MotionQuarterRemainder);
            _stationSecurityStop = null;
            _piratePauseClock = null;
            lock (_commandGate) _tacticalBattleRefusedCommands.Clear();
            _nextEngineCycleId = 0;
            _nextShipEventId = 0;
            _shipEvents.Clear();
            CollectLoadedEngineCycleIds(runtimeObjects);

            // Assign the masterSeed resolved above (before the object-building loop) —
            // not recomputed here, so this stays a pure assignment of the single value
            // already used to seed station generation.
            MasterSeed = resolvedMasterSeed;
            _auroraSystem = chapterSystem;
            _solarSystem = gs.SolarSystem;
            _clusterMap = clusterMap;
            _aiMap = gs.AiMap;
            _aiPlacementValidation = aiPlacementValidation;
            MasterSeedWasMissingOnLoad = resolvedMasterSeedWasMissingOnLoad;

            // Player Tokens (DB\Documentation\02-FirstRelease\Mechanics\Money.md): the starting balance
            // comes from the scenario's playerTokens — every shipped scenario sets 2000.
            // Null (a scenario/save predating the field) means 0 — plain default, never
            // randomized (unlike station Credits, which the docs explicitly call out as
            // RNG-generated).
            PlayerCredits = gs.PlayerTokens ?? 0;

            _objects.Clear();
            _objects.AddRange(runtimeObjects);
            RestoreCarrierState(gs);
            _demoCampaign = restoredDemoCampaign with { BattleResults = null };
            _frozenBattleResults = restoredBattleResults;
            _requireBattleResults = false;
            _lootOperations.Clear();
            InitializeCrewUpkeep(gs.GameTimeMs);
            _appliedMotionTimeMs = gs.MotionTimeMs;
            _processedWorldTimeMs = gs.GameTimeMs;
            _processedSimulationTimeMs = gs.MotionTimeMs;
            LoadDialogueState(gs.DialogueState, gs.MotionTimeMs);
            CommitStory(initialStory, "start", gs.MotionTimeMs);

            _economyTime = (gs.EconomyTime ?? new EconomyTimeData()) with
            {
                ActiveContracts = (gs.EconomyTime?.ActiveContracts ?? []).ToImmutableArray()
            };
            _stationDistrict = _economyTime.StationDistrict;
            _stationTravelReceipts.Clear();
            _stationTravelReceipts.UnionWith(_economyTime.TravelReceipts ?? []);
            _tradingMap = gs.TradingMap;
            _voyageState = restoredVoyage;
            _lastVoyageFuelSettlement = gs.LastVoyageFuelSettlement;
            CommitTradingContinuation(restoredTrading);
            _marketKnowledge = restoredKnowledge;
            _stationResourceFields = gs.StationResourceFields;
            _resourceAsteroids = resourceAsteroids;
            _neutralResourceImages = neutralResourceImages;
            _arrivalStop = null;
            _stepPace = SimulationSpeed.Speed0;
            _worldRevision++;
            _flight = gs.Flight ?? RestorePass();
            RestoreLegacyPort(gs.MotionTimeMs);
            RestoreCommandJournal(gs);
            RestoreResourceSurveyCommandIds();
            RestorePendingEncounterBattle();
            SetTacticalBattleCommandBlock(CombatOrLootOpen);
            if (LootOpen) _clock.Reset(gs.GameTimeMs, SimulationSpeed.Speed0, gs.MotionTimeMs, gs.MotionQuarterRemainder);
        }
    }

    /// <summary>
    /// Materializes a requested seeded trading map before runtime construction, or passes a
    /// materialized save map through unchanged. All work is staged in the returned
    /// <see cref="GameStateData"/> so a rejected graph, geometry, or generated station never
    /// mutates the currently loaded world.
    /// </summary>
    private GameStateData MaterializeOrRestoreTradingMap(
        ScenarioFile scenario,
        GameStateData normalizedState,
        bool isSave,
        ulong masterSeed)
    {
        if (normalizedState.TradingMap is { } savedMap)
        {
            TradingMapGeometryGenerator.ValidateMaterialized(
                savedMap, ScenarioGroupPlacement.InitialGeometry(normalizedState).SpaceObjects
                    // Moving ships may legitimately approach any station after generation.
                    // Startup clearance is not a constraint on their saved flight position.
                    .Where(o => (!isSave && scenario.SaveFormatVersion == 0 && normalizedState.SolarSystem is null) ||
                        (o.ObjectType is not (SpaceObjectType.PlayerShip or SpaceObjectType.NpcShip) && o.PersistenceType != "Temporary"))
                    .ToArray(), masterSeed, _registry, normalizedState.SolarSystem, normalizedState.ClusterMap);
            return normalizedState;
        }

        if (normalizedState.TradingMapGeneration is not { } request)
            return normalizedState;

        if (isSave || scenario.SaveFormatVersion != 0)
            throw new ScenarioException("tradingMapGeneration is only valid while starting a New Game.");

        var graph = TradingGraphGenerator.Generate(request, masterSeed, _registry);
        var geometry = TradingMapGeometryGenerator.Generate(graph, normalizedState.SpaceObjects, masterSeed);
        var mapState = geometry.State with
        {
            RngStreams = geometry.State.RngStreams.OrderBy(stream => stream.Name, StringComparer.Ordinal).ToArray(),
        };
        var generatedStations = geometry.Stations.ToDictionary(
            station => station.ObjectId,
            StringComparer.Ordinal);
        var materializedObjects = new List<SpaceObjectData>(
            normalizedState.SpaceObjects.Count + geometry.Stations.Count - 1);

        foreach (var obj in normalizedState.SpaceObjects)
        {
            if (generatedStations.TryGetValue(obj.ObjectId, out var generatedStation))
                materializedObjects.Add(generatedStation);
            else
                materializedObjects.Add(obj);
        }

        foreach (var station in geometry.Stations)
            if (!normalizedState.SpaceObjects.Any(obj => string.Equals(obj.ObjectId, station.ObjectId, StringComparison.Ordinal)))
                materializedObjects.Add(station);

        return normalizedState with
        {
            SpaceObjects = materializedObjects,
            TradingMapGeneration = null,
            TradingMap = mapState,
        };
    }

    private static ulong GenerateRandomMasterSeed()
    {
        Span<byte> bytes = stackalloc byte[8];
        System.Security.Cryptography.RandomNumberGenerator.Fill(bytes);
        return BitConverter.ToUInt64(bytes);
    }

    /// <summary>Add a test object (legacy — prefer LoadScenario for production).</summary>
    public void AddTestObject(ObjectMotionSnapshot initial)
    {
        _objects.Add(new SpaceObjectRuntime(initial, "Test", 0, ImmutableArray<InstalledModuleRuntime>.Empty));
    }

    /// <summary>Wake the snapshot producer, coalescing requests that precede its next capture.</summary>
    public void RequestSnapshot()
    {
        lock (_worldStateLock)
        {
            if (_snapshotRequested.CurrentCount == 0) _snapshotRequested.Release();
        }
    }

    public async IAsyncEnumerable<AuthoritativeSnapshot> RunAsync(
        [EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        // Discard time while the application/loop was stopped. Object baselines
        // already come from LoadScenario and must survive pre-loop time commands.
        lock (_worldStateLock) _clock.ResetRealBaseline();
        // Yield the initial snapshot immediately (before any delay).
        // Capture atomically — no time has passed, so we read without advancing.
        yield return CaptureSnapshot(advanceClock: false);

        while (!cancellationToken.IsCancellationRequested && !_disposed)
        {
            await _snapshotRequested.WaitAsync(SnapshotIntervalMs, cancellationToken).ConfigureAwait(false);

            yield return CaptureSnapshot(advanceClock: true);
        }
    }

    public AuthoritativeSnapshot CaptureSnapshot(bool advanceClock = false)
    {
        // Clock capture and world advancement share the same session lock. A pause
        // or explicit time command cannot overtake a previously captured clock value.
        lock (_worldStateLock)
            return BuildSnapshot(advanceClock && !_pointFrozen ? _clock.UpdateAndCapture() : _clock.Capture());
    }

    private AuthoritativeSnapshot BuildSnapshot(SimulationClockState clockState)
    {
        lock (_worldStateLock)
        {
            long gameTimeMs = clockState.MotionTimeMs;
            long? storyRevision = _scenarioContext?.Revision;
            bool dialogueWasActive = _dialogue.Active is not null;

            // Gating this on the CURRENT speed (rather than always calling it) is wrong: the
            // snapshot loop yields once per real second regardless of speed, so the first
            // snapshot built right after a pause can carry a gameTimeMs that already includes
            // a running period from before the pause took effect (SimulationClock.SetSpeed
            // correctly accumulates that time before switching). Skipping cycle completion for
            // that snapshot leaves turn-cycle steps that are genuinely due un-applied — the
            // object's stored Direction goes stale, TurnStepRemainingMs's Math.Max(1, ...)
            // clamp silently hides how overdue it is, and the NEXT running snapshot's
            // completion loop then catches up several steps at once, visible as an unexplained
            // snap. Completion is itself correctly gated on gameTimeMs progression already (its
            // loop condition no-ops when no time has passed), so no external speed check is
            // needed here.
            AdvanceWorldTo(clockState.GameTimeMs, gameTimeMs, clockState.MotionQuarterRemainder, clockState.Speed);
            if ((_auroraStop ?? _piratePauseClock ?? _arrivalStop) is { } pirateStop) { clockState = pirateStop; gameTimeMs = pirateStop.MotionTimeMs; }
            if (_stationSecurityStop is { } stopped)
            {
                clockState = stopped;
                gameTimeMs = stopped.MotionTimeMs;
            }
            ApplyPendingCommands(gameTimeMs);
            if (IsStoppedByStationSecurity)
                RejectCommandsAfterStationSecurityStop(gameTimeMs);
            else
            {
                ApplyPendingDialogueCommands(gameTimeMs);
                ReconcileVoyageAfterDialogue();
                ResolvePermit();
                SynchronizeOrbitalBindings(_objects, gameTimeMs);
                UpdateStationSecurity(gameTimeMs);
                // A stop raised by this late pass publishes its own clock, exactly as the next
                // snapshot will, instead of the earlier capture.
                if (_stationSecurityStop is { } lateStop)
                {
                    ApplyStationSecurityStop();
                    clockState = lateStop;
                    gameTimeMs = lateStop.MotionTimeMs;
                }
                ValidateResourceSurveys(gameTimeMs, _ => _processedWorldTimeMs);
            }
            // Re-validate on every snapshot (not only when the client reports new
            // interaction state): if the selected/active object disappeared from the
            // world, the property and every subsequent snapshot must reflect that
            // immediately (§54 "Жизненный цикл объекта").
            TickDemoCampaign(clockState.GameTimeMs);
            ActiveObjectId = NormalizeObjectId(ActiveObjectId);
            SelectedObjectId = NormalizeObjectId(SelectedObjectId);

            var objects = ImmutableArray.CreateBuilder<ObjectMotionSnapshot>();
            foreach (var obj in _objects)
            {
                long elapsed = gameTimeMs - obj.StartGameTimeMs;
                var cycleMotion = GetActiveEngineCycleMotion(obj, gameTimeMs);
                // Project ordinary objects straight into the outgoing DTO: avoid
                // allocating a full intermediate motion snapshot for every asteroid.
                double x = 0, y = 0;
                bool linear = obj.InitialMotion.SpeedHoldAccelerationKmS2 is null && obj.InitialMotion.TurnHoldRateDegPerSec is null &&
                    cycleMotion.ApproachRoute is null && _motion is LinearMotionPredictor &&
                    LinearMotionPredictor.TryPredictLinearPosition(obj.InitialMotion, elapsed, out x, out y);
                var motion = linear ? obj.InitialMotion : PredictMotion(obj, elapsed);
                // Render projection: the client may only see factual data
                // (type, relation, name) for objects the player knows about.
                // The player ship is always known — protects legacy saves
                // without isKnown. Unknown objects get the sentinel render type
                // and null factual fields.
                bool known = obj.IsKnown || obj.InitialMotion.ObjectId == PlayerShipObjectId;
                bool mapKnown = known || _solarSystem is not null;
                bool isPlayerShipRow = obj.InitialMotion.ObjectId == PlayerShipObjectId;
                bool isKnownStation = known && obj.ObjectType == SpaceObjectType.Station;
                _resourceAsteroids.TryGetValue(obj.InitialMotion.ObjectId, out var resourceAsteroid);
                var dockOperator = isKnownStation && !obj.StationCrew.IsDefaultOrEmpty
                    ? obj.StationCrew.FirstOrDefault(c => c.Role == StationCrewRoles.DockOperator)
                    : null;
                objects.Add(motion with
                {
                    X = linear ? x : motion.X,
                    Y = linear ? y : motion.Y,
                    TurnHoldRateDegPerSec = isPlayerShipRow ? motion.TurnHoldRateDegPerSec : null,
                    SpeedHoldAccelerationKmS2 = isPlayerShipRow ? motion.SpeedHoldAccelerationKmS2 : null,
                    SpeedHoldLatched = isPlayerShipRow && motion.SpeedHoldLatched,
                    ActiveEngineCommandType = isPlayerShipRow && motion.TurnHoldRateDegPerSec is not null ? ShipEngineCommandTypes.TurnHold : isPlayerShipRow && motion.SpeedHoldAccelerationKmS2 is not null ? ShipEngineCommandTypes.SpeedHold : cycleMotion.CommandType,
                    EngineManeuver = known ? ProjectEngineManeuver(obj, gameTimeMs) : null,
                    TurnStepDegrees = cycleMotion.TurnStepDegrees,
                    TurnStepRemainingMs = cycleMotion.TurnStepRemainingMs,
                    TurnStepIntervalMs = cycleMotion.TurnStepIntervalMs,
                    NavigationTargetX = cycleMotion.NavigationTargetX,
                    NavigationTargetY = cycleMotion.NavigationTargetY,
                    NavigationAngularInertiaDegPerSec = cycleMotion.NavigationAngularInertiaDegPerSec,
                    NavigationLockedCourseDegrees = cycleMotion.NavigationLockedCourseDegrees,
                    NavigationPhase = cycleMotion.NavigationPhase,
                    NavigationEscapeCourseDegrees = cycleMotion.NavigationEscapeCourseDegrees,
                    NavigationRequiredDepartureDistance = cycleMotion.NavigationRequiredDepartureDistance,
                    NavigationTargetSpeedKmS = cycleMotion.NavigationTargetSpeedKmS,
                    NavigationTargetDirectionDegrees = cycleMotion.NavigationTargetDirectionDegrees,
                    NavigationApproachTrailDistanceWorldUnits = cycleMotion.NavigationApproachTrailDistanceWorldUnits,
                    ApproachRoute = cycleMotion.ApproachRoute,
                    NavigationTargetObjectId = isPlayerShipRow ? obj.Modules
                        .FirstOrDefault(m => m.ActiveCycle?.CommandType == NavigationComputerCommandTypes.Approach)?.ActiveCycle?.TargetObjectId : null,
                    IsMapOnly = mapKnown && !known,
                    ObjectType = mapKnown ? obj.ObjectType : null,
                    RenderObjectType = mapKnown ? obj.ObjectType : SpaceObjectType.UnknownSpaceObject,
                    RelationToPlayer = known ? GetRelationToPlayer(obj) : null,
                    DisplayName = mapKnown && resourceAsteroid is null ? obj.Name : null,
                    Image = !known ? null : resourceAsteroid is { CompositionKnown: false }
                        ? _neutralResourceImages[obj.InitialMotion.ObjectId] : obj.Image,
                    Survey = ProjectResourceSurvey(obj, resourceAsteroid, gameTimeMs),
                    MaxSpeedKmS = GetMaxSpeedKmS(obj),
                    IsDocked = obj.IsDocked,
                    DockedStationObjectId = obj.DockedStationObjectId,
                    CaptainDisplayName = known ? obj.CaptainDisplayName : null,
                    CaptainPortraitImage = known ? obj.CaptainPortraitImage : null,
                    DockOperatorDisplayName = dockOperator?.DisplayName,
                    DockOperatorPortraitImage = dockOperator?.PortraitImage,
                    DockingRangeKm = isKnownStation ? StationDockingRangeKm(obj) : null,
                    IsDestroyed = obj.IsDestroyed,
                    ModuleHealth = known && isPlayerShipRow &&
                        obj.ObjectType is (SpaceObjectType.PlayerShip or SpaceObjectType.NpcShip)
                        ? obj.Modules.Select(m =>
                        {
                            var type = _registry.ModuleTypes.GetDefinition(m.ModuleTypeIndex);
                            return new ModuleHealthSnapshot(m.ModuleId, type.DisplayName,
                                m.StructurePoints, type.StructurePointsMax, m.Destroyed);
                        }).ToImmutableArray()
                        : ImmutableArray<ModuleHealthSnapshot>.Empty
                });
            }

            SolarSystemMapSnapshot? map = _solarSystem;
            AuroraSurvey? survey = null;
            if (_auroraSystem != null && _demoCampaign.Knowledge is { } knowledge)
            {
                (map, survey) = _auroraSystem.Project(knowledge, objects, gameTimeMs);
                if (_demoCampaign.ChapterComplete != null)
                {
                    var site = _auroraSystem.Wrecks;
                    objects.Add(new(site.Id, site.X, site.Y, 0, 0, ObjectType: "WreckField", RenderObjectType: "WreckField", DisplayName: "17b"));
                }
            }

            // Drain results of commands processed since the previous snapshot.
            // Results accumulated by ApplyPendingCommands from CaptureSaveStateCore
            // are published by this next BuildSnapshot — correct: the command was
            // processed "since the previous snapshot".
            // Deduplicate by CommandId: keep only the last (final) disposition.
            // Both BuildSnapshot and CaptureSaveStateCore call ApplyPendingCommands,
            // so a command processed twice in one drain window produces two entries
            // — the last one is authoritative (e.g. Deferred then Executed).
            var commandResults = _commandResults
                .GroupBy(r => r.CommandId)
                .Select(g => g.Last())
                .ToImmutableArray();
            _commandResults.Clear();

            // Drain ship events — no deduplication needed: each event has a
            // unique EventId and is recorded exactly once.
            var shipEvents = _shipEvents.ToImmutableArray();
            _shipEvents.Clear();

            var installedModules = BuildInstalledModuleProjection(gameTimeMs);

            var snapshot = new AuthoritativeSnapshot(
                SnapshotSequence: _nextSequence++,
                GameTimeMs: clockState.GameTimeMs,
                CurrentSpeed: _dialogue.Active is not null ? SimulationSpeed.Speed0 : dialogueWasActive || storyRevision != _scenarioContext?.Revision ? _clock.Speed : clockState.Speed,
                Objects: objects.ToImmutable(),
                PlayerShipObjectId: PlayerShipObjectId,
                CommandResults: commandResults,
                Flight: ProjectFlight(),
                FlightFuel: ProjectFlightFuel(),
                WorldRevision: _worldRevision,
                ShipEvents: shipEvents,
                InstalledModules: installedModules,
                CarrierOperations: BuildCarrierOperationsProjection(),
                DemoCampaign: BuildDemoCampaignProjection(survey),
                ActiveObjectId: ActiveObjectId,
                SelectedObjectId: SelectedObjectId,
                PlayerCredits: PlayerCredits,
                DockedStationTrade: BuildDockedStationTradeProjection(),
                PlayerCrewCount: ResolvePlayerCrewCount(),
                ActiveDialogue: BuildDialogueSnapshot(gameTimeMs),
                DialogueEvents: _dialogue.Events.ToImmutableArray(),
                PlayerCharacter: _dialogue.Progress.PlayerCharacter,
                Quests: _dialogue.Progress.Quests.Values.OrderBy(q => q.QuestId, StringComparer.Ordinal).ToImmutableArray(),
                CurrentStationDistrict: _stationDistrict,
                PortFees: BuildPortFeeSnapshot(), MissingRations: _economyTime.MissingRations,
                ActiveContracts: (_economyTime.ActiveContracts ?? []).ToImmutableArray(),
                RouteArrivalGameTimeMs: _economyTime.RouteArrivalGameTimeMs, SimulationTimeMs: gameTimeMs,
                Voyage: BuildVoyageSnapshot(),
                SolarSystemMap: map,
                TradingRoutes: BuildTradingRouteProjection(clockState.GameTimeMs),
                LastVoyageFuelSettlement: _lastVoyageFuelSettlement,
                VoyageFinances: BuildVoyageFinanceProjection(),
                StationMarketKnowledge: BuildStationMarketKnowledgeProjection(clockState.GameTimeMs), ClusterMap: _clusterMap, AiMap: _aiMap,
                DebugTuning: CaptureDebugTuning(),
                IsTacticalBattleActive: _tacticalBattleSession is not null)
            { Scenario = _scenarioContext?.View, RescueShuttle = BuildRescueProjection() };
            return snapshot;
        }
    }

    /// <summary>
    /// Number of crew members aboard the player ship (story-20260901-112254). 0 when there is
    /// no player ship or it carries no crew — mirrors <see cref="BuildDockedStationTradeProjection"/>'s
    /// "no player ship" guard.
    /// </summary>
    private int ResolvePlayerCrewCount()
    {
        if (string.IsNullOrWhiteSpace(PlayerShipObjectId))
            return 0;

        var ship = _objects.FirstOrDefault(o => o.InitialMotion.ObjectId == PlayerShipObjectId);
        return ship is null || ship.Crew.IsDefaultOrEmpty ? 0 : ship.Crew.Length;
    }

    /// <summary>
    /// Build the docked station's tradeable inventory projection (DB\Documentation\02-FirstRelease\
    /// Mechanics\{Money,StationInventory,Trading}.md), story-20260822-193700 Batch 4.
    /// Non-null only while the player ship is actually docked to a station.
    /// The station's raw <see cref="SpaceObjectRuntime.Credits"/> balance is never
    /// serialized here — only the derived <see cref="StationInventoryItemSnapshot.
    /// MaxSellableQuantity"/> (see CP-1 in the story), so the client never learns the
    /// station's hidden balance.
    /// </summary>
    private StationTradeSnapshot? BuildDockedStationTradeProjection()
    {
        if (_voyageState is { Phase: not VoyagePhases.Docked })
            return null;
        if (string.IsNullOrWhiteSpace(PlayerShipObjectId))
            return null;

        var ship = _objects.FirstOrDefault(o => o.InitialMotion.ObjectId == PlayerShipObjectId);
        if (ship is null || !ship.IsDocked || ship.DockedStationObjectId is null)
            return null;

        var station = _objects.FirstOrDefault(o => o.InitialMotion.ObjectId == ship.DockedStationObjectId);
        if (station is null || IsAiBase(station.InitialMotion.ObjectId) || station.Inventory.IsDefaultOrEmpty)
            return null;

        return BuildStationTradeProjection(station);
    }

    // Read-only diagnostic projection reuses the authoritative market owner. It neither docks
    // the player nor exposes hidden station budgets through a production Contracts API.
    internal ImmutableArray<(StationTradeSnapshot Market, long Budget, long MaximumBudget)> CaptureMarketDiagnosticsForTests()
    {
        lock (_worldStateLock)
        {
            return _objects.Where(o => o.ObjectType == SpaceObjectType.Station && o.MarketProfileId is not null)
                .OrderBy(o => o.InitialMotion.ObjectId, StringComparer.Ordinal)
                .Select(o => (BuildStationTradeProjection(o), o.MarketBudgetCredits ?? 0,
                    MarketProfileOf(o) is { Economy: not null } profile ? MarketMaxBudget(profile, o.StationSize) : o.Credits))
                .ToImmutableArray();
        }
    }

    private StationTradeSnapshot BuildStationTradeProjection(SpaceObjectRuntime station)
    {
        bool bounded = TryGetMarket(station, out var marketProfile, out var marketEconomy);
        var items = ImmutableArray.CreateBuilder<StationInventoryItemSnapshot>(station.Inventory.Length);
        foreach (var item in station.Inventory)
        {
            var itemType = _registry.ItemTypes.GetDefinition(item.ItemTypeIndex);
            // Story-20260825-084409 Batch 2 (U5/U7/U8): station-size factor (by category and
            // ConsumedResource status) plus any applicable station-event factors. Legacy
            // station.PriceCoefficient still never participates in this formula (§59).
            var factors = ResolveStationPriceFactors(station, item.ItemTypeIndex, itemType);
            long unitPrice = StationPricing.ComputeUnitPriceCredits(itemType.BasePriceCredits ?? 0, factors);
            // A bounded market buys out of its trading budget and only up to its free storage;
            // an unconfigured one keeps spending the whole hidden Credits balance as before.
            long purse = bounded ? station.MarketBudgetCredits ?? 0 : station.Credits;
            long rawMaxSellable = unitPrice > 0 ? purse / unitPrice : 0;
            // Selling is fully per-unit (DB/Documentation/02-FirstRelease/Screens/Trade.md, "UI-решение:
            // панель действия" — this supersedes the former §59/U9 sell-package-size rule) —
            // MaxSellableQuantity is the raw affordable quantity, no package flooring.
            long maxSellable = rawMaxSellable;

            long? targetStock = null;
            long? maxStock = null;
            long? freeCapacity = null;
            StationMarketStockState? stockState = null;
            if (bounded && itemType.StorageKind == ItemStorageKind.Cargo &&
                TryMarketLimits(marketProfile, marketEconomy, station.StationSize, itemType.TypeId, out var limits))
            {
                targetStock = limits.Target;
                maxStock = limits.MaxStock;
                freeCapacity = Math.Max(0, limits.MaxStock - item.StockQuantity);
                stockState = MarketBand(item.StockQuantity, limits.Target, marketEconomy);
                maxSellable = Math.Min(maxSellable, freeCapacity.Value);
            }

            items.Add(new StationInventoryItemSnapshot(
                ItemTypeId: itemType.TypeId,
                StockQuantity: item.StockQuantity,
                UnitPriceCredits: unitPrice,
                MaxSellableQuantity: maxSellable,
                Category: ToTradeItemCategory(itemType.Category),
                UnitMassKg: itemType.UnitMassKg,
                TargetStock: targetStock,
                MaxStock: maxStock,
                FreeStockCapacity: freeCapacity,
                StockState: stockState));
        }

        // Only a profile market publishes its revision; a profile-less one keeps it internal (D-U2).
        return new StationTradeSnapshot(station.InitialMotion.ObjectId, items.MoveToImmutable(),
            station.MarketProfileId is null ? null : station.MarketRevision, BuildActiveEventProjection(station, _processedWorldTimeMs));
    }

    /// <summary>
    /// Build a minimal UI projection of installed modules for the player ship.
    /// The full list (including modules with empty CommandTypeIds) is returned —
    /// the Commands Panel performs its own data-driven filtering.
    /// Returns empty when there is no player ship or no module type registry.
    /// </summary>
    private ImmutableArray<InstalledModuleSnapshot> BuildInstalledModuleProjection(long motionTimeMs)
    {
        if (string.IsNullOrWhiteSpace(PlayerShipObjectId))
            return ImmutableArray<InstalledModuleSnapshot>.Empty;

        var ship = _objects.FirstOrDefault(o => o.InitialMotion.ObjectId == PlayerShipObjectId);
        if (ship == null || ship.Modules.IsEmpty)
            return ImmutableArray<InstalledModuleSnapshot>.Empty;

        if (_registry.ModuleTypes.Count == 0)
            return ImmutableArray<InstalledModuleSnapshot>.Empty;

        var builder = ImmutableArray.CreateBuilder<InstalledModuleSnapshot>(ship.Modules.Length);
        for (int i = 0; i < ship.Modules.Length; i++)
        {
            var module = ship.Modules[i];
            var moduleType = _registry.ModuleTypes.GetDefinition(module.ModuleTypeIndex);
            builder.Add(new InstalledModuleSnapshot(
                ModuleId: module.ModuleId,
                ModuleTypeId: moduleType.TypeId,
                DisplayName: moduleType.DisplayName,
                Position: i,
                CommandTypeIds: moduleType.CommandTypeIds,
                PowerState: module.PowerState,
                OperationalState: module.OperationalState,
                StructurePoints: module.StructurePoints,
                ActiveCommandType: ResourceSurveyModuleCommand(ship.InitialMotion.ObjectId, module.ModuleId)
                    ?? module.ActiveCycle?.CommandType,
                FuelAmountKg: moduleType.FuelCapacityKg is > 0 ? module.FuelAmountKg : null,
                FuelCapacityKg: moduleType.FuelCapacityKg is > 0 ? moduleType.FuelCapacityKg : null,
                Commands: BuildModuleCommands(moduleType.CommandTypeIds),
                Cargo: BuildCargoProjection(module.Cargo),
                AvailableCapacityKg: module.AvailableCapacityKg,
                CabinesCount: moduleType.CabinesCount,
                CargoCapacityKg: moduleType.CargoCapacityKg,
                StructureCurrent: module.StructurePoints,
                StructureMax: moduleType.StructurePointsMax,
                IsDestroyed: module.Destroyed,
                EngineMotion: IsEngineCategory(moduleType) && moduleType.MaxSpeedMps is { } maxSpeed &&
                    moduleType.LinearInertiaMps2 is { } acceleration && moduleType.AngularInertiaDegPerSec is { } turnRate
                    ? new(maxSpeed / 1000.0, acceleration / 1000.0, turnRate) : null));
        }

        return builder.MoveToImmutable();
    }

    /// <summary>
    /// Project a module's cargo stacks (item type index -> item type id) for the
    /// <see cref="InstalledModuleSnapshot.Cargo"/> field (story-20260822-193700 Batch 4).
    /// Empty for modules that carry no cargo — mirrors the module.Cargo shape as-is,
    /// no cross-module aggregation (that's a Client concern).
    /// </summary>
    private ImmutableArray<CargoStackSnapshot> BuildCargoProjection(ImmutableArray<CargoStackRuntime> cargo)
    {
        if (cargo.IsDefaultOrEmpty)
            return ImmutableArray<CargoStackSnapshot>.Empty;

        var builder = ImmutableArray.CreateBuilder<CargoStackSnapshot>(cargo.Length);
        foreach (var stack in cargo)
            builder.Add(new CargoStackSnapshot(_registry.ItemTypes.GetDefinition(stack.ItemTypeIndex).TypeId, stack.Quantity));

        return builder.MoveToImmutable();
    }

    /// <summary>
    /// Sum of a module's cargo mass in kg: <c>sum(stack.quantity * item.unitMassKg)</c> over all
    /// cargo stacks. Shared by the Buy-command capacity validation and the
    /// <see cref="InstalledModuleSnapshot.AvailableCapacityKg"/> projection so both use the exact
    /// same authoritative mass computation.
    /// </summary>
    private long ComputeCargoMassKg(ImmutableArray<CargoStackRuntime> cargo)
    {
        long cargoMassKg = 0;
        foreach (var stack in cargo)
            cargoMassKg = checked(cargoMassKg + checked(stack.Quantity * _registry.ItemTypes.GetDefinition(stack.ItemTypeIndex).UnitMassKg));

        return cargoMassKg;
    }

    /// <summary>
    /// Authoritative <see cref="InstalledModuleRuntime.AvailableCapacityKg"/> value for a module,
    /// given its type and current cargo: <c>cargoCapacityKg - ComputeCargoMassKg(cargo)</c>, or
    /// null for modules without CargoCapacityKg. Called once at module creation
    /// (<see cref="BuildRuntimeModules"/>) and again whenever a module's Cargo is mutated
    /// (trade.buy / trade.sell in <see cref="TryStartTradeCommand"/>) so the stored value stays
    /// authoritative runtime state rather than being recomputed at snapshot time.
    /// </summary>
    private long? ComputeAvailableCapacityKg(ModuleTypeDefinition moduleType, ImmutableArray<CargoStackRuntime> cargo) =>
        moduleType.CargoCapacityKg is > 0 ? moduleType.CargoCapacityKg.Value - ComputeCargoMassKg(cargo) : null;

    /// <summary>
    /// Per-module command metadata (display name + target requirement) for the
    /// Commands Panel UI. One entry per CommandTypeId, in declaration order, filled
    /// from the command definitions registry. Every commandTypeId is guaranteed to
    /// resolve: GameDataRegistry.Create rejects module types that reference an
    /// unknown command definition.
    /// </summary>
    private ImmutableArray<ModuleCommandSnapshot> BuildModuleCommands(ImmutableArray<string> commandTypeIds)
    {
        if (commandTypeIds.IsDefaultOrEmpty)
            return ImmutableArray<ModuleCommandSnapshot>.Empty;

        var builder = ImmutableArray.CreateBuilder<ModuleCommandSnapshot>(commandTypeIds.Length);
        foreach (string commandTypeId in commandTypeIds)
        {
            var commandDef = _registry.CommandDefinitions.GetDefinition(
                _registry.CommandDefinitions.GetIndex(commandTypeId));
            builder.Add(new ModuleCommandSnapshot(commandTypeId, commandDef.DisplayName, commandDef.Target));
        }

        return builder.MoveToImmutable();
    }

    /// <summary>
    /// Take a thread-safe, consistent snapshot of the full authoritative world state
    /// (all objects, all modules including ActiveCycle/PowerState/OperationalState/
    /// StructurePoints/Cargo, IsKnown) as a save-file-shaped ScenarioFile.
    /// Safe to call concurrently with the background 1 Hz simulation loop — both
    /// share <see cref="_worldStateLock"/>. Camera/zoom/focus are client-side only
    /// and are never captured here (Focus is always null in the result).
    /// </summary>
    public ScenarioFile CaptureSaveState()
    {
        lock (_worldStateLock)
        {
            return CaptureSaveStateCore(_clock.Capture());
        }
    }

    /// <summary>Test seam: capture save state at an explicit (gameTimeMs, speed) instead of the real clock — mirrors CaptureSnapshotForTests.</summary>
    internal ScenarioFile CaptureSaveStateForTests(long gameTimeMs, SimulationSpeed speed, long? simulationTimeMs = null, int quarters = 0)
    {
        lock (_worldStateLock)
        {
            return CaptureSaveStateCore(new SimulationClockState(gameTimeMs, speed, simulationTimeMs, quarters));
        }
    }

    private ScenarioFile CaptureSaveStateCore(SimulationClockState clockState)
    {
        ThrowIfTacticalBattleActive();
        ThrowIfLootOperationsActive();
        ThrowIfStoppedByStationSecurity();
        long gameTimeMs = clockState.MotionTimeMs;
        long? storyRevision = _scenarioContext?.Revision;
        bool dialogueWasActive = _dialogue.Active is not null;

        // Bring ActiveCycle/position/direction fully up to date for gameTimeMs before
        // capturing — otherwise a cycle that has already logically completed (but whose
        // completion hasn't been applied yet because the 1 Hz BuildSnapshot loop hasn't
        // ticked since) would be captured stale. Idempotent: a cycle already caught up to
        // gameTimeMs is a no-op here (same guard BuildSnapshot relies on).
        AdvanceWorldTo(clockState.GameTimeMs, gameTimeMs, clockState.MotionQuarterRemainder, clockState.Speed);
        if ((_auroraStop ?? _piratePauseClock ?? _arrivalStop) is { } pirateStop) { clockState = pirateStop; gameTimeMs = pirateStop.MotionTimeMs; }
        ThrowIfStoppedByStationSecurity();

        // Mirror BuildSnapshot's other half: a command the player sent in the narrow
        // window between the last 1 Hz tick and this save (e.g. F5 pressed right after
        // clicking a command button) is still sitting in _pendingCommands otherwise —
        // captured nowhere, and lost outright once the old session is disposed on F9.
        // Applying it here, in the same order BuildSnapshot uses (cycles, then commands),
        // makes "continue after F9" match "continue without saving" for this case too.
        ApplyPendingCommands(gameTimeMs);
        ApplyPendingDialogueCommands(gameTimeMs);
        ReconcileVoyageAfterDialogue();
        ResolvePermit();
        SynchronizeOrbitalBindings(_objects, gameTimeMs);
        UpdateStationSecurity(gameTimeMs);
        // A deadline armed by the commands above can destroy the ship here: never write that world.
        ThrowIfStoppedByStationSecurity();
        ValidateResourceSurveys(gameTimeMs, _ => _processedWorldTimeMs);

        TickDemoCampaign(clockState.GameTimeMs);

        var spaceObjects = new List<SpaceObjectData>(_objects.Count);
        foreach (var obj in _objects)
        {
            long elapsed = gameTimeMs - obj.StartGameTimeMs;
            var motion = PredictMotion(obj, elapsed);
            bool isStation = obj.ObjectType == SpaceObjectType.Station;
            bool isPlayerShip = obj.ObjectType == SpaceObjectType.PlayerShip;
            bool isShip = isPlayerShip || obj.ObjectType == SpaceObjectType.NpcShip;

            spaceObjects.Add(new SpaceObjectData(
                ObjectId: obj.InitialMotion.ObjectId,
                ObjectType: obj.ObjectType,
                PersistenceType: obj.PersistenceType,
                Name: obj.Name,
                PositionX: motion.X,
                PositionY: motion.Y,
                SpeedMps: motion.SpeedKmS * 1000.0,
                DirectionDegrees: motion.Direction,
                MovementType: motion.Orbit is not null ? "Orbital" : motion.SpeedKmS > 0 ? "Linear" : "Stationary",
                MassKg: obj.MassKg,
                CompositionType: obj.CompositionType,
                Modules: BuildSaveModules(obj),
                IsKnown: obj.IsKnown,
                Image: obj.Image,
                HullLayout: obj.HullLayout,
                IsDocked: obj.IsDocked,
                DockedStationObjectId: obj.DockedStationObjectId,
                Credits: isStation ? obj.Credits : null,
                PriceCoefficient: isStation ? obj.PriceCoefficient : null,
                Inventory: isStation && !obj.Inventory.IsDefaultOrEmpty
                    ? obj.Inventory.Select(BuildSaveInventoryItem).ToList()
                    : null,
                ExplicitInventoryItemTypeIds: isStation && obj.ExplicitInventoryItemTypeIds is { Count: > 0 }
                    ? obj.ExplicitInventoryItemTypeIds.Order(StringComparer.Ordinal).ToArray()
                    : null,
                StationSize: isStation ? obj.StationSize.ToString() : null,
                ProducingModules: isStation && !obj.ProducingModules.IsDefaultOrEmpty
                    ? obj.ProducingModules.Select(BuildSaveProducingModule).ToList()
                    : null,
                Events: isStation && !obj.Events.IsDefaultOrEmpty
                    ? obj.Events.Select(BuildSaveEvent).ToList()
                    : null,
                Crew: isShip && !obj.Crew.IsDefaultOrEmpty
                    ? obj.Crew.Select(BuildSaveCrewMember).ToList()
                    : null,
                StationCrew: isStation && !obj.StationCrew.IsDefaultOrEmpty
                    ? obj.StationCrew.Select(BuildSaveStationCrewMember).ToList()
                    : null,
                CaptainDisplayName: isShip ? obj.CaptainDisplayName : null,
                CaptainPortraitImage: isShip ? obj.CaptainPortraitImage : null,
                PortFeeCreditsPerDay: obj.PortFeeCreditsPerDay,
                SecurityZoneRadiusKm: obj.SecurityZoneRadiusKm,
                PiracyWarningGracePeriodMs: obj.PiracyWarningGracePeriodMs,
                IsDestroyed: obj.IsDestroyed, Passengers: obj.Passengers.IsDefault ? [] : obj.Passengers,
                FirstPortFeeGameTimeMs: obj.FirstPortFeeGameTimeMs,
                NextPortFeeDueGameTimeMs: obj.NextPortFeeDueGameTimeMs,
                PortFeeDebt: obj.PortFeeDebt,
                MarketProfileId: isStation ? obj.MarketProfileId : null,
                MarketProfileFingerprint: isStation ? obj.MarketProfileFingerprint : null,
                MarketBudgetCredits: isStation ? obj.MarketBudgetCredits : null,
                MarketRevision: isStation && obj.MarketProfileId is not null ? obj.MarketRevision : null,
                RelationToPlayer: obj.RelationToPlayer,
                ShipClassId: obj.ShipClassId,
                RescueFuelUsedFraction: obj.RescueFuelUsedFraction, EmergencyRations: obj.EmergencyRations,
                CarrierState: isPlayerShip ? BuildCarrierStateData(obj) : null,
                Orbit: obj.IsDocked ? null : obj.InitialMotion.Orbit,
                WorldOffsetX: obj.IsDocked ? 0 : obj.InitialMotion.WorldOffsetX, WorldOffsetY: obj.IsDocked ? 0 : obj.InitialMotion.WorldOffsetY));
        }

        var gameState = new GameStateData(
            GameTimeMs: clockState.GameTimeMs,
            CurrentSpeed: (_dialogue.Active is not null ? SimulationSpeed.Speed0 : dialogueWasActive || storyRevision != _scenarioContext?.Revision ? _clock.Speed : clockState.Speed).ToString(),
            PlayerShipObjectId: PlayerShipObjectId ?? string.Empty,
            Focus: null, // camera/focus is client-side only — never saved (decision G.20)
            SpaceObjects: spaceObjects,
            MasterSeed: MasterSeed,
            PlayerTokens: PlayerCredits,
            DemoCampaign: CaptureDemoCampaignState(),
            DialogueState: _dialogue.Save(),
            CommandReceipts: CaptureCommandReceipts(),
            PendingCommands: CapturePendingCommands(),
            Flight: ProjectFlight(),
            EconomyTime: CaptureEconomyTime(), SimulationTimeMs: gameTimeMs, MotionQuarterRemainder: clockState.MotionQuarterRemainder,
            CatalogCompatibility: _registry.CatalogCompatibility,
            TradingMap: _tradingMap,
            StationResourceFields: _stationResourceFields,
            VoyageState: _voyageState,
            SolarSystem: _solarSystem, DebugTuning: CaptureDebugTuningOverlay(),
            MarketEventCatalogFingerprint: _registry.StationMarketEvents.Count > 0 ? _registry.StationMarketEventCatalogFingerprint : null,
            LastVoyageFuelSettlement: _lastVoyageFuelSettlement,
            MarketKnowledge: CaptureMarketKnowledge(clockState.GameTimeMs),
            VoyageLedgers: CaptureVoyageLedgers(),
            VoyageFuelSettlements: _voyageFuelSettlements.Values.OrderBy(v => v.VoyageId, StringComparer.Ordinal).ToArray(),
            EngineIdentityCounters: new(_nextEngineCycleId, _nextShipEventId), ClusterMap: _clusterMap, AiMap: _aiMap)
        { AuroraSystem = _auroraSystem };

        gameState = SaveMigration20.WorldOnly(gameState);
        return new ScenarioFile(
            Metadata: new ScenarioMetadata(ScenarioId: "quicksave", Name: "Quicksave"),
            GameState: gameState with
            {
                ScenarioContext = _scenarioContext,
                TradingEconomyContinuation = CaptureMarketContinuation(TradingEconomySaveMigration.ManifestFromPersistedFacts(gameState))
                with
                { DurableTerminalReceiptIds = _durableVoyageTerminalIds.Order(StringComparer.Ordinal).ToArray() }
            },
            SaveFormatVersion: SaveFormat.CurrentSaveFormatVersion);
    }

    private IReadOnlyList<ShipModuleData> BuildSaveModules(SpaceObjectRuntime obj)
    {
        if (obj.Modules.Length == 0)
            return Array.Empty<ShipModuleData>();

        var modules = new List<ShipModuleData>(obj.Modules.Length);
        foreach (var module in obj.Modules)
        {
            var moduleType = _registry.ModuleTypes.GetDefinition(module.ModuleTypeIndex);
            modules.Add(new ShipModuleData(
                ModuleId: module.ModuleId,
                ModuleTypeId: moduleType.TypeId,
                OccupiedCells: module.OccupiedCells
                    .Select(cell => new HullCellCoordinate(cell.X, cell.Y))
                    .ToArray(),
                StructurePoints: module.StructurePoints,
                PowerState: module.PowerState,
                OperationalState: module.OperationalState,
                ActiveCycle: module.ActiveCycle,
                Cargo: BuildSaveCargo(module),
                FuelAmountKg: moduleType.FuelCapacityKg is > 0 ? module.FuelAmountKg : null,
                LastTurnGameTimeMs: moduleType.AngularInertiaDegPerSec is > 0
                    ? module.LastTurnGameTimeMs
                    : null,
                OperatorCrewId: module.OperatorCrewId,
                FuelCostBasisCredits: moduleType.FuelCapacityKg is > 0 ? module.FuelCostBasisCredits : null,
                Destroyed: module.Destroyed));
        }

        return modules;
    }

    private IReadOnlyList<CargoStackData> BuildSaveCargo(InstalledModuleRuntime module)
    {
        if (module.Cargo.Length == 0)
            return Array.Empty<CargoStackData>();

        var cargo = new List<CargoStackData>(module.Cargo.Length);
        foreach (var stack in module.Cargo)
        {
            var itemType = _registry.ItemTypes.GetDefinition(stack.ItemTypeIndex);
            cargo.Add(new CargoStackData(ItemTypeId: itemType.TypeId, Quantity: stack.Quantity,
                CostBasisCredits: stack.Quantity == 0 ? 0 : stack.CostBasisCredits,
                AcquisitionSources: stack.Quantity == 0 ? ["bootstrap"] : stack.AcquisitionSources.IsDefaultOrEmpty
                    ? [CargoAcquisitionSources.LegacyUnknown] : stack.AcquisitionSources.ToArray(),
                ExpensedAmmoCredits: stack.ExpensedAmmoCredits));
        }

        return cargo;
    }

    private StationInventoryItemData BuildSaveInventoryItem(StationInventoryItemRuntime item)
    {
        var itemType = _registry.ItemTypes.GetDefinition(item.ItemTypeIndex);
        return new StationInventoryItemData(ItemTypeId: itemType.TypeId, Quantity: item.StockQuantity);
    }

    private StationProducingModuleData BuildSaveProducingModule(StationProducingModuleRuntime module)
    {
        var factoryType = _registry.FactoryTypes.GetDefinition(module.FactoryTypeIndex);
        // Pending output is written by stable item id, never by registry index, and omitted
        // entirely when the module has nothing waiting — so a save taken after a partial unload
        // reloads as exactly the remainder and never re-issues the output.
        var pendingOutput = module.PendingOutput.IsDefaultOrEmpty
            ? null
            : module.PendingOutput.Select(BuildSaveInventoryItem).ToList();
        return new StationProducingModuleData(
            ProducingModuleTypeId: factoryType.TypeId,
            Active: module.Active, NextProductionDueGameTimeMs: module.NextProductionDueGameTimeMs,
            PendingOutput: pendingOutput);
    }

    private StationEventData BuildSaveEvent(StationEventRuntime evt)
    {
        return new StationEventData(
            EventId: evt.EventId,
            DisplayName: evt.DisplayName,
            Description: evt.Description,
            StartedGameTimeMs: evt.StartedGameTimeMs,
            DurationMs: evt.DurationMs,
            PriceFactors: evt.PriceFactors.Select(BuildSaveEventPriceFactor).ToList(), DefinitionId: evt.DefinitionId,
            DisplayNameKey: evt.DisplayNameKey, DescriptionKey: evt.DescriptionKey, EffectSummaryKey: evt.EffectSummaryKey,
            ItemEffects: evt.ItemEffects.IsDefault ? null : evt.ItemEffects.ToArray(), RouteEffect: evt.RouteEffect,
            ActivationStockDeltaApplied: evt.ActivationStockDeltaApplied);
    }

    private StationEventPriceFactorData BuildSaveEventPriceFactor(StationEventPriceFactorRuntime factor)
    {
        string? itemTypeId = factor.ItemTypeIndex is { } index
            ? _registry.ItemTypes.GetDefinition(index).TypeId
            : null;

        return new StationEventPriceFactorData(
            Category: factor.Category?.ToString(),
            ItemTypeId: itemTypeId,
            Factor: factor.Factor);
    }

    private static ShipCrewMemberData BuildSaveCrewMember(CrewMemberRuntime member)
    {
        return new ShipCrewMemberData(member.Id, member.DisplayName,
            member.AccuracySkill, member.ManeuverabilitySkill,
            member.Gender, member.PortraitAssetId, member.Role, member.Initiative, member.SensorRangeBonusPercent,
            member.SalvageBonusPercentagePoints, member.DialogueDuty);
    }

    private static StationCrewMemberData BuildSaveStationCrewMember(StationCrewMemberRuntime member) =>
        new(member.Id, member.Role, member.DisplayName, member.PortraitImage);

    public void Dispose()
    {
        _disposed = true;
    }

    private ImmutableArray<InstalledModuleRuntime> BuildRuntimeModules(SpaceObjectData obj, int saveVersion)
    {
        if (obj.Modules is not { Count: > 0 })
            return ImmutableArray<InstalledModuleRuntime>.Empty;
        if (_registry.ModuleTypes.Count == 0)
        {
            throw new ScenarioException(
                "Scenario contains module instances, but this SimulationEngine has no type registry. " +
                "Create production engines with SimulationEngine.CreateFromSettingsFile(...).");
        }

        var modules = ImmutableArray.CreateBuilder<InstalledModuleRuntime>(obj.Modules.Count);
        var moduleIds = new HashSet<string>(StringComparer.Ordinal);

        // Hull cells occupied so far by any module on this object — checked and filled as
        // one flat set across the whole ship (requirements §57 replaces the old
        // per-platform Dictionary<int,HashSet<int>> model).
        var occupiedHullCells = new HashSet<(int X, int Y)>();

        foreach (var module in obj.Modules)
        {
            if (string.IsNullOrWhiteSpace(module.ModuleId))
                throw new ScenarioException($"Module on '{obj.ObjectId}' has empty moduleId.");
            if (!moduleIds.Add(module.ModuleId))
                throw new ScenarioException($"Duplicate moduleId '{module.ModuleId}' on '{obj.ObjectId}'.");

            int moduleTypeIndex = _registry.ModuleTypes.GetIndex(module.ModuleTypeId);
            var moduleType = _registry.ModuleTypes.GetDefinition(moduleTypeIndex);
            var placedCells = ValidateModulePlacement(obj.ObjectId, obj.HullLayout, module, moduleType, occupiedHullCells);
            if (module.StructurePoints < 0 || module.StructurePoints > moduleType.StructurePointsMax)
            {
                throw new ScenarioException(
                    $"Module '{module.ModuleId}' structurePoints {module.StructurePoints} is outside 0..{moduleType.StructurePointsMax}.");
            }
            var cargo = BuildRuntimeCargo(obj, module, saveVersion);

            // Fuel: engine module types carry a FuelCapacityKg; the installed instance
            // stores its current FuelAmountKg. If the JSON omits FuelAmountKg for an
            // engine module, default to a full tank (§56.10).
            long fuelAmountKg = ResolveFuelAmountKg(module, moduleType, obj.ObjectId);

            // Last-turn timestamp: only engine modules with angular inertia track it.
            // A JSON null means the module never turned (or the save predates the field)
            // — valid, and it must not block the first turn.
            long? lastTurnGameTimeMs = ResolveLastTurnGameTimeMs(module, moduleType);

            // Available cargo capacity is authoritative runtime state, computed once here at
            // module-creation time (this covers both a fresh scenario load and a save-game load —
            // it is fully deterministic from CargoCapacityKg + persisted Cargo, so recomputing it
            // from scratch on every BuildRuntimeModules run is correct and never desyncs) and kept
            // up to date afterward by trade.buy/trade.sell (TryStartTradeCommand).
            long? availableCapacityKg = ComputeAvailableCapacityKg(moduleType, cargo);
            if (obj.ShipClassId is RescueClass or LightCarrierClass && (availableCapacityKg is < 0 || (availableCapacityKg == null && !cargo.IsDefaultOrEmpty)))
                throw new ScenarioException("Rescue cargo outside hold capacity.");

            modules.Add(new InstalledModuleRuntime(
                module.ModuleId,
                moduleTypeIndex,
                placedCells,
                module.PowerState,
                module.OperationalState,
                module.StructurePoints,
                module.ActiveCycle,
                cargo,
                fuelAmountKg,
                lastTurnGameTimeMs,
                availableCapacityKg,
                module.OperatorCrewId,
                ResolveFuelCostBasis(module, moduleType, fuelAmountKg, obj.ObjectId),
                module.Destroyed));
        }

        return modules.ToImmutable();
    }

    /// <summary>
    /// Validate a module's hull-grid placement (requirements §57): the occupied cell
    /// count must match the module type's SlotSize, every cell must belong to the
    /// object's HullLayout, and no cell may already be occupied by another module on
    /// the same object. Returns the module's occupied cells as a coordinate tuple array
    /// for the runtime model, and adds them to <paramref name="occupiedHullCells"/> so
    /// subsequent modules on the same object are checked against them too.
    /// </summary>
    private static ImmutableArray<(int X, int Y)> ValidateModulePlacement(
        string objectId,
        HullLayoutData? hullLayout,
        ShipModuleData module,
        ModuleTypeDefinition moduleType,
        HashSet<(int X, int Y)> occupiedHullCells)
    {
        int expectedCells = moduleType.FootprintWidth is { } fw && moduleType.FootprintHeight is { } fh
            ? fw * fh
            : moduleType.SlotSize;
        if (module.OccupiedCells.Count != expectedCells)
        {
            throw new ScenarioException(
                $"Module '{module.ModuleId}' on '{objectId}' occupies {module.OccupiedCells.Count} cells, " +
                $"but module type '{moduleType.TypeId}' requires {expectedCells}.");
        }

        if (hullLayout is null)
        {
            throw new ScenarioException(
                $"Object '{objectId}' has modules but no hullLayout to place them on.");
        }

        var hullCells = new HashSet<(int X, int Y)>(hullLayout.Cells.Select(c => (c.X, c.Y)));

        var placedCells = ImmutableArray.CreateBuilder<(int X, int Y)>(module.OccupiedCells.Count);
        var moduleCells = new HashSet<(int X, int Y)>();
        foreach (var cell in module.OccupiedCells)
        {
            var coordinate = (cell.X, cell.Y);

            if (!moduleCells.Add(coordinate))
            {
                throw new ScenarioException(
                    $"Module '{module.ModuleId}' on '{objectId}' duplicates occupied cell ({cell.X},{cell.Y}).");
            }

            if (!hullCells.Contains(coordinate))
            {
                throw new ScenarioException(
                    $"Module '{module.ModuleId}' on '{objectId}' occupies cell ({cell.X},{cell.Y}) " +
                    "which is outside the object's hull layout.");
            }

            if (!occupiedHullCells.Add(coordinate))
            {
                throw new ScenarioException(
                    $"Module '{module.ModuleId}' on '{objectId}' overlaps occupied cell ({cell.X},{cell.Y}) " +
                    "with another module.");
            }

            placedCells.Add(coordinate);
        }

        return placedCells.MoveToImmutable();
    }

    private ImmutableArray<CargoStackRuntime> BuildRuntimeCargo(SpaceObjectData obj, ShipModuleData module, int saveVersion)
    {
        if (module.Cargo is not { Count: > 0 })
            return ImmutableArray<CargoStackRuntime>.Empty;

        var cargo = ImmutableArray.CreateBuilder<CargoStackRuntime>(module.Cargo.Count);
        foreach (var stack in module.Cargo)
        {
            int itemTypeIndex = _registry.ItemTypes.GetIndex(stack.ItemTypeId);
            if (stack.Quantity < 0)
            {
                throw new ScenarioException(
                    $"Cargo stack '{stack.ItemTypeId}' in module '{module.ModuleId}' on '{obj.ObjectId}' has negative quantity.");
            }

            long? basis = stack.CostBasisCredits;
            var sources = stack.AcquisitionSources?.Order(StringComparer.Ordinal).ToImmutableArray() ?? default;
            if (stack.Quantity == 0 && basis is null) { basis = 0; sources = ["bootstrap"]; }
            else if (sources.IsDefault && saveVersion == 0)
            {
                var price = _registry.ItemTypes.GetDefinition(itemTypeIndex).BasePriceCredits;
                if (price is not > 0)
                    throw new ScenarioException($"Cargo '{stack.ItemTypeId}' bootstrap requires a positive base price or explicit acquisition metadata.");
                try { basis = checked(stack.Quantity * price.Value); }
                catch (OverflowException error) { throw new ScenarioException($"Cargo '{stack.ItemTypeId}' cost basis bootstrap overflowed.", error); }
                sources = ["bootstrap"];
            }
            else if (sources.IsDefault) sources = [CargoAcquisitionSources.LegacyUnknown];
            cargo.Add(new CargoStackRuntime(itemTypeIndex, stack.Quantity, basis, sources, stack.ExpensedAmmoCredits));
        }

        return cargo.ToImmutable();
    }

    /// <summary>Resolve conserved acquisition cost; legacy tanks use the catalog base price once.</summary>
    private long ResolveFuelCostBasis(ShipModuleData module, ModuleTypeDefinition type, long amount, string objectId)
    {
        void Reject(string detail) => throw new ScenarioException($"Module '{module.ModuleId}' on '{objectId}' fuelCostBasisCredits: {detail}.");
        if (module.FuelCostBasisCredits is < 0) Reject("must be nonnegative");
        if (type.FuelCapacityKg is not > 0 || amount == 0)
        {
            if (module.FuelCostBasisCredits is > 0) Reject("positive basis requires a nonempty fuel tank");
            return 0;
        }
        if (module.FuelCostBasisCredits is { } basis) return basis;
        if (!_registry.ItemTypes.Contains("item.fuel")) Reject("legacy bootstrap requires item.fuel");
        var price = _registry.ItemTypes.GetDefinition(_registry.ItemTypes.GetIndex("item.fuel")).BasePriceCredits;
        if (price is not >= 0) Reject("legacy bootstrap requires a nonnegative item.fuel base price");
        try { return checked(amount * price!.Value); }
        catch (OverflowException error) { throw new ScenarioException($"Module '{module.ModuleId}' fuel basis bootstrap overflowed.", error); }
    }

    /// <summary>Conserved proportional basis; exact integer midpoint rounding without Int64 product overflow.</summary>
    internal static long AllocateFuelCostBasis(long totalKg, long totalBasis, long takenKg)
    {
        if (totalKg < 0 || totalBasis < 0 || takenKg < 0 || takenKg > totalKg || totalKg == 0 && totalBasis != 0)
            throw new ArgumentOutOfRangeException(nameof(takenKg), "Fuel allocation requires consistent nonnegative kg and basis.");
        if (takenKg == 0) return 0;
        if (takenKg == totalKg) return totalBasis;
        Int128 scaled = checked((Int128)totalBasis * takenKg);
        Int128 whole = scaled / totalKg;
        if (scaled % totalKg * 2 >= totalKg) whole++;
        return checked((long)whole);
    }

    /// <summary>
    /// Resolve and validate <see cref="InstalledModuleRuntime.FuelAmountKg"/> from JSON data.
    /// Engine modules (<see cref="ModuleTypeDefinition.FuelCapacityKg"/> &gt; 0) require
    /// 0 ≤ FuelAmountKg ≤ FuelCapacityKg. If the JSON omits the field (null), default to
    /// a full tank. Non-engine modules get 0 and skip validation (§56.10).
    /// </summary>
    private static long ResolveFuelAmountKg(ShipModuleData module, ModuleTypeDefinition moduleType, string objectId)
    {
        if (moduleType.FuelCapacityKg is not (> 0))
            return 0;

        long fuelAmountKg = module.FuelAmountKg ?? moduleType.FuelCapacityKg.Value;

        if (fuelAmountKg < 0 || fuelAmountKg > moduleType.FuelCapacityKg.Value)
        {
            throw new ScenarioException(
                $"Module '{module.ModuleId}' on '{objectId}' fuelAmountKg {fuelAmountKg} " +
                $"is outside 0..{moduleType.FuelCapacityKg.Value}.");
        }

        return fuelAmountKg;
    }

    /// <summary>
    /// Resolve <see cref="InstalledModuleRuntime.LastTurnGameTimeMs"/> from JSON data.
    /// Only engine modules with angular inertia (<see cref="ModuleTypeDefinition.AngularInertiaDegPerSec"/>
    /// &gt; 0) track the last-turn timestamp; all other modules get null. A missing JSON
    /// field (null) is valid — the module never turned (or the save predates the field).
    /// </summary>
    private static long? ResolveLastTurnGameTimeMs(ShipModuleData module, ModuleTypeDefinition moduleType)
    {
        return moduleType.AngularInertiaDegPerSec is > 0 ? module.LastTurnGameTimeMs : null;
    }

    /// <summary>Player ship's graphical representation — always the Tetrarch-class sprite.</summary>
    private const string PlayerShipImage = "Images/CelestialObjects/Spacecraft/ship-tetrarch-class.png";

    /// <summary>Sprite pool for asteroids whose compositionType is anything other than "Ice".</summary>
    private static readonly ImmutableArray<string> RegularAsteroidImages = ImmutableArray.Create(
        "Images/CelestialObjects/Asteroid/asteroid-1.png",
        "Images/CelestialObjects/Asteroid/asteroid-2.png",
        "Images/CelestialObjects/Asteroid/asteroid-3.png",
        "Images/CelestialObjects/Asteroid/asteroid-4.png",
        "Images/CelestialObjects/Asteroid/asteroid-5.png",
        "Images/CelestialObjects/Asteroid/asteroid-6.png",
        "Images/CelestialObjects/Asteroid/asteroid-7.png",
        "Images/CelestialObjects/Asteroid/asteroid-8.png",
        "Images/CelestialObjects/Asteroid/asteroid-9.png",
        "Images/CelestialObjects/Asteroid/asteroid-10.png",
        "Images/CelestialObjects/Asteroid/asteroid-11.png",
        "Images/CelestialObjects/Asteroid/asteroid-12.png");

    /// <summary>Sprite pool for asteroids whose compositionType is "Ice".</summary>
    private static readonly ImmutableArray<string> IceAsteroidImages = ImmutableArray.Create(
        "Images/CelestialObjects/Asteroid/ice-asteroid-1.png",
        "Images/CelestialObjects/Asteroid/ice-asteroid-2.png",
        "Images/CelestialObjects/Asteroid/ice-asteroid-3.png",
        "Images/CelestialObjects/Asteroid/ice-asteroid-4.png",
        "Images/CelestialObjects/Asteroid/ice-asteroid-5.png");

    /// <summary>Name pool for a randomly generated female station crew member.</summary>
    private static readonly ImmutableArray<string> FemaleCrewNames = ImmutableArray.Create(
        "Elena Vasquez", "Priya Nandakumar", "Yuki Tanaka", "Ingrid Solberg", "Fatima Al-Rashid",
        "Chen Wei", "Sofia Moretti", "Amara Okafor", "Lena Kowalski", "Mei Lin",
        "Nadia Petrova", "Grace Okonkwo", "Aiko Sato", "Isabel Duarte", "Zara Malik",
        "Freya Andersen", "Rosa Delgado", "Kavya Reddy", "Hana Kobayashi", "Marta Nowak");

    /// <summary>Name pool for a randomly generated male ship captain.</summary>
    private static readonly ImmutableArray<string> MaleCrewNames = ImmutableArray.Create(
        "Marcus Webb", "Diego Alvarez", "Kenji Watanabe", "Lars Eriksson", "Omar Haddad",
        "Viktor Nowicki", "Rafael Costa", "Amit Chandra", "Bram de Vries", "Sami Virtanen",
        "Nikolai Volkov", "Ethan Brooks", "Tariq Amari", "Julian Hoffmann", "Kwame Mensah",
        "Felix Baumgartner", "Ravi Sharma", "Dmitri Sokolov", "Mateo Fernandez", "Owen Fitzgerald");

    /// <summary>
    /// Resolve an object's graphical representation: explicit scenario/save value used
    /// as-is (so a resolved image, once saved, is never reshuffled on a later load),
    /// otherwise the fixed Tetrarch sprite for a player or NPC ship, or — for an asteroid — a
    /// deterministic pick from the Ice or regular sprite pool (by compositionType) derived
    /// from masterSeed via the asteroid's own named RNG stream. Every other object type has
    /// no image assigned yet (null).
    /// </summary>
    private static string? ResolveObjectImage(SpaceObjectData obj, bool isPlayerShip, bool isAsteroid, ulong masterSeed)
    {
        if (obj.Image is { } explicitImage)
            return explicitImage;

        if (isPlayerShip)
            return PlayerShipImage;

        if (isAsteroid)
        {
            var pool = string.Equals(obj.CompositionType, "Ice", StringComparison.OrdinalIgnoreCase)
                ? IceAsteroidImages
                : RegularAsteroidImages;
            var random = RngStreamNames.CreateDeterministicRandom(
                RngStreamSeedDerivation.DeriveStreamSeed(masterSeed, RngStreamNames.AsteroidImage(obj.ObjectId)));
            return pool[random.Next(pool.Length)];
        }

        return null;
    }

    private Dictionary<string, StationMarketProfileDefinition> ResolveMarketProfiles(
        IReadOnlyList<SpaceObjectData> objects,
        bool loadingSave,
        int saveFormatVersion)
    {
        var result = new Dictionary<string, StationMarketProfileDefinition>(StringComparer.OrdinalIgnoreCase);
        foreach (var obj in objects)
        {
            if (obj.MarketProfileId is not { } profileId)
                continue;

            if (loadingSave && saveFormatVersion < 8)
                throw new ScenarioException($"Station '{obj.ObjectId}', marketProfileId '{profileId}' is not supported before save format 8. Save was not modified.");

            if (!_registry.StationMarketProfiles.Contains(profileId))
                throw new ScenarioException($"Station '{obj.ObjectId}', marketProfileId '{profileId}': unknown profile. Save was not modified.");

            var profile = _registry.StationMarketProfiles.GetDefinition(
                _registry.StationMarketProfiles.GetIndex(profileId));
            if (obj.MarketProfileFingerprint is { } fingerprint &&
                !string.Equals(fingerprint, profile.Fingerprint, StringComparison.Ordinal) &&
                !LootCatalogCompatibility.IsPrevious(profile, fingerprint))
                throw new ScenarioException($"Station '{obj.ObjectId}', market profile '{profileId}', marketProfileFingerprint does not match. Save was not modified.");

            if (loadingSave)
            {
                if (obj.MarketProfileFingerprint is null)
                    throw new ScenarioException($"Station '{obj.ObjectId}', market profile '{profileId}', marketProfileFingerprint is required for a save. Save was not modified.");
                if (obj.Credits is null)
                    throw new ScenarioException($"Station '{obj.ObjectId}', market profile '{profileId}', credits are required for a save. Save was not modified.");
                if (obj.StationSize is null)
                    throw new ScenarioException($"Station '{obj.ObjectId}', market profile '{profileId}', stationSize is required for a save. Save was not modified.");
                if (obj.Inventory is null)
                    throw new ScenarioException($"Station '{obj.ObjectId}', market profile '{profileId}', inventory is required for a save. Save was not modified.");

                var savedItemIds = obj.Inventory.Select(entry => entry.ItemTypeId).ToHashSet(StringComparer.Ordinal);
                foreach (string expectedItemId in profile.InitialInventory.Select(stock => stock.ItemTypeId).Append("item.fuel"))
                    if (!savedItemIds.Contains(expectedItemId) &&
                        !LootCatalogCompatibility.CanAddMissingStock(profile, obj.MarketProfileFingerprint, expectedItemId))
                        throw new ScenarioException($"Station '{obj.ObjectId}', market profile '{profileId}', inventory is missing '{expectedItemId}'. Save was not modified.");
            }

            result.Add(obj.ObjectId, profile);
        }

        return result;
    }

    private static long ResolveProfileStationCredits(
        SpaceObjectData obj,
        StationMarketProfileDefinition profile,
        StationSize stationSize) =>
        obj.Credits ?? ScaleProfileValue(profile.InitialCredits, profile.SizeFactors[stationSize]);

    private ImmutableArray<StationInventoryItemRuntime> ResolveProfileStationInventory(
        SpaceObjectData obj,
        StationMarketProfileDefinition profile,
        StationSize stationSize)
    {
        int sizeFactor = profile.SizeFactors[stationSize];
        var quantities = profile.InitialInventory.ToDictionary(
            stock => stock.ItemTypeId,
            stock => ScaleProfileValue(stock.Quantity, sizeFactor),
            StringComparer.Ordinal);
        quantities.Add("item.fuel", ScaleProfileValue(profile.RefuelStockKg, sizeFactor));
        if (obj.MarketProfileFingerprint is { } saved && saved != profile.Fingerprint &&
            LootCatalogCompatibility.IsBeforeServices(profile, saved))
            quantities[LootCatalogCompatibility.ServiceStock] = 0;

        foreach (var entry in obj.Inventory ?? [])
        {
            if (!_registry.ItemTypes.Contains(entry.ItemTypeId))
                throw new ScenarioException($"Station '{obj.ObjectId}', market profile '{profile.TypeId}', inventory.itemTypeId: unknown item '{entry.ItemTypeId}'.");
            var item = _registry.ItemTypes.GetDefinition(_registry.ItemTypes.GetIndex(entry.ItemTypeId));
            if (item.BasePriceCredits is null)
                throw new ScenarioException($"Station '{obj.ObjectId}', market profile '{profile.TypeId}', item '{entry.ItemTypeId}': basePriceCredits is required.");
            quantities[entry.ItemTypeId] = entry.Quantity;
        }

        var inventory = ImmutableArray.CreateBuilder<StationInventoryItemRuntime>(quantities.Count);
        foreach (var pair in quantities.OrderBy(pair => pair.Key, StringComparer.Ordinal))
            inventory.Add(new StationInventoryItemRuntime(_registry.ItemTypes.GetIndex(pair.Key), pair.Value));
        return inventory.MoveToImmutable();
    }

    private static long ScaleProfileValue(long value, int sizeFactor) => checked((long)decimal.Round(
        checked((decimal)value * sizeFactor / 1000m), 0, MidpointRounding.AwayFromZero));

    /// <summary>
    /// Resolve a station's Credits balance (DB\Documentation\02-FirstRelease\Mechanics\Money.md): explicit
    /// scenario/save value used as-is, otherwise a deterministic value in 10,000..50,000
    /// (inclusive) derived from masterSeed via the station's own named RNG stream — so
    /// generation never regenerates once the value has been resolved and saved once.
    /// </summary>
    private static long ResolveStationCredits(SpaceObjectData obj, ulong masterSeed)
    {
        if (obj.Credits is { } explicitCredits)
            return explicitCredits;

        var random = RngStreamNames.CreateDeterministicRandom(
            RngStreamSeedDerivation.DeriveStreamSeed(masterSeed, RngStreamNames.StationCredits(obj.ObjectId)));
        // NextInt64(min, max) has an exclusive upper bound — +1 to include 50,000.
        return random.NextInt64(10_000, 50_001);
    }

    /// <summary>
    /// Resolve a station's price coefficient (DB\Documentation\02-FirstRelease\Mechanics\
    /// StationInventory.md): explicit scenario/save value used as-is, otherwise a
    /// deterministic value in 500..2000 (inclusive) — fixed-point representation of the
    /// documented 0.5..2.0 range (1000 == 1.0x; the project forbids float/double for
    /// authoritative values) — derived from masterSeed via the station's own named RNG
    /// stream.
    /// </summary>
    private static int ResolveStationPriceCoefficient(SpaceObjectData obj, ulong masterSeed)
    {
        if (obj.PriceCoefficient is { } explicitCoefficient)
            return explicitCoefficient;

        var random = RngStreamNames.CreateDeterministicRandom(
            RngStreamSeedDerivation.DeriveStreamSeed(masterSeed, RngStreamNames.StationPriceCoefficient(obj.ObjectId)));
        // Next(min, max) has an exclusive upper bound — +1 to include 2000.
        return random.Next(500, 2001);
    }

    /// <summary>
    /// Resolve a station's tradeable stock (DB\Documentation\02-FirstRelease\Mechanics\
    /// StationInventory.md): one entry per registered item type that carries a
    /// BasePriceCredits (i.e. is currently sellable by a station at all). Each entry uses
    /// its explicit scenario/save quantity when present, otherwise a deterministic value in
    /// 20..500 (inclusive) derived from masterSeed via a stream named for this specific
    /// (station, item type) pair — not one shared stream for the whole station's
    /// inventory — so a future tradeable good never shifts the sequence already consumed
    /// by an existing one for the same station.
    /// </summary>
    private ImmutableArray<StationInventoryItemRuntime> ResolveStationInventory(SpaceObjectData obj, ulong masterSeed)
    {
        foreach (var entry in obj.Inventory ?? [])
        {
            if (!_registry.ItemTypes.Contains(entry.ItemTypeId))
                throw new ScenarioException($"Station '{obj.ObjectId}', inventory.itemTypeId: unknown item '{entry.ItemTypeId}'.");
            var item = _registry.ItemTypes.GetDefinition(_registry.ItemTypes.GetIndex(entry.ItemTypeId));
            if (item.BasePriceCredits is null)
                throw new ScenarioException($"Station '{obj.ObjectId}', item '{entry.ItemTypeId}': basePriceCredits is required for a tradeable inventory entry.");
        }
        if (_registry.ItemTypes.Count == 0)
            return ImmutableArray<StationInventoryItemRuntime>.Empty;

        var explicitByItemTypeId = obj.Inventory?.ToDictionary(
            i => i.ItemTypeId, i => i.Quantity, StringComparer.Ordinal);

        var inventory = ImmutableArray.CreateBuilder<StationInventoryItemRuntime>();
        for (int i = 0; i < _registry.ItemTypes.Count; i++)
        {
            var itemType = _registry.ItemTypes.GetDefinition(i);
            if (itemType.BasePriceCredits is null)
                continue;

            long stockQuantity;
            if (explicitByItemTypeId is not null && explicitByItemTypeId.TryGetValue(itemType.TypeId, out long explicitQuantity))
            {
                stockQuantity = explicitQuantity;
            }
            else
            {
                var random = RngStreamNames.CreateDeterministicRandom(
                    RngStreamSeedDerivation.DeriveStreamSeed(masterSeed, RngStreamNames.StationInventory(obj.ObjectId, itemType.TypeId)));
                // NextInt64(min, max) has an exclusive upper bound — +1 to include 500.
                stockQuantity = random.NextInt64(20, 501);
            }

            inventory.Add(new StationInventoryItemRuntime(i, stockQuantity));
        }

        return inventory.ToImmutable();
    }

    /// <summary>
    /// Resolve a station's size (requirements §59, DB\Documentation\02-FirstRelease\TechnicalTasks\
    /// StationEconomyProductionAndSizing.md "Размеры станции"): explicit scenario/save value
    /// used as-is, otherwise a fixed fallback — <b>never</b> RNG-generated (unlike
    /// Credits/PriceCoefficient/Inventory above; story-20260825-084409 Batch 2 explicitly
    /// forbids randomizing StationSize).
    /// </summary>
    /// <remarks>
    /// Fallback choice: <see cref="StationSize.Medium"/>. §59 defines StationSize only as a
    /// per-station property and gives no guidance for a station whose scenario/save omits it
    /// (every real station the game ships an explicit size for — SPC-0002 gets "Large" per
    /// the acceptance criteria — this fallback only matters for content/test fixtures that
    /// predate the field). Medium sits in the middle of both coefficient tables it drives
    /// (§59 "Коэффициенты общих ресурсов" 1.00..1.20 и "Коэффициенты товаров" 1.00..1.20) —
    /// it is deliberately not the cheapest (Outpost) nor the most expensive (Huge/Outpost,
    /// depending on category) extreme in either table, making it the least-surprising
    /// "typical station" default absent other information.
    /// </remarks>
    private static StationSize ResolveStationSize(SpaceObjectData obj)
    {
        if (obj.StationSize is { } explicitValue)
        {
            if (!Enum.TryParse<StationSize>(explicitValue, ignoreCase: true, out var parsed))
            {
                throw new ScenarioException(
                    $"Station '{obj.ObjectId}' has unknown stationSize '{explicitValue}' " +
                    "(expected Huge, Large, Medium, or Outpost).");
            }

            return parsed;
        }

        return StationSize.Medium;
    }

    /// <summary>
    /// Resolve a station's producing-module instances (§59 "Производящие модули станции"):
    /// fully explicit, never RNG-generated. Missing/empty scenario data resolves to an empty
    /// list (the common case — most stations have no producing modules).
    /// </summary>
    private ImmutableArray<StationProducingModuleRuntime> ResolveStationProducingModules(SpaceObjectData obj)
    {
        if (obj.ProducingModules is not { Count: > 0 })
            return ImmutableArray<StationProducingModuleRuntime>.Empty;

        var modules = ImmutableArray.CreateBuilder<StationProducingModuleRuntime>(obj.ProducingModules.Count);
        foreach (var module in obj.ProducingModules)
        {
            // Unknown factory type id surfaces as ContentException — same convention as
            // BuildRuntimeModules' module.ModuleTypeId -> _registry.ModuleTypes.GetIndex.
            int factoryTypeIndex = _registry.FactoryTypes.GetIndex(module.ProducingModuleTypeId);
            var recipe = _registry.FactoryTypes.GetDefinition(factoryTypeIndex).Recipe;
            if (recipe.CycleDurationMs <= 0 || recipe.Inputs.Concat(recipe.Outputs).Any(m => m.Count <= 0 || !_registry.ItemTypes.Contains(m.ItemTypeId)) ||
                recipe.Inputs.Select(m => m.ItemTypeId).Distinct(StringComparer.Ordinal).Count() != recipe.Inputs.Length)
                throw new ScenarioException($"Station '{obj.ObjectId}', market profile '{obj.MarketProfileId ?? "legacy"}', producing module '{module.ProducingModuleTypeId}': recipe duration and material counts must be positive, material IDs known, and inputs unique. Save was not modified.");
            // Pending remainders are addressed by stable item id in the save and resolved to
            // registry indices here; their semantic checks run in the market preflight.
            var pendingOutput = ImmutableArray<StationInventoryItemRuntime>.Empty;
            if (module.PendingOutput is { Count: > 0 } saved)
            {
                var pending = ImmutableArray.CreateBuilder<StationInventoryItemRuntime>(saved.Count);
                foreach (var remainder in saved)
                {
                    if (remainder is null || !_registry.ItemTypes.Contains(remainder.ItemTypeId))
                        throw new ScenarioException($"Object '{obj.ObjectId}', producing module '{module.ProducingModuleTypeId}', pendingOutput references unknown item '{remainder?.ItemTypeId}'. Save was not modified.");
                    pending.Add(new StationInventoryItemRuntime(
                        _registry.ItemTypes.GetIndex(remainder.ItemTypeId), remainder.Quantity));
                }
                pendingOutput = pending.MoveToImmutable();
            }
            modules.Add(new StationProducingModuleRuntime(
                factoryTypeIndex, module.Active, module.NextProductionDueGameTimeMs, pendingOutput));
        }

        return modules.ToImmutable();
    }

    /// <summary>
    /// Resolve a station's active events/buffs/debuffs (§59 "События, бафы и дебафы
    /// станции") — schema + persistence only (story-20260825-084409 CP-3): no scenario ever
    /// populates this today, so the common path is always the empty-list fast return, but a
    /// synthetic test/save station carrying explicit events round-trips them faithfully.
    /// </summary>
    private ImmutableArray<StationEventRuntime> ResolveStationEvents(SpaceObjectData obj)
    {
        if (obj.Events is not { Count: > 0 })
            return ImmutableArray<StationEventRuntime>.Empty;

        var events = ImmutableArray.CreateBuilder<StationEventRuntime>(obj.Events.Count);
        foreach (var evt in obj.Events)
        {
            if (string.IsNullOrWhiteSpace(evt.EventId))
                throw new ScenarioException($"Station '{obj.ObjectId}' has an event with empty eventId.");

            // A missing/null "priceFactors" array is tolerated as "this event contributes no
            // price factors" rather than a hard load error — schema-only (CP-3), so an event
            // that exists purely for its display name/description (no price effect yet) is a
            // legitimate authoring choice, not malformed data.
            var priceFactorsData = evt.PriceFactors ?? Array.Empty<StationEventPriceFactorData>();
            var factors = ImmutableArray.CreateBuilder<StationEventPriceFactorRuntime>(priceFactorsData.Count);
            foreach (var factor in priceFactorsData)
            {
                TradeCategory? category = null;
                if (factor.Category is { } categoryValue)
                {
                    if (!Enum.TryParse<TradeCategory>(categoryValue, ignoreCase: true, out var parsedCategory))
                    {
                        throw new ScenarioException(
                            $"Station '{obj.ObjectId}' event '{evt.EventId}' has unknown price factor " +
                            $"category '{categoryValue}' (expected Resource or Good).");
                    }

                    category = parsedCategory;
                }

                // Unknown itemTypeId surfaces as ContentException — same convention as every
                // other type-registry lookup in this file.
                int? itemTypeIndex = factor.ItemTypeId is { } itemTypeId
                    ? _registry.ItemTypes.GetIndex(itemTypeId)
                    : null;

                factors.Add(new StationEventPriceFactorRuntime(category, itemTypeIndex, factor.Factor));
            }

            events.Add(new StationEventRuntime(
                evt.EventId, evt.DisplayName, evt.Description, evt.StartedGameTimeMs, evt.DurationMs,
                factors.ToImmutable()));
        }

        return events.ToImmutable();
    }

    /// <summary>
    /// Resolve a ship's crew members (story-20260901-112254, "Crew and cabin occupancy"):
    /// fully explicit, never RNG-generated. Missing/empty scenario data resolves to an empty
    /// list (the common case for every object except the player ship, and for every
    /// scenario/save predating this field).
    /// </summary>
    private ImmutableArray<CrewMemberRuntime> ResolveShipCrew(SpaceObjectData obj, ulong resolvedMasterSeed)
    {
        ValidateEngineerCrew(obj);
        if (obj.Crew is not { Count: > 0 })
            return ImmutableArray<CrewMemberRuntime>.Empty;

        var seenCrewIds = new HashSet<string>(StringComparer.Ordinal);
        var crew = ImmutableArray.CreateBuilder<CrewMemberRuntime>(obj.Crew.Count);
        foreach (var member in obj.Crew)
        {
            if (string.IsNullOrWhiteSpace(member.CrewId))
                throw new ScenarioException($"Ship '{obj.ObjectId}' has a crew member with empty crewId.");

            if (!seenCrewIds.Add(member.CrewId))
            {
                throw new ScenarioException(
                    $"Ship '{obj.ObjectId}' has duplicate crew member id '{member.CrewId}'.");
            }

            crew.Add(new CrewMemberRuntime(member.CrewId, member.DisplayName,
                member.AccuracySkill, member.ManeuverabilitySkill,
                member.Gender, member.PortraitAssetId, member.Role, member.Initiative, member.SensorRangeBonusPercent,
                ResolveEngineerBonus(resolvedMasterSeed, obj.ObjectId, member), member.DialogueDuty));
        }

        return crew.ToImmutable();
    }

    /// <summary>
    /// Resolve a station's named crew members (director/dock operator etc.) — independent
    /// twin path to <see cref="ResolveShipCrew"/>, not RNG-generated for Role/CrewId (always
    /// explicit), but DisplayName/PortraitImage follow the same "explicit scenario/save value
    /// used as-is, otherwise deterministic once from masterSeed and persisted on save"
    /// convention as <see cref="ResolveStationCredits"/>/<see cref="ResolveObjectImage"/>.
    /// Missing/empty scenario data resolves to an empty list (the common case for every
    /// station without named crew, and for every scenario/save predating this field).
    /// </summary>
    private ImmutableArray<StationCrewMemberRuntime> ResolveStationCrew(SpaceObjectData obj, ulong masterSeed, bool loadingSave)
    {
        if (obj.StationCrew is not { Count: > 0 } stationCrew)
            return ImmutableArray<StationCrewMemberRuntime>.Empty;

        var seenIds = new HashSet<string>(StringComparer.Ordinal);
        var result = ImmutableArray.CreateBuilder<StationCrewMemberRuntime>(stationCrew.Count);
        foreach (var member in stationCrew)
        {
            if (string.IsNullOrWhiteSpace(member.CrewId))
                throw new ScenarioException($"Station '{obj.ObjectId}' has a stationCrew entry with an empty crewId.");
            if (!seenIds.Add(member.CrewId))
                throw new ScenarioException($"Station '{obj.ObjectId}' has duplicate stationCrew crewId '{member.CrewId}'.");

            var displayName = member.DisplayName ?? ResolveStationCrewMemberName(obj.ObjectId, member.CrewId, masterSeed);
            var portraitImage = member.PortraitImage ?? ResolveStationCrewMemberPortrait(obj.ObjectId, member.CrewId, masterSeed);
            if (loadingSave && _demoDefinitions.ChapterOne && obj.ObjectId == "SPC-0002" && member.CrewId == "CHR-0003")
                portraitImage = UpdatedFreeportPortrait(member.CrewId, portraitImage) ?? portraitImage;
            result.Add(new StationCrewMemberRuntime(member.CrewId, member.Role, displayName, portraitImage));
        }

        return result.ToImmutable();
    }

    private static string ResolveStationCrewMemberName(string stationObjectId, string crewId, ulong masterSeed)
    {
        var random = RngStreamNames.CreateDeterministicRandom(
            RngStreamSeedDerivation.DeriveStreamSeed(masterSeed, RngStreamNames.StationCrewMemberName(stationObjectId, crewId)));
        return FemaleCrewNames[random.Next(FemaleCrewNames.Length)];
    }

    private string ResolveStationCrewMemberPortrait(string stationObjectId, string crewId, ulong masterSeed)
    {
        var random = RngStreamNames.CreateDeterministicRandom(
            RngStreamSeedDerivation.DeriveStreamSeed(masterSeed, RngStreamNames.StationCrewMemberPortrait(stationObjectId, crewId)));
        return _femaleCrewPortraits[random.Next(_femaleCrewPortraits.Length)];
    }

    /// <summary>Generate an NPC ship name on an independent per-ship stream.</summary>
    private static string ResolveShipName(string shipObjectId, ulong masterSeed)
    {
        string[] prefixes = ["Black", "Crimson", "Iron", "Silent", "Void", "Ash", "Dark", "Scarlet"];
        string[] suffixes = ["Fang", "Corsair", "Raven", "Viper", "Reaver", "Wraith", "Talon", "Wolf"];
        var random = RngStreamNames.CreateDeterministicRandom(
            RngStreamSeedDerivation.DeriveStreamSeed(masterSeed, RngStreamNames.ShipName(shipObjectId)));
        return $"{prefixes[random.Next(prefixes.Length)]} {suffixes[random.Next(suffixes.Length)]}";
    }

    /// <summary>
    /// Resolve the ship's captain display name — an independent named fact, NOT
    /// derived from Crew[0]/<see cref="ResolveShipCrew"/>. Same "explicit
    /// scenario/save value used as-is, otherwise deterministic once from masterSeed and
    /// persisted on save" convention as <see cref="ResolveStationCrewMemberName"/>, except
    /// there is no crewId component in the RNG stream name (the captain isn't a
    /// <see cref="ShipCrewMemberData"/> element).
    /// </summary>
    private static string ResolveCaptainDisplayName(string shipObjectId, ulong masterSeed)
    {
        var random = RngStreamNames.CreateDeterministicRandom(
            RngStreamSeedDerivation.DeriveStreamSeed(masterSeed, RngStreamNames.ShipCaptainName(shipObjectId)));
        return MaleCrewNames[random.Next(MaleCrewNames.Length)];
    }

    /// <summary>Resolve the ship's captain portrait image; see <see cref="ResolveCaptainDisplayName"/>.</summary>
    private static string ResolveCaptainPortrait(string? portrait, bool playerShip) =>
        playerShip ? CharacterPortraits.ResolvePlayerCaptain(portrait) : portrait ?? CharacterPortraits.DefaultMale;

    /// <summary>
    /// True when <paramref name="itemTypeId"/> is a <see cref="TradeCategory.Resource"/> input
    /// of at least one of the station's currently active producing modules (§59 "Минимальное
    /// правило для торговли": "если станция имеет производящий модуль, которому нужен
    /// Resource, этот Resource считается ConsumedResource... если один ресурс нужен нескольким
    /// производящим модулям, для выбора категории достаточно факта потребления хотя бы одним
    /// модулем"). Inactive producing modules (<see cref="StationProducingModuleRuntime.Active"/>
    /// == false) do not make their inputs ConsumedResource.
    /// </summary>
    private bool IsConsumedResource(SpaceObjectRuntime station, string itemTypeId)
    {
        if (station.ProducingModules.IsDefaultOrEmpty)
            return false;

        foreach (var producingModule in station.ProducingModules)
        {
            if (!producingModule.Active)
                continue;

            var factoryType = _registry.FactoryTypes.GetDefinition(producingModule.FactoryTypeIndex);
            if (factoryType.Recipe.Inputs.Any(input => string.Equals(input.ItemTypeId, itemTypeId, StringComparison.Ordinal)))
                return true;
        }

        return false;
    }

    /// <summary>
    /// Resolve every applicable <c>StationPriceFactor</c> (§59 "Формула цены" — "Минимальные
    /// применимые факторы: коэффициент размера станции по категории номенклатуры;
    /// коэффициенты station events / buffs / debuffs") for one tradeable item at one station,
    /// in a fixed, deterministic order: the station-size factor first, then each applicable
    /// station-event factor ordered by (StartedGameTimeMs, EventId) (§59 "deterministic
    /// порядок применения при одинаковом времени начала") — though
    /// <see cref="StationPricing.ComputeUnitPriceCredits"/> multiplies in one pass and its
    /// result is provably order-independent regardless, so this ordering is for
    /// determinism/readability, not correctness.
    /// </summary>
    private ImmutableArray<int> ResolveStationPriceFactors(SpaceObjectRuntime station, int itemTypeIndex, ItemTypeDefinition itemType)
    {
        var sources = ResolveStationPriceFactorSources(station, itemTypeIndex, itemType);
        var factors = ImmutableArray.CreateBuilder<int>(sources.Length);
        foreach (var source in sources)
            factors.Add(source.FactorPermille);
        return factors.MoveToImmutable();
    }

    /// <summary>One resolved <c>StationPriceFactor</c> with the metadata a quote explains it by (EP-0001-US-0015-TK-0004).</summary>
    private readonly record struct StationPriceFactorSource(int FactorPermille, string Code, string? SourceId);

    /// <summary>
    /// The factors of <see cref="ResolveStationPriceFactors"/> in the same order, each with a stable price-reason
    /// code: <c>station_profile</c> (the station-size factor, sourced by the market profile id, null without a
    /// profile) and one <c>event</c> per applicable event factor, sourced by its EventId.
    /// </summary>
    private ImmutableArray<StationPriceFactorSource> ResolveStationPriceFactorSources(
        SpaceObjectRuntime station, int itemTypeIndex, ItemTypeDefinition itemType)
    {
        bool isConsumedResource = itemType.Category == TradeCategory.Resource
            && IsConsumedResource(station, itemType.TypeId);

        var factors = ImmutableArray.CreateBuilder<StationPriceFactorSource>();
        factors.Add(new StationPriceFactorSource(
            StationSizeFactors.Resolve(station.StationSize, itemType.Category, isConsumedResource),
            TradeQuoteCalculator.StationProfileReason, station.MarketProfileId));

        if (!station.Events.IsDefaultOrEmpty)
        {
            var applicableEvents = station.Events
                .Where(e => e.StartedGameTimeMs <= _processedWorldTimeMs &&
                    (e.DurationMs is null || _processedWorldTimeMs - e.StartedGameTimeMs < e.DurationMs))
                .OrderBy(e => e.StartedGameTimeMs)
                .ThenBy(e => e.EventId, StringComparer.Ordinal);

            foreach (var stationEvent in applicableEvents)
            {
                foreach (var factor in stationEvent.PriceFactors)
                {
                    if (StationEventPriceFactorApplies(factor, itemTypeIndex, itemType.Category))
                        factors.Add(new StationPriceFactorSource(factor.Factor, TradeQuoteCalculator.EventReason, stationEvent.EventId));
                }
            }
        }

        return factors.ToImmutable();
    }

    /// <summary>
    /// Addressing rule for a <see cref="StationEventPriceFactorRuntime"/> (see
    /// <see cref="StationEventPriceFactorData"/>): a factor with a specific
    /// <see cref="StationEventPriceFactorRuntime.ItemTypeIndex"/> applies only to that item; a
    /// factor with only a <see cref="StationEventPriceFactorRuntime.Category"/> applies to
    /// every item of that category; a factor with neither applies station-wide.
    /// </summary>
    private static bool StationEventPriceFactorApplies(StationEventPriceFactorRuntime factor, int itemTypeIndex, TradeCategory category)
    {
        if (factor.ItemTypeIndex is { } expectedIndex)
            return expectedIndex == itemTypeIndex;

        if (factor.Category is { } expectedCategory)
            return expectedCategory == category;

        return true;
    }

    // --- Market revision (EP-0001-US-0015-TK-0003) ------------------------------------------------------
    // One effective market transaction = one increment: the caller prepares the next value with
    // NextMarketRevision before staging anything (all fallible work — lookup, overflow — happens there),
    // then CommitMarketRevision after its own world assignments only assigns that value and invalidates the
    // station's quotes. The prepared slot remembers the resolved index, so the commit needs no lookup.

    private int _preparedRevisionIndex = -1;
    private string? _preparedRevisionStationId;

    /// <summary>Invalidation hook: forget every issued quote of the station whose market just changed.</summary>
    partial void OnMarketRevisionCommitted(string stationObjectId);

    /// <summary>
    /// Resolve the station and compute its next revision (<c>checked</c>). Mutates no world state; an
    /// unknown station or a revision at <see cref="long.MaxValue"/> throws before the caller stages anything.
    /// </summary>
    private long NextMarketRevision(string stationObjectId)
    {
        for (int i = 0; i < _objects.Count; i++)
        {
            if (_objects[i].ObjectType == SpaceObjectType.Station &&
                string.Equals(_objects[i].InitialMotion.ObjectId, stationObjectId, StringComparison.Ordinal))
                return PrepareMarketRevision(i);
        }

        throw new InvalidOperationException($"Unknown market station '{stationObjectId}'.");
    }

    private long PrepareMarketRevision(int stationIndex)
    {
        long next = checked(_objects[stationIndex].MarketRevision + 1);
        _preparedRevisionIndex = stationIndex;
        _preparedRevisionStationId = _objects[stationIndex].InitialMotion.ObjectId;
        return next;
    }

    /// <summary>
    /// Assign the revision prepared by <see cref="NextMarketRevision"/> and invalidate the station's quotes.
    /// Runs after the caller's world assignments, so it does no lookup, no arithmetic and never throws.
    /// </summary>
    private void CommitMarketRevision(string stationObjectId, long nextRevision)
    {
        int index = _preparedRevisionIndex;
        System.Diagnostics.Debug.Assert(index >= 0 &&
            string.Equals(_preparedRevisionStationId, stationObjectId, StringComparison.Ordinal),
            "CommitMarketRevision without a matching NextMarketRevision.");
        _objects[index] = _objects[index] with { MarketRevision = nextRevision };
        _preparedRevisionIndex = -1;
        _preparedRevisionStationId = null;
        OnMarketRevisionCommitted(stationObjectId);
    }

    /// <summary>
    /// Seam for the future station-event lifecycle (US-0007): an event start/end/effect change is one market
    /// transaction. Throws <see cref="OverflowException"/> with no effect at the maximum revision.
    /// </summary>
    internal void CommitEventMarketChangeForTests(string stationObjectId)
    {
        lock (_worldStateLock)
        {
            long next = NextMarketRevision(stationObjectId);
            CommitMarketRevision(stationObjectId, next);
        }
    }

    /// <summary>Test seam: whether a quote id is still held by the session quote cache.</summary>
    internal bool IsQuoteIssuedForTests(string quoteId)
    {
        lock (_worldStateLock)
            return _issuedQuotes.ContainsKey(quoteId);
    }

    internal ImmutableArray<SpaceObjectRuntime> RuntimeObjects => _objects.ToImmutableArray();

    /// <summary>
    /// Test seam: remove an object from the world (simulates it disappearing —
    /// destroyed or otherwise no longer resolvable) without going through any real
    /// destruction mechanic, which does not exist yet. Used to exercise navigation.approach's
    /// target-invalid-mid-cycle cancellation path (Checkpoint 3).
    /// </summary>
    internal void RemoveObjectForTests(string objectId)
    {
        lock (_worldStateLock)
        {
            _objects.RemoveAll(o => string.Equals(o.InitialMotion.ObjectId, objectId, StringComparison.Ordinal));
        }
    }

    private string? GetRelationToPlayer(SpaceObjectRuntime obj)
    {
        if (IsAiBase(obj.InitialMotion.ObjectId)) return PlayerRelation.Enemy;
        if (obj.InitialMotion.ObjectId == PlayerShipObjectId)
            return PlayerRelation.Self;
        if (obj.ObjectType == SpaceObjectType.NpcShip)
            return obj.RelationToPlayer ?? PlayerRelation.Neutral;
        return null;
    }

    private bool IsAiBase(string? objectId) => objectId is not null && _aiMap is { } map &&
        !map.Bases.IsDefaultOrEmpty && map.Bases.Any(b => string.Equals(b.ObjectId, objectId, StringComparison.OrdinalIgnoreCase));

    internal AuthoritativeSnapshot CaptureSnapshotForTests(
        long gameTimeMs = 0,
        SimulationSpeed? speed = null,
        long? simulationTimeMs = null)
    {
        return BuildSnapshot(new SimulationClockState(gameTimeMs, speed ?? _clock.Speed, simulationTimeMs));
    }

    private void ApplyPendingCommands(long gameTimeMs)
    {
        lock (_commandGate)
        {
            _commandResults.AddRange(_replayedResults.Values);
            _replayedResults.Clear();
        }
        RecordTacticalBattleRefusedCommands();
        var commands = DrainPendingCommands();
        List<PlayerCommand>? deferred = null;

        foreach (var command in commands)
        {
            if (CampaignEnded)
            {
                RecordCommandResult(command, CommandResultStatus.Rejected, gameTimeMs, CampaignEndedReason);
                continue;
            }
            if (CombatOrLootOpen || HasCapturedEncounter || _encounterStoragePending)
            {
                RecordCommandResult(command, CommandResultStatus.Rejected, gameTimeMs, TacticalBattleActiveReason);
                continue;
            }
            var outcome = TryStartCommand(command, gameTimeMs);
            if (outcome.Disposition == CommandStartDisposition.Deferred)
            {
                // Final disposition unknown yet — the command gets a second chance
                // below; its result is recorded after the second pass.
                deferred ??= [];
                deferred.Add(command);
            }
            else if (outcome.Disposition == CommandStartDisposition.Rejected)
            {
                // Rejected immediately — no cycle was created.
                RecordCommandResult(command, CommandResultStatus.Rejected,
                    command.CommandType == ScannerCommandTypes.StructuralScan ? _processedWorldTimeMs : gameTimeMs, outcome.ReasonCode,
                    tradeReceipt: outcome.TradeReceipt);
            }
            // Started: the cycle was created. The final CommandResult is written later
            // by CompleteActiveEngineCycles on completion/interruption (§56.5).
        }

        if (deferred is { Count: > 0 })
        {
            // Complete any zero-duration one-shot cycles that were just started
            // in the first pass — this gives deferred commands a second chance
            // within the same snapshot instead of waiting a full second.
            CompleteActiveEngineCycles(gameTimeMs);

            List<PlayerCommand>? stillDeferred = null;
            foreach (var command in deferred)
            {
                var outcome = TryStartCommand(command, gameTimeMs);
                if (outcome.Disposition == CommandStartDisposition.Deferred)
                {
                    stillDeferred ??= [];
                    stillDeferred.Add(command);
                }
                else if (outcome.Disposition == CommandStartDisposition.Rejected)
                {
                    RecordCommandResult(command, CommandResultStatus.Rejected, gameTimeMs, outcome.ReasonCode,
                        tradeReceipt: outcome.TradeReceipt);
                }
                // Started: cycle created, result on completion.
            }

            if (stillDeferred is { Count: > 0 })
            {
                // Actually requeued — deferred for the remainder of this tick.
                foreach (var command in stillDeferred)
                {
                    _commandResults.Add(new CommandResult(
                        command.CommandId,
                        command.ObjectId,
                        command.ModuleId,
                        command.CommandType,
                        CommandResultStatus.Deferred,
                        gameTimeMs,
                        CommandReasonCodes.Busy));
                }

                RequeueDeferredCommands(stillDeferred);
            }
        }
    }

    private void RecordCommandResult(
        PlayerCommand command, CommandResultStatus status, long gameTimeMs, string? reasonCode = null,
        long? executedQuantity = null, TradeExecutionReceipt? tradeReceipt = null)
    {
        var result = new CommandResult(
            command.CommandId,
            command.ObjectId,
            command.ModuleId,
            command.CommandType,
            status,
            gameTimeMs,
            reasonCode,
            executedQuantity,
            tradeReceipt);
        _commandResults.Add(result);
        RememberResult(result);
    }

    private void RecordCommandResultFromCycle(
        ActiveCycleData cycle, CommandResultStatus status, long gameTimeMs, string? reasonCode = null)
    {
        if (cycle.CommandId is null)
            return; // legacy save: cycle has no command tracing — nothing to report

        var result = new CommandResult(
            cycle.CommandId,
            cycle.ObjectId ?? "",
            cycle.ModuleId ?? "",
            cycle.CommandType,
            status,
            gameTimeMs,
            reasonCode);
        _commandResults.Add(result);
        RememberResult(result);
    }

    private void RecordShipEvent(string objectId, string moduleId, string eventType, string? reasonCode, long gameTimeMs)
    {
        string eventId = $"EVE-{++_nextShipEventId:D6}";
        _shipEvents.Add(new ShipEvent(eventId, objectId, moduleId, eventType, reasonCode, gameTimeMs));
    }

    private List<PlayerCommand> DrainPendingCommands()
    {
        lock (_commandGate)
        {
            if (_pendingCommands.Count == 0)
                return [];

            var commands = new List<PlayerCommand>(_pendingCommands);
            _pendingCommands.Clear();
            return commands;
        }
    }

    private void RequeueDeferredCommands(List<PlayerCommand> commands)
    {
        lock (_commandGate)
        {
            _pendingCommands.InsertRange(0, commands);
        }
    }

    /// <summary>
    /// Routes a pending command to the handler owned by its module type. Engine module
    /// commands (module.engine.basic) go through the existing, heavily-tested
    /// <see cref="TryStartEngineCommand"/> unchanged; navigation.dock/navigation.undock
    /// are NavigationComputer commands and go through
    /// <see cref="TryStartNavigationCommand"/> instead; trade.buy/trade.sell/trade.refuel
    /// (station trading, DB\Documentation\02-FirstRelease\Mechanics\{Money,StationInventory,Trading}.md) go
    /// through <see cref="TryStartTradeCommand"/>. Everything else (including
    /// navigation.stationsList, not implemented yet) falls through to
    /// TryStartEngineCommand, which rejects it with UnknownCommandType exactly as before
    /// this dispatcher existed.
    /// </summary>
    private CommandStartOutcome TryStartCommand(PlayerCommand command, long gameTimeMs)
    {
        if (command.CommandType == DebugTuningCommandTypes.Apply)
            return TryApplyDebugTuning(command, gameTimeMs);
        if (IsStoppedByStationSecurity)
            return command.CommandType is TradeCommandTypes.Buy or TradeCommandTypes.Sell or TradeCommandTypes.Refuel &&
                (command.QuoteId is not null || command.MarketRevision is not null)
                    ? RejectQuotedTrade(command, StationSecurityStoppedReason)
                    : CommandStartOutcome.Rejected(StationSecurityStoppedReason);
        if (command.CommandType == ScannerCommandTypes.StructuralScan)
            return TryStartResourceSurvey(command, gameTimeMs);

        // A quoted trade gets its zero-effect receipt even when refused before trade dispatch.
        bool quotedTrade = command.CommandType is TradeCommandTypes.Buy or TradeCommandTypes.Sell or TradeCommandTypes.Refuel &&
            (command.QuoteId is not null || command.MarketRevision is not null);
        if (_objects.Any(o => o.InitialMotion.ObjectId == command.ObjectId && o.IsDestroyed))
            return quotedTrade ? RejectQuotedTrade(command, "player_destroyed") : CommandStartOutcome.Rejected("player_destroyed");
        if (_dialogue.Active is not null)
            return quotedTrade ? RejectQuotedTrade(command, "dialogue_active") : CommandStartOutcome.Rejected(
                command.CommandType is ShipEngineCommandTypes.TurnHold or ShipEngineCommandTypes.SpeedHold ? CommandReasonCodes.EngineDisabled : "dialogue_active");

        if (command.CommandType is NavigationComputerCommandTypes.Dock or NavigationComputerCommandTypes.Undock)
            return ExecuteTurnHoldOverride(command, gameTimeMs, () => TryStartNavigationCommand(command, gameTimeMs));

        if (command.CommandType is TradeCommandTypes.Buy or TradeCommandTypes.Sell or TradeCommandTypes.Refuel)
            return TryStartTradeCommand(command, gameTimeMs);

        if (command.CommandType == ShipEngineCommandTypes.FlightOrder)
            return TryStartFlight(command, gameTimeMs);
        if (command.CommandType == NavigationComputerCommandTypes.Approach && UsesFlightOrders(command))
            return CommandStartOutcome.Rejected(CommandReasonCodes.UnknownCommandType);

        var manual = TryStartManualCommand(command, gameTimeMs);
        if (manual.Disposition == CommandStartDisposition.Started && command.Active != false)
            TrackManualOrder(command);
        if (manual.Disposition == CommandStartDisposition.Started && command.Active != false &&
            _scenarioContext is { AutoDock: true } approach && command.ObjectId == PlayerShipObjectId &&
            command.ModuleId == "rescue-engine")
            _scenarioContext = approach with { AutoDock = false };
        return manual;
    }

    private CommandStartOutcome TryStartManualCommand(PlayerCommand command, long gameTimeMs)
    {
        if (command.CommandType is ShipEngineCommandTypes.TurnHold or ShipEngineCommandTypes.SpeedHold)
        {
            var result = command.CommandType == ShipEngineCommandTypes.TurnHold ?
                TryTurnHold(command, gameTimeMs) : TrySpeedHold(command, gameTimeMs);
            return command.Active == true ? HandleThreatManualOverride(result) : result;
        }

        return HandleThreatManualOverride(ExecuteTurnHoldOverride(command, gameTimeMs, () => TryStartEngineCommand(command, gameTimeMs)));
    }
    /// <summary>1 world unit = 100 m (DB/Documentation/00-Process/CLAUDE.md developer guide), so 1 km = 10 world units.</summary>
    private const double WorldUnitsPerKm = 10.0;

    /// <summary>
    /// Fallback range if a Dock command definition omits rangeKm (should not happen with
    /// real content — Data/Commands/NavigationComputer/commands.json always sets it).
    /// Matches the documented first-release default (Docking.md).
    /// </summary>
    private const double DefaultDockRangeKm = 200.0;

    private bool StationAccessDenied(string? id) =>
        _dialogue.Progress.StationAccessStates.TryGetValue(id ?? "", out var access) && access.AccessDenied;

    private double? StationDockingRangeKm(SpaceObjectRuntime station)
    {
        string id = station.InitialMotion.ObjectId;
        if (station.IsDestroyed || IsAiBase(id) || StationAccessDenied(id) || DockDialogueId is null ||
            _voyageState is { Phase: not VoyagePhases.Docked } voyage && id != voyage.DestinationStationObjectId)
            return null;

        var commands = _registry.CommandDefinitions;
        if (!commands.Contains(NavigationComputerCommandTypes.Dock)) return null;
        return commands.GetDefinition(commands.GetIndex(NavigationComputerCommandTypes.Dock)).RangeKm ?? DefaultDockRangeKm;
    }

    /// <summary>Validate navigation.dock or navigation.undock and apply the authoritative docking transition.</summary>
    private CommandStartOutcome TryStartNavigationCommand(PlayerCommand command, long gameTimeMs, bool validateOnly = false, bool accessOnly = false)
    {
        if (!string.Equals(command.ObjectId, PlayerShipObjectId, StringComparison.Ordinal))
            return CommandStartOutcome.Rejected(CommandReasonCodes.UnknownObject);

        int objectIndex = _objects.FindIndex(o =>
            string.Equals(o.InitialMotion.ObjectId, command.ObjectId, StringComparison.Ordinal) &&
            string.Equals(o.ObjectType, "PlayerShip", StringComparison.OrdinalIgnoreCase));
        if (objectIndex < 0)
            return CommandStartOutcome.Rejected(CommandReasonCodes.UnknownObject);

        var obj = _objects[objectIndex];
        if (obj.IsDestroyed) return CommandStartOutcome.Rejected("player_destroyed");

        int moduleIndex = FindModuleIndex(obj.Modules, command.ModuleId);
        if (moduleIndex < 0)
            return CommandStartOutcome.Rejected(CommandReasonCodes.UnknownModule);

        var module = obj.Modules[moduleIndex];
        var moduleType = _registry.ModuleTypes.GetDefinition(module.ModuleTypeIndex);
        if (!IsNavigationCommandType(moduleType, command.CommandType))
            return CommandStartOutcome.Rejected(CommandReasonCodes.UnknownCommandType);

        if (!CanExecuteModuleCommand(module))
            return CommandStartOutcome.Rejected(DestroyedModuleReason(module) ?? CommandReasonCodes.ModuleUnavailable);

        if (command.CommandType == NavigationComputerCommandTypes.Undock)
        {
            if (_tradingMap is not null && _voyageState is { Phase: not VoyagePhases.Docked })
                return CommandStartOutcome.Rejected(CommandReasonCodes.VoyageAlreadyActive);
            if (!obj.IsDocked)
                return CommandStartOutcome.Rejected(CommandReasonCodes.NotDocked);
            if (_tradingMap is not null)
            {
                var blocker = ResolveVoyageDepartureBlock(obj, command.TargetObjectId);
                if (blocker is not null)
                {
                    if (!validateOnly && blocker is not (CommandReasonCodes.InsufficientVoyageFuel or CommandReasonCodes.FuelEfficiencyUnavailable or "value_overflow"))
                        _voyageState = new VoyageStateData(VoyagePhases.Docked, BlockReasonCode: blocker);
                    return CommandStartOutcome.Rejected(blocker);
                }
            }
            if (validateOnly)
                return CommandStartOutcome.Started;

            long elapsedMs = Math.Max(0, gameTimeMs - obj.StartGameTimeMs);
            var currentMotion = PredictMotion(obj, elapsedMs);
            if (_tradingMap is not null)
            {
                var route = FindEffectiveDepartureRoute(obj.DockedStationObjectId!, command.TargetObjectId!);
                if (route is null || route.Availability == TradingRouteAvailability.Unavailable)
                    return CommandStartOutcome.Rejected(CommandReasonCodes.RouteUnavailable);
                // Check the complete schedule before changing voyage or undocking state.
                if (_processedWorldTimeMs > long.MaxValue - route.EffectiveTravelEstimateGameTimeMs)
                    return CommandStartOutcome.Rejected(CommandReasonCodes.RouteUnavailable);
                var departureTarget = _objects.First(o => o.InitialMotion.ObjectId == command.TargetObjectId);
                var departureMotion = PredictMotion(departureTarget,
                    Math.Max(0, gameTimeMs - departureTarget.StartGameTimeMs));
                double departureDx = departureMotion.X - currentMotion.X;
                double departureDy = departureMotion.Y - currentMotion.Y;
                double distance = Math.Sqrt(departureDx * departureDx + departureDy * departureDy);
                if (_voyageState?.ThreatRoute is { } planned && planned.Option.DestinationStationId == command.TargetObjectId)
                    distance = ThreatPathLength(new(planned.OriginX, planned.OriginY), planned.Option.Waypoints);
                if (!double.IsFinite(distance) || distance <= 0)
                    return CommandStartOutcome.Rejected(CommandReasonCodes.VoyageDestinationUnavailable);
                var fuelBlocker = PrepareVoyageFuel(obj, route.BaseEdge.DistanceKm, route.EffectiveFuelMultiplierPermille,
                    out var reservedModules, out var fuelParts, out var fuelDistance, out var efficiency);
                if (fuelBlocker is not null) return CommandStartOutcome.Rejected(fuelBlocker);
                obj = obj with { Modules = reservedModules };
                var departureVoyage = new VoyageStateData(VoyagePhases.Undocking, command.CommandId,
                    obj.DockedStationObjectId, command.TargetObjectId, gameTimeMs, distance,
                    TravelEstimateGameTimeMs: route.EffectiveTravelEstimateGameTimeMs,
                    FuelMultiplierPermille: route.EffectiveFuelMultiplierPermille,
                    RiskProfileId: route.BaseEdge.RiskProfileId, ActiveEventIds: route.ActiveEventIds,
                    StartedGameTimeMs: _processedWorldTimeMs,
                    ArrivalGameTimeMs: checked(_processedWorldTimeMs + route.EffectiveTravelEstimateGameTimeMs),
                    FuelReservationParts: fuelParts, FuelDistanceKm: fuelDistance, FuelEfficiencyKmPerKg: efficiency,
                    ThreatRoute: _voyageState?.ThreatRoute is { } chosen && chosen.Option.DestinationStationId == command.TargetObjectId ? chosen : null);
                try { BeginVoyageLedger(departureVoyage, _processedWorldTimeMs); }
                catch (OverflowException) { return CommandStartOutcome.Rejected("value_overflow"); }
                _voyageState = departureVoyage;
            }
            _activeRepairQuote = null;
            _activeDecoyQuote = null;
            _objects[objectIndex] = obj with
            {
                InitialMotion = currentMotion with { Orbit = null, OrbitSampleSimulationTimeMs = null, WorldOffsetX = 0, WorldOffsetY = 0 },
                StartGameTimeMs = gameTimeMs,
                IsDocked = false,
                DockedStationObjectId = null,
                FirstPortFeeGameTimeMs = null,
                NextPortFeeDueGameTimeMs = null,
                Modules = obj.Modules.Select(m => m with { ActiveCycle = null }).ToImmutableArray()
            };
            AdvanceThreatRoute(gameTimeMs);
            RecordCommandResult(command, CommandResultStatus.Executed, gameTimeMs);
            return CommandStartOutcome.Started;
        }

        if (IsAiBase(command.TargetObjectId)) return CommandStartOutcome.Rejected("station_access_denied");
        if (obj.IsDocked) return CommandStartOutcome.Rejected("already_docked");
        if (StationAccessDenied(command.TargetObjectId))
            return CommandStartOutcome.Rejected("station_access_denied");

        if (string.IsNullOrWhiteSpace(command.TargetObjectId))
            return CommandStartOutcome.Rejected(CommandReasonCodes.MissingTarget);

        int targetIndex = _objects.FindIndex(o =>
            string.Equals(o.InitialMotion.ObjectId, command.TargetObjectId, StringComparison.Ordinal));
        if (targetIndex < 0)
            return CommandStartOutcome.Rejected(CommandReasonCodes.UnknownTarget);

        var target = _objects[targetIndex];
        if (!string.Equals(target.ObjectType, SpaceObjectType.Station, StringComparison.OrdinalIgnoreCase))
            return CommandStartOutcome.Rejected(CommandReasonCodes.DockTargetNotStation);
        if (_voyageState is { Phase: not VoyagePhases.Docked } activeVoyage &&
            command.TargetObjectId != activeVoyage.DestinationStationObjectId)
            return CommandStartOutcome.Rejected(CommandReasonCodes.VoyageWrongDestination);
        if (accessOnly) return target.IsDestroyed || !target.IsKnown ? CommandStartOutcome.Rejected("target_lost") : CommandStartOutcome.Started;

        long shipElapsedMs = Math.Max(0, gameTimeMs - obj.StartGameTimeMs);
        var shipMotion = PredictMotion(obj, shipElapsedMs);
        long targetElapsedMs = Math.Max(0, gameTimeMs - target.StartGameTimeMs);
        var targetMotion = PredictMotion(target, targetElapsedMs);

        double dx = targetMotion.X - shipMotion.X;
        double dy = targetMotion.Y - shipMotion.Y;
        double distanceWorldUnits = Math.Sqrt(dx * dx + dy * dy);

        int commandIndex = _registry.CommandDefinitions.GetIndex(command.CommandType);
        var commandDef = _registry.CommandDefinitions.GetDefinition(commandIndex);
        double rangeWorldUnits = (commandDef.RangeKm ?? DefaultDockRangeKm) * WorldUnitsPerKm;
        bool autoDock = !validateOnly && _flight?.DockRequestId != command.CommandId && ChapterServices && command.TargetObjectId == AuroraRoute.StationId;
        if (distanceWorldUnits > rangeWorldUnits)
            return autoDock ? BeginAutoDock(command, gameTimeMs)
                : CommandStartOutcome.Rejected(CommandReasonCodes.DockOutOfRange);

        if (!VelocityPlan.Compatible(shipMotion, targetMotion))
        {
            return autoDock ? BeginAutoDock(command, gameTimeMs)
                : CommandStartOutcome.Rejected(CommandReasonCodes.DockNotSynchronized);
        }

        if (validateOnly) return CommandStartOutcome.Started;
        if (_dialogue.ProcessedCommandIds.Contains(command.CommandId))
        {
            RecordCommandResult(command, CommandResultStatus.Executed, gameTimeMs);
            return CommandStartOutcome.Started;
        }
        if (DockDialogueId == null) return CommandStartOutcome.Rejected("unknown_dialogue");
        var error = StartDialogue(DockDialogueId, target.InitialMotion.ObjectId,
            target.StationCrew.FirstOrDefault(c => c.Role == StationCrewRoles.DockOperator)?.Id ?? target.InitialMotion.ObjectId,
            command.CommandId, gameTimeMs);
        if (error is not null) return CommandStartOutcome.Rejected(error);
        _dialogue.ProcessedCommandIds = _dialogue.ProcessedCommandIds.Add(command.CommandId);

        if (_voyageState is { Phase: not VoyagePhases.Docked } voyage)
            _voyageState = voyage with { Phase = VoyagePhases.Docking, ProgressPermille = 1000 };

        RecordCommandResult(command, CommandResultStatus.Executed, gameTimeMs);
        return CommandStartOutcome.Started;
    }

    private static bool IsNavigationCommandType(ModuleTypeDefinition moduleType, string commandType)
    {
        return string.Equals(moduleType.TypeId, "module.bridge.navigation.computer.basic", StringComparison.Ordinal) &&
               moduleType.CommandTypeIds.Contains(commandType, StringComparer.Ordinal);
    }

    /// <summary>
    /// Generic module-state gate for non-Engine module commands: power/operational/structure
    /// only. Unlike <see cref="CanExecuteEngineCommand"/>, this does NOT check propulsion
    /// parameters (MaxSpeedMps/TurnStepDegrees/inertia) — NavigationComputer (and other
    /// non-Engine module types) never define those.
    /// </summary>
    private static string? DestroyedModuleReason(InstalledModuleRuntime module) =>
        module.Destroyed ? CommandReasonCodes.ModuleDestroyed : null;
    private static bool CanExecuteModuleCommand(InstalledModuleRuntime module)
    {
        return DestroyedModuleReason(module) is null &&
               string.Equals(module.PowerState, "On", StringComparison.OrdinalIgnoreCase) &&
               string.Equals(module.OperationalState, "Ready", StringComparison.OrdinalIgnoreCase) &&
               module.StructurePoints > 0;
    }

    /// <summary>
    /// Handles trade.buy / trade.sell / trade.refuel — station trading (requirements
    /// DB\Documentation\02-FirstRelease\Mechanics\{Money,StationInventory,Trading}.md). Like navigation.dock,
    /// these are immediate one-shot authoritative actions (no ActiveCycle/duration) validated
    /// only by <see cref="CanExecuteModuleCommand"/> (power/operational/structure) — a trade
    /// module is never "busy", so trade commands are always either Started or Rejected, never
    /// Deferred. Buy and Refuel are all-or-nothing (CP-2); only Sell may execute partially, when
    /// the station's hidden Credits balance cannot afford the full request (Money.md) — see
    /// <see cref="CommandResult.ExecutedQuantity"/>.
    /// A command carrying any quote binding field (QuoteId or MarketRevision) goes through the quoted
    /// path (SimulationEngine.TradeExecution.cs) and never falls back to this legacy one.
    /// Profile markets require a quote; only no-profile stations retain unquoted execution
    /// (EP-0001-US-0003-TK-0002).
    /// </summary>
    private CommandStartOutcome TryStartTradeCommand(PlayerCommand command, long gameTimeMs)
    {
        if (command.QuoteId is not null || command.MarketRevision is not null)
            return TryStartQuotedTrade(command, gameTimeMs);

        try { return PrepareAndCommitTrade(command, gameTimeMs); }
        catch (OverflowException) { return CommandStartOutcome.Rejected("value_overflow"); }
    }

    private CommandStartOutcome PrepareAndCommitTrade(PlayerCommand command, long gameTimeMs)
    {
        // Addressing, module/docking/quantity/item checks and the fuel routing guard are shared
        // with the quoted path, in the same rejection order as before.
        if (!TryResolveTradeTarget(command.ObjectId, command.ModuleId, command.CommandType, command.ItemTypeId,
                command.Quantity, out var target, out string reasonCode))
            return CommandStartOutcome.Rejected(reasonCode);

        if (target.Station.MarketProfileId is not null)
            return RejectQuotedTrade(command, CommandReasonCodes.QuoteRequired);

        int objectIndex = target.ObjectIndex;
        var obj = target.Ship;
        int moduleIndex = target.ModuleIndex;
        var module = target.Module;
        var moduleType = target.ModuleType;
        int stationIndex = target.StationIndex;
        var station = target.Station;
        int stationInventoryIndex = target.StationInventoryIndex;
        int itemTypeIndex = target.ItemTypeIndex;
        var itemType = target.ItemType;
        long qty = target.Quantity;

        var stationInventoryItem = station.Inventory[stationInventoryIndex];
        // Story-20260825-084409 Batch 2 (U5/U7/U8) — see BuildDockedStationTradeProjection's
        // identical comment. Legacy station.PriceCoefficient no longer participates (§59).
        var priceFactors = ResolveStationPriceFactors(station, itemTypeIndex, itemType);
        long unitPriceCredits = StationPricing.ComputeUnitPriceCredits(itemType.BasePriceCredits ?? 0, priceFactors);

        if (command.CommandType == TradeCommandTypes.Buy)
        {
            long cargoCapacityKg = moduleType.CargoCapacityKg ?? 0;
            long cost = checked(unitPriceCredits * qty);
            if (cost > PlayerCredits)
                return CommandStartOutcome.Rejected(CommandReasonCodes.InsufficientPlayerCredits);

            if (qty > stationInventoryItem.StockQuantity)
                return CommandStartOutcome.Rejected(CommandReasonCodes.InsufficientStationStock);

            long currentCargoMassKg = ComputeCargoMassKg(module.Cargo);

            long addedMassKg = checked(qty * itemType.UnitMassKg);
            if (checked(currentCargoMassKg + addedMassKg) > cargoCapacityKg || addedMassKg > PlayerFreeHoldKg(obj)) // sealed contract cargo, EP-0034 US-0004
                return CommandStartOutcome.Rejected(CommandReasonCodes.CargoCapacityExceeded);

            long updatedCredits = checked(PlayerCredits - cost);

            // A legacy commit changes the market too, so it outdates every quote issued before it.
            long nextRevision = NextMarketRevision(station.InitialMotion.ObjectId);
            var updatedInventory = station.Inventory.SetItem(stationInventoryIndex,
                stationInventoryItem with { StockQuantity = stationInventoryItem.StockQuantity - qty });
            var updatedStation = station with
            {
                Credits = checked(station.Credits + cost),
                MarketBudgetCredits = ReplenishBudgetFromIncome(station, cost),
                Inventory = updatedInventory,
            };

            var updatedShip = UpdateModule(obj, moduleIndex,
                m => WithCargoDelta(m, moduleType, itemTypeIndex, qty, out _, cost));

            PlayerCredits = updatedCredits;
            _objects[stationIndex] = updatedStation;
            _objects[objectIndex] = updatedShip;
            CommitMarketRevision(station.InitialMotion.ObjectId, nextRevision);

            RecordCommandResult(command, CommandResultStatus.Executed, gameTimeMs);
            return CommandStartOutcome.Started;
        }

        if (command.CommandType == TradeCommandTypes.Sell)
        {
            int stackIndex = FindCargoStackIndex(module.Cargo, itemTypeIndex);
            long playerQty = stackIndex >= 0 ? module.Cargo[stackIndex].Quantity : 0;
            if (qty > playerQty)
                return CommandStartOutcome.Rejected(CommandReasonCodes.InsufficientCargoQuantity);

            // Partial fill: the only direction where the station's hidden Credits balance can
            // limit the operation (CP-1/Money.md) — Buy/Refuel only ever add to it. Selling is
            // fully per-unit (DB/Documentation/02-FirstRelease/Screens/Trade.md, "UI-решение: панель действия"
            // — this supersedes the former §59/U9 sell-package-size rule), so no flooring is
            // applied to the partial-fill quantity.
            bool boundedMarket = TryGetMarket(station, out var sellProfile, out var sellEconomy);
            // A bounded market pays out of its trading budget, not the full hidden balance.
            long stationPurse = boundedMarket ? station.MarketBudgetCredits ?? 0 : station.Credits;
            long maxStationCanAfford = unitPriceCredits > 0 ? stationPurse / unitPriceCredits : long.MaxValue;
            long executedQty = Math.Min(qty, maxStationCanAfford);
            if (boundedMarket && itemType.StorageKind == ItemStorageKind.Cargo &&
                TryMarketLimits(sellProfile, sellEconomy, station.StationSize, itemType.TypeId, out var sellLimits))
            {
                long freeCapacity = Math.Max(0, sellLimits.MaxStock - stationInventoryItem.StockQuantity);
                // A full warehouse is a distinct refusal from an empty purse: nothing changes and
                // the client can say which limit was hit.
                if (freeCapacity <= 0)
                    return CommandStartOutcome.Rejected("station_stock_full");
                executedQty = Math.Min(executedQty, freeCapacity);
            }
            if (executedQty <= 0)
                return CommandStartOutcome.Rejected(CommandReasonCodes.InsufficientStationStock);

            long proceeds = checked(unitPriceCredits * executedQty);
            long updatedCredits = checked(PlayerCredits + proceeds);

            long nextRevision = NextMarketRevision(station.InitialMotion.ObjectId);
            var updatedInventory = station.Inventory.SetItem(stationInventoryIndex,
                stationInventoryItem with { StockQuantity = checked(stationInventoryItem.StockQuantity + executedQty) });
            var updatedStation = station with
            {
                Credits = checked(station.Credits - proceeds),
                // Spending draws down the budget and the balance by the same proceeds.
                MarketBudgetCredits = boundedMarket ? checked(stationPurse - proceeds) : station.MarketBudgetCredits,
                Inventory = updatedInventory,
            };

            var updatedShip = UpdateModule(obj, moduleIndex,
                m => WithCargoDelta(m, moduleType, itemTypeIndex, -executedQty, out _));

            PlayerCredits = updatedCredits;
            _objects[stationIndex] = updatedStation;
            _objects[objectIndex] = updatedShip;
            CommitMarketRevision(station.InitialMotion.ObjectId, nextRevision);

            RecordCommandResult(command, CommandResultStatus.Executed, gameTimeMs,
                executedQuantity: executedQty < qty ? executedQty : null);
            return CommandStartOutcome.Started;
        }

        // TradeCommandTypes.Refuel — all-or-nothing, like Buy, but fills the module's fuel tank
        // (kg directly — Quantity is the mass) rather than a Cargo stack; item.fuel's
        // UnitMassKg is never consulted here regardless of its content value (story-20260825-
        // 084409 decision 3: Fuel is only special-cased for Buy/Refuel routing, not for how its
        // mass is measured on this branch).
        {
            long fuelCapacityKg = AvailableFuelTankCapacity(module.ModuleId, moduleType.FuelCapacityKg ?? 0);
            long cost = checked(unitPriceCredits * qty);
            if (cost > PlayerCredits)
                return CommandStartOutcome.Rejected(CommandReasonCodes.InsufficientPlayerCredits);

            if (qty > stationInventoryItem.StockQuantity)
                return CommandStartOutcome.Rejected(CommandReasonCodes.InsufficientStationStock);

            if (checked(module.FuelAmountKg + qty) > fuelCapacityKg)
                return CommandStartOutcome.Rejected(CommandReasonCodes.FuelCapacityExceeded);

            long updatedCredits = checked(PlayerCredits - cost);

            long nextRevision = NextMarketRevision(station.InitialMotion.ObjectId);
            var updatedInventory = station.Inventory.SetItem(stationInventoryIndex,
                stationInventoryItem with { StockQuantity = stationInventoryItem.StockQuantity - qty });
            var updatedStation = station with
            {
                Credits = checked(station.Credits + cost),
                MarketBudgetCredits = ReplenishBudgetFromIncome(station, cost),
                Inventory = updatedInventory,
            };

            var updatedShip = UpdateModule(obj, moduleIndex, m => m with { FuelAmountKg = checked(m.FuelAmountKg + qty), FuelCostBasisCredits = checked(m.FuelCostBasisCredits + cost) });
            PlayerCredits = updatedCredits;
            _objects[stationIndex] = updatedStation;
            _objects[objectIndex] = updatedShip;
            CommitMarketRevision(station.InitialMotion.ObjectId, nextRevision);

            RecordCommandResult(command, CommandResultStatus.Executed, gameTimeMs);
            return CommandStartOutcome.Started;
        }
    }

    /// <summary>
    /// Maps the Engine-internal <see cref="TradeCategory"/> to the Contracts-side string mirror
    /// (<see cref="TradeItemCategories"/>) published on <see cref="StationInventoryItemSnapshot.
    /// Category"/> — see that field's doc comment for why it is a string, not a duplicate enum
    /// (story-20260825-084409 Batch 3, U10).
    /// </summary>
    private static string ToTradeItemCategory(TradeCategory category) => category switch
    {
        TradeCategory.Resource => TradeItemCategories.Resource,
        TradeCategory.Good => TradeItemCategories.Good,
        _ => throw new ArgumentOutOfRangeException(nameof(category), category, "Unknown TradeCategory.")
    };

    private CommandStartOutcome TryStartEngineCommand(PlayerCommand command, long gameTimeMs)
    {
        if (!string.Equals(command.ObjectId, PlayerShipObjectId, StringComparison.Ordinal))
            return CommandStartOutcome.Rejected(CommandReasonCodes.UnknownObject);

        int objectIndex = _objects.FindIndex(o =>
            string.Equals(o.InitialMotion.ObjectId, command.ObjectId, StringComparison.Ordinal) &&
            string.Equals(o.ObjectType, "PlayerShip", StringComparison.OrdinalIgnoreCase));
        if (objectIndex < 0)
            return CommandStartOutcome.Rejected(CommandReasonCodes.UnknownObject);

        var obj = _objects[objectIndex];
        int moduleIndex = FindModuleIndex(obj.Modules, command.ModuleId);
        if (moduleIndex < 0)
            return CommandStartOutcome.Rejected(CommandReasonCodes.UnknownModule);

        var module = obj.Modules[moduleIndex];
        var moduleType = _registry.ModuleTypes.GetDefinition(module.ModuleTypeIndex);
        if (!IsEngineCommandType(moduleType, command.CommandType))
            return CommandStartOutcome.Rejected(CommandReasonCodes.UnknownCommandType);

        if (RescueDry(obj) && command.CommandType != ShipEngineCommandTypes.CancelAll)
            return CommandStartOutcome.Rejected(OutOfRescueFuel);

        // Match commands (engine.speedSynchronization / engine.directionSynchronization, §56.9)
        // carry an explicit, authoritative target. Parameter validation comes right after
        // UnknownCommandType and before CancelAll/state checks: a parameter-level error
        // (missing/unknown target) is more specific than a module-state error and is
        // published deterministically. A whitespace-only target id counts as missing.
        // The target may be the ship itself — it exists in the world, §56.9 does not forbid it.
        int? matchTargetIndex = null;
        if (IsMatchEngineCommand(command.CommandType))
        {
            if (string.IsNullOrWhiteSpace(command.TargetObjectId))
                return CommandStartOutcome.Rejected(CommandReasonCodes.MissingTarget);

            matchTargetIndex = _objects.FindIndex(o =>
                string.Equals(o.InitialMotion.ObjectId, command.TargetObjectId, StringComparison.Ordinal));
            if (matchTargetIndex < 0)
                return CommandStartOutcome.Rejected(CommandReasonCodes.UnknownTarget);
        }

        // Trailing-pursuit navigation (navigation.approach) carries an explicit,
        // authoritative target object like the match commands above, but — unlike
        // SpeedSynchronization/DirectionSynchronization — it never captures a scalar
        // speed/direction at start: the target's live state is re-read fresh on every
        // completed cycle (see ApplyApproachStep), because the aim point itself moves
        // as the target moves.
        int? approachTargetIndex = null;
        if (command.CommandType == NavigationComputerCommandTypes.Approach)
        {
            if (string.IsNullOrWhiteSpace(command.TargetObjectId))
                return CommandStartOutcome.Rejected(CommandReasonCodes.MissingTarget);

            approachTargetIndex = _objects.FindIndex(o =>
                string.Equals(o.InitialMotion.ObjectId, command.TargetObjectId, StringComparison.Ordinal));
            if (approachTargetIndex < 0)
                return CommandStartOutcome.Rejected(CommandReasonCodes.UnknownTarget);
        }

        // Navigate-to-point (engine.orbit) carries an explicit, authoritative
        // world-coordinate target. Like match-parameter validation, this runs right after
        // UnknownCommandType and before CancelAll/state checks: a parameter-level error is
        // more specific than a module-state error and is published deterministically.
        // Both coordinates are required and must be finite (NaN/±Infinity would poison
        // the deterministic navigation math).
        double? navigateTargetX = null;
        double? navigateTargetY = null;
        string? navPhase = null;
        double? initialEscapeCourse = null;
        double? initialRequiredDistance = null;
        if (command.CommandType == ShipEngineCommandTypes.Orbit)
        {
            if (command.TargetWorldX is not { } targetWorldX ||
                command.TargetWorldY is not { } targetWorldY ||
                !double.IsFinite(targetWorldX) ||
                !double.IsFinite(targetWorldY))
            {
                return CommandStartOutcome.Rejected(CommandReasonCodes.InvalidTargetCoordinates);
            }

            navigateTargetX = targetWorldX;
            navigateTargetY = targetWorldY;

            // Staged maneuver: determine initial phase based on target proximity.
            long elapsed = Math.Max(0, gameTimeMs - obj.StartGameTimeMs);
            var motion = PredictMotion(obj, elapsed);
            if (motion.SpeedKmS <= 0 && UsesFlightOrders(command))
                return CommandStartOutcome.Rejected(CommandReasonCodes.NavigationRequiresMotion);
            int navInertia = moduleType.AngularInertiaDegPerSec ?? 0;
            if (!DeepSpaceSaga.Motion.NavigationWaypointMath.IsTargetSafe(
                    motion.X, motion.Y, motion.Direction, motion.SpeedKmS,
                    targetWorldX, targetWorldY, navInertia))
            {
                return CommandStartOutcome.Rejected(CommandReasonCodes.NavigationTargetTooClose);
            }

            // Determine initial navigation phase based on target proximity.
            if (navInertia > 0 && motion.SpeedKmS > 0)
            {
                double speedUnitsPerSec = motion.SpeedKmS * 10.0;
                double angularVelocity = navInertia * Math.PI / 180.0;
                double turnR = speedUnitsPerSec / angularVelocity;
                double dist = Math.Sqrt(
                    (targetWorldX - motion.X) * (targetWorldX - motion.X) +
                    (targetWorldY - motion.Y) * (targetWorldY - motion.Y));

                if (dist < turnR)
                {
                    // Inside turn radius — check if target is straight ahead.
                    double dx = targetWorldX - motion.X;
                    double dy = targetWorldY - motion.Y;
                    double dirRad = motion.Direction * Math.PI / 180.0;
                    bool ahead = dx * Math.Sin(dirRad) - dy * Math.Cos(dirRad) > 0;
                    double perpDist = Math.Abs(dx * Math.Cos(dirRad) + dy * Math.Sin(dirRad));

                    if (!ahead || perpDist > NavigationWaypointMath.ArrivalEpsilon)
                    {
                        navPhase = "EscapeTurn";
                        double escDeg = Math.Atan2(motion.X - targetWorldX, -(motion.Y - targetWorldY)) * 180.0 / Math.PI;
                        initialEscapeCourse = escDeg < 0 ? escDeg + 360 : escDeg;
                    }
                }
            }
        }

        if (command.CommandType == ShipEngineCommandTypes.CancelAll)
        {
            if (module.ActiveCycle is { } cancelledCycle)
            {
                // §56.5: complete → apply → write CommandResult → write ShipEvent.
                RecordCommandResultFromCycle(cancelledCycle, CommandResultStatus.Cancelled, gameTimeMs,
                    ShipEventReasonCodes.CancelledByCommand);
                RecordShipEvent(command.ObjectId, command.ModuleId,
                    ShipEventTypes.CycleCancelled, ShipEventReasonCodes.CancelledByCommand, gameTimeMs);
            }

            _objects[objectIndex] = UpdateEngineMotion(obj, moduleIndex, gameTimeMs,
                module => module with { ActiveCycle = null }, motion => motion);
            // CancelAll itself succeeded — write its own CommandResult.
            RecordCommandResult(command, CommandResultStatus.Executed, gameTimeMs);
            return CommandStartOutcome.Started;
        }

        if (!CanExecuteEngineCommand(module, moduleType))
            return CommandStartOutcome.Rejected(DestroyedModuleReason(module) ?? CommandReasonCodes.ModuleUnavailable);

        if (command.CommandType == NavigationComputerCommandTypes.Approach &&
            (PredictMotion(obj, Math.Max(0, gameTimeMs - obj.StartGameTimeMs)).SpeedKmS <= 0 ||
             moduleType.AngularInertiaDegPerSec is not > 0))
            return CommandStartOutcome.Rejected(CommandReasonCodes.NavigationRequiresMotion);

        if (command.CommandType is ShipEngineCommandTypes.MaintainCourse or ShipEngineCommandTypes.MaintainSpeed)
        {
            if (module.ActiveCycle is { } prior && (ManualAxis(prior.CommandType) & ManualAxis(command.CommandType)) != 0)
                ReleaseSteering(objectIndex, moduleIndex, gameTimeMs);
            RecordCommandResult(command, CommandResultStatus.Executed, gameTimeMs);
            return CommandStartOutcome.Started;
        }

        // Angular inertia anti-spam: a step-turn command arriving sooner than
        // 1 / AngularInertiaDegPerSec seconds after the previous turn is Rejected
        // BEFORE the busy/auto-repeat branches — so a Rejected turn neither defers
        // nor cancels an active cycle. First turn (LastTurnGameTimeMs null) is never
        // blocked. Applies to repeated attempts of deferred commands too, since
        // TryStartEngineCommand runs the same check on the second pass.
        // Until-cancel commands are intentionally NOT blocked: mutual replacement
        // (TurnLeftUntilCancel ↔ TurnRightUntilCancel) and idempotent re-sends are
        // legitimate flows, and auto-repeat steps land ≥ 1000 ms apart — far outside
        // the 250 ms window at 4 deg/sec (decision: operator, 2026-08-10).
        if (IsStepTurnCommand(command.CommandType) &&
            moduleType.AngularInertiaDegPerSec is { } inertia &&
            module.LastTurnGameTimeMs is { } lastTurn &&
            gameTimeMs - lastTurn < MinTurnIntervalMs(inertia))
        {
            return CommandStartOutcome.Rejected(CommandReasonCodes.TurnInertiaBlocked);
        }

        if (module.ActiveCycle is { } activeCycle)
        {
            if (!activeCycle.IsAutoRepeat)
                return CommandStartOutcome.Deferred(CommandReasonCodes.Busy);

            // Same command type — idempotent, continue existing cycle. Navigation is an
            // exception: idempotent only when the world target matches exactly; a
            // navigate command with a DIFFERENT target is not a no-op — it falls through
            // to the cancel-and-replace branch below (AC8: new Ctrl+Click replaces the
            // old trajectory, old cycle Cancelled + ShipEvent).
            // navigation.approach is a THIRD, distinct case: unlike SpeedSync/
            // DirectionSync (always idempotent) and Orbit (idempotent only same-target),
            // a re-sent Approach ALWAYS cancels-and-restarts — regardless of whether the
            // target is the same — because re-aiming should reset any state accumulated
            // by the in-flight pursuit. It is excluded from this idempotent check
            // entirely and always falls through to the cancel-and-replace branch below.
            if (string.Equals(command.CommandType, activeCycle.CommandType, StringComparison.Ordinal) &&
                command.CommandType != NavigationComputerCommandTypes.Approach)
            {
                bool sameNavigateTarget = command.CommandType != ShipEngineCommandTypes.Orbit ||
                                          (command.TargetWorldX == activeCycle.TargetWorldX &&
                                           command.TargetWorldY == activeCycle.TargetWorldY);
                if (sameNavigateTarget)
                {
                    // Idempotent re-send: the cycle continues. Write Executed for the
                    // re-sent command (the original command's final result comes on
                    // completion). This keeps the client informed that the re-send was
                    // accepted without waiting for the next cycle step.
                    RecordCommandResult(command, CommandResultStatus.Executed, gameTimeMs);
                    return CommandStartOutcome.Started;
                }
            }

            // Any other engine command implicitly cancels the active periodic
            // (auto-repeat) cycle and falls through to start its own cycle below.
            // §56.5: write CommandResult(Cancelled) for the old cycle, then ShipEvent.
            RecordCommandResultFromCycle(activeCycle, CommandResultStatus.Cancelled, gameTimeMs,
                ShipEventReasonCodes.CancelledByCommand);
            RecordShipEvent(command.ObjectId, command.ModuleId,
                ShipEventTypes.CycleCancelled, ShipEventReasonCodes.CancelledByCommand, gameTimeMs);
            obj = UpdateEngineMotion(obj, moduleIndex, gameTimeMs, current => current, motion => motion);
        }

        bool isAutoRepeat = IsCyclicEngineCommand(command.CommandType);

        // Capture the target's scalar state at cycle start (§56.9): cycle completion reads
        // ONLY the captured value stored in ActiveCycle, so later target changes or the
        // target disappearing do not affect the result. SpeedSynchronization captures speed
        // only, DirectionSynchronization captures course only; TargetObjectId is always stored
        // (diagnostics + restore after save/load, §1253-1298).
        string? targetObjectId = null;
        double? capturedTargetSpeedKmS = null;
        double? capturedTargetCourseDegrees = null;
        double? initialApproachTargetSpeedKmS = null;
        double? initialApproachTargetDirectionDegrees = null;
        double? initialApproachTrailDistanceWorldUnits = null;
        ApproachRoute? initialApproachRoute = null;
        if (matchTargetIndex is { } targetIndex)
        {
            var target = _objects[targetIndex];
            long targetElapsedMs = Math.Max(0, gameTimeMs - target.StartGameTimeMs);
            var targetMotion = PredictMotion(target, targetElapsedMs);
            targetObjectId = command.TargetObjectId;
            if (command.CommandType == ShipEngineCommandTypes.SpeedSynchronization)
                capturedTargetSpeedKmS = targetMotion.SpeedKmS;
            else
                capturedTargetCourseDegrees = targetMotion.Direction;
        }
        else if (approachTargetIndex is not null)
        {
            // Store the target reference AND bake an initial aim point + live target
            // speed/direction right now — not just on first cycle completion. Without
            // this, the snapshot sent out before the first ~1s cycle completes has
            // ActiveEngineCommandType == navigation.approach but null navigation fields;
            // the client's Approach-specific prediction guard (LinearMotionPredictor)
            // then fails and falls through to the generic turn-step fallback, spinning
            // the ship continuously in one direction. While paused this never
            // self-corrects, since game time — and therefore the first cycle — never
            // advances (this was a real, user-reported bug).
            var target = _objects[approachTargetIndex.Value];
            long targetElapsedMs = Math.Max(0, gameTimeMs - target.StartGameTimeMs);
            var targetMotion = PredictMotion(target, targetElapsedMs);

            var approachCommandDef = _registry.CommandDefinitions.GetDefinition(
                _registry.CommandDefinitions.GetIndex(command.CommandType));
            double configuredTrailDistanceWorldUnits =
                (approachCommandDef.TrailDistanceKm ?? 0) * WorldUnitsPerKm;
            long shipElapsedMs = Math.Max(0, gameTimeMs - obj.StartGameTimeMs);
            var shipMotion = PredictMotion(obj, shipElapsedMs);
            double trailDistanceWorldUnits = Math.Max(1, configuredTrailDistanceWorldUnits);
            initialApproachRoute = ApproachLineCaptureMath.Plan(shipMotion, targetMotion.X, targetMotion.Y,
                targetMotion.Direction, targetMotion.SpeedKmS, trailDistanceWorldUnits,
                moduleType.AngularInertiaDegPerSec ?? 0);
            if (initialApproachRoute is null)
                return CommandStartOutcome.Rejected(CommandReasonCodes.NavigationRequiresMotion);
            if (initialApproachRoute.Length < 1e-8)
            {
                _objects[objectIndex] = UpdateEngineMotion(obj, moduleIndex, gameTimeMs,
                    current => current with { ActiveCycle = null }, motion => motion);
                RecordCommandResult(command, CommandResultStatus.Executed, gameTimeMs);
                return CommandStartOutcome.Started;
            }
            targetObjectId = command.TargetObjectId;
            navigateTargetX = targetMotion.X;
            navigateTargetY = targetMotion.Y;
            navPhase = ApproachLineCaptureMath.Phase;
            initialApproachTargetSpeedKmS = targetMotion.SpeedKmS;
            initialApproachTargetDirectionDegrees = targetMotion.Direction;
            initialApproachTrailDistanceWorldUnits = trailDistanceWorldUnits;
        }

        _objects[objectIndex] = UpdateModule(
            obj,
            moduleIndex,
            current => current with
            {
                ActiveCycle = CreateEngineCycle(
                    command.CommandType,
                    gameTimeMs,
                    isAutoRepeat,
                    moduleType,
                    targetObjectId,
                    capturedTargetSpeedKmS,
                    capturedTargetCourseDegrees,
                    commandId: command.CommandId,
                    objectId: command.ObjectId,
                    moduleId: command.ModuleId,
                    targetWorldX: navigateTargetX,
                    targetWorldY: navigateTargetY,
                    navigationPhase: navPhase,
                    navigationEscapeCourseDegrees: initialEscapeCourse,
                    navigationRequiredDepartureDistance: initialRequiredDistance,
                    navigationTargetSpeedKmS: initialApproachTargetSpeedKmS,
                    navigationTargetDirectionDegrees: initialApproachTargetDirectionDegrees,
                    navigationApproachTrailDistanceWorldUnits: initialApproachTrailDistanceWorldUnits,
                    approachRoute: initialApproachRoute)
            });
        return CommandStartOutcome.Started;
    }

    private static int FindModuleIndex(ImmutableArray<InstalledModuleRuntime> modules, string moduleId)
    {
        for (int i = 0; i < modules.Length; i++)
        {
            if (string.Equals(modules[i].ModuleId, moduleId, StringComparison.Ordinal))
                return i;
        }

        return -1;
    }

    private static int FindCargoStackIndex(ImmutableArray<CargoStackRuntime> cargo, int itemTypeIndex)
    {
        for (int i = 0; i < cargo.Length; i++)
        {
            if (cargo[i].ItemTypeIndex == itemTypeIndex)
                return i;
        }

        return -1;
    }

    private static int FindInventoryIndex(ImmutableArray<StationInventoryItemRuntime> inventory, int itemTypeIndex)
    {
        if (inventory.IsDefaultOrEmpty)
            return -1;

        for (int i = 0; i < inventory.Length; i++)
        {
            if (inventory[i].ItemTypeIndex == itemTypeIndex)
                return i;
        }

        return -1;
    }

    private static bool IsEngineCommandType(ModuleTypeDefinition moduleType, string commandType)
    {
        return IsEngineCategory(moduleType) &&
               commandType is (ShipEngineCommandTypes.Accelerate or ShipEngineCommandTypes.Brake or
                   ShipEngineCommandTypes.MaintainSpeed or ShipEngineCommandTypes.TurnLeftStep or
                   ShipEngineCommandTypes.TurnRightStep or ShipEngineCommandTypes.TurnLeftUntilCancel or
                   ShipEngineCommandTypes.TurnRightUntilCancel or ShipEngineCommandTypes.MaintainCourse or
                   ShipEngineCommandTypes.SpeedSynchronization or ShipEngineCommandTypes.DirectionSynchronization or
                   ShipEngineCommandTypes.Orbit or ShipEngineCommandTypes.CancelAll or NavigationComputerCommandTypes.Approach) &&
               moduleType.CommandTypeIds.Contains(commandType, StringComparer.Ordinal);
    }

    // Programmatically constructed legacy registries have no category metadata. Loaded
    // catalogs always declare one, so an explicit non-engine category cannot propel a ship.
    private static bool IsEngineCategory(ModuleTypeDefinition moduleType) =>
        moduleType.CategoryTypeId is null or "module.engine";

    private static bool CanExecuteEngineCommand(InstalledModuleRuntime module, ModuleTypeDefinition moduleType)
    {
        return IsEngineCategory(moduleType) && moduleType.MaxSpeedMps is > 0 &&
               moduleType.TurnStepDegrees is > 0 &&
               moduleType.LinearInertiaMps2 is > 0 &&
               moduleType.AngularInertiaDegPerSec is > 0 &&
               CanExecuteModuleCommand(module);
    }

    private ActiveCycleData CreateEngineCycle(
        string commandType,
        long gameTimeMs,
        bool isAutoRepeat,
        ModuleTypeDefinition moduleType,
        string? targetObjectId = null,
        double? capturedTargetSpeedKmS = null,
        double? capturedTargetCourseDegrees = null,
        string? commandId = null,
        string? objectId = null,
        string? moduleId = null,
        double? targetWorldX = null,
        double? targetWorldY = null,
        string? navigationPhase = null,
        double? navigationEscapeCourseDegrees = null,
        double? navigationRequiredDepartureDistance = null,
        double? navigationTargetSpeedKmS = null,
        double? navigationTargetDirectionDegrees = null,
        double? navigationApproachTrailDistanceWorldUnits = null,
        ApproachRoute? approachRoute = null)
    {
        string cycleId = $"CYC-ENGINE-{++_nextEngineCycleId:D6}";
        // Approach now shares Orbit's faster MinTurnIntervalMs (~250 ms at 4°/s) turn
        // cadence instead of the default ComputeEffectiveCycleTimeMs (~1000 ms). This
        // supersedes the original design (which deliberately left Approach out of this
        // ternary to satisfy "recomputed every second" with zero new constants): with
        // only ~1000 ms between corrections, Approach's turnStepDegrees content value
        // (calibrated for a ~250 ms cadence, e.g. 1° per 250 ms = 4°/s matching
        // AngularInertiaDegPerSec) only delivered 1/4 of its intended turn rate, so each
        // straight-line segment between corrections was 4x longer than intended —
        // producing exactly the wide, slow, non-converging arc reported by the user
        // (story-20260827-083137.md, Post-implementation bug fix #2). Re-reading the
        // live target state at this faster cadence still satisfies "recomputed every
        // second" as a floor — strictly exceeded (fresher, not staler), not violated.
        long durationMs = (commandType == ShipEngineCommandTypes.Orbit ||
                           commandType == NavigationComputerCommandTypes.Approach) &&
                          moduleType.AngularInertiaDegPerSec is { } inertia
            ? MinTurnIntervalMs(inertia)
            : ComputeEffectiveCycleTimeMs(moduleType, commandType);
        if (approachRoute is not null)
            durationMs = Math.Min(durationMs, Math.Max(1, (long)Math.Ceiling(approachRoute.DurationMs - approachRoute.ElapsedMs)));
        return new ActiveCycleData(
            cycleId,
            gameTimeMs,
            durationMs,
            commandType,
            isAutoRepeat,
            targetObjectId,
            capturedTargetSpeedKmS,
            capturedTargetCourseDegrees,
            commandId,
            objectId,
            moduleId,
            targetWorldX,
            targetWorldY,
            NavigationPhase: navigationPhase,
            NavigationEscapeCourseDegrees: navigationEscapeCourseDegrees,
            NavigationRequiredDepartureDistance: navigationRequiredDepartureDistance,
            NavigationTargetSpeedKmS: navigationTargetSpeedKmS,
            NavigationTargetDirectionDegrees: navigationTargetDirectionDegrees,
            NavigationApproachTrailDistanceWorldUnits: navigationApproachTrailDistanceWorldUnits,
            ApproachRoute: approachRoute);
    }

    /// <summary>
    /// Compute the effective cycle duration from the module type's base cycle time
    /// and the command definition's time factor (§56.3).
    /// EffectiveCycleTimeMs = Ceil(BaseCycleTimeMs * TimeFactor / 1000).
    /// </summary>
    private long ComputeEffectiveCycleTimeMs(ModuleTypeDefinition moduleType, string commandType)
    {
        int commandIndex = _registry.CommandDefinitions.GetIndex(commandType);
        var commandDef = _registry.CommandDefinitions.GetDefinition(commandIndex);
        long numerator = moduleType.BaseCycleTimeMs * commandDef.TimeFactor;
        return (numerator + CommandDefinition.Neutral - 1) / CommandDefinition.Neutral;
    }

    private static bool IsUntilCancelTurn(string commandType)
    {
        return commandType == ShipEngineCommandTypes.TurnLeftUntilCancel ||
               commandType == ShipEngineCommandTypes.TurnRightUntilCancel;
    }

    private static bool IsStepTurnCommand(string commandType)
    {
        return commandType == ShipEngineCommandTypes.TurnLeftStep ||
               commandType == ShipEngineCommandTypes.TurnRightStep;
    }

    /// <summary>
    /// Minimum interval between two turns enforced by angular inertia:
    /// Ceil(1000 / AngularInertiaDegPerSec) milliseconds (integer ceil).
    /// E.g. 4 deg/sec → 250 ms, 1 deg/sec → 1000 ms.
    /// </summary>
    private static long MinTurnIntervalMs(int inertiaDegPerSec)
    {
        return (1000 + inertiaDegPerSec - 1) / inertiaDegPerSec;
    }

    private static bool IsCyclicEngineCommand(string commandType)
    {
        return commandType == ShipEngineCommandTypes.Accelerate ||
               commandType == ShipEngineCommandTypes.Brake ||
               IsUntilCancelTurn(commandType) ||
               commandType == ShipEngineCommandTypes.Orbit ||
               commandType == NavigationComputerCommandTypes.Approach;
    }

    private static bool IsMatchEngineCommand(string commandType)
    {
        return commandType == ShipEngineCommandTypes.SpeedSynchronization ||
               commandType == ShipEngineCommandTypes.DirectionSynchronization;
    }

    private void CollectLoadedEngineCycleIds(IEnumerable<SpaceObjectRuntime> objects)
    {
        const string EngineCyclePrefix = "CYC-ENGINE-";
        foreach (var obj in objects)
        {
            foreach (var module in obj.Modules)
            {
                if (module.ActiveCycle is not { } cycle)
                    continue;

                if (cycle.CycleId.StartsWith(EngineCyclePrefix, StringComparison.Ordinal) &&
                    ulong.TryParse(cycle.CycleId[EngineCyclePrefix.Length..], out ulong loadedCycleNumber))
                {
                    _nextEngineCycleId = Math.Max(_nextEngineCycleId, loadedCycleNumber);
                }
            }
        }
    }

    private double? GetMaxSpeedKmS(SpaceObjectRuntime obj)
    {
        foreach (var module in obj.Modules.OrderBy(m => m.ModuleId, StringComparer.Ordinal))
        {
            var moduleType = _registry.ModuleTypes.GetDefinition(module.ModuleTypeIndex);
            if (CanExecuteModuleCommand(module) &&
                IsEngineCategory(moduleType) && moduleType.MaxSpeedMps is > 0)
                return moduleType.MaxSpeedMps.Value / 1000.0;
        }
        return null;
    }

    private EngineManeuverSnapshot? ProjectEngineManeuver(SpaceObjectRuntime obj, long time)
    {
        foreach (var module in obj.Modules)
        {
            if (module.ActiveCycle is not { } cycle) continue;
            var type = _registry.ModuleTypes.GetDefinition(module.ModuleTypeIndex);
            if (!CanExecuteEngineCommand(module, type) || cycle.CommandType is not
                (ShipEngineCommandTypes.Accelerate or ShipEngineCommandTypes.Brake or
                 ShipEngineCommandTypes.TurnLeftStep or ShipEngineCommandTypes.TurnRightStep or
                 ShipEngineCommandTypes.SpeedSynchronization or ShipEngineCommandTypes.DirectionSynchronization)) continue;
            // A zero-duration cycle has no scheduled deadline: it completes at
            // the next positive advance, including advances between guidance ticks.
            bool onUpdate = cycle.DurationMs == 0;
            long completion = onUpdate ? time : cycle.StartedGameTimeMs + cycle.DurationMs;
            double sign = cycle.CommandType == ShipEngineCommandTypes.Brake ? -1 : 1;
            bool changesSpeed = cycle.CommandType is ShipEngineCommandTypes.Accelerate or ShipEngineCommandTypes.Brake;
            var target = cycle.TargetObjectId is { } id ? _objects.FirstOrDefault(o =>
                o.InitialMotion.ObjectId == id && (o.IsKnown || id == PlayerShipObjectId)) : null;
            return new(cycle.CommandType, Math.Max(0, completion - time), cycle.DurationMs, cycle.IsAutoRepeat,
                changesSpeed ? sign * (type.LinearInertiaMps2 ?? 0) / 1000.0 : 0,
                changesSpeed ? sign * ComputeLinearInertiaDeltaKmS(obj, type, completion) : 0,
                cycle.CommandType == ShipEngineCommandTypes.TurnLeftStep ? -Math.Abs(type.TurnStepDegrees ?? 0) :
                cycle.CommandType == ShipEngineCommandTypes.TurnRightStep ? Math.Abs(type.TurnStepDegrees ?? 0) : 0,
                cycle.CapturedTargetSpeedKmS, cycle.CapturedTargetCourseDegrees,
                target?.InitialMotion.Orbit, target?.InitialMotion.Orbit is null ? null : time,
                target?.InitialMotion.WorldOffsetX ?? 0, target?.InitialMotion.WorldOffsetY ?? 0,
                CompletesOnMotionUpdate: onUpdate, MotionSampleTimeMs: onUpdate ? time : null);
        }
        return null;
    }

    private ActiveEngineCycleMotion GetActiveEngineCycleMotion(SpaceObjectRuntime obj, long gameTimeMs)
    {
        for (int moduleIndex = 0; moduleIndex < obj.Modules.Length; moduleIndex++)
        {
            var module = obj.Modules[moduleIndex];
            if (module.ActiveCycle is not { } cycle)
                continue;

            var moduleType = _registry.ModuleTypes.GetDefinition(module.ModuleTypeIndex);
            if (!IsEngineCommandType(moduleType, cycle.CommandType) || !CanExecuteEngineCommand(module, moduleType))
                continue;

            if (cycle.CommandType == ShipEngineCommandTypes.Orbit)
            {
                // Navigation cycles report their authoritative world target and the
                // module's angular inertia — the client-side trajectory projector uses
                // these to draw the future path without any engine math of its own.
                long remainingMs = Math.Max(1, cycle.StartedGameTimeMs + cycle.DurationMs - gameTimeMs);
                return new ActiveEngineCycleMotion(
                    cycle.CommandType,
                    Math.Abs(moduleType.TurnStepDegrees!.Value),
                    remainingMs,
                    cycle.DurationMs,
                    cycle.TargetWorldX,
                    cycle.TargetWorldY,
                    moduleType.AngularInertiaDegPerSec ?? 0,
                    NavigationLockedCourseDegrees: cycle.NavigationLockedCourseDegrees,
                    NavigationPhase: cycle.NavigationPhase,
                    NavigationEscapeCourseDegrees: cycle.NavigationEscapeCourseDegrees,
                    NavigationRequiredDepartureDistance: cycle.NavigationRequiredDepartureDistance);
            }

            if (cycle.CommandType == NavigationComputerCommandTypes.Approach)
            {
                // Coordinates must have the snapshot's timestamp, not the preceding
                // cycle boundary, so prediction extrapolates the target exactly once.
                var liveTarget = _objects.FirstOrDefault(o => o.InitialMotion.ObjectId == cycle.TargetObjectId);
                var targetMotion = liveTarget is null ? null : PredictMotion(liveTarget,
                    Math.Max(0, gameTimeMs - liveTarget.StartGameTimeMs));
                long remainingMs = Math.Max(1, cycle.StartedGameTimeMs + cycle.DurationMs - gameTimeMs);
                return new ActiveEngineCycleMotion(
                    cycle.CommandType,
                    Math.Abs(moduleType.TurnStepDegrees ?? 0),
                    remainingMs,
                    cycle.DurationMs,
                    targetMotion?.X ?? cycle.TargetWorldX,
                    targetMotion?.Y ?? cycle.TargetWorldY,
                    moduleType.AngularInertiaDegPerSec ?? 0,
                    // Reuses the Orbit-origin NavigationLockedCourseDegrees field,
                    // cycle-scoped for Approach — see ApplyApproachStep's doc-comment.
                    NavigationLockedCourseDegrees: cycle.NavigationLockedCourseDegrees,
                    NavigationPhase: cycle.NavigationPhase,
                    NavigationEscapeCourseDegrees: cycle.NavigationEscapeCourseDegrees,
                    NavigationRequiredDepartureDistance: cycle.NavigationRequiredDepartureDistance,
                    NavigationTargetSpeedKmS: targetMotion?.SpeedKmS ?? cycle.NavigationTargetSpeedKmS,
                    NavigationTargetDirectionDegrees: targetMotion?.Direction ?? cycle.NavigationTargetDirectionDegrees,
                    NavigationApproachTrailDistanceWorldUnits:
                        cycle.NavigationApproachTrailDistanceWorldUnits,
                    ApproachRoute: cycle.ApproachRoute is { } route
                        ? route with { ElapsedMs = route.ElapsedMs + gameTimeMs - cycle.StartedGameTimeMs }
                        : null);
            }

            if (!IsUntilCancelTurn(cycle.CommandType))
                return new ActiveEngineCycleMotion(cycle.CommandType, 0, 0, 0);

            int turnSign = cycle.CommandType == ShipEngineCommandTypes.TurnLeftUntilCancel ? -1 : 1;
            long turnRemainingMs = Math.Max(1, cycle.StartedGameTimeMs + cycle.DurationMs - gameTimeMs);
            return new ActiveEngineCycleMotion(
                cycle.CommandType,
                turnSign * moduleType.TurnStepDegrees!.Value,
                turnRemainingMs,
                cycle.DurationMs);
        }

        return default;
    }

    private ObjectMotionSnapshot? FlightTarget(string? id, long time)
    {
        if (id == null || id == PlayerShipObjectId) return null;
        var obj = _objects.FirstOrDefault(o => o.InitialMotion.ObjectId == id && !o.IsDestroyed && o.IsKnown);
        return obj == null ? ObservedGroup(id, time) : RuntimeMotion.At(obj, time);
    }

    private void AdvanceMotionTo(long gameTimeMs, Func<long, long> surveyCalendarAt)
    {
        if (IsStoppedByStationSecurity) return;
        int shuttle = FreeFlyingRescue();
        if (!HasFlight && !CycleHelp && shuttle < 0 && !ChapterServices && _demoCampaign.PirateWorld is null && !HasResourceSurveys && !_dialogue.Progress.SecurityIncidents.Any(i => !i.Completed))
        {
            CompleteActiveEngineCycles(gameTimeMs);
            _appliedMotionTimeMs = gameTimeMs;
            RefreshCycleOrder();
            return;
        }
        // Visit steering boundaries and security deadlines in time order. Predicting
        // straight across an unapplied turn gives the wrong position at a deadline.
        while (true)
        {
            long next = gameTimeMs;
            next = Math.Min(next, NextPirateControlTime());
            foreach (var obj in _objects)
            {
                if (obj.InitialMotion.ObjectId != PlayerShipObjectId) continue;
                foreach (var module in obj.Modules)
                {
                    if (module.ActiveCycle is not { } cycle || cycle.StartedGameTimeMs >= gameTimeMs) continue;
                    if (cycle.DurationMs > 0)
                        next = Math.Min(next, cycle.StartedGameTimeMs + cycle.DurationMs);
                    else if (shuttle >= 0 && _demoDefinitions.ChapterOne &&
                        _scenarioContext is { ArrivalReached: true, FirstDocked: false } or { AutoDock: true } &&
                        cycle.TargetObjectId == AuroraRoute.StationId && IsMatchEngineCommand(cycle.CommandType))
                        next = Math.Min(next, cycle.StartedGameTimeMs + 1);
                }
            }
            foreach (var incident in _dialogue.Progress.SecurityIncidents)
                if (!incident.Completed && incident.DeadlineGameTimeMs <= gameTimeMs &&
                    _objects.Any(o => o.InitialMotion.ObjectId == PlayerShipObjectId && !o.IsDestroyed) &&
                    _objects.Any(o => o.InitialMotion.ObjectId == incident.StationObjectId && o.SecurityZoneRadiusKm is not null))
                    next = Math.Min(next, incident.DeadlineGameTimeMs);
            var timing = PlanArrival(next);
            long? atEvent = timing == null ? null : _appliedMotionTimeMs + timing.Value.OffsetMs;
            if (atEvent.HasValue) next = atEvent.Value;
            if (shuttle >= 0 && next > _appliedMotionTimeMs)
            {
                next = LimitRescueStep(shuttle, next);
                next = ObserveAuroraArrival(shuttle, next, surveyCalendarAt);
            }
            next = LimitPortStep(next);
            bool flightAtStart = HasFlight;
            _observedAtStepStart = flightAtStart && _flight?.TargetId is { } id ? ObservedGroup(id, _appliedMotionTimeMs) : null;
            var pirateStep = AdvancePirateWorld(next);
            next = pirateStep.Time;
            if (ChapterServices && next > _appliedMotionTimeMs) ObserveDeliveryContacts(next, surveyCalendarAt);
            if (shuttle >= 0 && next > _appliedMotionTimeMs) DebitRescueFuel(shuttle, next);
            AdvanceFlight(next);
            _observedAtStepStart = null;
            if (flightAtStart && pirateStep.Stopped && _demoCampaign.PirateWorld?.Groups.Any(g => !g.Retired && g.Phase == "captured") == true)
                InterruptCapturedFlight();
            _appliedMotionTimeMs = next;
            ValidateResourceSurveys(next, surveyCalendarAt);
            UpdateStationSecurity(next);
            if (IsStoppedByStationSecurity) return;
            var dockingCycle = shuttle >= 0 && _demoDefinitions.ChapterOne
                ? _objects[shuttle].Modules.FirstOrDefault(m => m.ModuleId == "rescue-engine")?.ActiveCycle : null;
            CompleteActiveEngineCycles(next);
            RefreshCycleOrder();
            AdvanceThreatRoute(next);
            UpdateStationSecurity(next);
            ValidateResourceSurveys(next, surveyCalendarAt);
            if (!pirateStep.Stopped && _flight is { Status: FlightStatus.Running, Phase: "PortReady" })
            {
                _auroraStop = new(surveyCalendarAt(next), SimulationSpeed.Speed0, next);
                return;
            }
            if (shuttle >= 0 && _demoDefinitions.ChapterOne && CheckDockStep(next, dockingCycle))
            {
                _auroraStop = new(surveyCalendarAt(next), SimulationSpeed.Speed0, next);
                return;
            }
            if (pirateStep.Stopped)
            {
                _piratePauseClock = new(surveyCalendarAt(next), SimulationSpeed.Speed0, next);
                return;
            }
            if (ApplyArrival(next, surveyCalendarAt, flightAtStart, atEvent == next ? timing : null)) return;
            if (next >= gameTimeMs) break;
        }
    }

    private void CompleteActiveEngineCycles(long gameTimeMs)
    {
        for (int objectIndex = 0; objectIndex < _objects.Count; objectIndex++)
        {
            var obj = _objects[objectIndex];
            if (!string.Equals(obj.InitialMotion.ObjectId, PlayerShipObjectId, StringComparison.Ordinal))
                continue;

            for (int moduleIndex = 0; moduleIndex < obj.Modules.Length; moduleIndex++)
            {
                while (true)
                {
                    var module = obj.Modules[moduleIndex];
                    if (module.ActiveCycle is
                        {
                            CommandType: ShipEngineCommandTypes.Orbit,
                            TargetWorldX: double tx, TargetWorldY: double ty
                        } pass &&
                        gameTimeMs > pass.StartedGameTimeMs && CanExecuteEngineCommand(module, _registry.ModuleTypes.GetDefinition(module.ModuleTypeIndex)))
                    {
                        long from = Math.Max(pass.StartedGameTimeMs, obj.StartGameTimeMs);
                        long to = Math.Min(gameTimeMs, pass.StartedGameTimeMs + pass.DurationMs);
                        var start = RuntimeMotion.At(obj, from);
                        var end = RuntimeMotion.At(obj, Math.Max(from, to));
                        if (to >= from && NavigationWaypointMath.FirstEntry(start.X, start.Y, end.X, end.Y, tx, ty) is double fraction)
                        {
                            long hit = from + (long)Math.Ceiling((to - from) * fraction - 1e-10);
                            _objects[objectIndex] = obj = UpdateEngineMotion(obj, moduleIndex, hit, m => m with { ActiveCycle = null }, m => m);
                            RecordCommandResultFromCycle(pass, CommandResultStatus.Executed, hit);
                            RecordShipEvent(obj.InitialMotion.ObjectId, module.ModuleId, ShipEventTypes.CommandCompleted, null, hit);
                            break;
                        }
                    }
                    if (module.ActiveCycle is not { } cycle || gameTimeMs <= cycle.StartedGameTimeMs ||
                        gameTimeMs - cycle.StartedGameTimeMs < cycle.DurationMs)
                    {
                        break;
                    }

                    var moduleType = _registry.ModuleTypes.GetDefinition(module.ModuleTypeIndex);
                    if (!IsEngineCommandType(moduleType, cycle.CommandType) || !CanExecuteEngineCommand(module, moduleType))
                    {
                        // Derive interruption reason from module state before clearing the cycle.
                        string? interruptReason = module.Destroyed || module.StructurePoints <= 0
                            ? ShipEventReasonCodes.ModuleDestroyed
                            : !string.Equals(module.PowerState, "On", StringComparison.Ordinal)
                                ? ShipEventReasonCodes.PowerOff
                                : !string.Equals(module.OperationalState, "Ready", StringComparison.Ordinal)
                                    ? ShipEventReasonCodes.ModuleDisabled
                                    : ShipEventReasonCodes.IncompatibleState;

                        // §56.5: write CommandResult(Cancelled) → write ShipEvent.
                        RecordCommandResultFromCycle(cycle, CommandResultStatus.Cancelled, gameTimeMs, interruptReason);
                        _objects[objectIndex] = UpdateEngineMotion(obj, moduleIndex, gameTimeMs,
                            current => current with { ActiveCycle = null }, motion => motion);
                        obj = _objects[objectIndex];
                        RecordShipEvent(obj.InitialMotion.ObjectId, module.ModuleId,
                            ShipEventTypes.CycleInterrupted, interruptReason, gameTimeMs);
                        break;
                    }

                    // Checkpoint 3: an Approach cycle whose target has disappeared from the
                    // world (destroyed, or otherwise no longer resolvable) cancels the same
                    // way the module-unavailable check above does — CommandResult(Cancelled)
                    // + ShipEvent(CycleInterrupted), reusing CommandReasonCodes.UnknownTarget
                    // (no new reason code invented for this).
                    if (cycle.CommandType == NavigationComputerCommandTypes.Approach &&
                        (cycle.TargetObjectId is null ||
                         !_objects.Exists(o => !o.IsDestroyed && string.Equals(
                             o.InitialMotion.ObjectId, cycle.TargetObjectId, StringComparison.Ordinal))))
                    {
                        RecordCommandResultFromCycle(cycle, CommandResultStatus.Cancelled, gameTimeMs,
                            CommandReasonCodes.UnknownTarget);
                        _objects[objectIndex] = UpdateEngineMotion(obj, moduleIndex, gameTimeMs,
                            current => current with { ActiveCycle = null }, motion => motion);
                        obj = _objects[objectIndex];
                        RecordShipEvent(obj.InitialMotion.ObjectId, module.ModuleId,
                            ShipEventTypes.CycleInterrupted, CommandReasonCodes.UnknownTarget, gameTimeMs);
                        break;
                    }

                    long completionGameTimeMs = cycle.DurationMs == 0
                        ? gameTimeMs
                        : cycle.StartedGameTimeMs + cycle.DurationMs;
                    ActiveCycleData? nextCycle = cycle.IsAutoRepeat
                        ? CreateEngineCycle(cycle.CommandType, completionGameTimeMs, isAutoRepeat: true, moduleType,
                            targetObjectId: cycle.TargetObjectId,
                            commandId: cycle.CommandId, objectId: cycle.ObjectId, moduleId: cycle.ModuleId,
                            targetWorldX: cycle.TargetWorldX, targetWorldY: cycle.TargetWorldY,
                            navigationPhase: cycle.NavigationPhase,
                            navigationEscapeCourseDegrees: cycle.NavigationEscapeCourseDegrees,
                            navigationRequiredDepartureDistance: cycle.NavigationRequiredDepartureDistance,
                            navigationTargetSpeedKmS: cycle.NavigationTargetSpeedKmS,
                            navigationTargetDirectionDegrees: cycle.NavigationTargetDirectionDegrees,
                            navigationApproachTrailDistanceWorldUnits:
                                cycle.NavigationApproachTrailDistanceWorldUnits,
                            approachRoute: cycle.ApproachRoute)
                        : null;
                    _objects[objectIndex] = ApplyCompletedEngineCommand(
                        obj,
                        moduleIndex,
                        moduleType,
                        cycle,
                        completionGameTimeMs,
                        nextCycle);
                    obj = _objects[objectIndex];

                    // Approach's steering checkpoints belong to one finite maneuver.
                    // Publishing completion at every checkpoint floods the transport at
                    // x100 (400 events/real second) and falsely reports unfinished work
                    // as complete. Cancellation/interruption still report above.
                    bool navigating = cycle.CommandType is NavigationComputerCommandTypes.Approach or ShipEngineCommandTypes.Orbit &&
                        obj.Modules[moduleIndex].ActiveCycle?.CommandType == cycle.CommandType;
                    if (!navigating)
                    {
                        RecordCommandResultFromCycle(cycle, CommandResultStatus.Executed, completionGameTimeMs);
                        RecordShipEvent(obj.InitialMotion.ObjectId, module.ModuleId,
                            ShipEventTypes.CommandCompleted, reasonCode: null, completionGameTimeMs);
                    }

                    if (!cycle.IsAutoRepeat)
                        break;
                }
            }
        }
    }

    private SpaceObjectRuntime ApplyCompletedEngineCommand(
        SpaceObjectRuntime obj,
        int moduleIndex,
        ModuleTypeDefinition moduleType,
        ActiveCycleData cycle,
        long gameTimeMs,
        ActiveCycleData? nextCycle)
    {
        // Orbital targets have an analytic, continuously changing tangent. Sample at
        // this cycle's physical completion epoch; preserve captured legacy semantics.
        if (IsMatchEngineCommand(cycle.CommandType) && cycle.TargetObjectId is { } matchId &&
            _objects.FirstOrDefault(o => o.InitialMotion.ObjectId == matchId) is { } match &&
            match.InitialMotion.Orbit is not null)
        {
            var tangent = RuntimeMotion.At(match, gameTimeMs);
            cycle = cycle with
            {
                CapturedTargetSpeedKmS = tangent.SpeedKmS,
                CapturedTargetCourseDegrees = tangent.Direction
            };
        }
        return cycle.CommandType switch
        {
            ShipEngineCommandTypes.Accelerate => UpdateEngineMotion(
                obj,
                moduleIndex,
                gameTimeMs,
                module => module with { ActiveCycle = nextCycle },
                motion => motion with
                {
                    SpeedKmS = Math.Min(
                        moduleType.MaxSpeedMps!.Value / 1000.0,
                        motion.SpeedKmS + ComputeLinearInertiaDeltaKmS(obj, moduleType, gameTimeMs))
                }),

            ShipEngineCommandTypes.Brake => UpdateEngineMotion(
                obj,
                moduleIndex,
                gameTimeMs,
                module => module with { ActiveCycle = nextCycle },
                motion => motion with
                {
                    SpeedKmS = Math.Max(
                        0,
                        motion.SpeedKmS - ComputeLinearInertiaDeltaKmS(obj, moduleType, gameTimeMs))
                }),

            ShipEngineCommandTypes.TurnLeftStep or ShipEngineCommandTypes.TurnLeftUntilCancel => ApplyTurn(
                obj,
                moduleIndex,
                moduleType,
                turnSign: -1,
                gameTimeMs,
                nextCycle),

            ShipEngineCommandTypes.TurnRightStep or ShipEngineCommandTypes.TurnRightUntilCancel => ApplyTurn(
                obj,
                moduleIndex,
                moduleType,
                turnSign: 1,
                gameTimeMs,
                nextCycle),

            // Legacy match cycles (§56.9) use the scalar captured at cycle start;
            // later target changes or the target disappearing do not affect the result.
            // SpeedSynchronization changes only the scalar speed (course untouched),
            // DirectionSynchronization changes only the course (speed untouched).
            // The captured value may exceed the ship's own MaxSpeedKmS (it came from a real
            // object), so speed is clamped the same way Accelerate clamps.
            // Legacy-save guard: a match cycle loaded from a save written by older code may
            // have a null captured field (match commands then passed without a target) —
            // such a cycle completes as a no-op instead of throwing.
            ShipEngineCommandTypes.SpeedSynchronization when cycle.CapturedTargetSpeedKmS is { } capturedSpeedKmS => UpdateEngineMotion(
                obj,
                moduleIndex,
                gameTimeMs,
                module => module with { ActiveCycle = nextCycle },
                motion => motion with
                {
                    SpeedKmS = Math.Min(moduleType.MaxSpeedMps!.Value / 1000.0, capturedSpeedKmS)
                }),

            ShipEngineCommandTypes.DirectionSynchronization when cycle.CapturedTargetCourseDegrees is { } capturedCourseDegrees => UpdateEngineMotion(
                obj,
                moduleIndex,
                gameTimeMs,
                module => module with { ActiveCycle = nextCycle },
                motion => motion with
                {
                    Direction = NormalizeDirection(capturedCourseDegrees)
                }),

            // Navigation (engine.orbit): one discrete turn step per cycle
            // (DurationMs = MinTurnIntervalMs, so ~250 ms per step at 4 deg/sec), heading
            // for the authoritative world target. On arrival the auto-repeat chain is cut
            // (nextCycle = null) — the cycle completes normally, writing CommandResult(Executed)
            // + ShipEvent(CommandCompleted) in CompleteActiveEngineCycles. Legacy-save guard:
            // a navigation cycle loaded from a save written by older code may have null
            // target coordinates — such a cycle completes as a no-op instead of throwing.
            ShipEngineCommandTypes.Orbit when cycle.TargetWorldX is { } targetX && cycle.TargetWorldY is { } targetY =>
                ApplyNavigationStep(obj, moduleIndex, moduleType, targetX, targetY, gameTimeMs, nextCycle),

            ShipEngineCommandTypes.Orbit => obj,

            // Trailing-pursuit navigation (navigation.approach): re-aims fresh from the
            // target's live state every completed cycle (never locks a permanent course,
            // unlike Orbit). Target-existence was already verified by
            // CompleteActiveEngineCycles right before calling this method, so
            // TargetObjectId is guaranteed resolvable here; the `when` guard is a
            // legacy-save no-op safeguard only (a cycle loaded from a save written by
            // older code may have a null TargetObjectId).
            NavigationComputerCommandTypes.Approach when cycle.TargetObjectId is { } approachTargetId =>
                ApplyApproachStep(obj, moduleIndex, moduleType, approachTargetId, cycle, gameTimeMs, nextCycle),

            NavigationComputerCommandTypes.Approach => obj,

            _ => UpdateEngineMotion(obj, moduleIndex, gameTimeMs,
                module => module with { ActiveCycle = nextCycle }, motion => motion)
        };
    }

    /// <summary>
    /// Advance the committed route without changing speed. Replan only for a changed
    /// target trajectory; old saved cycles migrate to a route at their next boundary.
    /// </summary>
    private SpaceObjectRuntime ApplyApproachStep(
        SpaceObjectRuntime obj, int moduleIndex, ModuleTypeDefinition moduleType,
        string targetObjectId, ActiveCycleData cycle, long gameTimeMs, ActiveCycleData? nextCycle)
    {
        var target = _objects.Single(o => o.InitialMotion.ObjectId == targetObjectId);
        var targetMotion = PredictMotion(target, Math.Max(0, gameTimeMs - target.StartGameTimeMs));
        ObjectMotionSnapshot? shipMotion = null;
        var route = cycle.ApproachRoute;
        bool replan = route is null || route.PlannerVersion != ApproachLineCaptureMath.PlannerVersion ||
            ApproachLineCaptureMath.TargetChanged(route, targetMotion, cycle.DurationMs);
        bool complete = !replan && route!.ElapsedMs + cycle.DurationMs >= route.DurationMs - 1e-7;
        if (complete)
        {
            shipMotion = PredictMotion(obj, Math.Max(0, gameTimeMs - obj.StartGameTimeMs));
            if (!ApproachLineCaptureMath.IsAlignedBehind(shipMotion, targetMotion))
            {
                replan = true;
                complete = false;
            }
        }
        if (replan)
        {
            shipMotion ??= PredictMotion(obj, Math.Max(0, gameTimeMs - obj.StartGameTimeMs));
            route = ApproachLineCaptureMath.Plan(shipMotion, targetMotion.X, targetMotion.Y,
                targetMotion.Direction, targetMotion.SpeedKmS,
                cycle.NavigationApproachTrailDistanceWorldUnits ?? 10, moduleType.AngularInertiaDegPerSec ?? 0);
            complete = route is null || route.Length < 1e-8;
        }
        else if (route is not null)
            route = route with { ElapsedMs = route.ElapsedMs + cycle.DurationMs };
        if (nextCycle is not null)
            nextCycle = nextCycle with
            {
                NavigationPhase = ApproachLineCaptureMath.Phase,
                ApproachRoute = route,
                DurationMs = route is null ? nextCycle.DurationMs : Math.Min(nextCycle.DurationMs,
                    Math.Max(1, (long)Math.Ceiling(route.DurationMs - route.ElapsedMs))),
                TargetWorldX = targetMotion.X,
                TargetWorldY = targetMotion.Y,
                NavigationTargetSpeedKmS = targetMotion.SpeedKmS,
                NavigationTargetDirectionDegrees = targetMotion.Direction,
                NavigationLockedCourseDegrees = null,
                NavigationEscapeCourseDegrees = null,
                NavigationRequiredDepartureDistance = null
            };
        if (!replan && !complete && nextCycle is not null)
        {
            // The route predicts from its immutable origin. Rebasing the ship's
            // motion record at every steering checkpoint only allocates another
            // pose; the route and cycle already carry the exact elapsed time.
            return obj with
            {
                Modules = obj.Modules.SetItem(moduleIndex,
                    obj.Modules[moduleIndex] with { ActiveCycle = nextCycle })
            };
        }
        return UpdateEngineMotion(obj, moduleIndex, gameTimeMs,
            module => module with { ActiveCycle = complete ? null : nextCycle }, motion => motion);
    }

    private ObjectMotionSnapshot PredictMotion(SpaceObjectRuntime obj, long elapsedMs)
    {
        long until = obj.StartGameTimeMs + elapsedMs;
        if (until > _appliedMotionTimeMs && PreviewFlight(obj, until) is { } prediction) return prediction.Ship;
        return RuntimeMotion.At(obj, until);
    }
    private static double ComputeLinearInertiaDeltaKmS(
        SpaceObjectRuntime obj, ModuleTypeDefinition moduleType, long gameTimeMs)
    {
        long elapsedMs = Math.Max(0, gameTimeMs - obj.StartGameTimeMs);
        return moduleType.LinearInertiaMps2!.Value / 1000.0 * (elapsedMs / 1000.0);
    }

    private SpaceObjectRuntime ApplyTurn(
        SpaceObjectRuntime obj,
        int moduleIndex,
        ModuleTypeDefinition moduleType,
        int turnSign,
        long gameTimeMs,
        ActiveCycleData? nextCycle)
    {
        return UpdateEngineMotion(
            obj,
            moduleIndex,
            gameTimeMs,
            module => module with { ActiveCycle = nextCycle, LastTurnGameTimeMs = gameTimeMs },
            motion => motion with
            {
                Direction = NormalizeDirection(motion.Direction + turnSign * moduleType.TurnStepDegrees!.Value)
            });
    }

    /// <summary>
    /// Apply one discrete navigation step toward an authoritative world target
    /// (engine.orbit). Uses the same roll-then-apply shape as every other
    /// cycle completion (via <see cref="UpdateEngineMotion"/>): the ship's motion is
    /// rolled forward to the completion time, then NavigationWaypointMath decides the
    /// turn delta for THIS step. When the ship has arrived (within ArrivalEpsilon, or
    /// course-locked with the target dead ahead), nextCycle is dropped — the auto-repeat
    /// chain stops and the cycle completes.
    /// </summary>
    private SpaceObjectRuntime ApplyNavigationStep(
        SpaceObjectRuntime obj,
        int moduleIndex,
        ModuleTypeDefinition moduleType,
        double targetX,
        double targetY,
        long gameTimeMs,
        ActiveCycleData? nextCycle)
    {
        var cycle = obj.Modules[moduleIndex].ActiveCycle;
        long elapsedMs = Math.Max(0, gameTimeMs - obj.StartGameTimeMs);
        // First contact is checked on the elapsed segment before the turn boundary.
        var currentMotion = PredictMotion(obj, elapsedMs);

        // Staged navigation: use StagedStep for EscapeTurn / EscapeDepart / Approach.
        var stepTimeMs = MinTurnIntervalMs(moduleType.AngularInertiaDegPerSec!.Value);
        var staged = NavigationWaypointMath.StagedStep(
            currentMotion.X, currentMotion.Y,
            currentMotion.Direction, currentMotion.SpeedKmS,
            targetX, targetY,
            moduleType.TurnStepDegrees!.Value,
            moduleType.AngularInertiaDegPerSec!.Value,
            stepTimeMs,
            phase: cycle?.NavigationPhase,
            lockedCourseDegrees: cycle?.NavigationLockedCourseDegrees,
            escapeCourseDegrees: cycle?.NavigationEscapeCourseDegrees,
            requiredDepartureDistance: cycle?.NavigationRequiredDepartureDistance);

        if (nextCycle is not null)
        {
            bool enteringApproach = string.Equals(
                staged.NextNavigationPhase, "Approach", StringComparison.Ordinal);
            nextCycle = nextCycle with
            {
                NavigationLockedCourseDegrees = enteringApproach
                    ? null
                    : staged.LockedCourseDegrees ?? nextCycle.NavigationLockedCourseDegrees,
                NavigationPhase = staged.NextNavigationPhase ?? nextCycle.NavigationPhase,
                NavigationEscapeCourseDegrees = staged.EscapeCourseDegrees ?? nextCycle.NavigationEscapeCourseDegrees,
                NavigationRequiredDepartureDistance = staged.RequiredDepartureDistance ?? nextCycle.NavigationRequiredDepartureDistance,
            };
        }

        return UpdateEngineMotion(
            obj,
            moduleIndex,
            gameTimeMs,
            module => module with
            {
                ActiveCycle = nextCycle,
                LastTurnGameTimeMs = staged.TurnDeltaDegrees != 0 ? gameTimeMs : module.LastTurnGameTimeMs
            },
            motion => staged.TurnDeltaDegrees != 0
                ? motion with { Direction = NormalizeDirection(motion.Direction + staged.TurnDeltaDegrees) }
                : motion);
    }

    private SpaceObjectRuntime UpdateEngineMotion(
        SpaceObjectRuntime obj,
        int moduleIndex,
        long gameTimeMs,
        Func<InstalledModuleRuntime, InstalledModuleRuntime> updateModule,
        Func<ObjectMotionSnapshot, ObjectMotionSnapshot> updateMotion)
    {
        long elapsedMs = Math.Max(0, gameTimeMs - obj.StartGameTimeMs);
        var currentMotion = PredictMotion(obj, elapsedMs);
        var modules = obj.Modules.SetItem(moduleIndex, updateModule(obj.Modules[moduleIndex]));

        return obj with
        {
            InitialMotion = updateMotion(currentMotion),
            StartGameTimeMs = gameTimeMs,
            Modules = modules
        };
    }

    private static SpaceObjectRuntime UpdateModule(
        SpaceObjectRuntime obj,
        int moduleIndex,
        Func<InstalledModuleRuntime, InstalledModuleRuntime> updateModule)
    {
        return obj with { Modules = obj.Modules.SetItem(moduleIndex, updateModule(obj.Modules[moduleIndex])) };
    }

    private static double NormalizeDirection(double degrees)
    {
        double normalized = degrees % 360;
        return normalized < 0 ? normalized + 360 : normalized;
    }
}

internal sealed record SpaceObjectRuntime(
    ObjectMotionSnapshot InitialMotion,
    string ObjectType,
    long StartGameTimeMs,
    ImmutableArray<InstalledModuleRuntime> Modules,
    string? Name = null,
    string PersistenceType = "Permanent",
    long? MassKg = null,
    string? CompositionType = null,
    bool IsKnown = false,
    /// <summary>
    /// Path to this object's graphical representation, carried forward from the
    /// scenario/save (see <see cref="DeepSpaceSaga.Engine.Scenario.SpaceObjectData.Image"/>).
    /// Null means no image is assigned yet.
    /// </summary>
    string? Image = null,
    /// <summary>
    /// Hull grid geometry carried forward from the scenario/save (requirements §57).
    /// Required (non-null) whenever Modules is non-empty — see ValidateModulePlacement.
    /// </summary>
    HullLayoutData? HullLayout = null,
    /// <summary>Authoritative docking state (navigation.dock). Source of truth for
    /// <see cref="ObjectMotionSnapshot.IsDocked"/>, projected onto the outgoing snapshot
    /// row in BuildSnapshot the same way ObjectType/DisplayName are.</summary>
    bool IsDocked = false,
    /// <summary>ObjectId of the station this object is docked to. Null unless <see cref="IsDocked"/>.</summary>
    string? DockedStationObjectId = null,
    /// <summary>
    /// Station's Credits balance (DB\Documentation\02-FirstRelease\Mechanics\Money.md). Only meaningful for
    /// ObjectType == Station; 0 for every other object type (never RNG-resolved for them).
    /// </summary>
    long Credits = 0,
    /// <summary>
    /// Station's price coefficient, fixed-point where 1000 == 1.0x (DB\Documentation\02-FirstRelease\
    /// Mechanics\StationInventory.md's 0.5..2.0 range == 500..2000). Only meaningful for
    /// ObjectType == Station; 1000 (neutral) for every other object type.
    /// </summary>
    int PriceCoefficient = 1000,
    /// <summary>
    /// Station's tradeable stock, one entry per sellable item type. Only meaningful for
    /// ObjectType == Station; empty for every other object type.
    /// </summary>
    ImmutableArray<StationInventoryItemRuntime> Inventory = default,
    ImmutableHashSet<string>? ExplicitInventoryItemTypeIds = null,
    /// <summary>
    /// Station's size classification (§59), resolved once by
    /// <see cref="SimulationEngine.ResolveStationSize"/> and then persisted explicitly — same
    /// "resolved once, explicit from then on" shape as <see cref="Credits"/>, except this is
    /// never RNG-generated (story-20260825-084409 Batch 2 instruction). Only meaningful for
    /// ObjectType == Station; <see cref="StationSize.Medium"/> (neutral placeholder, never
    /// read) for every other object type.
    /// </summary>
    StationSize StationSize = StationSize.Medium,
    /// <summary>
    /// Station's producing-module instances (§59 "Производящие модули станции"). Fully
    /// explicit, never RNG-generated. Only meaningful for ObjectType == Station; empty for
    /// every other object type.
    /// </summary>
    ImmutableArray<StationProducingModuleRuntime> ProducingModules = default,
    /// <summary>
    /// Station's active events/buffs/debuffs (§59, story-20260825-084409 CP-3 — schema +
    /// persistence only). Only meaningful for ObjectType == Station; empty for every other
    /// object type and for every station no scenario/save ever populates one for.
    /// </summary>
    ImmutableArray<StationEventRuntime> Events = default,
    /// <summary>
    /// Ship's crew members (story-20260901-112254). Only meaningful for
    /// ObjectType == PlayerShip or NpcShip; empty for every other object type.
    /// </summary>
    ImmutableArray<CrewMemberRuntime> Crew = default,
    /// <summary>
    /// Station's named crew members (director/dock operator etc.) — independent of
    /// <see cref="Crew"/>/<see cref="CrewMemberRuntime"/> (cosmetic/narrative only, not
    /// PlayerShip cabin-occupancy accounting). Only meaningful for ObjectType == Station;
    /// empty for every other object type.
    /// </summary>
    ImmutableArray<StationCrewMemberRuntime> StationCrew = default,
    /// <summary>
    /// Ship captain's display name — an independent named fact, not derived from
    /// <see cref="Crew"/>[0]/<see cref="CrewMemberRuntime"/>. Only meaningful for
    /// ObjectType == PlayerShip or NpcShip; null for every other object type.
    /// </summary>
    string? CaptainDisplayName = null,
    /// <summary>Ship captain's portrait image path; see <see cref="CaptainDisplayName"/>.</summary>
    string? CaptainPortraitImage = null,
    long? PortFeeCreditsPerDay = null,
    int? SecurityZoneRadiusKm = null,
    long? PiracyWarningGracePeriodMs = null,
    bool IsDestroyed = false,
    ImmutableArray<ShipPassengerData> Passengers = default,
    long? FirstPortFeeGameTimeMs = null,
    long? NextPortFeeDueGameTimeMs = null,
    long PortFeeDebt = 0,
    string? MarketProfileId = null,
    string? MarketProfileFingerprint = null,
    long? MarketBudgetCredits = null,
    /// <summary>
    /// Station market revision (EP-0001-US-0015-TK-0003): advanced once by every effective market transaction
    /// (a trade, one hourly pass, an event change) through NextMarketRevision/CommitMarketRevision and bound
    /// into every quote. At least 1 for every station; saved and published only for a station with a market
    /// profile (D-U2). 0 for every other object type.
    /// </summary>
    long MarketRevision = 0,
    string? RelationToPlayer = null,
    string? ShipClassId = null, int? EmergencyRations = null, decimal? RescueFuelUsedFraction = null);

/// <summary>One crew member aboard a ship (see <see cref="ShipCrewMemberData"/>).</summary>
internal sealed record CrewMemberRuntime(string Id, string DisplayName,
    int AccuracySkill = 0, int ManeuverabilitySkill = 0,
    string? Gender = null, string? PortraitAssetId = null, string? Role = null, int Initiative = 0,
    int SensorRangeBonusPercent = 0, int SalvageBonusPercentagePoints = 0, string? DialogueDuty = null);

/// <summary>One named crew member displayed on a station (see <see cref="StationCrewMemberData"/>).</summary>
internal sealed record StationCrewMemberRuntime(string Id, string Role, string DisplayName, string PortraitImage);

/// <summary>
/// One producing-module instance installed on a station (see <see cref="StationProducingModuleData"/>).
/// <see cref="FactoryTypeIndex"/> indexes <see cref="GameDataRegistry.FactoryTypes"/>.
/// </summary>
/// <param name="PendingOutput">
/// Finished recipe output that did not fit in station cargo and is waiting for room (US-0002
/// AC-03). Empty for every station without a bounded economy, since only such a station caps
/// recipe output at all. A module never starts a new cycle while this is non-empty.
/// </param>
internal sealed record StationProducingModuleRuntime(
    int FactoryTypeIndex,
    bool Active,
    long? NextProductionDueGameTimeMs = null,
    ImmutableArray<StationInventoryItemRuntime> PendingOutput = default);

/// <summary>
/// One station event/buff/debuff (see <see cref="StationEventData"/>) — schema + persistence
/// only, story-20260825-084409 CP-3.
/// </summary>
internal sealed record StationEventRuntime(
    string EventId,
    string DisplayName,
    string? Description,
    long StartedGameTimeMs,
    long? DurationMs,
    ImmutableArray<StationEventPriceFactorRuntime> PriceFactors,
    string? DefinitionId = null, string? DisplayNameKey = null, string? DescriptionKey = null, string? EffectSummaryKey = null,
    ImmutableArray<StationMarketEventItemEffectData> ItemEffects = default, StationMarketEventRouteEffectData? RouteEffect = null,
    bool ActivationStockDeltaApplied = false);

/// <summary>
/// One multiplicative price factor contributed by a <see cref="StationEventRuntime"/>. See
/// <see cref="StationEventPriceFactorData"/> for the addressing-mode rules (specific item,
/// category-wide, or station-wide when both are null).
/// </summary>
internal sealed record StationEventPriceFactorRuntime(
    TradeCategory? Category,
    int? ItemTypeIndex,
    int Factor);

internal sealed record InstalledModuleRuntime(
    string ModuleId,
    int ModuleTypeIndex,
    ImmutableArray<(int X, int Y)> OccupiedCells,
    string PowerState,
    string OperationalState,
    int StructurePoints,
    ActiveCycleData? ActiveCycle,
    ImmutableArray<CargoStackRuntime> Cargo,
    long FuelAmountKg = 0,
    long? LastTurnGameTimeMs = null,
    long? AvailableCapacityKg = null,
    string? OperatorCrewId = null,
    long FuelCostBasisCredits = 0,
    bool Destroyed = false);

internal sealed record CargoStackRuntime(
    int ItemTypeIndex,
    long Quantity,
    long? CostBasisCredits = null,
    ImmutableArray<string> AcquisitionSources = default,
    long ExpensedAmmoCredits = 0);

/// <summary>One tradeable item's stock on a station (see StationInventoryItemData).</summary>
internal sealed record StationInventoryItemRuntime(
    int ItemTypeIndex,
    long StockQuantity);

internal readonly record struct ActiveEngineCycleMotion(
    string? CommandType,
    int TurnStepDegrees,
    long TurnStepRemainingMs,
    long TurnStepIntervalMs,
    double? NavigationTargetX = null,
    double? NavigationTargetY = null,
    int NavigationAngularInertiaDegPerSec = 0,
    double? NavigationLockedCourseDegrees = null,
    string? NavigationPhase = null,
    double? NavigationEscapeCourseDegrees = null,
    double? NavigationRequiredDepartureDistance = null,
    double? NavigationTargetSpeedKmS = null,
    double? NavigationTargetDirectionDegrees = null,
    double? NavigationApproachTrailDistanceWorldUnits = null,
    ApproachRoute? ApproachRoute = null);

internal enum CommandStartDisposition
{
    Started,
    Deferred,
    Rejected
}

/// <summary>
/// Internal result of <see cref="SimulationEngine"/> command start: disposition plus
/// a machine-readable reason code for non-started commands (snake_case, §56.6 style).
/// </summary>
internal readonly record struct CommandStartOutcome(
    CommandStartDisposition Disposition,
    string? ReasonCode,
    /// <summary>Zero-effect receipt of a rejected quoted trade; recorded once by the rejecting caller.</summary>
    TradeExecutionReceipt? TradeReceipt = null)
{
    public static CommandStartOutcome Started => new(CommandStartDisposition.Started, null);

    public static CommandStartOutcome Deferred(string reasonCode) => new(CommandStartDisposition.Deferred, reasonCode);

    public static CommandStartOutcome Rejected(string reasonCode) => new(CommandStartDisposition.Rejected, reasonCode);

    public static CommandStartOutcome Rejected(string reasonCode, TradeExecutionReceipt? receipt) =>
        new(CommandStartDisposition.Rejected, reasonCode, receipt);
}
