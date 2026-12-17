using System.Collections.Immutable;
using System.Text.Json;
using System.Text.Json.Serialization;
using DeepSpaceSaga.Contracts;

namespace DeepSpaceSaga.Engine.Scenario;

/// <summary>
/// Loads and validates a scenario JSON file.
/// </summary>
public static class ScenarioLoader
{
    private static readonly HashSet<string> KnownObjectTypes = new(StringComparer.OrdinalIgnoreCase)
        { "PlayerShip", "NpcShip", "Station", "Asteroid", SpaceObjectType.Factory, "Wreck", "Missile", "Countermeasure", "Sun", "Planet" };

    private static readonly HashSet<string> KnownPersistenceTypes = new(StringComparer.OrdinalIgnoreCase)
        { "Permanent", "Temporary" };

    private static readonly HashSet<string> KnownSpeeds = new(StringComparer.OrdinalIgnoreCase)
        { "Speed0", "Speed1", "SpeedDouble", "Speed2", "SpeedTen", "Speed3", "Speed4" };

    private static readonly HashSet<string> KnownPowerStates = new(StringComparer.OrdinalIgnoreCase)
        { "On", "Off" };

    private static readonly HashSet<string> KnownOperationalStates = new(StringComparer.OrdinalIgnoreCase)
        { "Ready", "Disabled", "Damaged" };

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow,
    };

    private static readonly JsonSerializerOptions WriteJsonOptions = new()
    {
        WriteIndented = true,
    };

    /// <param name="allowNonZeroGameTime">
    /// New Game scenarios must start at gameTimeMs = 0. Save files legitimately carry
    /// gameTimeMs &gt; 0 — pass true only for the explicit save/load bootstrap path
    /// (see SimulationEngine.CreateFromSaveFile / EngineContentLoader.CreateEngineFromSaveFile).
    /// </param>
    /// <param name="contentRoot">
    /// Root the optional <see cref="ScenarioMetadata.StarterCarrierManifest"/> is resolved against
    /// (EP-0029 US-0011). Null infers the root by walking up from the scenario file's directory
    /// until a directory containing the relative manifest path is found. Ignored by saves.
    /// </param>
    public static ScenarioFile LoadFromFile(string path, bool allowNonZeroGameTime = false, bool isSave = false,
        string? contentRoot = null)
    {
        if (!File.Exists(path))
            throw new ScenarioException($"Scenario file not found: {path}");

        string json;
        try
        {
            json = File.ReadAllText(path);
        }
        catch (Exception ex)
        {
            throw new ScenarioException($"Failed to read scenario file: {path}", ex);
        }

        var scenario = Parse(json, allowNonZeroGameTime, isSave);
        return Complete(scenario, allowNonZeroGameTime, isSave, path, contentRoot);
    }

    public static ScenarioFile LoadFromJson(string json, bool allowNonZeroGameTime = false, bool isSave = false)
    {
        var scenario = Parse(json, allowNonZeroGameTime, isSave);
        return Complete(scenario, allowNonZeroGameTime, isSave, sourcePath: null, contentRoot: null);
    }

    private static void UniqueFlightFields(JsonElement value)
    {
        if (value.ValueKind == JsonValueKind.Array)
            foreach (var item in value.EnumerateArray()) UniqueFlightFields(item);
        if (value.ValueKind != JsonValueKind.Object) return;
        var names = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (var field in value.EnumerateObject())
        {
            if (!names.Add(field.Name)) throw new ScenarioException("Duplicate flight field.");
            UniqueFlightFields(field.Value);
        }
    }

    private static ScenarioFile Parse(string json, bool allowNonZeroGameTime, bool isSave)
    {
        ScenarioFile scenario;
        HashSet<string>? legacyActors = null;
        try
        {
            using var envelope = JsonDocument.Parse(json);
            if (envelope.RootElement.ValueKind != JsonValueKind.Object)
                throw new JsonException("Scenario envelope must be an object.");
            var root = envelope.RootElement;
            int version = root.TryGetProperty("saveFormatVersion", out var field) &&
                field.ValueKind == JsonValueKind.Number && field.TryGetInt32(out int parsed) ? parsed : 0;
            if (isSave) RequireSupportedSaveVersion(version);
            if (root.TryGetProperty("gameState", out var worldFields) && worldFields.ValueKind == JsonValueKind.Object &&
               worldFields.TryGetProperty("flight", out var flight) && flight.ValueKind != JsonValueKind.Null)
            {
                if (version != SaveFormat.CurrentSaveFormatVersion || flight.ValueKind != JsonValueKind.Object)
                    throw new ScenarioException("Invalid saved flight envelope.");
                UniqueFlightFields(flight);
            }
            if (root.TryGetProperty("gameState", out var game) && game.ValueKind == JsonValueKind.Object &&
                game.TryGetProperty("scenarioContext", out var context))
            {
                if (!isSave || version != SaveFormat.CurrentSaveFormatVersion || context.ValueKind != JsonValueKind.Object)
                    throw new ScenarioException("scenarioContext requires a current save.");
                try { Content.ScenarioContent.CheckKeys(context); }
                catch (Content.ContentException ex) { throw new ScenarioException("Duplicate scenarioContext field.", ex); }
            }
            if (root.TryGetProperty("gameState", out var state) && LegacyCombatSaveReader.HasSections(state))
            {
                if (version is not (18 or SaveMigration20.PreviousVersion))
                    throw new ScenarioException("Invalid save: obsolete real-time combat data. Save was not modified.");
                json = LegacyCombatSaveReader.ExtractWorld(root, version, out legacyActors);
            }
            else if (isSave && version is 18 or SaveMigration20.PreviousVersion)
                throw new ScenarioException("Invalid legacy combat save: missing continuation envelopes. Save was not modified.");
            scenario = JsonSerializer.Deserialize<ScenarioFile>(json, JsonOptions)
                       ?? throw new ScenarioException("Scenario JSON deserialized to null.");
        }
        catch (JsonException ex)
        {
            throw new ScenarioException($"Invalid scenario JSON: {ex.Message}", ex);
        }

        if (isSave || legacyActors is not null)
        {
            if (scenario.SaveFormatVersion <= SaveMigration20.TargetVersion)
                scenario = SaveMigration20.Upgrade(scenario, allowNonZeroGameTime, legacyActors);
        }
        if (scenario.SaveFormatVersion == SaveMigration21.PreviousVersion)
            scenario = SaveMigration21.Upgrade(scenario, allowNonZeroGameTime);
        if (scenario.SaveFormatVersion == 21)
        {
            if (scenario.GameState.DemoCampaign is not null)
                throw new ScenarioException("Save21 cannot contain Save22 campaign metadata.");
            scenario = scenario with { SaveFormatVersion = SaveFormat.CurrentSaveFormatVersion };
        }
        return scenario;
    }

    private static ScenarioFile Complete(ScenarioFile scenario, bool allowNonZeroGameTime, bool isSave,
        string? sourcePath, string? contentRoot)
    {
        scenario = ApplyStarterCarrierManifest(scenario, isSave, sourcePath, contentRoot);
        return ValidateAndNormalize(scenario, allowNonZeroGameTime);
    }

    /// <summary>
    /// Materialize the referenced starter carrier into the world player ship (EP-0029 US-0011).
    /// Only a version-0 New Game can resolve a manifest: a save (explicit <paramref name="isSave"/>
    /// or any positive save format) carries expanded state and never re-grants, and JSON content
    /// without a file path cannot resolve one at all. The returned metadata never keeps the
    /// reference, so no serialized scenario or save can carry a live grant.
    /// </summary>
    private static ScenarioFile ApplyStarterCarrierManifest(ScenarioFile scenario, bool isSave,
        string? sourcePath, string? contentRoot)
    {
        if (scenario.Metadata.StarterCarrierManifest is not { } declared)
            return scenario;

        if (isSave || scenario.SaveFormatVersion > 0)
            return scenario with { Metadata = scenario.Metadata with { StarterCarrierManifest = null } };

        if (sourcePath is null)
            throw new ScenarioException(
                "starterCarrierManifest requires a scenario file path; a New Game manifest cannot be resolved from JSON content.");

        string root = contentRoot ?? InferManifestRoot(sourcePath, declared);
        string manifestPath = ResolveManifestPath(root, declared);
        if (!File.Exists(manifestPath))
            throw new ScenarioException(
                $"starterCarrierManifest file not found: {declared} (resolved to {manifestPath}).");

        var manifest = StarterCarrierManifest.Load(manifestPath);
        var gs = scenario.GameState;
        var objects = gs.SpaceObjects ?? [];
        var playerShip = objects.FirstOrDefault(o =>
            string.Equals(o.ObjectId, gs.PlayerShipObjectId, StringComparison.OrdinalIgnoreCase))
            ?? throw new ScenarioException(
                $"starterCarrierManifest: player ship '{gs.PlayerShipObjectId}' not found in spaceObjects.");

        if (playerShip.HullLayout is not null || playerShip.Modules is { Count: > 0 } ||
            playerShip.Crew is { Count: > 0 } || playerShip.CarrierState is not null)
            throw new ScenarioException(
                $"Ship '{playerShip.ObjectId}' mixes inline carrier fields with starterCarrierManifest; only one source is allowed.");

        if (manifest.ShipClassId is { } manifestClass &&
            !string.Equals(manifestClass, playerShip.ShipClassId, StringComparison.Ordinal))
            throw new ScenarioException(
                $"starterCarrierManifest shipClassId '{manifestClass}' does not match scenario ship '{playerShip.ShipClassId}'.");

        var expanded = playerShip with
        {
            HullLayout = manifest.HullLayout,
            Modules = manifest.Modules,
            Crew = manifest.Crew,
            CarrierState = manifest.CarrierState,
        };

        return scenario with
        {
            Metadata = scenario.Metadata with { StarterCarrierManifest = null },
            GameState = gs with
            {
                SpaceObjects = objects
                    .Select(o => string.Equals(o.ObjectId, playerShip.ObjectId, StringComparison.OrdinalIgnoreCase) ? expanded : o)
                    .ToArray(),
            },
        };
    }

    /// <summary>
    /// Reject rooted/traversal references before touching the filesystem, then walk up from the
    /// scenario directory until a directory containing the relative manifest path is found.
    /// </summary>
    private static string InferManifestRoot(string scenarioPath, string declared)
    {
        string relative = NormalizeManifestRelativePath(declared);
        string? directory = Path.GetDirectoryName(Path.GetFullPath(scenarioPath));
        while (directory is not null)
        {
            if (File.Exists(Path.Combine(directory, relative)))
                return directory;
            directory = Path.GetDirectoryName(directory);
        }

        throw new ScenarioException(
            $"starterCarrierManifest file not found: {declared} (no ancestor directory of {scenarioPath} contains it).");
    }

    private static string ResolveManifestPath(string root, string declared)
    {
        string relative = NormalizeManifestRelativePath(declared);
        string rootFull = Path.GetFullPath(root);
        string resolved = Path.GetFullPath(Path.Combine(rootFull, relative));
        string prefix = rootFull.EndsWith(Path.DirectorySeparatorChar)
            ? rootFull
            : rootFull + Path.DirectorySeparatorChar;
        StringComparison comparison = OperatingSystem.IsWindows()
            ? StringComparison.OrdinalIgnoreCase
            : StringComparison.Ordinal;
        if (!resolved.StartsWith(prefix, comparison))
            throw new ScenarioException($"starterCarrierManifest resolves outside the content root: {declared}.");
        return resolved;
    }

    private static string NormalizeManifestRelativePath(string declared)
    {
        if (string.IsNullOrWhiteSpace(declared))
            throw new ScenarioException("starterCarrierManifest must not be empty.");
        if (Path.IsPathRooted(declared))
            throw new ScenarioException($"starterCarrierManifest must be relative to the content root: {declared}.");

        var segments = declared.Split(['/', '\\'], StringSplitOptions.RemoveEmptyEntries);
        if (segments.Any(segment => segment == ".."))
            throw new ScenarioException($"starterCarrierManifest must not contain traversal segments: {declared}.");
        return segments.Length == 0 ? string.Empty : Path.Combine(segments);
    }


    internal static void RequireSupportedSaveVersion(int version)
    {
        if (version is not (18 or SaveMigration20.PreviousVersion or SaveMigration20.TargetVersion or 21 or SaveFormat.CurrentSaveFormatVersion))
            throw new ScenarioException($"incompatible_save_version: expected {SaveFormat.CurrentSaveFormatVersion}, found {version}. Save was not modified.");
    }

    internal static ScenarioFile ValidateAndNormalize(ScenarioFile scenario, bool allowNonZeroGameTime)
    {
        Validate(scenario, allowNonZeroGameTime);
        var gs = scenario.GameState;
        if (gs.DemoCampaign is not null)
            DemoCampaignData.Validate(gs.DemoCampaign, gs.GameTimeMs);
        SimulationEngine.ValidateSavedFlight(gs);
        var ids = gs.SpaceObjects.ToDictionary(o => o.ObjectId, o => o.ObjectId, StringComparer.OrdinalIgnoreCase);
        if ((gs.CommandReceipts?.Any(r => r is null || string.IsNullOrWhiteSpace(r.CommandId)) ?? false) ||
            (gs.PendingCommands?.Any(c => c is null || string.IsNullOrWhiteSpace(c.CommandId)) ?? false))
            throw new ScenarioException("Invalid saved command journal.");
        if (gs.CommandReceipts?.Any(r => r.TradeReceipt is not null && !IsValidTradeReceipt(r)) ?? false)
            throw new ScenarioException("Invalid saved trade receipt.");
        string? Resolve(string? id) => id is not null && ids.TryGetValue(id, out var canonical) ? canonical : id;
        var objects = gs.SpaceObjects.Select(o => o with
        {
            ObjectType = KnownObjectTypes.Single(t => t.Equals(o.ObjectType, StringComparison.OrdinalIgnoreCase)),
            PersistenceType = KnownPersistenceTypes.Single(t => t.Equals(o.PersistenceType, StringComparison.OrdinalIgnoreCase)),
            DockedStationObjectId = Resolve(o.DockedStationObjectId),
            Modules = o.Modules?.Select(m => m with
            {
                PowerState = KnownPowerStates.Single(t => t.Equals(m.PowerState, StringComparison.OrdinalIgnoreCase)),
                OperationalState = KnownOperationalStates.Single(t => t.Equals(m.OperationalState, StringComparison.OrdinalIgnoreCase)),
                ActiveCycle = m.ActiveCycle is not { } c ? null : c with
                { ObjectId = Resolve(c.ObjectId), TargetObjectId = Resolve(c.TargetObjectId) }
            }).ToArray()
        }).ToArray();
        var normalizedState = gs with
        {
            PlayerShipObjectId = ids[gs.PlayerShipObjectId],
            CurrentSpeed = KnownSpeeds.Single(s => s.Equals(gs.CurrentSpeed, StringComparison.OrdinalIgnoreCase)),
            SolarSystem = gs.SolarSystem is not { } solar ? null : solar with
            {
                Planets = solar.Planets.Select(p => p with { ObjectId = Resolve(p.ObjectId)! }).ToImmutableArray(),
                Orbits = solar.Orbits.Select(o => o with { ObjectId = Resolve(o.ObjectId)! }).ToImmutableArray()
            },
            SpaceObjects = objects
        };
        normalizedState = TradingMapDataValidation.ValidateAndNormalize(normalizedState, scenario.SaveFormatVersion);
        return TradingEconomySaveMigration.Normalize(scenario with { GameState = normalizedState });
    }

    /// <summary>
    /// Structural shape of a saved trade receipt (EP-0001-US-0003-TK-0002). Deliberately not checked
    /// against the current world or catalog: the historical station may be gone and prices may have
    /// changed. A rejection echoes the raw request, so its item/quote/quantity fields are not checked.
    /// </summary>
    private static bool IsValidTradeReceipt(CommandResult result)
    {
        var receipt = result.TradeReceipt!;
        if (result.CommandType is not (TradeCommandTypes.Buy or TradeCommandTypes.Sell or TradeCommandTypes.Refuel) ||
            receipt.ExecutedQuantity < 0 || receipt.TotalCredits < 0 ||
            (!receipt.LimitReasons.IsDefault && receipt.LimitReasons.Any(string.IsNullOrWhiteSpace)))
            return false;

        bool hasCargoResult = receipt.RealizedCargoCostCredits is not null || receipt.GrossResultCredits is not null;
        if (hasCargoResult && (result.CommandType != TradeCommandTypes.Sell || result.Status != CommandResultStatus.Executed ||
            receipt.RealizedCargoCostCredits is not >= 0 || receipt.GrossResultCredits is null ||
            receipt.GrossResultCredits != receipt.TotalCredits - receipt.RealizedCargoCostCredits.Value)) return false;

        if (result.Status != CommandResultStatus.Executed)
        {
            return receipt.ExecutedQuantity == 0 && receipt.TotalCredits == 0 &&
                (receipt.StationObjectId is null
                    ? receipt.ResultMarketRevision is null
                    : receipt.ResultMarketRevision is >= 1);
        }

        return result.ReasonCode is null &&
            !string.IsNullOrWhiteSpace(receipt.StationObjectId) &&
            !string.IsNullOrWhiteSpace(receipt.ItemTypeId) &&
            !string.IsNullOrWhiteSpace(receipt.QuoteId) &&
            receipt.QuotedMarketRevision is >= 1 and < long.MaxValue &&
            receipt.ResultMarketRevision == receipt.QuotedMarketRevision + 1 &&
            receipt.RequestedQuantity is > 0 and var requested &&
            receipt.ExecutedQuantity > 0 && receipt.ExecutedQuantity <= requested &&
            (result.CommandType == TradeCommandTypes.Sell || receipt.ExecutedQuantity == requested);
    }

    /// <summary>
    /// Serialize a scenario/save-state to JSON using the same schema LoadFromJson reads.
    /// Centralized here (Engine) so save-file writers never duplicate JSON format decisions.
    /// </summary>
    public static string Serialize(ScenarioFile scenario)
    {
        return JsonSerializer.Serialize(scenario, WriteJsonOptions);
    }

    /// <summary>Parse a speed string from the scenario. Throws on unknown values.</summary>
    public static SimulationSpeed ParseSpeed(string speed)
    {
        if (!KnownSpeeds.Contains(speed))
            throw new ScenarioException(
                $"Unknown currentSpeed '{speed}'. Expected one of: {string.Join(", ", KnownSpeeds)}.");

        return speed switch
        {
            "Speed0" => SimulationSpeed.Speed0,
            "Speed1" => SimulationSpeed.Speed1,
            "SpeedDouble" => SimulationSpeed.SpeedDouble,
            "SpeedTen" => SimulationSpeed.SpeedTen,
            "Speed2" => SimulationSpeed.Speed2,
            "Speed3" => SimulationSpeed.Speed3,
            "Speed4" => SimulationSpeed.Speed4,
            _ => throw new ScenarioException($"Unknown currentSpeed: {speed}")
        };
    }

    private static void Validate(ScenarioFile scenario, bool allowNonZeroGameTime = false)
    {
        if (scenario.SaveFormatVersion < 0 || scenario.SaveFormatVersion > SaveFormat.CurrentSaveFormatVersion)
            throw new ScenarioException($"Unsupported saveFormatVersion: {scenario.SaveFormatVersion}.");
        var gs = scenario.GameState;
        if (gs is null)
            throw new ScenarioException("Missing gameState.");
        if (scenario.SaveFormatVersion == SaveFormat.CurrentSaveFormatVersion) SaveMigration20.RequireWorldOnly(gs);
        if (scenario.SaveFormatVersion >= TradingEconomySaveMigration.ManifestSaveVersion && gs.MasterSeed is null)
            throw new ScenarioException("Trading economy save: missing masterSeed. Save was not modified.");
        if (scenario.SaveFormatVersion >= 7 && gs.CatalogCompatibility is null)
            throw new ScenarioException("Missing catalogCompatibility in save format 7 or later.");
        if (scenario.SaveFormatVersion >= 6 && gs.SimulationTimeMs is null)
            throw new ScenarioException("Missing simulationTimeMs in save format 6.");
        if (gs.MotionQuarterRemainder is < 0 or > 3 || !allowNonZeroGameTime && gs.MotionQuarterRemainder != 0)
            throw new ScenarioException("Invalid motionQuarterRemainder; expected 0..3 for saves or 0 for New Game.");
        if (gs.GameTimeMs < 0 || gs.SimulationTimeMs < 0 || gs.PlayerTokens < 0)
            throw new ScenarioException("Game time and player balance must be nonnegative.");

        if (string.IsNullOrWhiteSpace(gs.PlayerShipObjectId))
            throw new ScenarioException("Missing playerShipObjectId.");

        if (string.IsNullOrWhiteSpace(gs.CurrentSpeed))
            throw new ScenarioException("Missing currentSpeed.");

        // Validate speed string
        ParseSpeed(gs.CurrentSpeed);

        // New Game scenarios must start at gameTimeMs = 0. Save files (allowNonZeroGameTime: true)
        // are the sole exception — they represent a paused, already-in-progress game.
        if (!allowNonZeroGameTime && (gs.GameTimeMs != 0 || gs.MotionTimeMs != 0))
            throw new ScenarioException(
                $"gameTimeMs must be 0 for New Game, got {gs.GameTimeMs}.");

        var objects = gs.SpaceObjects;
        if (objects is null || objects.Count == 0)
            throw new ScenarioException("No spaceObjects in scenario.");

        // Duplicate objectIds (also catches null elements)
        var ids = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (var obj in objects)
        {
            if (obj is null)
                throw new ScenarioException("spaceObjects contains a null element.");
            if (string.IsNullOrWhiteSpace(obj.ObjectId))
                throw new ScenarioException("Space object has empty objectId.");
            if (!ids.Add(obj.ObjectId))
                throw new ScenarioException($"Duplicate objectId: {obj.ObjectId}");
        }

        // Player ship exists and has correct type
        var playerShip = objects.FirstOrDefault(o =>
            string.Equals(o.ObjectId, gs.PlayerShipObjectId, StringComparison.OrdinalIgnoreCase));
        if (playerShip is null)
            throw new ScenarioException($"Player ship '{gs.PlayerShipObjectId}' not found in spaceObjects.");

        if (!string.Equals(playerShip.ObjectType, "PlayerShip", StringComparison.OrdinalIgnoreCase))
            throw new ScenarioException(
                $"Player ship '{playerShip.ObjectId}' has objectType '{playerShip.ObjectType}', expected 'PlayerShip'.");

        ValidateEconomyTime(scenario);
        // Serialized v2 worlds are complete materializations, unlike the private solar candidate.
        if (gs.SolarSystem?.GeneratorVersion == 2 && gs.ClusterMap is null)
            throw new ScenarioException("solarSystem: version 2 requires materialized clusterMap.");
        SolarSystemGeneration.ValidateWorld(gs);
        AiBaseGenerator.ValidateWorld(gs);
        EnvironmentFieldGenerator.ValidateWorld(gs);
        PointOfInterestGenerator.ValidateWorld(gs);

        // Validate each object (nulls already caught in the duplicate-check loop)
        foreach (var obj in objects)
        {
            ValidateObject(obj, scenario.SaveFormatVersion is 18 or 19);
            foreach (var module in obj.Modules ?? [])
                foreach (var stack in module.Cargo ?? []) ValidateCargoCostMetadata(stack, scenario.SaveFormatVersion);
            ValidateMarketProfileMetadata(scenario.SaveFormatVersion, obj);
        }
    }

    private static void ValidateCargoCostMetadata(CargoStackData stack, int version)
    {
        void Reject() => throw new ScenarioException($"Cargo '{stack.ItemTypeId}' costBasisCredits/acquisitionSources metadata is invalid for save format {version}.");
        if (stack.ExpensedAmmoCredits < 0 || stack.ExpensedAmmoCredits > 0 &&
            (version == 0 || stack.ItemTypeId != SimulationEngine.TorpedoItemTypeId || stack.Quantity <= 0 ||
             stack.CostBasisCredits is long known && stack.ExpensedAmmoCredits > known)) Reject();
        bool missing = stack.CostBasisCredits is null && stack.AcquisitionSources is null;
        if (missing)
        {
            if (version >= 13) Reject();
            return;
        }
        if (stack.CostBasisCredits is < 0 || stack.Quantity == 0 && stack.CostBasisCredits is > 0 ||
            stack.AcquisitionSources is not { Count: > 0 } sources)
        { Reject(); return; }
        if (sources.Any(string.IsNullOrWhiteSpace) || sources.Distinct(StringComparer.Ordinal).Count() != sources.Count) Reject();
        if (sources.Contains(CargoAcquisitionSources.LegacyUnknown, StringComparer.Ordinal))
        {
            if (version == 0 || sources.Count != 1 || stack.CostBasisCredits is not null) Reject();
        }
        else if (stack.CostBasisCredits is null || sources.Any(s => !CargoAcquisitionSources.IsKnown(s))) Reject();
    }

    private static void ValidateMarketProfileMetadata(int saveFormatVersion, SpaceObjectData obj)
    {
        if (obj.MarketProfileId is not null && string.IsNullOrWhiteSpace(obj.MarketProfileId))
            throw new ScenarioException($"Object '{obj.ObjectId}', marketProfileId must not be blank.");
        if (obj.MarketProfileFingerprint is not null && string.IsNullOrWhiteSpace(obj.MarketProfileFingerprint))
            throw new ScenarioException($"Object '{obj.ObjectId}', marketProfileFingerprint must not be blank.");
        if (obj.MarketProfileFingerprint is not null && obj.MarketProfileId is null)
            throw new ScenarioException($"Object '{obj.ObjectId}', marketProfileFingerprint requires marketProfileId.");

        // Market revision (EP-0001-US-0015-TK-0003): saved for profile markets only, and never below 1.
        if (obj.MarketProfileId is null && obj.MarketRevision is not null)
            throw new ScenarioException($"Object '{obj.ObjectId}', marketRevision requires a market profile.");
        if (obj.MarketProfileId is not null && obj.MarketRevision is < 1)
            throw new ScenarioException($"Station '{obj.ObjectId}', marketRevision must be at least 1.");

        bool hasProfileMetadata = obj.MarketProfileId is not null || obj.MarketProfileFingerprint is not null;
        if (hasProfileMetadata && !obj.ObjectType.Equals("Station", StringComparison.OrdinalIgnoreCase))
            throw new ScenarioException($"Object '{obj.ObjectId}', market profile metadata is allowed only on Station objects.");
        if (hasProfileMetadata && saveFormatVersion is > 0 and < 8)
            throw new ScenarioException($"Station '{obj.ObjectId}', marketProfileId is not supported before save format 8.");
        if (saveFormatVersion >= 8 && obj.MarketProfileId is not null)
        {
            if (obj.MarketProfileFingerprint is null)
                throw new ScenarioException($"Station '{obj.ObjectId}', marketProfileFingerprint is required in save format 8.");
            if (obj.Credits is null)
                throw new ScenarioException($"Station '{obj.ObjectId}', credits are required for a profiled save.");
            if (obj.StationSize is null)
                throw new ScenarioException($"Station '{obj.ObjectId}', stationSize is required for a profiled save.");
            if (obj.Inventory is null)
                throw new ScenarioException($"Station '{obj.ObjectId}', inventory is required for a profiled save.");
        }
    }

    private static void ValidateEconomyTime(ScenarioFile scenario)
    {
        var state = scenario.GameState;
        if (scenario.SaveFormatVersion >= 5 && state.EconomyTime is null)
            throw new ScenarioException("Missing versioned economy time state.");
        if (state.EconomyTime is { } economy)
        {
            if (economy.RulesVersion != EconomyTimeData.CurrentRulesVersion)
                throw new ScenarioException($"Unsupported economic rules version: {economy.RulesVersion}. Save was not modified.");
            if (!Enum.IsDefined(economy.StationDistrict) || economy.RouteArrivalGameTimeMs < 0 || economy.MissingRations < 0)
                throw new ScenarioException("Invalid saved station district or route arrival time.");
            if (economy.TravelReceipts is { } receipts &&
                (receipts.Any(string.IsNullOrWhiteSpace) || receipts.Distinct(StringComparer.Ordinal).Count() != receipts.Count))
                throw new ScenarioException("Invalid station travel receipts.");
            var contractIds = new HashSet<string>(StringComparer.Ordinal);
            foreach (var contract in economy.ActiveContracts ?? [])
                if (contract is null || string.IsNullOrWhiteSpace(contract.ContractId) || !contractIds.Add(contract.ContractId) ||
                    contract.DeadlineGameTimeMs < 0 || contract.ExpectedPayout < 0 || contract.PassengerIds.IsDefault ||
                    contract.PassengerIds.Any(string.IsNullOrWhiteSpace) ||
                    !state.SpaceObjects.Any(o => o.ObjectId == contract.DestinationStationObjectId && o.ObjectType.Equals("Station", StringComparison.OrdinalIgnoreCase)))
                    throw new ScenarioException("Invalid saved contract timing or payout.");
        }
        foreach (var obj in state.SpaceObjects)
        {
            if (scenario.SaveFormatVersion > 0 && obj.IsDocked && obj.FirstPortFeeGameTimeMs is null)
                throw new ScenarioException("Docked save has incompatible economic rules: first port payment time is missing. Save was not modified.");
            if (obj.PortFeeDebt < 0 || obj.FirstPortFeeGameTimeMs < 0 || obj.FirstPortFeeGameTimeMs > state.GameTimeMs)
                throw new ScenarioException("Invalid first port payment or debt.");
            if (obj.IsDocked && !state.SpaceObjects.Any(o => string.Equals(o.ObjectId, obj.DockedStationObjectId, StringComparison.OrdinalIgnoreCase)
                && o.ObjectType.Equals("Station", StringComparison.OrdinalIgnoreCase)))
                throw new ScenarioException("Docked ship references an unknown station.");
            if (obj.NextPortFeeDueGameTimeMs is { } next &&
                (obj.FirstPortFeeGameTimeMs is not { } first || next <= first ||
                 (next - first) % GameCalendar.DayMs != 0))
                throw new ScenarioException("Invalid next port payment time.");
            // Only the controlled ship's billing schedule advances in this session.
            // Other ships retain their own payment metadata without charging PlayerCredits.
            if (string.Equals(obj.ObjectId, state.PlayerShipObjectId, StringComparison.OrdinalIgnoreCase) &&
                obj.NextPortFeeDueGameTimeMs is { } playerNext &&
                (playerNext <= state.GameTimeMs || playerNext - state.GameTimeMs > GameCalendar.DayMs))
                throw new ScenarioException("Next port payment must be the first scheduled payment after saved game time.");
            if (obj.ProducingModules?.Any(m => m.NextProductionDueGameTimeMs is { } due && due <= state.GameTimeMs) == true)
                throw new ScenarioException("Invalid saved production deadline.");
            if (obj.Passengers is { } passengers &&
                (passengers.Any(p => p is null || string.IsNullOrWhiteSpace(p.PassengerId)) ||
                 passengers.Select(p => p.PassengerId).Distinct(StringComparer.Ordinal).Count() != passengers.Count))
                throw new ScenarioException("Invalid onboard passenger manifest.");
        }
    }

    private static bool IsArchivedObjectType(string type) =>
        type.Equals("Wreck", StringComparison.OrdinalIgnoreCase) ||
        type.Equals("Missile", StringComparison.OrdinalIgnoreCase) ||
        type.Equals("Countermeasure", StringComparison.OrdinalIgnoreCase);

    private static void ValidateObject(SpaceObjectData obj, bool allowArchivedTypes)
    {
        if (obj.ShipClassId is not null &&
            (string.IsNullOrWhiteSpace(obj.ShipClassId) ||
             !(string.Equals(obj.ObjectType, SpaceObjectType.PlayerShip, StringComparison.OrdinalIgnoreCase) ||
               string.Equals(obj.ObjectType, SpaceObjectType.NpcShip, StringComparison.OrdinalIgnoreCase))))
            throw new ScenarioException($"Object '{obj.ObjectId}' has invalid shipClassId or is not a ship.");

        if (!double.IsFinite(obj.SpeedMps) || obj.SpeedMps < 0 || !double.IsFinite(obj.DirectionDegrees))
            throw new ScenarioException($"Invalid precise motion for '{obj.ObjectId}'.");
        if (string.IsNullOrWhiteSpace(obj.ObjectId))
            throw new ScenarioException("Space object has empty objectId.");

        if (string.IsNullOrWhiteSpace(obj.ObjectType))
            throw new ScenarioException($"Missing objectType for '{obj.ObjectId}'.");
        if (!KnownObjectTypes.Contains(obj.ObjectType) || (!allowArchivedTypes && IsArchivedObjectType(obj.ObjectType)))
            throw new ScenarioException($"Unknown objectType '{obj.ObjectType}' for '{obj.ObjectId}'.");

        if (obj.RelationToPlayer is { } relation &&
            (!(string.Equals(obj.ObjectType, SpaceObjectType.NpcShip, StringComparison.OrdinalIgnoreCase) ||
               string.Equals(obj.ObjectType, "Wreck", StringComparison.OrdinalIgnoreCase)) ||
             relation is not (PlayerRelation.Enemy or PlayerRelation.Friend or PlayerRelation.Neutral)))
            throw new ScenarioException($"Invalid relationToPlayer for '{obj.ObjectId}'.");

        if (string.IsNullOrWhiteSpace(obj.PersistenceType))
            throw new ScenarioException($"Missing persistenceType for '{obj.ObjectId}'.");
        if (!KnownPersistenceTypes.Contains(obj.PersistenceType))
            throw new ScenarioException($"Unknown persistenceType '{obj.PersistenceType}' for '{obj.ObjectId}'.");

        if (string.Equals(obj.ObjectType, "Wreck", StringComparison.OrdinalIgnoreCase) &&
            (!string.Equals(obj.PersistenceType, "Permanent", StringComparison.OrdinalIgnoreCase) ||
             !string.Equals(obj.MovementType, "Stationary", StringComparison.OrdinalIgnoreCase) ||
             obj.SpeedMps != 0 || obj.DirectionDegrees != 0 || obj.IsDestroyed || obj.IsDocked ||
             obj.DockedStationObjectId is not null || obj.HullLayout is not null ||
             obj.Modules is { Count: > 0 } || obj.Crew is { Count: > 0 } || obj.Passengers is { Count: > 0 } ||
             obj.Inventory is { Count: > 0 } || obj.ProducingModules is { Count: > 0 }))
            throw new ScenarioException($"Wreck '{obj.ObjectId}' must be permanent, stationary and empty.");

        if (obj.DirectionDegrees < 0 || obj.DirectionDegrees >= 360)
            throw new ScenarioException(
                $"directionDegrees {obj.DirectionDegrees} for '{obj.ObjectId}' is not in 0..359.");

        if (!double.IsFinite(obj.PositionX) || !double.IsFinite(obj.PositionY))
            throw new ScenarioException($"Non-finite coordinates for '{obj.ObjectId}'.");

        if (obj.Credits < 0)
            throw new ScenarioException($"Object '{obj.ObjectId}' has negative credits.");
        if (obj.Inventory is { } inventory)
        {
            var itemIds = new HashSet<string>(StringComparer.Ordinal);
            foreach (var entry in inventory)
            {
                if (entry is null)
                    throw new ScenarioException($"Object '{obj.ObjectId}' inventory contains a null element.");
                if (string.IsNullOrWhiteSpace(entry.ItemTypeId))
                    throw new ScenarioException($"Object '{obj.ObjectId}' inventory contains a blank itemTypeId.");
                if (!itemIds.Add(entry.ItemTypeId))
                    throw new ScenarioException($"Object '{obj.ObjectId}' inventory contains duplicate item '{entry.ItemTypeId}'.");
                if (entry.Quantity < 0)
                    throw new ScenarioException($"Object '{obj.ObjectId}' inventory item '{entry.ItemTypeId}' has negative quantity.");
            }
        }

        // Temporary objects must be asteroids
        if (string.Equals(obj.PersistenceType, "Temporary", StringComparison.OrdinalIgnoreCase))
        {
            if (!string.Equals(obj.ObjectType, "Asteroid", StringComparison.OrdinalIgnoreCase))
                throw new ScenarioException(
                    $"Temporary object '{obj.ObjectId}' must be Asteroid, got '{obj.ObjectType}'.");

            // Asteroid speed range: 100..20000 m/s
            if (obj.SpeedMps < 100 || obj.SpeedMps > 20000)
                throw new ScenarioException(
                    $"Asteroid '{obj.ObjectId}' speedMps {obj.SpeedMps} is outside 100..20000.");

            // Asteroid mass range: 1_000_000..1_000_000_000 kg
            if (obj.MassKg is not { } m || m < 1_000_000 || m > 1_000_000_000)
                throw new ScenarioException(
                    $"Asteroid '{obj.ObjectId}' massKg {obj.MassKg} is outside 1,000,000..1,000,000,000.");
        }

        ValidateCrewAssignments(obj);

        if (obj.Modules is { Count: > 0 })
        {
            foreach (var module in obj.Modules)
            {
                ValidateModule(obj.ObjectId, module);
            }
        }
    }

    private static void ValidateCrewAssignments(SpaceObjectData obj)
    {
        SimulationEngine.ValidateEngineerCrew(obj);
        var crewIds = new HashSet<string>(StringComparer.Ordinal);
        foreach (var crew in obj.Crew ?? [])
        {
            if (crew is null)
                throw new ScenarioException($"Ship '{obj.ObjectId}' has a null crew member.");
            crewIds.Add(crew.CrewId);
            if (crew.SensorRangeBonusPercent < 0)
                throw new ScenarioException($"Crew '{crew.CrewId}' sensorRangeBonusPercent must be nonnegative.");
            // World crew skills use the tactical 0..100 scale (EP-0029 US-0011 remediation).
            if (crew.AccuracySkill is < 0 or > 100)
                throw new ScenarioException($"Crew '{crew.CrewId}' accuracySkill must be in 0..100.");
            if (crew.ManeuverabilitySkill is < 0 or > 100)
                throw new ScenarioException($"Crew '{crew.CrewId}' maneuverabilitySkill must be in 0..100.");
        }
        var assigned = new HashSet<string>(StringComparer.Ordinal);
        foreach (var module in obj.Modules ?? [])
        {
            if (module?.OperatorCrewId is not { } crewId) continue;
            if (!crewIds.Contains(crewId))
                throw new ScenarioException($"Module '{module.ModuleId}' operator '{crewId}' must belong to ship '{obj.ObjectId}'.");
            if (!assigned.Add(crewId))
                throw new ScenarioException($"Crew '{crewId}' cannot operate two modules on ship '{obj.ObjectId}'.");
        }
    }

    private static void ValidateModule(string objectId, ShipModuleData module)
    {
        if (module is null)
            throw new ScenarioException($"Object '{objectId}' modules contains a null element.");

        if (string.IsNullOrWhiteSpace(module.ModuleId))
            throw new ScenarioException($"Object '{objectId}' has a module with empty moduleId.");
        if (string.IsNullOrWhiteSpace(module.ModuleTypeId))
            throw new ScenarioException($"Module '{module.ModuleId}' is missing moduleTypeId.");

        if (module.OccupiedCells is null || module.OccupiedCells.Count == 0)
            throw new ScenarioException($"Module '{module.ModuleId}' must occupy at least one cell.");

        foreach (var cell in module.OccupiedCells)
        {
            if (cell is null)
                throw new ScenarioException($"Module '{module.ModuleId}' occupiedCells contains a null element.");
            if (cell.X < 0 || cell.Y < 0)
                throw new ScenarioException(
                    $"Module '{module.ModuleId}' has occupied cell ({cell.X},{cell.Y}) with a negative coordinate.");
        }

        if (module.StructurePoints < 0)
            throw new ScenarioException($"Module '{module.ModuleId}' has negative structurePoints.");

        if (string.IsNullOrWhiteSpace(module.PowerState) || !KnownPowerStates.Contains(module.PowerState))
            throw new ScenarioException($"Module '{module.ModuleId}' has unknown powerState '{module.PowerState}'.");

        if (string.IsNullOrWhiteSpace(module.OperationalState) ||
            !KnownOperationalStates.Contains(module.OperationalState))
            throw new ScenarioException(
                $"Module '{module.ModuleId}' has unknown operationalState '{module.OperationalState}'.");

        if (module.ActiveCycle is { } activeCycle)
        {
            if (string.IsNullOrWhiteSpace(activeCycle.CycleId))
                throw new ScenarioException($"Module '{module.ModuleId}' has activeCycle with empty cycleId.");
            if (string.IsNullOrWhiteSpace(activeCycle.CommandType))
                throw new ScenarioException($"Module '{module.ModuleId}' has activeCycle with empty commandType.");
            if (activeCycle.StartedGameTimeMs < 0)
                throw new ScenarioException($"Module '{module.ModuleId}' has activeCycle with negative startedGameTimeMs.");
            if (activeCycle.DurationMs < 0)
                throw new ScenarioException($"Module '{module.ModuleId}' has activeCycle with negative durationMs.");
            if (activeCycle.ApproachRoute is { } route &&
                (activeCycle.CommandType != NavigationComputerCommandTypes.Approach ||
                 route.Type is null || route.Type.Length != 3 || route.Type.Any(c => c is not ('L' or 'R' or 'S')) ||
                 route.SpeedKmS <= 0 || route.TurnRate <= 0 || route.TargetSpeedKmS < 0 ||
                 route.First < 0 || route.Second < 0 || route.Third < 0 || route.TrailDistance < 0 ||
                 route.ElapsedMs < 0 || route.ElapsedMs > route.DurationMs ||
                 new[] { route.X, route.Y, route.Direction, route.SpeedKmS, route.First, route.Second,
                     route.Third, route.TargetX, route.TargetY, route.TargetDirection, route.TargetSpeedKmS,
                     route.TrailDistance, route.ElapsedMs, route.DurationMs }.Any(v => !double.IsFinite(v))))
                throw new ScenarioException($"Module '{module.ModuleId}' has an invalid Approach route.");
        }

        if (module.Cargo is { Count: > 0 })
        {
            foreach (var stack in module.Cargo)
            {
                if (stack is null)
                    throw new ScenarioException($"Module '{module.ModuleId}' cargo contains a null element.");
                if (string.IsNullOrWhiteSpace(stack.ItemTypeId))
                    throw new ScenarioException($"Module '{module.ModuleId}' cargo stack is missing itemTypeId.");
                if (stack.Quantity < 0)
                    throw new ScenarioException(
                        $"Module '{module.ModuleId}' cargo stack '{stack.ItemTypeId}' has negative quantity.");
            }
        }
    }
}

/// <summary>
/// Thrown when scenario loading or validation fails.
/// </summary>
public sealed class ScenarioException : Exception
{
    public ScenarioException(string message) : base(message) { }
    public ScenarioException(string message, Exception inner) : base(message, inner) { }
}
