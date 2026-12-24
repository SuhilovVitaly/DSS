using System.Security.Cryptography;
using System.Text.Json;
using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Engine.Content;
using DeepSpaceSaga.Engine.LocalClient;

/// <summary>Checks installed assets and sessions without starting a window or the client executable.</summary>
internal static class ScenarioPackageCheck
{
    internal static void CheckRoots(string scenarios, bool publicDemo)
    {
        if (publicDemo)
        {
            foreach (string folder in Directory.EnumerateDirectories(scenarios))
                if (Path.GetFileName(folder) is not ("Demo" or "_Shared"))
                    throw new InvalidDataException("Unexpected directory: " + folder);
        }
        else if (!File.Exists(Path.Combine(scenarios, "Aurora", "scenario.json")))
            throw new InvalidDataException("Missing Aurora/scenario.json");
    }

    internal static void CheckAlpha(string install)
    {
        string scenarios = Path.Combine(install, "Scenarios");
        foreach (string path in Directory.EnumerateFileSystemEntries(scenarios))
            if (Path.GetFileName(path) is not ("AuroraV2" or "_Shared"))
                throw new InvalidDataException("Unexpected scenario: " + path);

        using var settings = JsonDocument.Parse(File.ReadAllBytes(Path.Combine(install, "Settings.json")));
        if (settings.RootElement.GetProperty("defaultScenario").GetString() != "Scenarios/AuroraV2/scenario.json" ||
            settings.RootElement.GetProperty("gameSettings").GetProperty("campaignProfile").GetString() != "demo")
            throw new InvalidDataException("Incorrect Settings.json");

        string chapter = Path.Combine(scenarios, "AuroraV2");
        using var manifest = JsonDocument.Parse(File.ReadAllBytes(Path.Combine(chapter, "ScenarioContent.json")));
        if (!manifest.RootElement.TryGetProperty("debugPoints", out var points) ||
            points.ValueKind != JsonValueKind.String || points.GetString() != "DebugPoints/points.json")
            throw new InvalidDataException("Expected AuroraV2/DebugPoints/points.json in ScenarioContent.json");
        var package = ScenarioContent.Load(Path.Combine(chapter, "scenario.json"), "aurora");
        if (package?.Graph == null || package.Manifest.StoryVersion != 2 || package.Manifest.Assets == null)
            throw new InvalidDataException("Expected aurora/2 graph and assets in ScenarioContent.json");
        foreach (string path in package.Manifest.Assets.Values)
        {
            bool shared = path.StartsWith("shared:", StringComparison.Ordinal);
            if (!PackedPortraitCatalog.ContentImageExists(shared ? install : chapter, shared ? path[7..] : path))
                throw new InvalidDataException("Missing asset: " + path);
        }
        foreach (var locale in new[] { "English", "Russian" })
        {
            string file = Path.Combine(install, "Data", "Locale", locale + ".json");
            using var data = JsonDocument.Parse(File.ReadAllBytes(file));
            if (string.IsNullOrWhiteSpace(data.RootElement.GetProperty("Aurora.InstallError").GetString()))
                throw new InvalidDataException("Missing Aurora.InstallError: " + file);
        }
    }

    internal static void CheckAurora(string scenario)
    {
        if (ScenarioContent.Load(scenario, "aurora")?.Manifest.Rescue == null) throw new InvalidDataException("Missing Aurora route.");
    }

    internal static void CheckDemo(string install)
    {
        var package = ScenarioContent.Load(Path.Combine(install, "Scenarios/Demo/scenario.json"), "demo");
        if (package?.Graph?.Campaign == null) throw new InvalidDataException("Missing Demo campaign graph.");
    }

