using System.Collections.Immutable;
using System.Text.Json;
using System.Text.Json.Serialization;
using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Engine.Scenario;
using DeepSpaceSaga.Engine.TacticalBattle.Content;

namespace DeepSpaceSaga.Engine.Content;

public static class EngineContentLoader
{
    /// <summary>Original immutable catalog values, without starting a world or applying startup tuning.</summary>
    public static DebugTuningSnapshot LoadDebugTuningDefaults(string settingsPath) =>
        new DebugTuningState(LoadRegistryFromSettingsFile(settingsPath, out _, out _)).Snapshot;

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow,
    };

    public static string ResolvePlayableScenario(string directory, string id)
    {
        string file = ScenarioContent.ResolveUniquePath(directory, id);
        if (ScenarioLoader.LoadFromFile(file).Metadata.Hidden == true ||
            !File.Exists(Path.Combine(Path.GetDirectoryName(file)!, "ScenarioContent.json")))
            throw new ContentException("Scenario unavailable: " + id);
        return Path.GetFullPath(file);
    }

    // The picker only needs the initial player ship. Deserializing ScenarioFile here
    // also builds the serializer graph for every save version, campaign and battle.
    private sealed record Preview(ScenarioMetadata ScenarioMetadata, PreviewWorld GameState, int SaveFormatVersion);
    private sealed record PreviewWorld(long? GameTimeMs, string PlayerShipObjectId, PreviewObject[] SpaceObjects);
    private sealed record PreviewObject(string ObjectId, string ObjectType, string? ShipClassId, ShipCrewMemberData[]? Crew,
        JsonElement? HullLayout, JsonElement[]? Modules, JsonElement? CarrierState);
    private static readonly JsonSerializerOptions PreviewOptions = new() { PropertyNamingPolicy = JsonNamingPolicy.CamelCase };

    /// <summary>Read the active package and its initial crew. Full content validation runs at game start.</summary>
    public static ScenarioInfo ReadPlayableScenarioInfo(string directory, string id, Action<string>? onStarter = null)
    {
        string path = ScenarioContent.ResolveUniquePath(directory, id);
        var preview = JsonSerializer.Deserialize<Preview>(File.ReadAllText(path), PreviewOptions);
        if (preview is not { SaveFormatVersion: 0, ScenarioMetadata: { } metadata,
            GameState: { GameTimeMs: 0, SpaceObjects: not null } world } || metadata.Hidden == true ||
            metadata.ScenarioId != id || string.IsNullOrWhiteSpace(metadata.Name) || string.IsNullOrWhiteSpace(world.PlayerShipObjectId))
            throw new ContentException("Scenario unavailable: " + id);

        ScenarioContent.ReadManifest(path, id);
        var ships = world.SpaceObjects.Where(o => o != null &&
            string.Equals(o.ObjectId, world.PlayerShipObjectId, StringComparison.OrdinalIgnoreCase)).Take(2).ToArray();
        if (ships.Length != 1 || !string.Equals(ships[0].ObjectType, "PlayerShip", StringComparison.OrdinalIgnoreCase))
            throw new ContentException("Invalid scenario player ship: " + id);
        var player = ships[0];
        int? crew = player.Crew?.Length;
        if (metadata.StarterCarrierManifest is { } declared)
        {
            string starter = ScenarioLoader.ResolveManifestPath(Path.Combine(directory, ".."), declared);
            onStarter?.Invoke(starter);
            var manifest = StarterCarrierManifest.Load(starter);
            if (manifest.ShipClassId != null && manifest.ShipClassId != player.ShipClassId ||
                player.HullLayout != null || player.Modules is { Length: > 0 } || crew > 0 || player.CarrierState != null)
                throw new ContentException("Conflicting starter ship: " + id);
            crew = manifest.Crew!.Count;
        }
        return new ScenarioInfo(path, id, metadata.Name, metadata.Description ?? string.Empty) { CrewCount = crew };
    }

    public static SimulationEngine CreateEngineFromSettingsFile(string settingsPath)
    {
        var loaded = LoadFromSettingsFile(settingsPath);
        var fields = DemoCampaignDefinitions.IsAurora(loaded.Registry.Scope) ? null : LoadStationResourceFields(settingsPath, loaded.Registry);
        var engine = new SimulationEngine(loaded.Registry, LoadCrewPortraits(settingsPath));
        engine.ConfigureStationResourceFields(fields);
        if (DemoCampaignDefinitions.IsAurora(loaded.Registry.Scope))
            engine.ConfigureDemoCampaign(DemoCampaignDefinitions.LoadOpening(Path.GetDirectoryName(Path.GetFullPath(settingsPath))!, loaded.Registry.Scope!));
        else if (loaded.DefaultScenario.Metadata.ScenarioId == "demo" || loaded.DefaultScenario.GameState.DemoCampaign?.CatalogFingerprint is not null)
            ConfigureCampaignContent(engine, settingsPath);
        else if (loaded.DefaultScenario.Metadata.ScenarioId == "tutorial")
            ConfigureTutorialLoot(engine, settingsPath);
        var settings = ReadJson<EngineSettingsFile>(settingsPath, "settings");
        engine.BindScenarioPoints(settingsPath);
        engine.LoadScenario(loaded.DefaultScenario, generation: GenerationForScenario(settingsPath, settings.DefaultScenario));
        return engine;
    }

    /// <summary>
    /// Bootstrap a new engine from a save file instead of the settings' defaultScenario.
    /// Same type registry loading as CreateEngineFromSettingsFile; the scenario source is
    /// the save file, loaded with allowNonZeroGameTime: true (a save legitimately carries
    /// gameTimeMs &gt; 0 — New Game scenarios never do).
    /// </summary>
    public static SimulationEngine CreateEngineFromSaveFile(string settingsPath, string savePath)
    {
        var saveScenario = ScenarioLoader.LoadFromFile(savePath, allowNonZeroGameTime: true, isSave: true);
        var settings = ReadSettings(settingsPath, out var root);
        var scope = ScenarioContent.ResolveSavedScenario(saveScenario, Path.Combine(root, "Scenarios"));
        var registry = BuildRegistry(settingsPath, root, settings, scope, saveScenario);
        var fields = DemoCampaignDefinitions.IsAurora(registry.Scope) ? null : LoadStationResourceFields(settingsPath, registry);
        var engine = new SimulationEngine(registry, LoadCrewPortraits(settingsPath));
        engine.ConfigureStationResourceFields(fields);
        if (DemoCampaignDefinitions.IsAurora(registry.Scope))
            engine.ConfigureDemoCampaign(DemoCampaignDefinitions.LoadOpening(Path.GetDirectoryName(Path.GetFullPath(settingsPath))!, registry.Scope!));
        else if (saveScenario.Metadata.ScenarioId == "demo" || saveScenario.GameState.DemoCampaign?.CatalogFingerprint is not null)
            ConfigureCampaignContent(engine, settingsPath);
        else if (saveScenario.Metadata.ScenarioId == "tutorial" || saveScenario.GameState.DemoCampaign?.LootSession?.DebugSortie == true)
            ConfigureTutorialLoot(engine, settingsPath);
        engine.BindScenarioPoints(settingsPath, saveScenario.GameState.ScenarioContext);
        engine.LoadScenario(saveScenario, isSave: true);
        return engine;
    }

    /// <summary>
    /// Bootstrap a new engine from an explicitly chosen scenario file instead of settings'
    /// defaultScenario (the New Game -&gt; scenario picker path). New Game semantics —
    /// gameTimeMs must be 0, same as CreateEngineFromSettingsFile — unlike
    /// CreateEngineFromSaveFile's allowNonZeroGameTime: true.
    /// </summary>
    public static SimulationEngine CreateEngineFromScenarioFile(string settingsPath, string scenarioPath, ulong? pointSeed = null)
    {
        var scenario = ScenarioLoader.LoadFromFile(scenarioPath,
            contentRoot: Path.GetDirectoryName(Path.GetFullPath(settingsPath)));
        if (pointSeed != null) scenario = scenario with { GameState = scenario.GameState with { MasterSeed = pointSeed } };
        var scope = ScenarioContent.Load(scenarioPath, scenario.Metadata.ScenarioId);
        var settings = ReadSettings(settingsPath, out var root);
        var registry = BuildRegistry(settingsPath, root, settings, scope, scenario);
        var fields = DemoCampaignDefinitions.IsAurora(registry.Scope) ? null : LoadStationResourceFields(settingsPath, registry);
        var engine = new SimulationEngine(registry, LoadCrewPortraits(settingsPath));
        engine.ConfigureStationResourceFields(fields);
        if (DemoCampaignDefinitions.IsAurora(registry.Scope))
            engine.ConfigureDemoCampaign(DemoCampaignDefinitions.LoadOpening(Path.GetDirectoryName(Path.GetFullPath(settingsPath))!, registry.Scope!));
        else if (scenario.Metadata.ScenarioId == "demo" || scenario.GameState.DemoCampaign?.CatalogFingerprint is not null)
            ConfigureCampaignContent(engine, settingsPath);
        else if (scenario.Metadata.ScenarioId == "tutorial")
            ConfigureTutorialLoot(engine, settingsPath);
        engine.BindScenarioPoints(settingsPath);
        engine.LoadScenario(scenario, generation: GenerationForScenario(settingsPath, scenarioPath));
        return engine;
    }

    private static void ConfigureCampaignContent(SimulationEngine engine, string settingsPath) =>
        engine.ConfigureDemoCampaign(DemoCampaignDefinitions.Load(Path.GetDirectoryName(Path.GetFullPath(settingsPath))!));

    private static void ConfigureTutorialLoot(SimulationEngine engine, string settingsPath)
    {
        string root = Path.GetDirectoryName(Path.GetFullPath(settingsPath))!;
        engine.ConfigureTutorialLoot(DemoCampaignDefinitions.LoadLoot(root));
    }

    private static SolarSystemGenerationConfig? GenerationForScenario(string settingsPath, string scenarioPath)
    {
        var config = LoadSolarSystemGenerationConfig(settingsPath);
        var folder = Path.GetFileName(Path.GetDirectoryName(scenarioPath.Replace('/', Path.DirectorySeparatorChar)));
        return config?.EnabledScenarios.Contains(folder, StringComparer.Ordinal) == true ? config : null;
    }

    public static SolarSystemGenerationConfig? LoadSolarSystemGenerationConfig(string settingsPath)
    {
        var settings = ReadJson<EngineSettingsFile>(settingsPath, "settings");
        if (settings.TypeData is null) throw new ContentException($"{settingsPath}: missing typeData.");
        if (settings.TypeData.SolarSystem is not { } declaredPath) return null;
        if (string.IsNullOrWhiteSpace(declaredPath))
            throw new ContentException($"{settingsPath}: typeData.solarSystem contains an empty path.");
        var path = Resolve(Path.GetDirectoryName(Path.GetFullPath(settingsPath))!, declaredPath);
        try { return SolarSystemGeneration.ValidateConfig(ReadJson<SolarSystemGenerationConfig>(path, "solarSystem")); }
        catch (ContentException ex) { throw new ContentException($"{path}: {ex.Message}", ex); }
    }

    private sealed class DeclaredSolarSystemPathConverter : JsonConverter<string>
    {
        public override bool HandleNull => true;
        public override string Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options) =>
            reader.TokenType == JsonTokenType.String ? reader.GetString()!
                : throw new JsonException("solarSystem must be a non-null string path.");
        public override void Write(Utf8JsonWriter writer, string value, JsonSerializerOptions options) => writer.WriteStringValue(value);
    }

    private static StationResourceFieldConfig? LoadStationResourceFields(string settingsPath, GameDataRegistry registry)
    {
        var settings = ReadJson<EngineSettingsFile>(settingsPath, "settings");
        if (settings.TypeData.StationResourceFields is not { } declaredPath) return null;
        if (string.IsNullOrWhiteSpace(declaredPath))
            throw new ContentException($"{settingsPath}: typeData.stationResourceFields contains an empty content path.");
        string path = Resolve(Path.GetDirectoryName(Path.GetFullPath(settingsPath))!, declaredPath);
        try
        {
            return StationResourceFields.ValidateConfig(ReadJson<StationResourceFieldConfig>(path, "station resource fields"), registry);
        }
        catch (ContentException ex) { throw new ContentException($"{path}: {ex.Message}", ex); }
    }

    /// <summary>Discover portable portrait references once at bootstrap; resolved choices are saved on crew members.</summary>
    internal static ImmutableArray<string> LoadCrewPortraits(string settingsPath)
    {
        string root = Path.GetDirectoryName(Path.GetFullPath(settingsPath))!;
        string folder = Path.Combine(root, DeepSpaceSaga.Contracts.CharacterPortraits.FemaleFolder);
        if (!Directory.Exists(folder)) return [];
        return Directory.EnumerateFiles(folder)
            .Where(p => Path.GetExtension(p).Equals(".png", StringComparison.OrdinalIgnoreCase))
            .Select(p => Path.GetRelativePath(root, p).Replace('\\', '/'))
            .Order(StringComparer.Ordinal).ToImmutableArray();
    }

    internal static LoadedEngineContent LoadFromSettingsFile(string settingsPath)
    {
        var settings = ReadSettings(settingsPath, out var basePath);
        var path = Resolve(basePath, settings.DefaultScenario);
        var scenario = ScenarioLoader.LoadFromFile(path, contentRoot: basePath);
        var scope = ScenarioContent.Load(path, scenario.Metadata.ScenarioId);
        var registry = BuildRegistry(settingsPath, basePath, settings, scope, scenario);
        return new LoadedEngineContent(registry, scenario);
    }

    internal static GameDataRegistry LoadRegistryFromSettingsFile(
        string settingsPath, out string basePath, out EngineSettingsFile settings)
    {
        settings = ReadSettings(settingsPath, out basePath);
        return BuildRegistry(settingsPath, basePath, settings, null, null);
    }

    private static EngineSettingsFile ReadSettings(string settingsPath, out string basePath)
    {
        if (!File.Exists(settingsPath))
            throw new ContentException($"Settings file not found: {settingsPath}");

        basePath = Path.GetDirectoryName(Path.GetFullPath(settingsPath)) ?? AppContext.BaseDirectory;
        var settings = ReadJson<EngineSettingsFile>(settingsPath, "settings");

        if (settings.TypeData is null)
            throw new ContentException("Settings file is missing typeData.");
        if (string.IsNullOrWhiteSpace(settings.DefaultScenario))
            throw new ContentException("Settings file is missing defaultScenario.");

        return settings;
    }

    private static GameDataRegistry BuildRegistry(string settingsPath, string basePath, EngineSettingsFile settings,
        ScenarioContent? scope, ScenarioFile? world)
    {
        var commands = LoadCommandDefinitions(Resolve(basePath, settings.TypeData.CommandDefinitions));
        var moduleCategories = LoadModuleCategories(Resolve(basePath, settings.TypeData.ModuleTypes));
        var moduleImplementations = LoadModuleImplementations(
            Resolve(basePath, settings.TypeData.ModuleImplementations), moduleCategories);
        var catalog = LoadItemCatalog(Resolve(basePath, settings.TypeData.ItemTypes));
        if (settings.Economy is { } economy &&
            (economy.CatalogVersion != catalog.Version || economy.RulesVersion != EconomyTimeData.CurrentRulesVersion))
            throw new ContentException($"{settingsPath}: economy catalogVersion/rulesVersion does not match loaded content.");

        // Factory/recipe files are loaded by declaration: a key present in Settings.json makes
        // the file mandatory (missing file → ContentException); an absent key skips loading.
        var factoryTypes = settings.TypeData.FactoryTypes is null
            ? null
            : LoadFactoryTypes(Resolve(basePath, settings.TypeData.FactoryTypes));
        var recipes = settings.TypeData.Recipes is null
            ? null
            : LoadRecipes(Resolve(basePath, settings.TypeData.Recipes));

        string? profilePath = null;
        if (settings.TypeData.StationMarketProfiles is { } declaredProfilePath)
        {
            if (string.IsNullOrWhiteSpace(declaredProfilePath))
                throw new ContentException($"{settingsPath}: typeData.stationMarketProfiles contains an empty content path.");
            profilePath = Resolve(basePath, declaredProfilePath);
        }
        var profiles = profilePath is null ? null : LoadStationMarketProfiles(profilePath);
        IReadOnlyList<StationMarketEventDefinition>? marketEvents = null;
        if (settings.TypeData.StationMarketEvents is { } eventPath)
        {
            if (string.IsNullOrWhiteSpace(eventPath)) throw new ContentException("stationMarketEvents path is empty.");
            marketEvents = LoadStationMarketEvents(Resolve(basePath, eventPath));
        }
        IReadOnlyList<ShipClassDefinition>? shipClasses = null;
        if (settings.TypeData.ShipClasses is { } declaredShipClassPath)
        {
            if (string.IsNullOrWhiteSpace(declaredShipClassPath))
                throw new ContentException($"{settingsPath}: typeData.shipClasses contains an empty content path.");
            shipClasses = LoadShipClasses(Resolve(basePath, declaredShipClassPath));
        }
        var dialogues = scope?.Dialogues.ToList() ?? [];
        var quests = scope?.Quests.ToList() ?? [];
        if (scope == null)
        {
            string shared = Path.Combine(basePath, "Scenarios", "_Shared");
            bool docking = world == null || world.GameState.SpaceObjects.Any(o =>
                o.StationCrew?.Any(c => c.Role == StationCrewRoles.DockOperator) == true);
            if (docking && Directory.Exists(shared))
            {
                dialogues.AddRange(DialogueContentLoader.Load(ScenarioContent.Resolve(shared, "Dialogues/station-docking.json", "legacy docking")));
                quests.AddRange(DialogueContentLoader.LoadQuests(ScenarioContent.Resolve(shared, "Quests/station-arrival.json", "legacy arrival")));
            }
        }
        if (profiles is not null)
        {
            var profileItems = TypeRegistry<ItemTypeDefinition>.Create(catalog.Items, "item types");
            try
            {
                GameDataRegistry.ValidateStationMarketProfiles(profiles, profileItems);
            }
            catch (ContentException ex)
            {
                throw new ContentException($"{profilePath}: {ex.Message}", ex);
            }
        }
        return GameDataRegistry.Create(moduleCategories, moduleImplementations, catalog.Items, commands, factoryTypes, recipes,
            dialogues, quests, catalogVersion: catalog.Version,
            legacyCatalogFingerprint: settings.Economy?.LegacyCatalogFingerprint, stationMarketProfiles: profiles,
            shipClasses: shipClasses, stationMarketEvents: marketEvents, requireCompleteMarketEventSet: marketEvents is not null,
            scope: scope, tacticalBattle: TacticalBattleContentLoader.FromSettings(settingsPath, basePath, settings.TypeData.TacticalBattle));
    }

    internal static IReadOnlyList<StationMarketEventDefinition> LoadStationMarketEvents(string path)
    {
        var file = ReadJson<StationMarketEventsFile>(path, "station market events");
        if (file.SchemaVersion != 1 || file.Events.IsDefaultOrEmpty || file.Events.Any(e => e is null))
            throw new ContentException($"{path}: schemaVersion must equal 1 and events must be a nonempty array without null members.");
        return file.Events;
    }

    private sealed record StationMarketEventsFile(
        [property: JsonPropertyName("schemaVersion"), JsonRequired] int SchemaVersion,
        [property: JsonPropertyName("events"), JsonRequired] ImmutableArray<StationMarketEventDefinition> Events);

    internal static IReadOnlyList<ShipClassDefinition> LoadShipClasses(string path)
    {
        try
        {
            var file = ReadJson<ShipClassesFile>(path, "ship classes");
            if (file.ShipClasses is null || file.ShipClasses.Count == 0)
                throw new ContentException("shipClasses must contain at least one class.");
            foreach (var shipClass in file.ShipClasses)
            {
                if (shipClass is null)
                    continue; // null elements are rejected by CreateShipClassRegistry below
                if (shipClass.HullMax is { } hullMax && hullMax <= 0)
                    throw new ContentException($"Ship class '{shipClass.TypeId}': hullMax must be positive.");
                if (shipClass.TacticalManeuver is { } maneuver && maneuver <= 0)
                    throw new ContentException($"Ship class '{shipClass.TypeId}': tacticalManeuver must be positive.");
                if (shipClass.AppearanceId is { } appearance && string.IsNullOrWhiteSpace(appearance))
                    throw new ContentException($"Ship class '{shipClass.TypeId}': appearanceId must be non-empty.");
            }
            _ = GameDataRegistry.CreateShipClassRegistry(file.ShipClasses);
            return file.ShipClasses;
        }
        catch (ContentException ex)
        {
            throw new ContentException($"{path}: {ex.Message}", ex);
        }
    }

    internal static IReadOnlyList<StationMarketProfileDefinition> LoadStationMarketProfiles(string path)
    {
        try
        {
            var file = ReadJson<StationMarketProfilesFile>(path, "station market profiles");
            if (file.SchemaVersion != 1) throw new ContentException("schemaVersion must equal 1.");
            if (file.SizeFactors.ValueKind != JsonValueKind.Object)
                throw new ContentException("sizeFactors must be an object.");
            var factors = ImmutableDictionary.CreateBuilder<StationSize, int>();
            foreach (var property in file.SizeFactors.EnumerateObject())
            {
                if (!Enum.TryParse<StationSize>(property.Name, out var size) || !Enum.IsDefined(size) || size.ToString() != property.Name)
                    throw new ContentException($"sizeFactors contains unknown size '{property.Name}'.");
                if (property.Value.ValueKind != JsonValueKind.Number || !property.Value.TryGetInt32(out int factor))
                    throw new ContentException($"sizeFactors.{property.Name} must be an int.");
                if (!factors.TryAdd(size, factor))
                    throw new ContentException($"sizeFactors contains duplicate size '{property.Name}'.");
            }
            if (file.Profiles is null || file.Profiles.Count == 0)
                throw new ContentException("profiles must be a nonempty array.");

            var profiles = ImmutableArray.CreateBuilder<StationMarketProfileDefinition>();
            foreach (var element in file.Profiles)
            {
                string profileId = element.ValueKind == JsonValueKind.Object && element.TryGetProperty("typeId", out var id)
                    ? id.ToString() : "<missing>";
                try
                {
                    var dto = element.Deserialize<StationMarketProfileDto>(JsonOptions)
                        ?? throw new ContentException("profiles entry must not be null.");
                    if (dto.SupplyItemTypeIds is null) throw new ContentException("supplyItemTypeIds array is required.");
                    if (dto.DemandItemTypeIds is null) throw new ContentException("demandItemTypeIds array is required.");
                    if (dto.InitialInventory is null) throw new ContentException("initialInventory array is required.");
                    if (dto.InitialCredits is null) throw new ContentException("initialCredits is required.");
                    if (dto.RefuelStockKg is null) throw new ContentException("refuelStockKg is required.");
                    var inventory = dto.InitialInventory.Select(stock =>
                    {
                        if (stock is null) throw new ContentException("initialInventory entry must not be null.");
                        if (stock.Quantity is null)
                            throw new ContentException($"initialInventory item '{stock.ItemTypeId}': quantity is required.");
                        return new StationMarketStockDefinition(stock.ItemTypeId!, stock.Quantity.Value);
                    }).ToImmutableArray();
                    var economy = ParseStationMarketEconomy(dto.Economy);
                    profiles.Add(new StationMarketProfileDefinition(dto.TypeId!, dto.DisplayName!,
                        dto.SupplyItemTypeIds.ToImmutableArray(), dto.DemandItemTypeIds.ToImmutableArray(), inventory,
                        dto.InitialCredits.Value, dto.RefuelStockKg.Value, factors.ToImmutable(), economy));
                }
                catch (Exception ex) when (ex is JsonException or ContentException)
                {
                    throw new ContentException($"Market profile '{profileId}': {ex.Message}", ex);
                }
            }
            var result = profiles.ToImmutable();
            GameDataRegistry.ValidateStationMarketProfiles(result);
            return result;
        }
        catch (ContentException ex)
        {
            throw new ContentException($"{path}: {ex.Message}", ex);
        }
    }

    /// <summary>
    /// Parses the optional "economy" fragment of a market profile (US-0002 TK-0002). Null/absent
    /// stays null — the profile keeps US-0001 bootstrap-only behavior. Once present, every one of
    /// baseline fields is required (missing/null is rejected explicitly here so it never falls
    /// through as an implied zero/empty default) — only its four Hourly*/stockTargets arrays may
    /// themselves be legitimately empty. explicitStockTargets is an optional capacity extension.
    /// Semantic cross-checks against the owning profile's
    /// supply/demand/inventory (GameDataRegistry.ValidateStationMarketProfiles) happen after this
    /// method returns.
    /// </summary>
    private static StationMarketEconomyDefinition? ParseStationMarketEconomy(StationMarketEconomyDto? dto)
    {
        if (dto is null) return null;
        if (dto.ProductionSource is null) throw new ContentException("economy.productionSource is required.");
        if (!Enum.TryParse<StationMarketProductionSource>(dto.ProductionSource, out var source) ||
            !Enum.IsDefined(source) || source.ToString() != dto.ProductionSource)
            throw new ContentException($"economy.productionSource has unknown value '{dto.ProductionSource}'.");
        if (dto.HourlyInputs is null) throw new ContentException("economy.hourlyInputs array is required.");
        if (dto.HourlyOutputs is null) throw new ContentException("economy.hourlyOutputs array is required.");
        if (dto.HourlyConsumption is null) throw new ContentException("economy.hourlyConsumption array is required.");
        if (dto.StockTargets is null) throw new ContentException("economy.stockTargets array is required.");
        if (dto.ShortageThresholdPermille is null) throw new ContentException("economy.shortageThresholdPermille is required.");
        if (dto.SurplusThresholdPermille is null) throw new ContentException("economy.surplusThresholdPermille is required.");
        if (dto.BudgetRegenerationDivisorPerDay is null) throw new ContentException("economy.budgetRegenerationDivisorPerDay is required.");

        static ImmutableArray<StationMarketStockDefinition> ParseStockList(IReadOnlyList<StationMarketStockDto?> list, string field) =>
            list.Select(stock =>
            {
                if (stock is null) throw new ContentException($"{field} entry must not be null.");
                if (stock.ItemTypeId is null) throw new ContentException($"{field} entry: itemTypeId is required.");
                if (stock.Quantity is null) throw new ContentException($"{field} item '{stock.ItemTypeId}': quantity is required.");
                return new StationMarketStockDefinition(stock.ItemTypeId, stock.Quantity.Value);
            }).ToImmutableArray();

        static ImmutableArray<StationMarketTargetDefinition> ParseTargets(IReadOnlyList<StationMarketTargetDto?> list, string field) =>
            list.Select(target =>
            {
                if (target is null) throw new ContentException($"{field} entry must not be null.");
                if (target.ItemTypeId is null) throw new ContentException($"{field} entry: itemTypeId is required.");
                if (target.TargetStock is null)
                    throw new ContentException($"{field} item '{target.ItemTypeId}': targetStock is required.");
                return new StationMarketTargetDefinition(target.ItemTypeId, target.TargetStock.Value);
            }).ToImmutableArray();
        var targets = ParseTargets(dto.StockTargets, "economy.stockTargets");

        return new StationMarketEconomyDefinition(
            source,
            ParseStockList(dto.HourlyInputs, "economy.hourlyInputs"),
            ParseStockList(dto.HourlyOutputs, "economy.hourlyOutputs"),
            ParseStockList(dto.HourlyConsumption, "economy.hourlyConsumption"),
            targets,
            dto.ShortageThresholdPermille.Value,
            dto.SurplusThresholdPermille.Value,
            dto.BudgetRegenerationDivisorPerDay.Value,
            dto.ExplicitStockTargets is null ? [] : ParseTargets(dto.ExplicitStockTargets, "economy.explicitStockTargets"));
    }

    /// <summary>
    /// Loads the abstract module TYPE layer ("module-types.json"): commandTypeIds + slotSize
    /// only. A single file, not a directory (mirrors the pre-split module-types.json layout).
    /// </summary>
    internal static IReadOnlyList<ModuleCategoryDefinition> LoadModuleCategories(string path)
    {
        var file = ReadJson<ModuleTypesFile>(path, "module types");
        if (file.ModuleTypes is null)
            throw new ContentException("module-types file is missing moduleTypes.");

        return file.ModuleTypes.Select(dto =>
        {
            if (dto.CommandTypeIds is null)
                throw new ContentException($"Module type '{dto.TypeId}' is missing commandTypeIds.");

            return new ModuleCategoryDefinition(
                dto.TypeId,
                dto.DisplayName,
                dto.SlotSize,
                dto.CommandTypeIds.ToImmutableArray());
        }).ToArray();
    }

    /// <summary>
    /// Loads the concrete module IMPLEMENTATION layer (e.g. "Data/Modules/Engine/modules-engine.json"):
    /// each implementation's "type" field resolves its owning <see cref="ModuleCategoryDefinition"/>,
    /// from which SlotSize and CommandTypeIds are pulled to construct the flat, unchanged
    /// <see cref="ModuleTypeDefinition"/> runtime record. Supports either a single JSON file or a
    /// directory (recursively merges every "*.json" file found under it), mirroring
    /// <see cref="LoadCommandDefinitions"/>'s dual-mode support.
    /// </summary>
    internal static IReadOnlyList<ModuleTypeDefinition> LoadModuleImplementations(
        string path, IReadOnlyList<ModuleCategoryDefinition> categories)
    {
        var categoriesByTypeId = categories.ToDictionary(c => c.TypeId, StringComparer.Ordinal);

        IReadOnlyList<ModuleTypeDefinition> ValidateIds(IEnumerable<ModuleTypeDefinition> implementations)
        {
            var result = implementations.ToArray();
            // Includes duplicates across separate files in a recursively loaded directory.
            _ = TypeRegistry<ModuleTypeDefinition>.Create(result, $"{path}: module implementations");
            return result;
        }

        if (Directory.Exists(path))
        {
            var files = Directory.EnumerateFiles(path, "*.json", SearchOption.AllDirectories)
                .OrderBy(f => f, StringComparer.Ordinal)
                .ToArray();

            if (files.Length == 0)
            {
                throw new ContentException(
                    $"module-implementations directory contains no *.json files: {path}");
            }

            return ValidateIds(files.SelectMany(file => ReadModuleImplementationsFile(file, categoriesByTypeId)));
        }

        if (File.Exists(path))
            return ValidateIds(ReadModuleImplementationsFile(path, categoriesByTypeId));

        throw new ContentException(
            $"module-implementations path not found (neither file nor directory): {path}");
    }

    private static IEnumerable<ModuleTypeDefinition> ReadModuleImplementationsFile(
        string filePath, IReadOnlyDictionary<string, ModuleCategoryDefinition> categoriesByTypeId)
    {
        var file = ReadJson<ModuleImplementationsFile>(filePath, "module implementations");
        if (file.ModuleImplementations is null)
            throw new ContentException("module-implementations file is missing moduleImplementations.");

        return file.ModuleImplementations.Select(dto =>
        {
            if (string.IsNullOrWhiteSpace(dto.Type))
            {
                throw new ContentException(
                    $"Module implementation '{dto.TypeId}' is missing required 'type' " +
                    "(owning module type id).");
            }

            if (!categoriesByTypeId.TryGetValue(dto.Type, out var category))
            {
                throw new ContentException(
                    $"{filePath}: Module implementation '{dto.TypeId}' references unknown module type '{dto.Type}'.");
            }

            ValidateEngineParameters(dto, category);
            if (category.TypeId == "module.sensor")
            {
                if (dto.SensorRadiusWorldUnits is not { } radius || !double.IsFinite(radius) || radius <= 0)
                    throw new ContentException($"Module '{dto.TypeId}': sensorRadiusWorldUnits must be finite and positive.");
            }
            else if (dto.SensorRadiusWorldUnits is not null)
                throw new ContentException($"Module '{dto.TypeId}': sensorRadiusWorldUnits requires module.sensor.");
            if (dto.FuelEfficiencyKmPerKg is { } efficiency && (efficiency <= 0 || category.TypeId != "module.engine"))
                throw new ContentException($"Module '{dto.TypeId}': fuelEfficiencyKmPerKg must be positive and owned by module.engine.");

            if (dto.DroneCapacity is { } droneCapacity && droneCapacity < 0)
                throw new ContentException($"Module '{dto.TypeId}': droneCapacity must be non-negative.");
            if (dto.FootprintWidth is { } width && width <= 0)
                throw new ContentException($"Module '{dto.TypeId}': footprintWidth must be positive.");
            if (dto.FootprintHeight is { } height && height <= 0)
                throw new ContentException($"Module '{dto.TypeId}': footprintHeight must be positive.");

            // A missing/null baseSuccessChancePercent normalizes to 100 (§56.5).
            int baseSuccessChancePercent = dto.BaseSuccessChancePercent ?? 100;
            if (baseSuccessChancePercent is < 0 or > 100)
            {
                throw new ContentException(
                    $"Module type '{dto.TypeId}' has baseSuccessChancePercent " +
                    $"'{baseSuccessChancePercent}' outside the valid range 0..100.");
            }

            long baseCycleTimeMs = dto.BaseCycleTimeMs ?? 0;

            // Active module types (those whose owning category declares commandTypeIds) MUST
            // specify a positive BaseCycleTimeMs (§56.3).
            if (baseCycleTimeMs <= 0 && category.CommandTypeIds.Length > 0)
            {
                throw new ContentException(
                    $"Active module type '{dto.TypeId}' must specify a positive baseCycleTimeMs.");
            }

            var definition = new ModuleTypeDefinition(
                dto.TypeId,
                dto.DisplayName,
                category.SlotSize,
                dto.MassKg,
                dto.StructurePointsMax,
                dto.PowerConsumptionW,
                category.CommandTypeIds,
                dto.CargoCapacityKg,
                dto.MaxSpeedMps,
                dto.TurnStepDegrees,
                dto.LinearInertiaMps2,
                dto.AngularInertiaDegPerSec,
                baseCycleTimeMs,
                dto.FuelCapacityKg,
                baseSuccessChancePercent,
                dto.CabinesCount,
                dto.BasePriceCredits,
                category.TypeId,
                dto.FuelEfficiencyKmPerKg,
                dto.DroneCapacity,
                dto.FootprintWidth,
                dto.FootprintHeight,
                dto.SensorRadiusWorldUnits);
            return definition;
        });
    }

    private static void ValidateEngineParameters(ModuleImplementationDto dto, ModuleCategoryDefinition category)
    {
        if (!string.Equals(category.TypeId, "module.engine", StringComparison.Ordinal))
            return;

        if (dto.MaxSpeedMps is not > 0)
            throw new ContentException($"Module type '{dto.TypeId}' requires maxSpeedMps greater than zero.");
        if (dto.TurnStepDegrees is not > 0)
            throw new ContentException($"Module type '{dto.TypeId}' requires turnStepDegrees greater than zero.");
        if (dto.LinearInertiaMps2 is not > 0)
            throw new ContentException($"Module type '{dto.TypeId}' requires linearInertiaMps2 greater than zero.");
        if (dto.AngularInertiaDegPerSec is not > 0)
            throw new ContentException($"Module type '{dto.TypeId}' requires angularInertiaDegPerSec greater than zero.");
        if (dto.FuelCapacityKg is not > 0)
            throw new ContentException($"Module type '{dto.TypeId}' requires fuelCapacityKg greater than zero.");
    }

    /// <summary>
    /// Loads the item catalog (e.g. "Data/Items/Resource/items-resource.json") from either a
    /// single JSON file (legacy layout) or a directory (recursively merges every "*.json" file
    /// found under it — the physical per-tradeCategory layout, e.g. "Data/Items/Good/items-good.json"),
    /// mirroring <see cref="LoadModuleImplementations"/>'s dual-mode support.
    /// </summary>
    internal static IReadOnlyList<ItemTypeDefinition> LoadItemTypes(string path)
        => LoadItemCatalog(path).Items;

    private static (int Version, IReadOnlyList<ItemTypeDefinition> Items) LoadItemCatalog(string path)
    {
        string[] files;
        if (Directory.Exists(path))
        {
            files = Directory.EnumerateFiles(path, "*.json", SearchOption.AllDirectories)
                .OrderBy(f => f, StringComparer.Ordinal)
                .ToArray();

            if (files.Length == 0)
            {
                throw new ContentException(
                    $"item-types directory contains no *.json files: {path}");
            }

        }
        else if (File.Exists(path)) files = [path];
        else throw new ContentException($"item-types path not found (neither file nor directory): {path}");

        var result = ImmutableArray.CreateBuilder<ItemTypeDefinition>();
        var ids = new Dictionary<string, string>(StringComparer.Ordinal);
        var codes = new Dictionary<string, string>(StringComparer.Ordinal);
        int? version = null;
        foreach (string filePath in files)
        {
            var file = ReadJson<ItemTypesFile>(filePath, "item types");
            if (file.SchemaVersion is not (1 or 2))
                throw new ContentException($"{filePath}: unsupported item schemaVersion '{file.SchemaVersion}'.");
            if (file.SchemaVersion == 2 && file.CatalogVersion is null)
                throw new ContentException($"{filePath}: schemaVersion 2 requires catalogVersion.");
            int fileCatalogVersion = file.CatalogVersion ?? 1;
            if (fileCatalogVersion != 1)
                throw new ContentException($"{filePath}: unsupported catalogVersion '{file.CatalogVersion}'.");
            if (version is not null && version != fileCatalogVersion)
                throw new ContentException($"{filePath}: mixed catalogVersion values.");
            version = fileCatalogVersion;
            if (file.ItemTypes is null) throw new ContentException($"{filePath}: missing itemTypes.");
            foreach (var dto in file.ItemTypes)
            {
                if (dto is null) throw new ContentException($"{filePath}: itemTypes contains a null item.");
                string source = $"{filePath}: item '{dto.TypeId}'";
                if (file.SchemaVersion == 2 && (dto.TradeCategory is null || dto.TradeUnit is null ||
                    dto.StorageKind is null || dto.BuyQuantityStep is null || dto.SellQuantityStep is null))
                    throw new ContentException($"{source}: schemaVersion 2 requires tradeCategory, tradeUnit, storageKind, buyQuantityStep and sellQuantityStep.");
                // Explicit, versioned migration of the legacy catalog's known unit conventions.
                TradeUnit legacyUnit = dto.TypeId switch
                {
                    "item.fuel" => TradeUnit.Kilogram,
                    "item.food-rations" => TradeUnit.Ration,
                    "item.energy-cells" => TradeUnit.EnergyCell,
                    _ => dto.UnitMassKg == 1 ? TradeUnit.Kilogram : TradeUnit.Piece
                };
                var item = new ItemTypeDefinition(dto.TypeId, dto.DisplayName, dto.UnitMassKg,
                    dto.BasePriceCredits, ParseItemEnum(dto.TradeCategory, TradeCategory.Good, source, "tradeCategory"),
                    dto.CatalogCode, ParseItemEnum(dto.TradeUnit, legacyUnit, source, "tradeUnit"),
                    ParseItemEnum(dto.StorageKind, dto.TypeId == "item.fuel" ? ItemStorageKind.FuelTank : ItemStorageKind.Cargo,
                        source, "storageKind"), dto.BuyQuantityStep ?? 1, dto.SellQuantityStep ?? 1);
                ItemCatalogValidation.Validate(item, filePath);
                if (!ids.TryAdd(item.TypeId, filePath))
                    throw new ContentException($"{source}: duplicate typeId; first declared in {ids[item.TypeId]}.");
                if (item.CatalogCode is { } code && !codes.TryAdd(code, filePath))
                    throw new ContentException($"{source}: duplicate catalogCode '{code}'; first declared in {codes[code]}.");
                result.Add(item);
            }
        }
        return (version ?? 1, result.ToImmutable());
    }

    /// <summary>
    /// Only named enum values are accepted; numeric strings must not bypass schema validation.
    /// </summary>
    private static T ParseItemEnum<T>(string? jsonValue, T legacyDefault, string source, string field) where T : struct, Enum
    {
        if (jsonValue is null) return legacyDefault;
        if (!Enum.GetNames<T>().Contains(jsonValue, StringComparer.OrdinalIgnoreCase) ||
            !Enum.TryParse<T>(jsonValue, ignoreCase: true, out var value))
            throw new ContentException($"{source}: unknown {field} '{jsonValue}'.");
        return value;
    }

    /// <summary>
    /// Loads command definitions from either a single JSON file (legacy layout) or a
    /// directory (recursively merges every "*.json" file found under it — the physical
    /// per-module-type layout, e.g. "Data/Commands/Engine/commands.json"). Directory
    /// traversal order is sorted (<see cref="StringComparer.Ordinal"/>) so the merge is
    /// deterministic regardless of on-disk enumeration order. All files are merged into a
    /// single sequence before being handed to <see cref="TypeRegistry{TDefinition}.Create"/>
    /// so duplicate typeIds across files are still caught.
    /// </summary>
    internal static IReadOnlyList<CommandDefinition> LoadCommandDefinitions(string path)
    {
        if (Directory.Exists(path))
        {
            var files = Directory.EnumerateFiles(path, "*.json", SearchOption.AllDirectories)
                .OrderBy(f => f, StringComparer.Ordinal)
                .ToArray();

            if (files.Length == 0)
            {
                throw new ContentException(
                    $"command-definitions directory contains no *.json files: {path}");
            }

            return files.SelectMany(ReadCommandDefinitionsFile).ToArray();
        }

        if (File.Exists(path))
            return ReadCommandDefinitionsFile(path).ToArray();

        throw new ContentException(
            $"command-definitions path not found (neither file nor directory): {path}");
    }

    private static IEnumerable<CommandDefinition> ReadCommandDefinitionsFile(string filePath)
    {
        var file = ReadJson<CommandDefinitionsFile>(filePath, "command definitions");
        if (file.CommandDefinitions is null)
            throw new ContentException("command-definitions file is missing commandDefinitions.");

        return file.CommandDefinitions.Select(dto =>
        {
            int activationEnergyCellsCost = dto.ActivationEnergyCellsCost ?? 0;
            if (activationEnergyCellsCost < 0)
            {
                throw new ContentException(
                    $"Command definition '{dto.TypeId}' has activationEnergyCellsCost " +
                    $"'{activationEnergyCellsCost}' which must be >= 0.");
            }

            if (string.IsNullOrWhiteSpace(dto.Type))
            {
                throw new ContentException(
                    $"Command definition '{dto.TypeId}' is missing required 'type' " +
                    "(owning module type id).");
            }

            return new CommandDefinition(
                dto.TypeId,
                dto.DisplayName,
                ParseFixedPointFactor(dto.TimeFactor),
                ParseFixedPointFactor(dto.ComplexityFactor),
                ParseFixedPointFactor(dto.ConsumptionFactor),
                dto.Target ?? "none",
                activationEnergyCellsCost,
                dto.Type,
                dto.RangeKm);
        });
    }

    /// <summary>
    /// Convert a JSON decimal factor into a fixed-point integer where 1000 = 1.0.
    /// A missing (null) value defaults to the neutral factor 1000 (§56.3).
    /// </summary>
    private static int ParseFixedPointFactor(decimal? jsonValue)
    {
        if (jsonValue is null)
            return CommandDefinition.Neutral;

        return (int)Math.Round(jsonValue.Value * CommandDefinition.Neutral, MidpointRounding.AwayFromZero);
    }

    internal static IReadOnlyList<FactoryTypeDefinition> LoadFactoryTypes(string path)
    {
        var file = ReadJson<FactoryTypesFile>(path, "factory types");
        if (file.FactoryTypes is null)
            throw new ContentException("factory-types file is missing factoryTypes.");

        return file.FactoryTypes.Select(dto =>
        {
            if (dto.Recipe is null)
                throw new ContentException($"Factory type '{dto.TypeId}' is missing recipe.");
            if (dto.Recipe.Inputs is null)
                throw new ContentException($"Factory type '{dto.TypeId}' recipe is missing inputs.");
            if (dto.Recipe.Outputs is null)
                throw new ContentException($"Factory type '{dto.TypeId}' recipe is missing outputs.");

            return new FactoryTypeDefinition(
                dto.TypeId,
                dto.DisplayName,
                new RecipeDefinition(
                    dto.TypeId,
                    dto.DisplayName,
                    dto.Recipe.Inputs.Select(m => ToRecipeMaterial(dto.TypeId, m)).ToImmutableArray(),
                    dto.Recipe.Outputs.Select(m => ToRecipeMaterial(dto.TypeId, m)).ToImmutableArray(),
                    dto.Recipe.CycleTimeMs));
        }).ToArray();
    }

    private static IReadOnlyList<RecipeDefinition> LoadRecipes(string path)
    {
        var file = ReadJson<RecipesFile>(path, "recipes");
        if (file.Recipes is null)
            throw new ContentException("recipes file is missing recipes.");

        return file.Recipes.Select(dto =>
        {
            if (dto.Inputs is null)
                throw new ContentException($"Recipe '{dto.TypeId}' is missing inputs.");
            if (dto.Outputs is null)
                throw new ContentException($"Recipe '{dto.TypeId}' is missing outputs.");

            return new RecipeDefinition(
                dto.TypeId,
                dto.DisplayName,
                dto.Inputs.Select(m => ToRecipeMaterial(dto.TypeId, m)).ToImmutableArray(),
                dto.Outputs.Select(m => ToRecipeMaterial(dto.TypeId, m)).ToImmutableArray(),
                dto.CycleDurationMs);
        }).ToArray();
    }

    /// <summary>
    /// Convert a <see cref="RecipeMaterialDto"/> into a <see cref="RecipeMaterial"/>, parsing
    /// <c>needCoefficient</c> as a fixed-point factor (1000 == 1.0, missing == neutral 1000 —
    /// same convention as <see cref="ParseFixedPointFactor"/>) and rejecting a negative value
    /// (§59 "Производящие модули станции": the coefficient is stored data, but it still must
    /// be a sane non-negative multiplier).
    /// </summary>
    private static RecipeMaterial ToRecipeMaterial(string owningTypeId, RecipeMaterialDto dto)
    {
        int needCoefficient = ParseFixedPointFactor(dto.NeedCoefficient);
        if (needCoefficient < 0)
        {
            throw new ContentException(
                $"Recipe '{owningTypeId}' material '{dto.ItemTypeId}' has negative needCoefficient " +
                $"'{dto.NeedCoefficient}'.");
        }

        return new RecipeMaterial(dto.ItemTypeId, dto.Count, needCoefficient);
    }

    private static T ReadJson<T>(string path, string description)
    {
        if (!File.Exists(path))
            throw new ContentException($"{description} file not found: {path}");

        try
        {
            return JsonSerializer.Deserialize<T>(File.ReadAllText(path), JsonOptions)
                   ?? throw new ContentException($"{description} JSON deserialized to null.");
        }
        catch (JsonException ex)
        {
            throw new ContentException($"Invalid {description} JSON in {path}: {ex.Message}", ex);
        }
        catch (IOException ex)
        {
            throw new ContentException($"Failed to read {description} file: {path}", ex);
        }
    }

    private static string Resolve(string basePath, string relativeOrAbsolutePath)
    {
        if (string.IsNullOrWhiteSpace(relativeOrAbsolutePath))
            throw new ContentException("Settings file contains an empty content path.");

        return Path.IsPathRooted(relativeOrAbsolutePath)
            ? relativeOrAbsolutePath
            : Path.GetFullPath(Path.Combine(basePath, relativeOrAbsolutePath));
    }

    internal sealed record LoadedEngineContent(GameDataRegistry Registry, ScenarioFile DefaultScenario);

    internal sealed record EngineSettingsFile(
        [property: JsonPropertyName("typeData")] TypeDataPaths TypeData,
        [property: JsonPropertyName("defaultScenario")] string DefaultScenario,
        // Display/UI preferences (language, uiScale, selectedMonitorIndex, ...) are properties
        // of the client application, not of a game session — the engine has no business
        // knowing their shape. Typed as an opaque JsonElement (rather than a matching record)
        // so UnmappedMemberHandling.Disallow only ever validates what the engine actually
        // consumes (typeData/defaultScenario); the client (SkiaWindow.cs GetLanguage/
        // SaveLanguage, GetUiScale, etc.) can add, rename, or remove gameSettings fields
        // freely without ever touching engine code again.
        [property: JsonPropertyName("gameSettings")] JsonElement GameSettings = default,
        [property: JsonPropertyName("economy")] EconomyContentVersions? Economy = null);

    internal sealed record EconomyContentVersions(
        [property: JsonPropertyName("catalogVersion")] int CatalogVersion,
        [property: JsonPropertyName("rulesVersion")] int RulesVersion,
        [property: JsonPropertyName("legacyCatalogFingerprint")] string? LegacyCatalogFingerprint = null);

    internal sealed record TypeDataPaths(
        [property: JsonPropertyName("moduleTypes")] string ModuleTypes,
        [property: JsonPropertyName("moduleImplementations")] string ModuleImplementations,
        [property: JsonPropertyName("itemTypes")] string ItemTypes,
        [property: JsonPropertyName("commandDefinitions")] string CommandDefinitions,
        [property: JsonPropertyName("factoryTypes")] string? FactoryTypes,
        [property: JsonPropertyName("recipes")] string? Recipes,
        [property: JsonPropertyName("dialogues")] string? Dialogues = null,
        [property: JsonPropertyName("quests")] string? Quests = null,
        [property: JsonPropertyName("stationMarketProfiles"), JsonConverter(typeof(DeclaredProfilePathConverter))] string? StationMarketProfiles = null,
        [property: JsonPropertyName("stationResourceFields"), JsonConverter(typeof(DeclaredResourceFieldPathConverter))] string? StationResourceFields = null,
        [property: JsonPropertyName("shipClasses"), JsonConverter(typeof(DeclaredShipClassPathConverter))] string? ShipClasses = null,
        [property: JsonPropertyName("solarSystem"), JsonConverter(typeof(DeclaredSolarSystemPathConverter))] string? SolarSystem = null,
        [property: JsonPropertyName("stationMarketEvents"), JsonConverter(typeof(DeclaredProfilePathConverter))] string? StationMarketEvents = null,
        [property: JsonPropertyName("tacticalBattle")] JsonElement TacticalBattle = default);

    private sealed class DeclaredShipClassPathConverter : JsonConverter<string>
    {
        public override bool HandleNull => true;
        public override string Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options) =>
            reader.TokenType == JsonTokenType.String ? reader.GetString()!
                : throw new JsonException("shipClasses must be a non-null string path.");
        public override void Write(Utf8JsonWriter writer, string value, JsonSerializerOptions options) => writer.WriteStringValue(value);
    }

    private sealed record ShipClassesFile(
        [property: JsonPropertyName("shipClasses")] IReadOnlyList<ShipClassDefinition>? ShipClasses);

    private sealed class DeclaredResourceFieldPathConverter : JsonConverter<string>
    {
        public override bool HandleNull => true;
        public override string Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options) =>
            reader.TokenType == JsonTokenType.String ? reader.GetString()!
                : throw new JsonException("stationResourceFields must be a non-null string path.");
        public override void Write(Utf8JsonWriter writer, string value, JsonSerializerOptions options) => writer.WriteStringValue(value);
    }

    // An omitted optional path is different from an explicitly declared JSON null.
    private sealed class DeclaredProfilePathConverter : JsonConverter<string>
    {
        public override bool HandleNull => true;

        public override string Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options) =>
            reader.TokenType == JsonTokenType.String ? reader.GetString()!
                : throw new JsonException("stationMarketProfiles must be a non-null string path.");

        public override void Write(Utf8JsonWriter writer, string value, JsonSerializerOptions options) =>
            writer.WriteStringValue(value);
    }

    private sealed record StationMarketProfilesFile(
        [property: JsonPropertyName("schemaVersion")] int? SchemaVersion,
        [property: JsonPropertyName("sizeFactors")] JsonElement SizeFactors,
        [property: JsonPropertyName("profiles")] IReadOnlyList<JsonElement>? Profiles);

    private sealed record StationMarketProfileDto(
        [property: JsonPropertyName("typeId")] string? TypeId,
        [property: JsonPropertyName("displayName")] string? DisplayName,
        [property: JsonPropertyName("supplyItemTypeIds")] IReadOnlyList<string>? SupplyItemTypeIds,
        [property: JsonPropertyName("demandItemTypeIds")] IReadOnlyList<string>? DemandItemTypeIds,
        [property: JsonPropertyName("initialInventory")] IReadOnlyList<StationMarketStockDto?>? InitialInventory,
        [property: JsonPropertyName("initialCredits")] long? InitialCredits,
        [property: JsonPropertyName("refuelStockKg")] long? RefuelStockKg,
        /// <summary>Optional bounded-economy fragment (US-0002 AC-01). Absent/null keeps the profile US-0001 bootstrap-only.</summary>
        [property: JsonPropertyName("economy")] StationMarketEconomyDto? Economy = null);

    private sealed record StationMarketStockDto(
        [property: JsonPropertyName("itemTypeId")] string? ItemTypeId,
        [property: JsonPropertyName("quantity")] long? Quantity);

    private sealed record StationMarketEconomyDto(
        [property: JsonPropertyName("productionSource")] string? ProductionSource,
        [property: JsonPropertyName("hourlyInputs")] IReadOnlyList<StationMarketStockDto?>? HourlyInputs,
        [property: JsonPropertyName("hourlyOutputs")] IReadOnlyList<StationMarketStockDto?>? HourlyOutputs,
        [property: JsonPropertyName("hourlyConsumption")] IReadOnlyList<StationMarketStockDto?>? HourlyConsumption,
        [property: JsonPropertyName("stockTargets")] IReadOnlyList<StationMarketTargetDto?>? StockTargets,
        [property: JsonPropertyName("shortageThresholdPermille")] int? ShortageThresholdPermille,
        [property: JsonPropertyName("surplusThresholdPermille")] int? SurplusThresholdPermille,
        [property: JsonPropertyName("budgetRegenerationDivisorPerDay")] int? BudgetRegenerationDivisorPerDay,
        [property: JsonPropertyName("explicitStockTargets")] IReadOnlyList<StationMarketTargetDto?>? ExplicitStockTargets = null);

    private sealed record StationMarketTargetDto(
        [property: JsonPropertyName("itemTypeId")] string? ItemTypeId,
        [property: JsonPropertyName("targetStock")] long? TargetStock);

    private sealed record ModuleTypesFile(
        [property: JsonPropertyName("moduleTypes")] IReadOnlyList<ModuleCategoryDefinitionDto> ModuleTypes);

    private sealed record ModuleCategoryDefinitionDto(
        [property: JsonPropertyName("typeId")] string TypeId,
        [property: JsonPropertyName("displayName")] string DisplayName,
        [property: JsonPropertyName("slotSize")] int SlotSize,
        [property: JsonPropertyName("commandTypeIds")] IReadOnlyList<string> CommandTypeIds);

    private sealed record ModuleImplementationsFile(
        [property: JsonPropertyName("moduleImplementations")] IReadOnlyList<ModuleImplementationDto> ModuleImplementations);

    private sealed record ModuleImplementationDto(
        [property: JsonPropertyName("typeId")] string TypeId,
        [property: JsonPropertyName("displayName")] string DisplayName,
        [property: JsonPropertyName("type")] string? Type,
        [property: JsonPropertyName("massKg")] long MassKg,
        [property: JsonPropertyName("structurePointsMax")] int StructurePointsMax,
        [property: JsonPropertyName("powerConsumptionW")] long PowerConsumptionW,
        [property: JsonPropertyName("cargoCapacityKg")] long? CargoCapacityKg,
        [property: JsonPropertyName("maxSpeedMps")] int? MaxSpeedMps,
        [property: JsonPropertyName("turnStepDegrees")] int? TurnStepDegrees,
        [property: JsonPropertyName("linearInertiaMps2")] int? LinearInertiaMps2,
        [property: JsonPropertyName("angularInertiaDegPerSec")] int? AngularInertiaDegPerSec,
        [property: JsonPropertyName("baseCycleTimeMs")] long? BaseCycleTimeMs,
        [property: JsonPropertyName("fuelCapacityKg")] long? FuelCapacityKg,
        [property: JsonPropertyName("baseSuccessChancePercent")] int? BaseSuccessChancePercent,
        [property: JsonPropertyName("cabines")] int? CabinesCount,
        [property: JsonPropertyName("basePriceCredits")] long? BasePriceCredits = null,
        [property: JsonPropertyName("fuelEfficiencyKmPerKg")] long? FuelEfficiencyKmPerKg = null,
        [property: JsonPropertyName("droneCapacity")] int? DroneCapacity = null,
        [property: JsonPropertyName("footprintWidth")] int? FootprintWidth = null,
        [property: JsonPropertyName("footprintHeight")] int? FootprintHeight = null,
        [property: JsonPropertyName("sensorRadiusWorldUnits")] double? SensorRadiusWorldUnits = null);
    private sealed record ItemTypesFile(
        [property: JsonPropertyName("itemTypes")] IReadOnlyList<ItemTypeDefinitionDto?>? ItemTypes,
        [property: JsonPropertyName("schemaVersion")] int SchemaVersion = 1,
        [property: JsonPropertyName("catalogVersion")] int? CatalogVersion = null);

    private sealed record ItemTypeDefinitionDto(
        [property: JsonPropertyName("typeId")] string TypeId,
        [property: JsonPropertyName("displayName")] string DisplayName,
        [property: JsonPropertyName("unitMassKg")] long UnitMassKg,
        [property: JsonPropertyName("basePriceCredits")] long? BasePriceCredits = null,
        [property: JsonPropertyName("tradeCategory")] string? TradeCategory = null,
        [property: JsonPropertyName("catalogCode")] string? CatalogCode = null,
        [property: JsonPropertyName("tradeUnit")] string? TradeUnit = null,
        [property: JsonPropertyName("storageKind")] string? StorageKind = null,
        [property: JsonPropertyName("buyQuantityStep")] long? BuyQuantityStep = null,
        [property: JsonPropertyName("sellQuantityStep")] long? SellQuantityStep = null);

    private sealed record CommandDefinitionsFile(
        [property: JsonPropertyName("commandDefinitions")] IReadOnlyList<CommandDefinitionDto> CommandDefinitions);

    private sealed record CommandDefinitionDto(
        [property: JsonPropertyName("typeId")] string TypeId,
        [property: JsonPropertyName("displayName")] string DisplayName,
        [property: JsonPropertyName("timeFactor")] decimal? TimeFactor,
        [property: JsonPropertyName("complexityFactor")] decimal? ComplexityFactor,
        [property: JsonPropertyName("consumptionFactor")] decimal? ConsumptionFactor,
        [property: JsonPropertyName("target")] string? Target,
        [property: JsonPropertyName("activationEnergyCellsCost")] int? ActivationEnergyCellsCost,
        [property: JsonPropertyName("type")] string? Type,
        [property: JsonPropertyName("rangeKm")] int? RangeKm = null);

    private sealed record FactoryTypesFile(
        [property: JsonPropertyName("factoryTypes")] IReadOnlyList<FactoryTypeDefinitionDto> FactoryTypes);

    private sealed record FactoryTypeDefinitionDto(
        [property: JsonPropertyName("typeId")] string TypeId,
        [property: JsonPropertyName("displayName")] string DisplayName,
        [property: JsonPropertyName("recipe")] RecipeDto? Recipe);

    private sealed record RecipeDto(
        [property: JsonPropertyName("inputs")] IReadOnlyList<RecipeMaterialDto> Inputs,
        [property: JsonPropertyName("outputs")] IReadOnlyList<RecipeMaterialDto> Outputs,
        [property: JsonPropertyName("cycleTimeMs")] long CycleTimeMs);

    private sealed record RecipesFile(
        [property: JsonPropertyName("recipes")] IReadOnlyList<RecipeDefinitionDto> Recipes);

    private sealed record RecipeDefinitionDto(
        [property: JsonPropertyName("typeId")] string TypeId,
        [property: JsonPropertyName("displayName")] string DisplayName,
        [property: JsonPropertyName("inputs")] IReadOnlyList<RecipeMaterialDto> Inputs,
        [property: JsonPropertyName("outputs")] IReadOnlyList<RecipeMaterialDto> Outputs,
        [property: JsonPropertyName("cycleDurationMs")] long CycleDurationMs);

    private sealed record RecipeMaterialDto(
        [property: JsonPropertyName("itemTypeId")] string ItemTypeId,
        [property: JsonPropertyName("count")] long Count,
        [property: JsonPropertyName("needCoefficient")] decimal? NeedCoefficient = null);
}
