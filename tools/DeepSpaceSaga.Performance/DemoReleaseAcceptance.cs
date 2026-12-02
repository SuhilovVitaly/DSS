using System.Diagnostics;
using System.Security.Cryptography;
using System.Text.Json;
using DeepSpaceSaga.Engine.Content;
using DeepSpaceSaga.Engine.LocalClient;

internal static partial class DemoReleaseAcceptance
{
    internal static readonly string[] Required = ["DeepSpaceSaga.Client.exe", "DeepSpaceSaga.Client.dll", "coreclr.dll",
        "hostfxr.dll", "hostpolicy.dll", "glfw3.dll", "libSkiaSharp.dll", "Settings.json", "Scenarios/Demo/scenario.json",
        "Data/Audio/demo-audio.json", "Data/Locale/Russian.json", "Data/Locale/English.json", "Data/Demo/FirstVoyageGuidance.json",
        "Data/Demo/ThreatGuidance.json"];
    internal static void ValidateRequired(string package)
    {
        foreach (string file in Required)
            if (!File.Exists(Path.Combine(package, file))) throw new InvalidDataException("Missing package file " + file);
        using var manifest = JsonDocument.Parse(File.ReadAllBytes(Path.Combine(package, "Data/Audio/demo-audio.json")));
        var tracks = manifest.RootElement.GetProperty("tracks").EnumerateArray().ToArray();
        if (tracks.Length != 9) throw new InvalidDataException("Nine audio tracks required.");
        foreach (var track in tracks)
        {
            string id = track.GetProperty("id").GetString()!;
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
        string? version = FileVersionInfo.GetVersionInfo(Path.Combine(package, "DeepSpaceSaga.Client.dll")).ProductVersion;
        if (version?.EndsWith(commit, StringComparison.OrdinalIgnoreCase) != true) throw new InvalidDataException("Package does not match requested source SHA: " + version);
        Directory.CreateDirectory(output);
        var files = new SortedDictionary<string, string>(StringComparer.Ordinal);
        foreach (var file in Directory.EnumerateFiles(package, "*", SearchOption.AllDirectories))
        {
            using var input = File.OpenRead(file);
            files.Add(Path.GetRelativePath(package, file).Replace(Path.DirectorySeparatorChar, '/'), Convert.ToHexString(await SHA256.HashDataAsync(input)).ToLowerInvariant());
        }
        string profile = Directory.CreateDirectory(Path.Combine(output, "profile-" + Guid.NewGuid().ToString("N"))).FullName;
        await CheckSaveFallback(package, profile);
        await File.WriteAllTextAsync(Path.Combine(output, "package-manifest.json"), JsonSerializer.Serialize(new { schemaVersion = 1,
            commit, version, automated = "PASS", native = "OPEN", audio = "OPEN", product = "OPEN", files }, new JsonSerializerOptions { WriteIndented = true }));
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
