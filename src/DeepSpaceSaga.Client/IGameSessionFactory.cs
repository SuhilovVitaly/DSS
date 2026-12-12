using DeepSpaceSaga.Contracts;

namespace DeepSpaceSaga.Client;

internal readonly record struct SlotKey(string? Scenario, string Id)
{
    internal string Encode() => Scenario == null ? Id : $"@debug/{Scenario}/{Id}";
    internal static SlotKey Read(string key)
    {
        if (!key.StartsWith("@debug/", StringComparison.Ordinal)) return new(null, key);
        var parts = key.Split('/');
        if (PublicDemoProfile.Enabled || parts.Length != 3 || parts[1].Length == 0 || parts[2].Length == 0) throw new InvalidDataException("Invalid debug selector.");
        return new(parts[1], parts[2]);
    }
    internal static SaveSlotInfo Mark(string scenario, SaveSlotInfo info) => info with
    {
        SlotId = new SlotKey(scenario, info.SlotId).Encode(),
        DisplayName = $"[Отладка • {scenario}] {info.DisplayName}"
    };
}
public interface IGameSessionFactory
{
    DemoDebugSettings ConfigurePirateSquadChance(int? percent = null) => throw new NotSupportedException();
    DemoDebugSettings ConfigureFogOfWar(bool? enabled = null) => throw new NotSupportedException();
    bool IsDemoProfile => false;
    bool OffersScenarioChoice => false;
    SaveSlotInfo? GetLatestValidSave() => null;
    IGameSessionConnection CreateSession();

    /// <summary>Bootstrap a new session from the given save slot's file (F9 uses <see cref="SaveSlots.Quicksave"/>). Throws if the file is missing or invalid.</summary>
    IGameSessionConnection CreateSessionFromSave(string slotId);

    /// <summary>Bootstrap a new session from an explicitly chosen scenario file (the New Game -&gt; scenario picker). Throws if the file is missing or invalid.</summary>
    IGameSessionConnection CreateSessionFromScenario(string scenarioPath);

    /// <summary>List every playable scenario found under the scenarios root, ordered by scenarioId.</summary>
    ScenarioInfo[] ListScenarios();

    /// <summary>
    /// Full path of the hidden Tutorial scenario file (passed to <see cref="CreateSessionFromScenario"/>),
    /// or null when this factory has no tutorial. With null, New Game without saves logs the missing
    /// tutorial and opens the scenario picker instead of the tutorial battle.
    /// </summary>
    string? GetTutorialScenarioPath() => null;

    /// <summary>Whether a quicksave file currently exists on disk.</summary>
    bool HasQuickSave();

    /// <summary>List every save slot currently on disk, most recently saved first.</summary>
    SaveSlotInfo[] ListSaveSlots();
    SaveSlotInfo[] WritableSlots(string? scenario) => ListSaveSlots().Where(s => SlotKey.Read(s.SlotId).Scenario == scenario)
    .Select(s => s with { SlotId = SlotKey.Read(s.SlotId).Id, DisplayName = scenario == null ? s.DisplayName : SlotKey.Read(s.SlotId).Id })
    .Where(s => !Engine.LocalClient.SaveSlotNaming.Service(s.SlotId)).ToArray();

    /// <summary>
    /// Whether any save slot exists (New Game's «no saves → tutorial» check). Implementations should answer from the file
    /// list without reading slot contents; may throw IOException/UnauthorizedAccessException on file-system errors.
    /// </summary>
    bool HasAnySaveSlot() => ListSaveSlots().Length > 0;

    /// <summary>Delete a save slot's file, if present. No-op if the slot doesn't exist.</summary>
    void DeleteSaveSlot(string slotId);
}
