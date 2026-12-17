using System.Collections.Immutable;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Engine.Scenario;

namespace DeepSpaceSaga.Engine.Content;

public sealed record DemoClusterDefinition(int SchemaVersion, ImmutableArray<string> StationIds,
    ImmutableArray<string> Roles, ulong Seed, string StartStationId);

public sealed record DemoTradeDefinition(int SchemaVersion, ImmutableArray<string> CoreItemTypeIds);

public sealed record DemoRepairRates(long Hull, long Armor, long Engine, long Jam, long DecoyCharge);
public sealed record DemoOffer(string Id, string CatalogId, long Price, int Stock, ImmutableArray<string> StationIds);
public sealed record DemoRecruitment(ImmutableArray<string> Portraits, int SkillMin, int SkillMax, long Price, long RefreshGameTimeMs, long DailyWage = 20);
public sealed record DemoServicesDefinition(int SchemaVersion, ImmutableArray<string> StationIds,
    DemoRepairRates RepairRates, DemoRecruitment? Recruitment,
    ImmutableArray<DemoOffer> DroneOffers, ImmutableArray<DemoOffer> UpgradeOffers);
// EP-0034 US-0006: station job board. Money is whole Tokens, factors are permille (1000 = 1.0), times are calendar ms.
public sealed record DemoJobLimits(int Offers, long PublicationGameTimeMs, long ExpiryGameTimeMs, int PassengerMax,
    int CargoTonnesMin, int CargoTonnesMax);
public sealed record DemoJobRates(long Base, long PerPassenger, long PerCargoTonne, long PerDistanceKm, int UrgencyPermille);
// EP-0034 US-0006 TK-0006: deadline = max(minimum, (maneuver + max-speed ETA x cruise) x type permille). The optional
// flight estimate (absent = 0 ms / 1000, i.e. the plain max-speed ETA) covers undocking, acceleration, the approach turn,
// speed/heading synchronization and docking, which dominate short routes.
public sealed record DemoJobDeadlines(int OrdinaryPermille, int UrgentPermille, int CargoPermille, long MinimumGameTimeMs,
    long ManeuverGameTimeMs = 0, int CruisePermille = 1000);
public sealed record DemoJobRisk(string RiskProfileId, string Band, int Permille);
public sealed record DemoJobRoleFilter(string Role, int PassengerWeight, int UrgentPassengerWeight, int CargoWeight);
public sealed record DemoJobFirstOffer(string Type, int Count);
public sealed record DemoBountyDefinition(string Id, string IssuerStationId, string TargetGroupId, long RewardTokens);
public sealed record DemoJobsDefinition(int SchemaVersion, DemoJobLimits Limits, DemoJobRates Rates, DemoJobDeadlines Deadlines,
    ImmutableArray<DemoJobRisk> Risk, ImmutableArray<string> CargoItemTypeIds, ImmutableArray<DemoJobRoleFilter> RoleFilters,
    DemoJobFirstOffer FirstOffer, DemoJobPenalties? Penalties = null)
{
    public ImmutableArray<DemoBountyDefinition> Bounties { get; init; } = [];
}
// EP-0034 US-0003: cancellation/expiry penalty as permille of the promised payout (absent = 250, i.e. 25%).
public sealed record DemoJobPenalties(int CancelPermille, int ExpiryPermille);
public sealed record DemoRegion(double X, double Y, double Radius);
public sealed record DemoExperienceAwards(int Participation, int VictoryBonus);
public sealed record DemoSpecialization(string Id, string Skill, int Bonus);
public sealed record DemoProgressionDefinition(int SchemaVersion, DemoExperienceAwards Awards,
    ImmutableArray<int> Thresholds, ImmutableArray<DemoSpecialization> Specializations, int FirstRankAccuracyBonus = 5);

