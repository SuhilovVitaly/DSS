using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Engine.Scenario;

namespace DeepSpaceSaga.Engine.LocalClient;

/// <summary>
/// Enumerates playable scenario files on disk for the client's New Game -&gt; scenario
/// picker. Mirrors <see cref="SaveSlotRepository"/>'s role for save slots, but reads each
/// file's own scenarioMetadata (Name/Description) rather than deriving display data purely
/// from the file system.
/// </summary>
public static class ScenarioRepository
{
    /// <summary>scenarioId of the hidden Tutorial scenario the client starts directly.</summary>
    public const string TutorialScenarioId = "tutorial";
    public const string ManeuverScenarioId = "default_500";

    public static string ResolvePlayableScenario(string scenariosDirectory, string id) =>
        Content.EngineContentLoader.ResolvePlayableScenario(scenariosDirectory, id);

    /// <summary>
    /// List every "scenario.json" found anywhere under scenariosDirectory, ordered by
    /// scenarioId. Returns an empty array if the directory doesn't exist. A scenario file
    /// that fails to parse/validate is skipped rather than crashing the picker — an
    /// operator error in one scenario file must not take down every other one.
    /// Scenarios whose metadata sets hidden=true are excluded.
    /// </summary>
    public static ScenarioInfo[] ListScenarios(string scenariosDirectory, bool demoProfile = false, bool working = false)
    {
        if (!Directory.Exists(scenariosDirectory))
            return Array.Empty<ScenarioInfo>();

        if (working)
            return ListWorkingScenarios(scenariosDirectory, demoProfile);

        var result = new List<ScenarioInfo>();
        foreach (var path in Directory.EnumerateFiles(scenariosDirectory, "scenario.json", SearchOption.AllDirectories))
        {
            try
            {
                var scenario = ScenarioLoader.LoadFromFile(path);
                if (scenario.Metadata.Hidden == true || demoProfile && scenario.Metadata.ScenarioId != "demo")
                    continue;
                // Versions kept for Continue must never appear as separate New Game choices.
                if (scenario.Metadata.ScenarioId == "aurora" &&
                    !String.Equals(Path.GetFullPath(path),
                        ResolvePlayableScenario(scenariosDirectory, scenario.Metadata.ScenarioId),
                        StringComparison.OrdinalIgnoreCase)) continue;
                result.Add(new ScenarioInfo(
                    ScenarioPath: path,
                    ScenarioId: scenario.Metadata.ScenarioId,
                    Name: scenario.Metadata.Name,
                    Description: scenario.Metadata.Description ?? string.Empty));
            }
            catch (Exception error) when (error is Content.ContentException or ScenarioException or IOException or UnauthorizedAccessException or InvalidDataException or System.Text.Json.JsonException)
            {
                // Invalid scenario file — skip it, don't break the whole picker.
            }
        }

        return result.OrderBy(s => s.ScenarioId, StringComparer.Ordinal).ToArray();
    }

    internal static ScenarioInfo[] ListWorkingScenarios(string directory, bool demoProfile, Action<string>? onStarter = null)
    {
        var choices = new List<ScenarioInfo>();
        foreach (string id in new[] { "aurora", ManeuverScenarioId, "demo" })
        {
            if (demoProfile && id != "demo") continue;
            try
            {
                choices.Add(Content.EngineContentLoader.ReadPlayableScenarioInfo(directory, id, onStarter));
            }
            catch (Exception error) when (error is Content.ContentException or ScenarioException or IOException or
                UnauthorizedAccessException or InvalidDataException or System.Text.Json.JsonException)
            {
                // A broken package must not hide its playable siblings.
            }
        }
        return choices.ToArray();
    }

    /// <summary>
    /// Full path of the valid scenario file whose scenarioId is <see cref="TutorialScenarioId"/>
    /// (hidden or not), or null when the directory or such a file is missing. When several match,
    /// the ordinally first path wins so the result is deterministic.
    /// </summary>
    public static string? FindTutorialScenarioPath(string scenariosDirectory, bool demoProfile = false, bool working = false)
    {
        if (working)
            return ListScenarios(scenariosDirectory, working: true).SingleOrDefault(entry => entry.ScenarioId == "aurora")?.ScenarioPath;
        if (!Directory.Exists(scenariosDirectory))
            return null;

        foreach (var path in Directory.EnumerateFiles(scenariosDirectory, "scenario.json", SearchOption.AllDirectories)
                     .Order(StringComparer.Ordinal))
        {
            try
            {
                if (ScenarioLoader.LoadFromFile(path).Metadata.ScenarioId == (demoProfile ? "demo" : TutorialScenarioId))
                    return path;
            }
            catch (Exception error) when (error is Content.ContentException or ScenarioException or IOException or UnauthorizedAccessException or InvalidDataException or System.Text.Json.JsonException)
            {
                // Invalid scenario file — not the tutorial.
            }
        }

        return null;
    }
}
