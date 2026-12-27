using System.Diagnostics;
using System.Security.Cryptography;
using System.Text.Json;
using DeepSpaceSaga.Engine.Content;
using DeepSpaceSaga.Engine.LocalClient;

internal static partial class DemoReleaseAcceptance
{
    internal sealed record Gate(string Id, string Status, string Commit, string? Evidence, string? CriticalDefect = null);
    internal static readonly string[] GateIds = ["automated", "native", "audio", "performance", "product",
        "settlement-once", "permanent-loss", "autosave", "contracts", "encounters", "progression", "finale", "ru-en"];

    internal static string Evaluate(string commit, IReadOnlyList<Gate> gates)
    {
        if (commit.Length != 40 || !commit.All(Uri.IsHexDigit)) throw new InvalidDataException("Full Git SHA required.");
        if (!gates.Select(g => g.Id).Order().SequenceEqual(GateIds.Order())) throw new InvalidDataException("Incomplete or duplicate release gates.");
        return Assess(commit, gates);
    }

    private static string Assess(string commit, IReadOnlyList<Gate> rows)
    {
        foreach (var g in rows)
        {
            if (g.Commit != commit || g.Status is not ("OPEN" or "NOT RUN" or "BLOCKED" or "PASS"))
                throw new InvalidDataException("Stale or invalid gate " + g.Id);
            if (g.Status == "PASS" && (string.IsNullOrWhiteSpace(g.Evidence) || !Path.IsPathFullyQualified(g.Evidence) || !File.Exists(g.Evidence)))
                throw new InvalidDataException("Missing evidence for " + g.Id);
            if (g.Status == "PASS") ValidateProof(commit, g);
        }
        if (rows.Any(g => g.Status == "BLOCKED" || g.CriticalDefect is not null)) return "BLOCKED";
        return rows.All(g => g.Status == "PASS") ? "PASS" : "OPEN";
    }

    internal static async Task WriteMatrix(string root, string output, string commit, string? input, bool committedBoard = true)
    {
        if (!Path.IsPathFullyQualified(output)) throw new ArgumentException("Absolute evidence directory required.");
        var supplied = input is null ? GateIds.Select(id => new Gate(id, "OPEN", commit, null)).ToArray() :
            JsonSerializer.Deserialize<Gate[]>(await File.ReadAllTextAsync(input)) ?? throw new InvalidDataException("Missing gate entries");
        var gates = supplied.Where(g => GateIds.Contains(g.Id)).ToArray();
        Evaluate(commit, gates);
        var stories = new SortedDictionary<string, string>();
        const string pattern = @"^DB/Board/EP-(00(?:3[2-9]|4[0-3]))-[^/]+/(EP-\1-US-[^/]+)/\2\.md$";
        IEnumerable<string> paths = committedBoard
            ? (await ReadGit(root, "ls-tree", "-r", "--name-only", commit, "--", "DB/Board")).Split('\n', StringSplitOptions.RemoveEmptyEntries)
            : Directory.EnumerateFiles(Path.Combine(root, "DB", "Board"), "*.md", SearchOption.AllDirectories)
                .Select(f => Path.GetRelativePath(root, f).Replace('\\', '/'));
        foreach (string name in paths)
        {
            string path = name.TrimEnd('\r');
            var match = System.Text.RegularExpressions.Regex.Match(path, pattern);
            if (!match.Success) continue;
            string content = committedBoard ? await ReadGit(root, "show", commit + ":" + path) : await File.ReadAllTextAsync(Path.Combine(root, path));
            var section = System.Text.RegularExpressions.Regex.Match(content, @"(?ms)^## Acceptance criteria\s*\n(.*?)(?=^## |\z)");
            string criteriaText = section.Success ? section.Groups[1].Value : content;
            foreach (System.Text.RegularExpressions.Match ac in System.Text.RegularExpressions.Regex.Matches(criteriaText, @"(?m)^- \*\*(AC-\d+)[.:]?\*\*\s*(.+)$"))
                stories.TryAdd(match.Groups[2].Value + "/" + ac.Groups[1].Value, ac.Groups[2].Value.Trim());
        }
        if (stories.Count == 0) throw new InvalidDataException("No canonical Board criteria found.");
        var evidence = new Dictionary<string, Gate>(StringComparer.Ordinal);
        foreach (var row in supplied.Where(g => !GateIds.Contains(g.Id)))
            if (!stories.ContainsKey(row.Id) || !evidence.TryAdd(row.Id, row))
                throw new InvalidDataException("Unknown or duplicate criterion " + row.Id);
        var criteria = stories.Select(kv => (Criterion: kv.Value, Row: evidence.GetValueOrDefault(kv.Key)
            ?? new Gate(kv.Key, "OPEN", commit, null))).ToArray();
        string result = Assess(commit, gates.Concat(criteria.Select(c => c.Row)).ToArray());
        Directory.CreateDirectory(output);
        await File.WriteAllTextAsync(Path.Combine(output, "release-matrix.json"), JsonSerializer.Serialize(new
        {
            commit,
            result,
            gates,
            criteria = criteria.Select(c => new { id = c.Row.Id, criterion = c.Criterion, status = c.Row.Status, evidence = c.Row.Evidence, criticalDefect = c.Row.CriticalDefect })
        },
            new JsonSerializerOptions { WriteIndented = true }));
    }

