using System.Text.Json;
using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Engine.LocalClient;

namespace DeepSpaceSaga.Client;

internal static class PublicDemoProfile
{
#if DSS_AURORA_ALPHA
    internal static bool IsAlpha => true;
#else
    internal static bool IsAlpha => false;
#endif
    internal static string Revision => System.Reflection.CustomAttributeExtensions
        .GetCustomAttribute<System.Reflection.AssemblyInformationalVersionAttribute>(typeof(Program).Assembly)?
        .InformationalVersion.Split('+').ElementAtOrDefault(1) ?? "";

    internal static string AlphaStart(string install) =>
        Path.GetFullPath(Path.Combine(install, "Scenarios", "AuroraV2", "scenario.json"));

#if DSS_PUBLIC_DEMO
    internal static bool Enabled => true;
#else
    internal static bool Enabled => false;
#endif
    // Alpha shares the public menu and save restrictions, but permits console commands.
    internal static bool DebugCommandsEnabled => IsAlpha || !Enabled;

    internal static string Root => IsAlpha ? ResolveAlphaRoot(Environment.GetEnvironmentVariable("DSS_ALPHA_PROFILE_ROOT"),
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), AppContext.BaseDirectory) : Enabled ? ResolveRoot(Environment.GetEnvironmentVariable("DSS_DEMO_PROFILE_ROOT"),
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData)) : AppContext.BaseDirectory;
    // Only mutable preferences and slots belong to the profile. Content paths are installation-relative.
    internal static string ContentSettings(string install) => Path.Combine(install, "Settings.json");
    internal static bool IsManeuverScenario(string path) => !Enabled &&
        string.Equals(Path.GetFullPath(path), Path.Combine(AppContext.BaseDirectory, "Scenarios", "Default_500", "scenario.json"),
            StringComparison.OrdinalIgnoreCase);

    internal static string StartPath(string install, bool isPublic)
    {
        if (isPublic) return Path.GetFullPath(Path.Combine(install, "Scenarios", "Demo", "scenario.json"));
        using var settings = System.Text.Json.JsonDocument.Parse(File.ReadAllText(ContentSettings(install)));
        var relative = settings.RootElement.GetProperty("defaultScenario").GetString()?.Replace('\\', '/');
        // Public installations have no working package. Keep a distinct candidate for denial checks.
        if (Enabled && relative == "Scenarios/Demo/scenario.json") relative = "Scenarios/Aurora/scenario.json";
        if (relative is not ("Scenarios/Aurora/scenario.json" or "Scenarios/AuroraV2/scenario.json"))
            throw new InvalidDataException("Unrecognized working campaign path.");
        return Path.GetFullPath(Path.Combine(install, relative));
    }
    internal static string Settings => Path.Combine(Root, "Settings.json");
    internal static string ResolveRoot(string? requested, string localApplicationData)
    {
        if (string.IsNullOrWhiteSpace(requested)) return Path.Combine(localApplicationData, "DeepSpaceSaga", "Demo");
        if (!Path.IsPathFullyQualified(requested)) throw new InvalidDataException("The demo profile directory must be absolute.");
        return Path.GetFullPath(requested);
    }

    internal static string ResolveAlphaRoot(string? requested, string local, string install)
    {
        string path = string.IsNullOrWhiteSpace(requested) ? Path.Combine(local, "DeepSpaceSaga", "AuroraAlpha") : requested;
        if (!Path.IsPathFullyQualified(path)) throw new InvalidDataException("An absolute Aurora α profile is required.");
        path = Path.TrimEndingDirectorySeparator(Path.GetFullPath(path));
        if (Overlaps(path, install) || Overlaps(path, ResolveRoot(null, local)))
            throw new InvalidDataException("Use a separate Aurora α profile outside the installation and Demo profile.");
        RejectLinks(path);
        return path;
    }

    internal static bool Overlaps(string first, string second)
    {
        static bool ContainsPath(string parent, string child)
        {
            string relative = Path.GetRelativePath(parent, child);
            return !Path.IsPathRooted(relative) && relative != ".." && !relative.StartsWith(".." + Path.DirectorySeparatorChar, StringComparison.Ordinal);
        }
        return ContainsPath(first, second) || ContainsPath(second, first);
    }

    private static void RejectLinks(string path)
    {
        for (var dir = new DirectoryInfo(path); dir != null; dir = dir.Parent)
            if (dir.LinkTarget != null) throw new InvalidDataException("Profile redirection is not supported: " + dir.Name);
    }

    internal static void PrepareAlpha(string install, string profile)
    {
        foreach (var item in new[] { "Settings.json", "Interface.log", "Saves", "Screenshots", "BattleMetrics" })
        {
            string file = Path.Combine(profile, item);
            if (new FileInfo(file).LinkTarget != null || new DirectoryInfo(file).LinkTarget != null)
                throw new InvalidDataException("Redirected profile entry: " + item);
        }
        Prepare(install, profile);
        using var settings = File.Open(Path.Combine(profile, "Settings.json"), FileMode.Open, FileAccess.ReadWrite, FileShare.Read);
        using var log = File.Open(Path.Combine(profile, "Interface.log"), FileMode.OpenOrCreate, FileAccess.Write, FileShare.ReadWrite);
        string saves = Directory.CreateDirectory(Path.Combine(profile, "Saves")).FullName;
        using var probe = new FileStream(Path.Combine(saves, Guid.NewGuid().ToString("N") + ".tmp"),
            FileMode.CreateNew, FileAccess.Write, FileShare.None, 1, FileOptions.DeleteOnClose);
    }

    internal static string VerificationPath(string install, string output)
    {
        if (!Path.IsPathFullyQualified(output)) throw new InvalidDataException("Absolute verification path required.");
        string local = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
        string path = ResolveAlphaRoot(output, local, install);
        foreach (string? protectedRoot in new[] { Path.Combine(local, "DeepSpaceSaga", "AuroraAlpha"),
            Environment.GetEnvironmentVariable("DSS_ALPHA_PROFILE_ROOT"), Environment.GetEnvironmentVariable("DSS_DEMO_PROFILE_ROOT") })
            if (protectedRoot != null && Path.IsPathFullyQualified(protectedRoot) && Overlaps(path, protectedRoot))
                throw new InvalidDataException("Verification output overlaps a player profile.");
        return path;
    }

    internal static async Task VerifyAlpha(string install, string output, bool isolatedProcess = false)
    {
        string profile = VerificationPath(install, output);
        if (Directory.Exists(profile) || File.Exists(profile))
            throw new InvalidDataException("Use a new verification profile outside the personal profile.");
        if (Revision.Length != 40 || !Revision.All(Uri.IsHexDigit)) throw new InvalidDataException("Missing build SHA.");
        ReserveVerificationDirectory(profile);
        if (isolatedProcess)
        {
            Environment.SetEnvironmentVariable("DSS_ALPHA_PROFILE_ROOT", profile);
            Environment.SetEnvironmentVariable("DSS_VALIDATION_ROOT", null);
            Environment.SetEnvironmentVariable("DSS_DEMO_PROFILE_ROOT", null);
        }
        PrepareAlpha(install, profile);
        var factory = new Program.LocalGameSessionFactory(install, profile, alpha: true);
        ScenarioView owner;
        await using (var game = factory.CreateSession())
        {
            owner = await VerifyJournal(game);
            await game.SaveAsync("control");
        }
        string saves = Path.Combine(profile, "Saves");
        string continuation = Path.Combine(saves, SaveSlotNaming.ToFileName(SaveSlotNaming.ContinuationSlotId));
        await using (var stream = new FileStream(continuation, FileMode.CreateNew, FileAccess.Write))
            await stream.WriteAsync("{"u8.ToArray());
        File.SetLastWriteTimeUtc(Path.Combine(saves, "control.json"), DateTime.UtcNow.AddMinutes(-1));
        if (factory.ListSaveSlots().First().SlotId != SaveSlotNaming.ContinuationSlotId)
            throw new InvalidDataException("Continuation must be the newest candidate.");
        var valid = factory.GetLatestValidSave();
        if (valid?.SlotId != "control") throw new InvalidDataException("No fallback to the control slot.");
        await using (var restored = factory.CreateSessionFromSave(valid.SlotId))
        {
            if (await VerifyJournal(restored) != owner) throw new InvalidDataException("Fallback owner changed.");
            await restored.SaveAsync("verified");
        }
        await using (var reopened = factory.CreateSessionFromSave("verified"))
            if (await VerifyJournal(reopened) != owner) throw new InvalidDataException("Second load owner changed.");

        await using var report = new FileStream(Path.Combine(profile, "verification.json"), FileMode.CreateNew, FileAccess.Write);
        await JsonSerializer.SerializeAsync(report, new
        {
            commit = Revision,
            owner = new { scenarioId = owner.ScenarioId, storyVersion = owner.StoryVersion },
            runId = owner.CampaignRunId,
            slot = valid.SlotId,
            checks = new { journal = true, paused = true, locales = true, resources = true, fallback = true, secondLoad = true },
            status = "PASS"
        });
    }

    private static async Task<ScenarioView> VerifyJournal(IGameSessionConnection game)
    {
        using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(30));
        await using var snapshots = game.ReadSnapshotsAsync(timeout.Token).GetAsyncEnumerator();
        if (!await snapshots.MoveNextAsync()) throw new InvalidDataException("Missing first snapshot.");
        var snapshot = snapshots.Current;
        Program.LocalGameSessionFactory.RequireAlpha(snapshot.Scenario);
        if (snapshot.CurrentSpeed != SimulationSpeed.Speed0 || snapshot.ActiveDialogue?.TextKey != "Aurora.passage.bridge" ||
            snapshot.DemoCampaign?.Opening?.Phase != DemoOpeningPhase.Intro ||
            game is not IScenarioResourceSource { ScenarioResources: { } view } || view.Owner != snapshot.Scenario ||
            !Guid.TryParseExact(view.Owner.CampaignRunId, "N", out var run) || run == Guid.Empty)
            throw new InvalidDataException("Expected the paused Aurora journal and a matching run.");
        using var resources = new ScenarioResources(view);
        foreach (string language in new[] { "English", "Russian" })
            if (string.IsNullOrWhiteSpace(resources.Text(snapshot.ActiveDialogue.TextKey, language)))
                throw new InvalidDataException("Missing journal translation: " + language);
        return view.Owner;
    }

    internal static async Task VerifyInstallation(string output)
    {
        if (IsAlpha || !Enabled || !Path.IsPathFullyQualified(output)) throw new InvalidOperationException("Expected a public build and an absolute verification profile.");
        string install = Path.TrimEndingDirectorySeparator(Path.GetFullPath(AppContext.BaseDirectory));
        string profile = Path.GetFullPath(output);
        if (profile.Equals(install, StringComparison.OrdinalIgnoreCase) ||
            profile.StartsWith(install + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase))
            throw new ArgumentException("Verification profile must be outside the installation.");
        ReserveVerificationDirectory(profile);
        Environment.SetEnvironmentVariable("DSS_DEMO_PROFILE_ROOT", profile);
        Prepare(install, profile);
        string saves = Directory.CreateDirectory(Path.Combine(profile, "Saves")).FullName;
        var factory = new Program.LocalGameSessionFactory();
        await using (var game = factory.CreateSessionFromScenario(Path.Combine(install, "Scenarios", "Demo", "scenario.json")))
            await game.SaveAsync("valid");
        await File.WriteAllTextAsync(Path.Combine(saves, "campaign-continuation.json"), "{");
        var valid = factory.GetLatestValidSave();
        if (valid?.SlotId != "valid") throw new InvalidDataException("Package could not find a recoverable campaign.");
        await using var loaded = factory.CreateSessionFromSave(valid.SlotId);
        await loaded.SaveAsync("verified");
    }

    internal static void ReserveVerificationDirectory(string path)
    {
        var parent = Directory.GetParent(path) ?? throw new ArgumentException("Verification directory requires a parent.");
        Directory.CreateDirectory(parent.FullName);
        string fresh = Directory.CreateDirectory(Path.Combine(parent.FullName, ".verify-" + Guid.NewGuid().ToString("N"))).FullName;
        try { Directory.Move(fresh, path); }
        finally { if (Directory.Exists(fresh)) Directory.Delete(fresh); }
    }

    internal static void Prepare(string install, string profile)
    {
        Directory.CreateDirectory(profile);
        string settings = Path.Combine(profile, "Settings.json");
        if (File.Exists(settings)) return;
        string temp = settings + "." + Guid.NewGuid().ToString("N") + ".tmp";
        try
        {
            File.Copy(ContentSettings(install), temp);
            File.SetAttributes(temp, FileAttributes.Normal);
            try { File.Move(temp, settings); }
            catch (IOException) when (File.Exists(settings)) { }
        }
        finally { if (File.Exists(temp)) File.Delete(temp); }
    }
}
