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
    internal static string Root => Enabled ? ResolveRoot(Environment.GetEnvironmentVariable("DSS_DEMO_PROFILE_ROOT"),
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