    private static async Task<string> ReadGit(string root, params string[] args)
    {
        var info = new ProcessStartInfo("git") { WorkingDirectory = root, RedirectStandardOutput = true, UseShellExecute = false, CreateNoWindow = true };
        foreach (string arg in args) info.ArgumentList.Add(arg);
        using var process = Process.Start(info) ?? throw new IOException("Could not read candidate Board.");
        string value = await process.StandardOutput.ReadToEndAsync();
        await process.WaitForExitAsync();
        if (process.ExitCode != 0) throw new InvalidDataException("Cannot read the Board at the candidate commit.");
        return value;
    }

    private static void ValidateProof(string commit, Gate gate)
    {
        using var doc = JsonDocument.Parse(File.ReadAllBytes(gate.Evidence!));
        var proof = doc.RootElement;
        bool pass;
        if (gate.Id == "product")
        {
            var owner = proof.Deserialize<DemoPlaytestProtocol.OwnerReview>();
            pass = owner is not null && DemoPlaytestProtocol.OwnerVerdict(commit, owner) == "PASS";
        }
        else if (gate.Id == "performance")
        {
            var rows = proof.GetProperty("rows").EnumerateArray().ToArray();
            pass = proof.GetProperty("commit").GetString() == commit && rows.Select(r => r.GetProperty("scene").GetString())
                .Order().SequenceEqual(DemoNativeAcceptance.Scenes.Order()) && rows.All(r => r.GetProperty("status").GetString() == "passed");
        }
        else
        {
            pass = proof.GetProperty("commit").GetString() == commit && proof.GetProperty("id").GetString() == gate.Id &&
                proof.GetProperty("status").GetString() == "PASS" && proof.TryGetProperty("observation", out var observation) &&
                !string.IsNullOrWhiteSpace(observation.GetString()) && proof.TryGetProperty("artifact", out var source) &&
                Path.IsPathFullyQualified(source.GetString() ?? "") && File.Exists(source.GetString());
        }
        if (!pass) throw new InvalidDataException("Evidence does not pass " + gate.Id + " for this candidate.");
    }

    internal static readonly string[] Required = ["DeepSpaceSaga.Client.exe", "DeepSpaceSaga.Client.dll", "coreclr.dll",
        "hostfxr.dll", "hostpolicy.dll", "glfw3.dll", "libSkiaSharp.dll", "Settings.json", "Scenarios/Demo/scenario.json",
        "Data/Audio/demo-audio.json", "Data/Locale/Russian.json", "Data/Locale/English.json", "Data/Demo/FirstVoyageGuidance.json",
        "Data/Demo/ThreatGuidance.json"];
    internal static void ValidateRequired(string package)
    {
        foreach (string file in Required)
            if (!File.Exists(Path.Combine(package, file))) throw new InvalidDataException("Missing package file " + file);
        ValidateAudio(package);
    }

    internal static void ValidateAudio(string package)
    {
        using var manifest = JsonDocument.Parse(File.ReadAllBytes(Path.Combine(package, "Data/Audio/demo-audio.json")));
        var tracks = manifest.RootElement.GetProperty("tracks").EnumerateArray().ToArray();
        if (tracks.Length != 9) throw new InvalidDataException("Nine audio tracks required.");
        string[] ids = ["ui-confirm", "dock-complete", "encounter-warning", "battle-fire", "battle-hit", "drone-destroyed", "reward-paid", "music-map", "music-battle"];
        if (!tracks.Select(t => t.GetProperty("id").GetString()).Order().SequenceEqual(ids.Order())) throw new InvalidDataException("Missing or duplicate required audio tracks.");
        foreach (var track in tracks)
        {
            string id = track.GetProperty("id").GetString()!;
            bool music = id.StartsWith("music-", StringComparison.Ordinal);
            if (track.GetProperty("loop").GetBoolean() != music || track.GetProperty("bus").GetString() != (music ? "Music" : "Effects")) throw new InvalidDataException("Invalid audio routing: " + id);
            string path = track.GetProperty("path").GetString()!;
            if (path != "Audio/" + id + ".wav" || id.Any(c => !char.IsAsciiLetterOrDigit(c) && c != '-')) throw new InvalidDataException("Invalid audio path.");
            using var stream = File.OpenRead(Path.Combine(package, path));
            if (!Convert.ToHexString(SHA256.HashData(stream)).Equals(track.GetProperty("sha256").GetString(), StringComparison.OrdinalIgnoreCase))
                throw new InvalidDataException("Audio hash mismatch: " + id);
        }
    }