    internal static SortedDictionary<string, string> Inspect(string install, bool publicDemo)
    {
        CheckDemo(install);
        var files = new SortedDictionary<string, string>(StringComparer.Ordinal);
        void Add(string relative)
        {
            relative = relative.Replace('\\', '/');
            if (files.ContainsKey(relative)) return;
            using var stream = File.OpenRead(Path.Combine(install, relative));
            files.Add(relative, Convert.ToHexString(SHA256.HashData(stream)));
        }
        string scenarios = Path.Combine(install, "Scenarios");
        CheckRoots(scenarios, publicDemo);
        if (!publicDemo) CheckAurora(Path.Combine(scenarios, "Aurora", "scenario.json"));
        using var settings = JsonDocument.Parse(File.ReadAllText(Path.Combine(install, "Settings.json")));
        if (settings.RootElement.GetProperty("defaultScenario").GetString() != (publicDemo ? "Scenarios/Demo/scenario.json" : "Scenarios/Aurora/scenario.json") ||
           File.Exists(Path.Combine(install, "Settings.Public.json")))
            throw new InvalidDataException("Incorrect Settings.json in " + install);
        foreach (string path in Directory.EnumerateFiles(scenarios, "*", SearchOption.AllDirectories))
        {
            string relative = Path.GetRelativePath(scenarios, path).Replace('\\', '/');
            if (publicDemo && (relative.Split('/')[0] is not ("Demo" or "_Shared") ||
                relative.Contains("DebugPoints", StringComparison.OrdinalIgnoreCase) ||
                relative.Split('/').Any(p => p is "Fixtures" or "Tests") || relative.EndsWith(".test.json")))
                throw new InvalidDataException("Private file in public output: " + relative);
            Add("Scenarios/" + relative);
        }
        foreach (string relative in new[] { "Settings.json", "Data/Locale/Russian.json", "Data/Locale/English.json" }) Add(relative);
        var owners = new HashSet<string>(StringComparer.Ordinal);
        foreach (string dir in Directory.EnumerateDirectories(scenarios))
        {
            if (Path.GetFileName(dir) == "_Shared") continue;
            var path = Path.Combine(dir, "scenario.json");
            using var metadata = JsonDocument.Parse(File.ReadAllText(path));
            var id = metadata.RootElement.GetProperty("scenarioMetadata").GetProperty("scenarioId").GetString()!;
            if (!owners.Add(id)) throw new InvalidDataException("Duplicate scenario: " + id);
            var package = ScenarioContent.Load(path, id) ?? throw new InvalidDataException("Missing manifest: " + path);
            if (publicDemo && (package.Manifest.DebugPoints != null || id != "demo"))
                throw new InvalidDataException("Unexpected public entry: " + id);
            if (package.Manifest.Assets == null) continue;
            foreach (var asset in package.Manifest.Assets.Values)
            {
                if (!asset.StartsWith("shared:", StringComparison.Ordinal)) continue;
                string image = asset[7..];
                if (PackedPortraitCatalog.Load(install)?.TryGetFrame(image, out var frame) == true)
                {
                    Add(PackedPortraitCatalog.Folder + "/" + PackedPortraitCatalog.ManifestFile);
                    Add(PackedPortraitCatalog.Folder + "/" + frame.Pack);
                }
                else Add(image);
            }
        }
        if (!owners.Contains("demo") || !publicDemo && !owners.Contains("player_ship_only"))
            throw new InvalidDataException("Missing scenario entry in " + scenarios);
        return files;
    }

    internal static async Task RestoreTwice(string package, string profile, bool publicDemo, CancellationToken token, bool useDefault = false)
    {
        string settings = Path.Combine(package, "Settings.json");
        string slot = Path.Combine(profile, "opening.json");
        ScenarioView owner;
        DialogueState scene;
        await using (var session = useDefault ? LocalGameSessionConnection.CreateFromSettingsFile(settings, profile) : LocalGameSessionConnection.CreateFromScenarioFile(settings,
            Path.Combine(package, "Scenarios/Demo/scenario.json"), profile))
        {
            await using var stream = session.ReadSnapshotsAsync(token).GetAsyncEnumerator();
            if (!await stream.MoveNextAsync() || stream.Current.ActiveDialogue is not { } intro)
                throw new InvalidDataException("Missing opening.");
            owner = stream.Current.Scenario!;
            if (owner.ScenarioId != (useDefault && !publicDemo ? "aurora" : "demo"))
                throw new InvalidDataException("Unexpected opening owner.");
            await session.SendDialogueCommandAsync(new("advance", DialogueAction.Choose, intro.InstanceId, intro.Revision, "continue"), token);
            while (await stream.MoveNextAsync() && stream.Current.ActiveDialogue?.Revision == intro.Revision) { }
            scene = stream.Current.ActiveDialogue ?? throw new InvalidDataException("Lost dialogue.");
            if (scene.PreviousUtterance?.TextKey != intro.TextKey || scene.CurrentNodeId != "scanner")
                throw new InvalidDataException("Unexpected opening transition.");
            await session.SaveAsync("opening", token);
        }
        if (!publicDemo)
        {
            await using var other = LocalGameSessionConnection.CreateFromScenarioFile(settings,
                Path.Combine(package, "Scenarios/PlayerShipOnly/scenario.json"), profile);
            if (other.ScenarioResources?.Owner.ScenarioId != "player_ship_only" || other.ScenarioResources.English.ContainsKey(scene.TextKey))
                throw new InvalidDataException("Leaked Demo resources.");
        }
        for (int attempt = 0; attempt < 2; attempt++)
        {
            await using var loaded = LocalGameSessionConnection.CreateFromSaveFile(settings, slot, profile);
            await using var stream = loaded.ReadSnapshotsAsync(token).GetAsyncEnumerator();
            if (!await stream.MoveNextAsync() || stream.Current.Scenario != owner || stream.Current.ActiveDialogue is not { } resumed ||
                resumed.CurrentNodeId != scene.CurrentNodeId || resumed.Revision != scene.Revision ||
                resumed.InstanceId != scene.InstanceId || resumed.ParticipantId != scene.ParticipantId ||
                resumed.PreviousUtterance?.TextKey != scene.PreviousUtterance?.TextKey ||
                loaded.ScenarioResources is not { } view || view.English[resumed.TextKey] == view.Russian[resumed.TextKey])
                throw new InvalidDataException("Resume mismatch.");
            await loaded.SendDialogueCommandAsync(new("alarm", DialogueAction.Choose, resumed.InstanceId, resumed.Revision, "sound-alarm"), token);
            while (await stream.MoveNextAsync() && stream.Current.ActiveDialogue?.Revision == resumed.Revision) { }
            if (stream.Current.ActiveDialogue?.CurrentNodeId != "captain") throw new InvalidDataException("Cannot advance restored dialogue.");
        }
    }
}
