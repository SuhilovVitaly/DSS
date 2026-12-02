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