    internal static async Task RunPackage(string package, string output, string commit)
    {
        if (!Path.IsPathFullyQualified(package) || !Path.IsPathFullyQualified(output) || commit.Length != 40 || !commit.All(Uri.IsHexDigit))
            throw new ArgumentException("Absolute package and output paths and a full Git SHA are required.");
        package = Path.TrimEndingDirectorySeparator(Path.GetFullPath(package));
        output = Path.GetFullPath(output);
        if (output.Equals(package, StringComparison.OrdinalIgnoreCase) ||
            output.StartsWith(package + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase)) throw new ArgumentException("Evidence must be outside the installation.");
        ValidateRequired(package);
        ScenarioPackageCheck.Inspect(package, publicDemo: true);
        string? version = FileVersionInfo.GetVersionInfo(Path.Combine(package, "DeepSpaceSaga.Client.dll")).ProductVersion;
        if (version?.EndsWith(commit, StringComparison.OrdinalIgnoreCase) != true) throw new InvalidDataException("Package does not match requested source SHA: " + version);
        foreach (string assembly in new[] { "DeepSpaceSaga.Client", "DeepSpaceSaga.Contracts", "DeepSpaceSaga.Engine", "DeepSpaceSaga.Engine.LocalClient", "DeepSpaceSaga.Motion" })
        {
            string file = Path.Combine(package, assembly + ".dll");
            if (!File.Exists(file) || FileVersionInfo.GetVersionInfo(file).ProductVersion?.EndsWith(commit, StringComparison.OrdinalIgnoreCase) != true)
                throw new InvalidDataException("Missing or mismatched package assembly: " + assembly);
        }
        Directory.CreateDirectory(output);
        var files = new SortedDictionary<string, string>(StringComparer.Ordinal);
        foreach (var file in Directory.EnumerateFiles(package, "*", SearchOption.AllDirectories))
        {
            using var input = File.OpenRead(file);
            files.Add(Path.GetRelativePath(package, file).Replace(Path.DirectorySeparatorChar, '/'), Convert.ToHexString(await SHA256.HashDataAsync(input)).ToLowerInvariant());
        }
        string profile = Path.Combine(output, "profile-" + Guid.NewGuid().ToString("N"));
        var start = new ProcessStartInfo(Path.Combine(package, "DeepSpaceSaga.Client.exe")) { WorkingDirectory = package, UseShellExecute = false, CreateNoWindow = true };
        start.ArgumentList.Add("--verify-demo-profile"); start.ArgumentList.Add(profile);
        start.Environment["DSS_VALIDATION_ROOT"] = profile;
        using var child = Process.Start(start) ?? throw new IOException("Could not launch packaged verifier.");
        using var timeout = new CancellationTokenSource(TimeSpan.FromMinutes(2));
        try { await child.WaitForExitAsync(timeout.Token); }
        catch (OperationCanceledException) { child.Kill(entireProcessTree: true); throw; }
        if (child.ExitCode != 0 || !File.Exists(Path.Combine(profile, "Saves", "verified.json")))
            throw new InvalidDataException("Packaged client failed save / fallback verification.");
        await File.WriteAllTextAsync(Path.Combine(output, "package-manifest.json"), JsonSerializer.Serialize(new
        {
            schemaVersion = 1,
            commit,
            version,
            automated = "PASS",
            native = "OPEN",
            audio = "OPEN",
            product = "OPEN",
            files
        }, new JsonSerializerOptions { WriteIndented = true }));
    }

    internal static async Task CheckSaveFallback(string package, string profile)
    {
        var settings = Path.Combine(package, "Settings.json");
        await using (var session = LocalGameSessionConnection.CreateFromScenarioFile(settings, Path.Combine(package, "Scenarios", "Demo", "scenario.json"), profile))
            await session.SaveAsync("valid");
        string damaged = Path.Combine(profile, SaveSlotNaming.ToFileName(SaveSlotNaming.ContinuationSlotId));
        await File.WriteAllTextAsync(damaged, "{");
        var selected = SaveSlotRepository.GetLatestValidSlot(profile, settings);
        if (selected?.SlotId != "valid") throw new InvalidDataException("Damaged continuation hid valid save.");
        using var world = EngineContentLoader.CreateEngineFromSaveFile(settings, Path.Combine(profile, SaveSlotNaming.ToFileName(selected.SlotId)));
        if (world.CaptureSnapshot().DemoCampaign?.Start is null) throw new InvalidDataException("Selected save does not restore a demo campaign.");
    }
}