/// <summary>Frozen content used by this epic. Further sections are owned by their feature epics.</summary>
public sealed record DemoCampaignDefinitions(DemoClusterDefinition? Cluster, string? Fingerprint,
    DemoServicesDefinition? Services = null, DemoJobsDefinition? Jobs = null,
    DemoEncountersDefinition? Encounters = null, DemoProgressionDefinition? Progression = null)
{
    // Save22 originally hashed the shipped cluster bytes. Accept either checkout EOL,
    // only while the semantic cluster is still the original contract.
    private bool IsInitialLegacyFingerprint(string saved) => Fingerprint == "ED0B0694F34B4DA03E78F3465938AFDB61F0BECEF1730E8F6F9A8622F240248B" &&
        (saved == "DD3D6B26BC6E7EE55064EAE4735CED0335328C42F4886C442B9E91FF5A6899B3" || saved == "4D897CEA83F2EBF04BD11DC0AA5FEB9CF0049BDE58A5965ACB332DBA5F29FA8B");

    public string? LegacyClusterFingerprint { get; init; }
    public DemoLootDefinitions? Loot { get; init; }
    public DemoTradeDefinition? Trade { get; init; }

    // Optional reward catalogs have their own identity. Existing Save22 cluster hashes remain valid.
    public string? BountyFingerprint => Jobs is { Bounties.IsDefaultOrEmpty: false } jobs
        ? Convert.ToHexString(SHA256.HashData(JsonSerializer.SerializeToUtf8Bytes(
            jobs.Bounties.OrderBy(b => b.Id, StringComparer.Ordinal), Options))) : null;

    private static readonly JsonSerializerOptions Options = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow
    };

    internal bool OpeningOnly { get; init; }

    internal AuroraShopCatalog? Store { get; init; }
    internal AuroraJobsCatalog? ChapterJobs { get; init; }
    internal bool ChapterOne { get; init; }

    internal static DemoCampaignDefinitions LoadOpening(string root, ScenarioContent scope)
    {
        var progression = JsonSerializer.Deserialize<DemoProgressionDefinition>(
            File.ReadAllBytes(Path.Combine(root, "Data", "Demo", "progression.json")), Options)
            ?? throw new ScenarioException("Missing pilot progression.");
        var loot = LoadLoot(root) ?? throw new ScenarioException("Missing opening loot.");
        var hash = Convert.ToHexString(SHA256.HashData(JsonSerializer.SerializeToUtf8Bytes(new { profile = "aurora", progression, loot.Fingerprint }, Options)));
        bool chapter = scope.Manifest.StoryVersion == 2;
        if (chapter)
        {
            using var digest = IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
            digest.AppendData(Encoding.UTF8.GetBytes(hash + "/aurora/2"));
            var m = scope.Manifest;
            foreach (string relative in new[] { "ScenarioContent.json", m.Story, m.Jobs, m.Shop, m.LightCarrier, m.BaseEncounter }
                .Concat(m.Dialogues.Where(d => !d.StartsWith("shared:", StringComparison.Ordinal))).OfType<string>())
            {
                string json = File.ReadAllText(ScenarioContent.Resolve(scope.Root, relative, "chapter"));
                digest.AppendData(Encoding.UTF8.GetBytes(json.ReplaceLineEndings("\n")));
            }
            hash = Convert.ToHexString(digest.GetHashAndReset());
        }
        return new(null, hash, Progression: progression)
        {
            OpeningOnly = true,
            ChapterOne = chapter,
            Store = chapter ? AuroraShopCatalog.Read(scope) : null,
            ChapterJobs = chapter ? AuroraJobsCatalog.Read(scope) : null,
            Loot = loot
        };
    }

    internal static bool IsAurora(ScenarioContent? scope)
    {
        if (scope == null) return false;
        var m = scope.Manifest;
        bool single = !m.Capabilities.IsDefault && m.Capabilities.Contains("staticSingleStation");
        if (single != (m.ScenarioId == "aurora") || single && (!m.Capabilities.Contains("opening") || scope.Graph?.Handler("beginOpening") == null || scope.Graph.Campaign != null))
            throw new ScenarioException("Invalid staticSingleStation capabilities.");
        return single;
    }

    internal void ValidateAuroraWorld(GameStateData state)
    {
        var stations = state.SpaceObjects.Where(o => o.ObjectType == "Station").ToArray();
        if (ChapterOne)
        {
            if (ChapterJobs?.Base is { } profile && state.AuroraSystem is { } system &&
                (profile.BeltId != system.Belt.Id || profile.TargetId != system.Base.Id ||
                !ChapterJobs.Targets.Select(system.Place).Any(t => t.Id == system.Base.Id && t.X == system.Base.X && t.Y == system.Base.Y)))
                throw new ScenarioException("Base objective outside chapter map.");
            if (state.DemoCampaign?.Ledger is { } ledger && (Store == null || ledger.Purchased == null || ledger.Stored == null ||
                ledger.Slots.IsDefault || ledger.Visits <= 0 ||
                ledger.Purchased.Any(p => p.Value < 0 || !Store.Offers.Any(i => i.Id == p.Key && p.Value <= i.Stock)) ||
                ledger.Stored.Any(p => p.Value < 0 || p.Value > ledger.Purchased.GetValueOrDefault(p.Key))))
                throw new ScenarioException("Invalid Aurora inventory.");
            if (stations is not [
                {
                    ObjectId: "SPC-0002", IsKnown: true, MovementType: "Stationary", SpeedMps: 0,
                    IsDestroyed: false, Orbit: null, PortFeeCreditsPerDay: 0
                }] || stations[0].PositionX != (state.AuroraSystem?.StationX ?? AuroraSystem.PortX) ||
                stations[0].PositionY != (state.AuroraSystem?.StationY ?? AuroraSystem.PortY) ||
                state.TradingMapGeneration != null || state.TradingMap != null || state.ClusterMap != null ||
                state.DemoCampaign?.PirateWorld != null)
                throw new ScenarioException("Invalid chapter one freeport or world.");
            return;
        }
        if (stations is not [
            {
                ObjectId: "SPC-0002", IsKnown: true, Name: "Aurora X", MovementType: "Stationary",
                SpeedMps: 0, DirectionDegrees: 0, PositionX: 10000, PositionY: 7982.5, MarketProfileId: "market.transit", IsDestroyed: false, Orbit: null
            }] ||
            state.TradingMapGeneration != null || state.TradingMap != null || state.ClusterMap != null || state.AiMap != null || state.SolarSystem != null ||
            state.DemoCampaign?.StationJobs != null || state.DemoCampaign?.PirateWorld != null)
            throw new ScenarioException("Aurora requires one fixed station and no generated campaign.");
    }

    internal static DemoLootDefinitions? LoadLoot(string contentRoot)
    {
        string path = Path.Combine(contentRoot, "Data", "Demo", "loot.json");
        return File.Exists(path)
            ? JsonSerializer.Deserialize<DemoLootDefinitions>(File.ReadAllBytes(path), Options) ?? throw new ScenarioException("Missing loot definition.")
            : null;
    }

    /// <summary>
    /// Every recruitment portrait must exist as a file or as a listed frame of a present W10 pack.
    /// Only names are checked; decoding stays with the client.
    /// </summary>
    private static void ValidateRecruitmentPortraits(string contentRoot, IEnumerable<string> portraits)
    {
        foreach (string portrait in portraits)
            if (!PackedPortraitCatalog.ContentImageExists(contentRoot, portrait))
                throw new ScenarioException($"Demo recruitment portrait does not exist: {portrait}");
    }

    public static DemoCampaignDefinitions Load(string contentRoot)
    {
        string path = Path.Combine(contentRoot, "Data", "Demo", "cluster.json");
        try
        {
            var fingerprint = new StringBuilder();
            T? Read<T>(string name) where T : class
            {
                string file = Path.Combine(contentRoot, "Data", "Demo", name + ".json");
                if (!File.Exists(file)) return null;
                byte[] bytes = File.ReadAllBytes(file);
                if (name == "cluster") fingerprint.Append(name).Append(':').Append(Convert.ToHexString(SHA256.HashData(bytes))).Append(';');
                return JsonSerializer.Deserialize<T>(bytes, Options) ?? throw new ScenarioException($"Missing {name} definition.");
            }
            var cluster = Read<DemoClusterDefinition>("cluster");
            if (cluster is not null && (cluster.SchemaVersion != 1 || cluster.StationIds.IsDefault || cluster.Roles.IsDefault ||
                cluster.StationIds.Length != 5 || cluster.Roles.Length != cluster.StationIds.Length ||
                cluster.Roles.Distinct(StringComparer.Ordinal).Count() != 5 ||
                cluster.StationIds.Any(string.IsNullOrWhiteSpace) || cluster.Roles.Any(string.IsNullOrWhiteSpace) ||
                cluster.StationIds.Distinct(StringComparer.Ordinal).Count() != cluster.StationIds.Length ||
                !cluster.StationIds.Contains(cluster.StartStationId, StringComparer.Ordinal)))
                throw new ScenarioException("Invalid demo cluster version, station identities or roles.");
            var services = Read<DemoServicesDefinition>("services");
            var jobs = Read<DemoJobsDefinition>("jobs");
            var encounters = Read<DemoEncountersDefinition>("encounters");
            var progression = Read<DemoProgressionDefinition>("progression");
            var definitions = new DemoCampaignDefinitions(cluster,
                cluster is null ? null : Convert.ToHexString(SHA256.HashData(JsonSerializer.SerializeToUtf8Bytes(cluster, Options))),
                services, jobs, encounters, progression)
            {
                LegacyClusterFingerprint = fingerprint.Length == 0 ? null : Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(fingerprint.ToString()))),
                Loot = Read<DemoLootDefinitions>("loot"),
                Trade = Read<DemoTradeDefinition>("trade")
            };
            definitions.Validate();
            if (services?.Recruitment is { } recruitment)
                ValidateRecruitmentPortraits(contentRoot, recruitment.Portraits);
            return definitions;
        }
        catch (InvalidDataException error)
        {
            throw new ScenarioException($"Demo recruitment portraits cannot be checked: {error.Message}", error);
        }
        catch (JsonException error)
        {
            throw new ScenarioException($"Invalid demo content: {path}: {error.Message}", error);
        }
    }

    internal void ValidateReferences(GameDataRegistry registry)
    {
        Validate();
        var catalog = registry.TacticalBattle.Catalog;
        if (Services is { } services)
        {
            foreach (var offer in services.DroneOffers)
                if (catalog is null || !catalog.Layouts.Contains(offer.CatalogId))
                    throw new ScenarioException("Unknown demo drone loadout: " + offer.CatalogId);
            foreach (var offer in services.UpgradeOffers)
                if (catalog is null || !(catalog.Weapons.Contains(offer.CatalogId) || catalog.Armor.Contains(offer.CatalogId) || catalog.Shields.Contains(offer.CatalogId)))
                    throw new ScenarioException("Unknown demo upgrade: " + offer.CatalogId);
        }
        if (Jobs is { } jobs)
            foreach (var itemTypeId in jobs.CargoItemTypeIds)
                if (!registry.ItemTypes.Contains(itemTypeId) ||
                    registry.ItemTypes.GetDefinition(registry.ItemTypes.GetIndex(itemTypeId)) is not { UnitMassKg: > 0, StorageKind: ItemStorageKind.Cargo })
                    throw new ScenarioException("Unknown demo job cargo: " + itemTypeId);
        if (Trade is { } trade)
            foreach (string item in trade.CoreItemTypeIds)
                if (!registry.ItemTypes.Contains(item) ||
                    registry.ItemTypes.GetDefinition(registry.ItemTypes.GetIndex(item)).StorageKind != ItemStorageKind.Cargo)
                    throw new ScenarioException("Unknown demo trade cargo: " + item);
        if (Cluster is { } cluster)
        {
            if (Encounters?.Captain is { } captain && !cluster.StationIds.Contains(captain.StationId))
                throw new ScenarioException("Unknown captain challenge station: " + captain.StationId);
            ValidateStoryReferences(registry, cluster);
        }
        Encounters?.ValidateReferences(registry);
        Loot?.ValidateReferences(registry, Encounters, allowStandalone: OpeningOnly);
    }

    private void ValidateStoryReferences(GameDataRegistry registry, DemoClusterDefinition cluster)
    {
        if (!registry.Quests.Contains("demo.main")) return;
        var main = registry.Quests.GetDefinition(registry.Quests.GetIndex("demo.main"));
        foreach (var id in new[] { "demo.main", "demo.side" })
        {
            if (!registry.Quests.Contains(id)) continue;
            var quest = registry.Quests.GetDefinition(registry.Quests.GetIndex(id));
            foreach (var route in quest.StoryRoutes?.Values.AsEnumerable() ?? [])
                if (!cluster.StationIds.Contains(route.OriginStationId) || !cluster.StationIds.Contains(route.DestinationStationId) ||
                    !registry.Dialogues.Contains(route.BriefingDialogueId) || route.TradeItemId is { } item && !registry.ItemTypes.Contains(item))
                    throw new ScenarioException("Unknown story route station, item or briefing in " + id);
            foreach (var radio in quest.RadioCalls?.Values.AsEnumerable() ?? [])
            {
                if (!main.Objectives.Contains(radio.DuringObjective) || !registry.Dialogues.Contains(radio.DialogueId))
                    throw new ScenarioException("Unknown radio dialogue or main objective in " + id);
                var dialogue = registry.Dialogues.GetDefinition(registry.Dialogues.GetIndex(radio.DialogueId));
                if (!dialogue.Node(dialogue.EntryNodeId).Choices.Select(c => c.ChoiceId).ToHashSet().SetEquals(["accept", "decline"]))
                    throw new ScenarioException("Radio dialogue requires accept and decline choices.");
            }
        }
        var hooks = registry.Scope?.Graph?.Campaign;
        if (Encounters?.Captain is { } boss && registry.Dialogues.Contains(hooks?.EncounterClosed ?? boss.DialogueId))
            ValidateOutcomeNodes(registry.Dialogues.GetDefinition(registry.Dialogues.GetIndex(hooks?.EncounterClosed ?? boss.DialogueId)), hooks);
    }

    internal static void ValidateOutcomeNodes(DialogueDefinition finale, CampaignHooks? hooks)
    {
        IEnumerable<string> expected = hooks?.Outcome.Values ?? new[] { "victory", "carrier_lost", "defeat" };
        if (expected.Any(id => !finale.Nodes.Any(n => n.NodeId == id)))
            throw new ScenarioException("Captain dialogue is missing an outcome.");
    }

    private void Validate()
    {
        if (Encounters is not null && Loot is null)
            throw new ScenarioException("Demo encounters require Data/Demo/loot.json.");
        static void Require(bool valid, string section)
        {
            if (!valid) throw new ScenarioException("Invalid demo " + section + ".");
        }
        bool Stations(ImmutableArray<string> ids) => !ids.IsDefault && Cluster is not null &&
            ids.Distinct(StringComparer.Ordinal).Count() == ids.Length && ids.All(id => Cluster.StationIds.Contains(id, StringComparer.Ordinal));
        bool Offers(ImmutableArray<DemoOffer> offers) => !offers.IsDefault && offers.All(o => o is not null &&
            !string.IsNullOrWhiteSpace(o.Id) && !string.IsNullOrWhiteSpace(o.CatalogId) && o.Price >= 0 && o.Stock >= 0 && Stations(o.StationIds)) &&
            offers.Select(o => o.Id).Distinct(StringComparer.Ordinal).Count() == offers.Length;
        if (Trade is { } trade)
            Require(trade.SchemaVersion == 1 && !trade.CoreItemTypeIds.IsDefault &&
                trade.CoreItemTypeIds.Length is >= 6 and <= 10 && trade.CoreItemTypeIds.All(id => !string.IsNullOrWhiteSpace(id)) &&
                trade.CoreItemTypeIds.Distinct(StringComparer.Ordinal).Count() == trade.CoreItemTypeIds.Length, "trade cargo");
        if (Services is { } s)
        {
            Require(s.SchemaVersion == 1 && Stations(s.StationIds) && s.RepairRates is { Hull: >= 0, Armor: >= 0, Engine: >= 0, Jam: >= 0, DecoyCharge: >= 0 } &&
                Offers(s.DroneOffers) && Offers(s.UpgradeOffers), "services");
            if (s.Recruitment is { } recruitment)
                Require(!recruitment.Portraits.IsDefaultOrEmpty && recruitment.Portraits.All(p => !string.IsNullOrWhiteSpace(p) && !Path.IsPathRooted(p) && !p.Split('/', '\\').Contains("..")) &&
                    recruitment.SkillMin >= 0 && recruitment.SkillMax >= recruitment.SkillMin && recruitment.SkillMax <= 100 &&
                    recruitment.Price >= 0 && recruitment.DailyWage >= 0 && recruitment.RefreshGameTimeMs > 0, "recruitment");
        }
        if (Jobs is { } j)
        {
            Require(!j.Bounties.IsDefault && j.Bounties.All(b => b is not null &&
                !string.IsNullOrWhiteSpace(b.Id) && b.RewardTokens > 0 &&
                Cluster is not null && Cluster.StationIds.Contains(b.IssuerStationId, StringComparer.Ordinal) &&
                Encounters is not null && Enumerable.Range(1, Encounters.GroupCount)
                    .Any(i => b.TargetGroupId == $"pirate:{i:D2}")) &&
                j.Bounties.Select(b => b.Id).Distinct(StringComparer.Ordinal).Count() == j.Bounties.Length &&
                j.Bounties.Select(b => b.TargetGroupId).Distinct(StringComparer.Ordinal).Count() == j.Bounties.Length,
                "bounties");
            Require(j.SchemaVersion == 1 && j.Limits is { Offers: > 0 and <= 12, PublicationGameTimeMs: > 0, PassengerMax: > 0, CargoTonnesMin: > 0 } &&
                j.Limits.ExpiryGameTimeMs >= j.Limits.PublicationGameTimeMs && j.Limits.CargoTonnesMax >= j.Limits.CargoTonnesMin &&
                j.Rates is { Base: >= 0, PerPassenger: >= 0, PerCargoTonne: >= 0, PerDistanceKm: >= 0, UrgencyPermille: >= 1000 } &&
                j.Deadlines is { OrdinaryPermille: >= 1000, UrgentPermille: >= 1000, CargoPermille: >= 1000, MinimumGameTimeMs: > 0 } &&
                j.Deadlines is { ManeuverGameTimeMs: >= 0, CruisePermille: >= 1000 } &&
                j.Deadlines.UrgentPermille <= j.Deadlines.OrdinaryPermille &&
                j.Penalties is null or { CancelPermille: >= 0 and <= 1000, ExpiryPermille: >= 0 and <= 1000 }, "jobs");
            Require(!j.Risk.IsDefaultOrEmpty && j.Risk.All(r => r is not null && !string.IsNullOrWhiteSpace(r.RiskProfileId) &&
                    DeepSpaceSaga.Contracts.StationJobRiskBands.IsKnown(r.Band) && r.Permille >= 1000) &&
                j.Risk.Select(r => r.RiskProfileId).Distinct(StringComparer.Ordinal).Count() == j.Risk.Length, "jobs risk");
            Require(!j.CargoItemTypeIds.IsDefault && j.CargoItemTypeIds.All(id => !string.IsNullOrWhiteSpace(id)) &&
                j.CargoItemTypeIds.Distinct(StringComparer.Ordinal).Count() == j.CargoItemTypeIds.Length, "jobs cargo");
            Require(!j.RoleFilters.IsDefault && Cluster is not null && j.RoleFilters.All(f => f is not null &&
                    Cluster.Roles.Contains(f.Role, StringComparer.Ordinal) && f.PassengerWeight >= 0 && f.UrgentPassengerWeight >= 0 &&
                    f.CargoWeight >= 0 && (f.CargoWeight == 0 || j.CargoItemTypeIds.Length > 0) &&
                    checked(f.PassengerWeight + f.UrgentPassengerWeight + f.CargoWeight) > 0) &&
                j.RoleFilters.Select(f => f.Role).Distinct(StringComparer.Ordinal).Count() == j.RoleFilters.Length, "jobs role filters");
            Require(j.FirstOffer is { Count: > 0 } && DeepSpaceSaga.Contracts.StationJobTypes.CarriesPassengers(j.FirstOffer.Type) &&
                j.FirstOffer.Count <= j.Limits.PassengerMax &&
                j.RoleFilters.Any(f => f.Role == Cluster!.Roles[Cluster.StationIds.IndexOf(Cluster.StartStationId)]), "jobs first offer");
        }
        Encounters?.Validate();
        if (Progression is { } p)
            Require(p.SchemaVersion == 1 && p.Awards is { Participation: >= 0, VictoryBonus: >= 0 } && (long)p.Awards.Participation + p.Awards.VictoryBonus <= int.MaxValue && !p.Thresholds.IsDefault && p.Thresholds.Length == 2 && p.FirstRankAccuracyBonus is >= 0 and <= 100 &&
                p.Thresholds.All(t => t > 0) && p.Thresholds.SequenceEqual(p.Thresholds.Distinct().Order()) && !p.Specializations.IsDefault && p.Specializations.Length == 2 &&
                p.Specializations.All(s => s is not null && !string.IsNullOrWhiteSpace(s.Id) && (s.Id, s.Skill) is ("gunner", "accuracy") or ("navigator", "maneuver") && s.Bonus is >= 0 and <= 100) &&
                p.Specializations.Select(s => s.Id).Distinct(StringComparer.Ordinal).Count() == p.Specializations.Length, "progression");
    }

    internal void ValidateWorld(ScenarioFile scenario)
    {
        if (OpeningOnly)
        {
            ValidateAuroraWorld(scenario.GameState);
            if (scenario.GameState.DemoCampaign?.CatalogFingerprint is { } owner && owner != Fingerprint)
                throw new ScenarioException("Incompatible Aurora progression or loot.");
            return;
        }
        bool demo = scenario.Metadata.ScenarioId == "demo" || scenario.GameState.DemoCampaign?.CatalogFingerprint is not null;
        if (!demo) return;
        if (Cluster is null) throw new ScenarioException("Demo campaign requires Data/Demo/cluster.json.");
        if (scenario.GameState.MasterSeed != Cluster.Seed)
            throw new ScenarioException("Demo world seed does not match the frozen cluster.");
        if (scenario.GameState.DemoCampaign?.CatalogFingerprint is { } saved && saved != Fingerprint && saved != LegacyClusterFingerprint && !IsInitialLegacyFingerprint(saved))
            throw new ScenarioException("incompatible_demo_catalog: saved campaign was not modified.");
        var stations = scenario.GameState.SpaceObjects.Where(o => o.ObjectType == "Station")
            .Select(o => o.ObjectId).ToHashSet(StringComparer.Ordinal);
        if (!stations.SetEquals(Cluster.StationIds))
            throw new ScenarioException("Demo world stations do not match the frozen cluster.");
    }
}
