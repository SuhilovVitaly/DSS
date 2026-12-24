using DeepSpaceSaga.Contracts;
using System.Text.Json;

namespace DeepSpaceSaga.Engine.LocalClient;

/// <summary>
/// Lists and deletes save slots. Reads only gameTimeMs for display, without loading
/// or migrating the world. Corrupt metadata gets a safe placeholder.
/// </summary>
public static class SaveSlotRepository
{
    internal static string DefeatFile(string directory, Scenario.ScenarioContext context) =>
        Path.Combine(directory, ".aurora-defeat-" + Guid.ParseExact(context.CampaignRunId, "N").ToString("N"));

    internal static bool Defeated(string directory, Scenario.ScenarioContext? context) =>
        context is { ScenarioId: "aurora", StoryVersion: 2, BranchKind: "normal" } &&
        (context.AmbushLoss != null || File.Exists(DefeatFile(directory, context)));

    /// <summary>Newest readable compatible world; a corrupt newer slot never hides an older valid slot.</summary>
    public static SaveSlotInfo? GetLatestValidSlot(string saveDirectory, string? settingsPath = null,
        Action<ScenarioResourcesView>? validateResources = null) =>
        Latest(saveDirectory, settingsPath, validateResources, requireOwner: false, out _, out _);

    /// <summary>A scenario-only installation must skip even readable legacy worlds without resources.</summary>
    public static SaveSlotInfo? GetLatestOwnedSlot(string saveDirectory, string settingsPath,
        Action<ScenarioResourcesView> validateResources) =>
        Latest(saveDirectory, settingsPath, validateResources, requireOwner: true, out _, out _);

    /// <summary>Skipped is true when a newer candidate failed, including when all candidates failed.</summary>
    public static SaveSlotInfo? GetLatestOwnedSlot(string saveDirectory, string settingsPath,
        Action<ScenarioResourcesView> validateResources, out bool skipped, out string? version) =>
        Latest(saveDirectory, settingsPath, validateResources, requireOwner: true, out skipped, out version);

