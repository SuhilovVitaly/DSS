using System.Collections.Immutable;
using DeepSpaceSaga.Engine.Scenario;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace DeepSpaceSaga.Engine.Content;

internal sealed record RescueRoute(string StationId, long FuelKg);

internal sealed record SceneSpeaker(string Id, string Role, string Name, string Portrait, string Source = "cast");

internal sealed record ScenarioManifest(int SchemaVersion, string ScenarioId, int StoryVersion,
    ImmutableArray<string> Dialogues, ImmutableArray<string> Quests, string? Story = null,
    ImmutableDictionary<string, string>? Locales = null, ImmutableDictionary<string, string>? Assets = null,
    ImmutableArray<string> Capabilities = default, string? DebugPoints = null,
    string? DockRequested = null, string? SensorContact = null, RescueRoute? Rescue = null,
    string? Jobs = null, string? Shop = null, string? LightCarrier = null, string? BaseEncounter = null,
    ImmutableArray<SceneSpeaker> Speakers = default,
    DeepSpaceSaga.Contracts.LieutenantCatalog? Lieutenant = null);

internal sealed partial record ScenarioContent(string Root, ScenarioManifest Manifest,
    ImmutableArray<DialogueDefinition> Dialogues, ImmutableArray<QuestDefinition> Quests)
{
    internal StoryGraph? Graph { get; init; }

    internal static readonly JsonSerializerOptions Options = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow
    };

    internal static string ResolveUniquePath(string scenariosRoot, string id, int? storyVersion = null)
    {
        string? match = null;
        var versions = new HashSet<int>();
        if (id == "aurora" && storyVersion == null)
        {
            string settings = Path.Combine(scenariosRoot, "..", "Settings.json");
            storyVersion = 1;
            if (File.Exists(settings))
            {
                using var config = JsonDocument.Parse(File.ReadAllText(settings));
                if (config.RootElement.ValueKind != JsonValueKind.Object)
                    throw new ContentException("Invalid scenario settings.");
                if (config.RootElement.TryGetProperty("defaultScenario", out var path) &&
                    path.ValueKind is not (JsonValueKind.String or JsonValueKind.Null))
                    throw new ContentException("Invalid defaultScenario.");
                if (path.ValueKind == JsonValueKind.String && path.GetString()?.Replace('\\', '/') == "Scenarios/AuroraV2/scenario.json") storyVersion = 2;
            }
        }
        if (Directory.Exists(scenariosRoot))
        {
            foreach (var dir in Directory.EnumerateDirectories(scenariosRoot))
            {
                if (Path.GetFileName(dir) == "_Shared") continue;
                string file;
                try
                {
                    file = Resolve(dir, "scenario.json", "metadata");
                    using var doc = JsonDocument.Parse(File.ReadAllText(file));
                    if (doc.RootElement.ValueKind != JsonValueKind.Object ||
                        !doc.RootElement.TryGetProperty("scenarioMetadata", out var metadata) ||
                        metadata.ValueKind != JsonValueKind.Object || !metadata.TryGetProperty("scenarioId", out var key) ||
                        key.ValueKind != JsonValueKind.String || key.GetString() != id) continue;
                }
                catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or JsonException or ContentException)
                {
                    // A broken sibling is not a candidate. The owner must still resolve uniquely.
                    continue;
                }
                if (id == "aurora")
                {
                    using var manifest = JsonDocument.Parse(File.ReadAllText(Resolve(dir, "ScenarioContent.json", "manifest")));
                    var root = manifest.RootElement;
                    CheckKeys(root);
                    if (root.ValueKind != JsonValueKind.Object ||
                        root.TryGetProperty("scenarioId", out var owner) && (owner.ValueKind != JsonValueKind.String || owner.GetString() != id))
                        throw new ContentException("Mismatched Aurora manifest owner.");
                    int version = 1;
                    if (root.TryGetProperty("storyVersion", out var number) &&
                        (number.ValueKind != JsonValueKind.Number || !number.TryGetInt32(out version)))
                        throw new ContentException("Invalid Aurora storyVersion.");
                    if (!versions.Add(version) || Path.GetFileName(dir) != (version switch
                    {
                        1 => "Aurora",
                        2 => "AuroraV2",
                        _ => throw new ContentException("Unknown Aurora storyVersion.")
                    })) throw new ContentException("Duplicate or misplaced Aurora package.");
                    if (version != storyVersion) continue;
                }
                if (match != null) throw new ContentException($"Ambiguous saved scenarioId '{id}'.");
                match = file;
            }
        }
        if (match == null) throw new ContentException($"No installed scenarioId '{id}'.");
        return match;
    }

    internal static ScenarioContent? ResolveSavedScenario(ScenarioFile save, string scenariosRoot)
    {
        var context = save.GameState.ScenarioContext;
        bool legacyDemo = save.GameState.DemoCampaign?.CatalogFingerprint != null || save.Metadata.ScenarioId == "demo";
        if (context == null && !legacyDemo) return null;
        string id = context == null ? "demo" : context.ScenarioId;
        if (string.IsNullOrWhiteSpace(id)) throw new ContentException("Missing saved scenarioId.");
        var match = ResolveUniquePath(scenariosRoot, id, context?.StoryVersion);
        var package = Load(match, id);
        if (context == null) return package;
        if (package == null || package.Manifest.StoryVersion != context.StoryVersion)
            throw new ContentException($"{id}: missing or incompatible storyVersion.");
        if (context.NodeId != null && package.Graph?.Nodes.Any(n => n.Id == context.NodeId) != true)
            throw new ContentException($"{id}: unknown nodeId '{context.NodeId}'.");
        return package;
    }

    internal static ScenarioManifest ReadManifest(string scenarioFile, string owner)
    {
        string root = Path.GetDirectoryName(Path.GetFullPath(scenarioFile))!;
        string path = Resolve(root, "ScenarioContent.json", "manifest");
        using var doc = JsonDocument.Parse(File.ReadAllText(path));
        CheckKeys(doc.RootElement);
        var m = doc.Deserialize<ScenarioManifest>(Options) ?? throw new ContentException("Null manifest.");
        if (m.SchemaVersion != 1 || m.StoryVersion < 1)
            throw new ContentException("Expected schemaVersion 1 and positive storyVersion.");
        if (string.IsNullOrWhiteSpace(owner) || m.ScenarioId != owner)
            throw new ContentException($"scenarioId '{m.ScenarioId}' does not match metadata.");
        if (m.Dialogues.IsDefault || m.Quests.IsDefault)
            throw new ContentException("dialogues and quests arrays are required.");
        if (!m.Capabilities.IsDefault && (m.Capabilities.Any(string.IsNullOrWhiteSpace) ||
            m.Capabilities.Distinct(StringComparer.Ordinal).Count() != m.Capabilities.Length))
            throw new ContentException("Invalid capabilities.");
        bool chapter = owner == "aurora" && m.StoryVersion == 2;
        if (owner == "aurora" && (m.StoryVersion is not (1 or 2) || m.Story == null ||
            m.Capabilities.IsDefault || !m.Capabilities.ToHashSet(StringComparer.Ordinal).SetEquals(
                chapter ? new[] { "opening", "staticSingleStation", "chapterOne" } : new[] { "opening", "staticSingleStation" })))
            throw new ContentException("Invalid Aurora storyVersion, capabilities or graph.");
        if (owner == "aurora" &&
            !String.Equals(Path.GetFullPath(scenarioFile), ResolveUniquePath(Path.GetDirectoryName(root)!, owner, m.StoryVersion),
                StringComparison.OrdinalIgnoreCase))
            throw new ContentException("Unexpected Aurora package path.");
        return m;
    }

    internal static ScenarioContent? Load(string scenarioFile, string owner)
    {
        string root = Path.GetDirectoryName(Path.GetFullPath(scenarioFile))!;
        const string file = "ScenarioContent.json";
        try
        {
            if (!Directory.EnumerateFileSystemEntries(root, file).Any()) return null;
            var m = ReadManifest(scenarioFile, owner);
            bool chapter = owner == "aurora" && m.StoryVersion == 2;
            foreach (string catalog in new[] { m.Jobs, m.Shop, m.LightCarrier, m.BaseEncounter }.OfType<string>())
            {
                if (!chapter || !catalog.EndsWith(".json", StringComparison.Ordinal))
                    throw new ContentException($"Unexpected chapter catalog '{catalog}'.");
                using var data = JsonDocument.Parse(File.ReadAllText(Resolve(root, catalog, "chapter catalog")));
                CheckKeys(data.RootElement);
                if (data.RootElement.ValueKind != JsonValueKind.Object) throw new ContentException($"Invalid catalog '{catalog}'.");
            }
            if (m.DebugPoints != null) Resolve(root, m.DebugPoints, "debugPoints");
            var dialogues = ReadFiles(root, m.Dialogues, "dialogues", DialogueContentLoader.Load);
            if (m.ScenarioId == "aurora" && m.StoryVersion == 2)
                foreach (var scene in dialogues) DialogueContentLoader.ValidateFrames(scene);
            var quests = ReadFiles(root, m.Quests, "quests", DialogueContentLoader.LoadQuests);
            foreach (var id in new[] { m.DockRequested, m.SensorContact }.OfType<string>())
                if (!dialogues.Any(d => d.DialogueId == id && !d.AllowManualStart))
                    throw new ContentException($"Invalid world dialogue binding '{id}'.");
            if (m.DockRequested != null && m.DockRequested == m.SensorContact)
                throw new ContentException("Ambiguous docking and sensor bindings.");
            foreach (var d in dialogues)
                foreach (var choice in d.Nodes.SelectMany(n => n.Choices))
                {
                    if (choice.Effects.IsDefaultOrEmpty || !choice.Effects.Any(a => a.Type == "DockPlayerToStation")) continue;
                    bool Fee(string type) => choice.Effects.Count(a => a.Type == type && a.AmountSource == "station.portFeeCreditsPerDay") == 1;
                    if (d.DialogueId != m.DockRequested || !Fee("RemoveCredits") || !Fee("AddStationCredits"))
                        throw new ContentException($"Unbound docking or missing fee in '{d.DialogueId}'.");
                }
            var package = new ScenarioContent(root, m, dialogues, quests);
            return (m.Story == null ? package : package with
            {
                Graph = StoryGraph.Load(Resolve(root, m.Story, "story"), package)
            }).ValidateResources();
        }
        catch (Exception ex) when (ex is ContentException or InvalidDataException or JsonException or IOException or UnauthorizedAccessException or ArgumentException)
        {
            throw new ContentException($"{owner} ({root}/{file}): {ex.Message}", ex);
        }
    }

    private static ImmutableArray<T> ReadFiles<T>(string root, ImmutableArray<string> names, string field,
        Func<string, T[]> read) where T : ITypeDefinition
    {
        var ids = new HashSet<string>(StringComparer.Ordinal);
        var result = ImmutableArray.CreateBuilder<T>();
        foreach (string name in names)
        {
            string path;
            if (name?.StartsWith("shared:", StringComparison.Ordinal) == true)
            {
                string relative = name["shared:".Length..];
                string folder = field == "dialogues" ? "Dialogues/" : "Quests/";
                if (!relative.StartsWith(folder, StringComparison.Ordinal) || !relative.EndsWith(".json", StringComparison.Ordinal))
                    throw new ContentException($"{field}: invalid shared import '{name}'.");
                path = Resolve(Path.Combine(Path.GetDirectoryName(root)!, "_Shared"), relative, field);
            }
            else path = Resolve(root, name!, field);
            try
            {
                foreach (var value in read(path))
                {
                    if (!ids.Add(value.TypeId)) throw new ContentException($"Duplicate id '{value.TypeId}'.");
                    result.Add(value);
                }
            }
            catch (ContentException ex) { throw new ContentException($"{field} '{name}': {ex.Message}", ex); }
        }
        return result.ToImmutable();
    }

    internal static void CheckKeys(JsonElement value)
    {
        if (value.ValueKind == JsonValueKind.Array)
            foreach (var item in value.EnumerateArray()) CheckKeys(item);
        if (value.ValueKind != JsonValueKind.Object) return;
        var keys = new HashSet<string>(StringComparer.Ordinal);
        foreach (var property in value.EnumerateObject())
        {
            if (!keys.Add(property.Name)) throw new ContentException($"Duplicate key '{property.Name}'.");
            CheckKeys(property.Value);
        }
    }

    internal static string Resolve(string root, string relative, string field)
    {
        if (string.IsNullOrWhiteSpace(relative) || relative.Contains(':') || Path.IsPathRooted(relative))
            throw new ContentException($"{field}: expected local path '{relative}'.");
        string path = root;
        if ((File.GetAttributes(path) & FileAttributes.ReparsePoint) != 0)
            throw new ContentException($"{field}: linked package '{path}'.");
        foreach (var part in relative.Replace('\\', '/').Split('/'))
        {
            if (string.IsNullOrWhiteSpace(part) || part.EndsWith('.') || part.EndsWith(' '))
                throw new ContentException($"{field}: invalid path '{relative}'.");
            path = Path.Combine(path, part);
            if (!Path.Exists(path) || (File.GetAttributes(path) & FileAttributes.ReparsePoint) != 0)
                throw new ContentException($"{field}: missing or linked path '{relative}'.");
        }
        if (!File.Exists(path)) throw new ContentException($"{field}: expected file '{relative}'.");
        return path;
    }
}
