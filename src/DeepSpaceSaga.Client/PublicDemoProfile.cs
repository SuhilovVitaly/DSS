namespace DeepSpaceSaga.Client;

internal static class PublicDemoProfile
{
#if DSS_PUBLIC_DEMO
    internal static bool Enabled => true;
#else
    internal static bool Enabled => false;
#endif
    internal static string Root => Enabled ? ResolveRoot(Environment.GetEnvironmentVariable("DSS_DEMO_PROFILE_ROOT"),
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData)) : AppContext.BaseDirectory;
    internal static string Settings => Path.Combine(Root, "Settings.json");
    internal static string ResolveRoot(string? requested, string localApplicationData)
    {
        if (string.IsNullOrWhiteSpace(requested)) return Path.Combine(localApplicationData, "DeepSpaceSaga", "Demo");
        if (!Path.IsPathFullyQualified(requested)) throw new InvalidDataException("The demo profile directory must be absolute.");
        return Path.GetFullPath(requested);
    }

    internal static async Task VerifyInstallation(string output)
    {
        if (!Enabled || !Path.IsPathFullyQualified(output)) throw new InvalidOperationException("Expected a public build and an absolute verification profile.");
        string install = Path.TrimEndingDirectorySeparator(Path.GetFullPath(AppContext.BaseDirectory));
        string profile = Path.GetFullPath(output);
        if (profile.Equals(install, StringComparison.OrdinalIgnoreCase) ||
            profile.StartsWith(install + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase))
            throw new ArgumentException("Verification profile must be outside the installation.");
        Prepare(install, profile);
        string saves = Directory.CreateDirectory(Path.Combine(profile, "Saves")).FullName;
        string settings = Path.Combine(install, "Settings.json");
        await using (var game = DeepSpaceSaga.Engine.LocalClient.LocalGameSessionConnection.CreateFromScenarioFile(settings,
            Path.Combine(install, "Scenarios", "Demo", "scenario.json"), saves))
            await game.SaveAsync("valid");
        await File.WriteAllTextAsync(Path.Combine(saves, "campaign-continuation.json"), "{");
        var valid = DeepSpaceSaga.Engine.LocalClient.SaveSlotRepository.GetLatestValidSlot(saves, settings);
        if (valid?.SlotId != "valid") throw new InvalidDataException("Package could not find a recoverable campaign.");
        await using var loaded = DeepSpaceSaga.Engine.LocalClient.LocalGameSessionConnection.CreateFromSaveFile(settings, Path.Combine(saves, "valid.json"), saves);
        await loaded.SaveAsync("verified");
    }

    internal static void Prepare(string install, string profile)
    {
        Directory.CreateDirectory(profile);
        string settings = Path.Combine(profile, "Settings.json");
        if (File.Exists(settings)) return;
        string temp = settings + "." + Guid.NewGuid().ToString("N") + ".tmp";
        try
        {
            File.Copy(Path.Combine(install, "Settings.json"), temp);
            File.SetAttributes(temp, FileAttributes.Normal);
            try { File.Move(temp, settings); }
            catch (IOException) when (File.Exists(settings)) { }
        }
        finally { if (File.Exists(temp)) File.Delete(temp); }
    }
}