    private static SaveSlotInfo? Latest(string saveDirectory, string? settingsPath,
        Action<ScenarioResourcesView>? validateResources, bool requireOwner, out bool skipped, out string? version)
    {
        version = null;
        skipped = false;
        bool attempted = false;
        foreach (var slot in ListSlots(saveDirectory).OrderByDescending(s => s.SavedAtUtc).ThenBy(s => s.SlotId, StringComparer.Ordinal))
        {
            skipped = attempted;
            attempted = true;
            if (requireOwner && slot.SlotId != SaveSlotNaming.Sanitize(slot.SlotId)) continue;
            string path = Path.Combine(saveDirectory, SaveSlotNaming.ToFileName(slot.SlotId));
            try
            {
                using var stable = requireOwner ? File.OpenRead(path) : null;
                if (stable != null && File.GetLastWriteTimeUtc(path) != slot.SavedAtUtc) continue;
                if (settingsPath is null)
                {
                    var world = Scenario.ScenarioLoader.LoadFromFile(path, allowNonZeroGameTime: true, isSave: true);
                    if (world.GameState.ScenarioContext?.BranchKind == "debug" || Defeated(saveDirectory, world.GameState.ScenarioContext)) continue;
                    if (world.GameState.ScenarioContext?.AmbushLoss != null || world.GameState.SpaceObjects.Any(o => o.ObjectId == world.GameState.PlayerShipObjectId && o.IsDestroyed)) continue;
                }
                else
                {
                    using var candidate = Content.EngineContentLoader.CreateEngineFromSaveFile(settingsPath, path);
                    if (candidate.PointOwner?.BranchKind == "debug" || Defeated(saveDirectory, candidate.PointOwner)) continue;
                    if (validateResources != null && candidate.CaptureScenarioResources() is { } resources)
                        validateResources(resources);
                    else if (requireOwner) continue;
                    var snapshot = candidate.CaptureSnapshot();
                    if (snapshot.DemoCampaign?.Aurora?.Terminal == true || snapshot.Objects.Any(o => o.ObjectId == snapshot.PlayerShipObjectId && o.IsDestroyed)) continue;
                }
                if (stable != null) version = Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(stable));
                return slot;
            }
            catch (Exception error) when (error is not (OutOfMemoryException or OperationCanceledException))
            { /* Candidate is never adopted; continue to the previous durable slot. */ }
        }
        skipped = attempted;
        return null;
    }

    /// <summary>
    /// List every save slot currently on disk in saveDirectory, most recently saved
    /// first. Returns an empty array if the directory doesn't exist yet (e.g. no save
    /// has ever been made).
    /// </summary>
    public static SaveSlotInfo[] ListSlots(string saveDirectory)
    {
        if (!Directory.Exists(saveDirectory))
            return Array.Empty<SaveSlotInfo>();

        return Directory.EnumerateFiles(saveDirectory, "*.json").Where(f => !SaveSlotNaming.Reserved(Path.GetFileNameWithoutExtension(f)))
            .Select(path =>
            {
                string slotId = Path.GetFileNameWithoutExtension(path);
                return new SaveSlotInfo(
                    SlotId: slotId,
                    DisplayName: DisplayName(slotId),
                    SavedAtUtc: File.GetLastWriteTimeUtc(path), GameTimeMs: ReadGameTime(path));
            })
            .OrderByDescending(slot => slot.SavedAtUtc)
            .ToArray();
    }

    /// <summary>
    /// Whether at least one save slot file exists in saveDirectory. Answered from the file list alone — no slot file is
    /// opened or parsed — so it stays cheap however large the saves are. False when the directory doesn't exist yet.
    /// File-system errors (IOException, UnauthorizedAccessException) propagate to the caller.
    /// </summary>
    public static bool HasAnySlot(string saveDirectory) =>
        Directory.Exists(saveDirectory) && Directory.EnumerateFiles(saveDirectory, "*.json").Where(f => !SaveSlotNaming.Reserved(Path.GetFileNameWithoutExtension(f))).Any();

    /// <summary>
    /// Display name for a slot id: ordinary slots show their id, while the reserved automatic
    /// continuation checkpoint gets its fixed, localized-neutral campaign label.
    /// </summary>
    private static string DisplayName(string slotId) =>
        slotId == SaveSlotNaming.ContinuationSlotId ? SaveSlotNaming.ContinuationDisplayName : slotId;

    private static long? ReadGameTime(string path)
    {
        try
        {
            using var document = JsonDocument.Parse(File.ReadAllText(path));
            return document.RootElement.ValueKind == JsonValueKind.Object
                && document.RootElement.TryGetProperty("gameState", out var state)
                && state.ValueKind == JsonValueKind.Object
                && state.TryGetProperty("gameTimeMs", out var time)
                && time.ValueKind == JsonValueKind.Number && time.TryGetInt64(out long ms) && ms >= 0 ? ms : null;
        }
        catch (Exception error) when (error is IOException or UnauthorizedAccessException or JsonException)
        { return null; }
    }

    public static IEnumerable<(string Scenario, SaveSlotInfo Slot)> DebugSlots(string normal)
    {
        string parent = DebugBranchStorage.Base(normal);
        if (!Directory.Exists(parent)) yield break;
        foreach (string path in Directory.EnumerateDirectories(parent))
        {
            string scenario = Path.GetFileName(path);
            string root; string? generation;
            try { root = DebugBranchStorage.RootFor(normal, scenario); generation = DebugBranchStorage.Current(root); }
            catch (Exception ex) when (ex is IOException or InvalidDataException or UnauthorizedAccessException) { continue; }
            foreach (var slot in ListSlots(root).Where(s => !SaveSlotNaming.Service(s.SlotId))) yield return (scenario, slot);
            if (generation != null) foreach (var slot in ListSlots(Path.Combine(root, generation)).Where(s => s.SlotId == SaveSlotNaming.ContinuationSlotId)) yield return (scenario, slot);
        }
    }
    public static string DebugPath(string normal, string scenario, string slot)
    {
        if (slot != SaveSlotNaming.Sanitize(slot) || SaveSlotNaming.Reserved(slot)) throw new InvalidDataException();
        string root = DebugBranchStorage.RootFor(normal, scenario);
        if (slot == SaveSlotNaming.ContinuationSlotId) root = Path.Combine(root, DebugBranchStorage.Current(root) ?? throw new FileNotFoundException());
        return Path.Combine(root, SaveSlotNaming.ToFileName(slot));
    }
    public static void DeleteSlot(string saveDirectory, string slotId)
    {
        if (SaveSlotNaming.Reserved(slotId)) return;
        string path = Path.Combine(saveDirectory, SaveSlotNaming.ToFileName(slotId));
        if (File.Exists(path))
            File.Delete(path);
    }
}
