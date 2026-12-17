using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Engine.Content;

namespace DialogueEditor;

internal static class DialogueValidator
{
    internal static void Check(ScenarioWorkspace workspace, Dictionary<string, byte[]> files)
    {
        var temp = Directory.CreateTempSubdirectory("dss-dialogue-");
        try
        {
            string root = temp.CreateSubdirectory("Scenarios/AuroraV2").FullName;
            var scope = workspace.Scope;
            var manifest = scope.Manifest;

            static void Copy(string from, string to, string name)
            {
                string path = ScenarioContent.Resolve(from, name, "export");
                string output = Path.Combine(to, name);
                Directory.CreateDirectory(Path.GetDirectoryName(output)!);
                if (!File.Exists(output)) File.Copy(path, output);
            }

            foreach (string name in new[] { "scenario.json", manifest.Story, manifest.DebugPoints, manifest.Jobs,
                manifest.Shop, manifest.LightCarrier, manifest.BaseEncounter }.OfType<string>())
                Copy(scope.Root, root, name);
            foreach (var name in manifest.Dialogues.Concat(manifest.Quests))
            {
                if (name.StartsWith("shared:", StringComparison.Ordinal))
                    Copy(Path.Combine(scope.ContentRoot, "Scenarios/_Shared"), Path.Combine(temp.FullName, "Scenarios/_Shared"), name[7..]);
                else if (!files.ContainsKey(name)) Copy(scope.Root, root, name);
            }
            foreach (var name in manifest.Assets!.Values.Distinct())
            {
                if (!name.StartsWith("shared:", StringComparison.Ordinal)) Copy(scope.Root, root, name);
                else if (File.Exists(Path.Combine(scope.ContentRoot, name[7..]))) Copy(scope.ContentRoot, temp.FullName, name[7..]);
                else
                {
                    var edition = PackedPortraitCatalog.EditionFor(name[7..]) ?? throw new InvalidDataException(name);
                    var folder = PackedPortraitCatalog.FolderFor(edition);
                    var catalog = PackedPortraitCatalog.Load(scope.ContentRoot, edition);
                    if (catalog?.TryGetFrame(name[7..], out var frame) != true) throw new InvalidDataException(name);
                    Copy(scope.ContentRoot, temp.FullName, folder + "/" + PackedPortraitCatalog.ManifestFile);
                    Copy(scope.ContentRoot, temp.FullName, folder + "/" + frame.Pack);
                }
            }
            foreach (var (name, data) in files)
            {
                string path = Path.Combine(root, name);
                Directory.CreateDirectory(Path.GetDirectoryName(path)!);
                File.WriteAllBytes(path, data);
            }
            _ = ScenarioContent.Load(Path.Combine(root, "scenario.json"), manifest.ScenarioId)
                ?? throw new InvalidDataException("Отсутствует манифест.");
        }
        finally { temp.Delete(true); }
    }
}
