using System.Text.Json;
using System.Security.Cryptography;
namespace DeepSpaceSaga.Engine.Content;

internal static class ScenarioPointReader
{
    internal static ScenarioPointCatalog Read(ScenarioContent? scope)
    {
        if (scope?.Manifest.DebugPoints is not { } relative) return ScenarioPointCatalog.Empty;
        var path = ScenarioContent.Resolve(scope.Root, relative, "debugPoints");
        try
        {
            var bytes = File.ReadAllBytes(path);
            using var doc = JsonDocument.Parse(bytes);
            ScenarioContent.CheckKeys(doc.RootElement);
            var data = doc.Deserialize<ScenarioPointCatalog>(ScenarioContent.Options);
            if (data is not { Version: 1 } || data.StoryVersion != scope.Manifest.StoryVersion || data.ScenarioId != scope.Manifest.ScenarioId ||
            data.Points.IsDefaultOrEmpty || !doc.RootElement.TryGetProperty("seed", out _))
                throw new ContentException("Expected version 1, scenarioId, storyVersion, seed and points.");
            var seen = new HashSet<(string, string)>();
            for (int i = 0; i < data.Points.Length; i++)
            {
                var p = data.Points[i];
                void Check(bool ok, string key) { if (!ok) throw new ContentException($"points[{i}].{key}"); }
                Check(p != null && p.Number == i + 1, "number");
                Check(!string.IsNullOrWhiteSpace(p!.NodeId) && scope.Graph?.Nodes.Any(n => n.Id == p.NodeId) == true, "nodeId");
                Check(p.When is "nodeEntry" or "resultsOpen" or "arrivalReached" && seen.Add((p.NodeId, p.When)), "when");
                foreach (string key in new[] { p.TitleKey, p.DescriptionKey }) Check(!string.IsNullOrWhiteSpace(key) && scope.English.ContainsKey(key) && scope.Russian.ContainsKey(key), "locales." + key);
                Check(!p.Recipe.IsDefaultOrEmpty, "recipe");
                for (int j = 0; j < p.Recipe.Length; j++)
                {
                    var step = p.Recipe[j];
                    if (step?.Args is not { } args) throw new ContentException($"points[{i}].recipe[{j}].args");
                    Check(step.Op switch
                    {
                        "victory" => args == new PointArguments(Hull: args.Hull, Ammo: args.Ammo) && args.Hull == 399 && !args.Ammo.IsDefault && args.Ammo.SequenceEqual(new[] { 11, 11, 5, 5 }) &&
 i == 0 && scope.Graph?.Handler("enterAmbush") != null && scope.Graph.Node(p.NodeId).When == "resultsClosed",
                        "capture" => args == new PointArguments() && i > 0 && data.Points[i - 1].When == "resultsOpen" && scope.Graph?.Handler("interrogate") != null,
                        "dialogue" => args == new PointArguments(args.DialogueId, args.ChoiceId) && !string.IsNullOrWhiteSpace(args.ChoiceId) && scope.Dialogues.Any(d => d.DialogueId == args.DialogueId &&
                        d.Nodes.Any(n => n.Choices.Any(c => c.ChoiceId == args.ChoiceId) || n.Choices.IsEmpty && args.ChoiceId == "continue")),
                        "advanceMotion" => args == new PointArguments(MovingMs: 2500) && scope.Graph?.Handler("showSabotage") != null,
                        "approach" => !string.IsNullOrWhiteSpace(args.StationId) && args == new PointArguments(StationId: scope.Manifest.Rescue?.StationId),
                        _ => false
                    }, $"recipe[{j}].op/args");
                }
                if (p.When == "arrivalReached")
                {
                    Check(i > 0 && i == data.Points.Length - 1 && data.Points[i - 1] is { When: "nodeEntry" } origin &&
                    origin.NodeId == p.NodeId && origin.TitleKey != p.TitleKey && origin.DescriptionKey != p.DescriptionKey, "arrivalReached");
                }
                Check(p.When switch { "resultsOpen" => p.Recipe[^1].Op == "victory", "arrivalReached" => p.Recipe[^1].Op == "approach", _ => p.Recipe[^1].Op is not ("victory" or "approach") }, "when/recipe");
            }

            return data with { Revision = Convert.ToHexString(SHA256.HashData(bytes)) };
        }
        catch (Exception ex) when (ex is ContentException or JsonException or IOException or ArgumentException)
        { throw new ContentException($"{path}: {ex.Message}", ex); }
    }
}
