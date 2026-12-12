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
                        "victory" => args == new PointArguments(Hull: args.Hull, Ammo: args.Ammo) && args.Hull is > 0 and <= 400 && !args.Ammo.IsDefault && args.Ammo.Length == 4 && args.Ammo.All(a => a >= 0),
                        "capture" => args == new PointArguments(),
                        "dialogue" => args == new PointArguments(args.DialogueId, args.ChoiceId) && !string.IsNullOrWhiteSpace(args.ChoiceId) && scope.Dialogues.Any(d => d.DialogueId == args.DialogueId &&
                        d.Nodes.Any(n => n.Choices.Any(c => c.ChoiceId == args.ChoiceId) || n.Choices.IsEmpty && args.ChoiceId == "continue")),
                        "advanceMotion" => args == new PointArguments(MovingMs: 2500),
                        "approach" => !string.IsNullOrWhiteSpace(args.StationId) && args == new PointArguments(StationId: scope.Manifest.Rescue?.StationId),
                        _ => false
                    }, $"recipe[{j}].op/args");
                }
                Check(p.When switch { "resultsOpen" => p.Recipe[^1].Op == "victory", "arrivalReached" => p.Recipe[^1].Op == "approach", _ => p.Recipe[^1].Op is not ("victory" or "approach") }, "when/recipe");
            }
            if (data.Points.SelectMany(p => p.Recipe).Any(s => s.Op == "victory") &&
scope.Graph?.Handler("enterAmbush") == null) throw new ContentException("recipe.victory requires an opening ambush.");
            return data with { Revision = Convert.ToHexString(SHA256.HashData(bytes)) };
        }
        catch (Exception ex) when (ex is ContentException or JsonException or IOException or ArgumentException)
        { throw new ContentException($"{path}: {ex.Message}", ex); }
    }
}
