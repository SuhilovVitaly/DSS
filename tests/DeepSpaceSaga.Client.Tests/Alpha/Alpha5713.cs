using DeepSpaceSaga.Client.UI;
using DeepSpaceSaga.Client.UI.Screens.TacticalBattle;

namespace DeepSpaceSaga.Client.Tests;

public class Alpha5713
{
    [Fact]
    public void SeparateRoots()
    {
        var local = Path.GetTempPath();
        string install = Path.Combine(local, "game");
        Assert.Equal(Path.Combine(local, "DeepSpaceSaga", "AuroraAlpha"), PublicDemoProfile.ResolveAlphaRoot(null, local, install));
        foreach (string bad in new[] { "relative", install, Path.Combine(install, "other"), PublicDemoProfile.ResolveRoot(null, local) })
            Assert.Throws<InvalidDataException>(() => PublicDemoProfile.ResolveAlphaRoot(bad, local, install));
        if (PublicDemoProfile.IsAlpha)
        {
            Assert.NotEqual(PublicDemoProfile.ResolveRoot(null, local), PublicDemoProfile.Root);
            string? validation = Environment.GetEnvironmentVariable("DSS_VALIDATION_ROOT");
            Assert.Equal(Path.Combine(validation ?? PublicDemoProfile.Root, "Interface.log"), InterfaceLog.FileName);
            Assert.Equal(Path.Combine(validation ?? PublicDemoProfile.Root, validation == null ? "BattleMetrics" : "battle-metrics"),
                TacticalBattleMetrics.DirectoryPath);
        }
    }

    [Fact]
    public void KeepsPreferences()
    {
        var temp = Directory.CreateTempSubdirectory();
        try
        {
            string profile = Path.Combine(temp.FullName, "Мой профиль");
            PublicDemoProfile.PrepareAlpha(AppContext.BaseDirectory, profile);
            string file = Path.Combine(profile, "Settings.json");
            File.WriteAllText(file, """{"language":"Russian"}""");
            PublicDemoProfile.PrepareAlpha(AppContext.BaseDirectory, profile);
            Assert.Equal("""{"language":"Russian"}""", File.ReadAllText(file));
            Assert.Empty(Directory.GetFiles(Path.Combine(profile, "Saves")));
        }
        finally { temp.Delete(true); }
    }

    [Fact]
    public void ReadOnlyInstall()
    {
        var temp = Directory.CreateTempSubdirectory();
        string settings = Path.Combine(temp.FullName, "Settings.json");
        try
        {
            File.WriteAllText(settings, "{}");
            File.SetAttributes(settings, FileAttributes.ReadOnly);
            string profile = Path.Combine(temp.FullName, "test");
            PublicDemoProfile.PrepareAlpha(temp.FullName, profile);
            Assert.Equal("{}", File.ReadAllText(settings));
            Assert.True(File.GetAttributes(settings).HasFlag(FileAttributes.ReadOnly));
            Assert.False(File.GetAttributes(Path.Combine(profile, "Settings.json")).HasFlag(FileAttributes.ReadOnly));
            Assert.ThrowsAny<IOException>(() => PublicDemoProfile.PrepareAlpha(temp.FullName, settings));
        }
        finally
        {
            File.SetAttributes(settings, FileAttributes.Normal);
            temp.Delete(true);
        }
    }
}
