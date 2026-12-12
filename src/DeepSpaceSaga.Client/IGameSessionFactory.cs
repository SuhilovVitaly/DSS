using DeepSpaceSaga.Contracts;

namespace DeepSpaceSaga.Client;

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

    /// <summary>
    /// Whether any save slot exists (New Game's «no saves → tutorial» check). Implementations should answer from the file
    /// list without reading slot contents; may throw IOException/UnauthorizedAccessException on file-system errors.
    /// </summary>
    bool HasAnySaveSlot() => ListSaveSlots().Length > 0;

    /// <summary>Delete a save slot's file, if present. No-op if the slot doesn't exist.</summary>
    void DeleteSaveSlot(string slotId);
}
