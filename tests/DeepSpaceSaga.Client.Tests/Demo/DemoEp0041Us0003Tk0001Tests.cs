using System.Text.Json;
namespace DeepSpaceSaga.Client.Tests.Demo;

public sealed class DemoEp0041Us0003Tk0001Tests
{
    [Fact]
    public void FreshAndExistingProfilesKeepTheInstallSeparate()
    {
        string dir = Directory.CreateDirectory(Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString())).FullName;
        try
        {
            string install = Directory.CreateDirectory(Path.Combine(dir, "install")).FullName;
            string profile = PublicDemoProfile.ResolveRoot(null, dir);
            File.WriteAllText(Path.Combine(install, "Settings.json"), """{"defaultScenario":"Scenarios/Demo/scenario.json"}""");
            PublicDemoProfile.Prepare(install, profile);
            string user = Path.Combine(profile, "Settings.json");
            Assert.Contains("Scenarios/Demo", File.ReadAllText(user));
            File.WriteAllText(user, """{"gameSettings":{"language":"English"}}""");
            PublicDemoProfile.Prepare(install, profile);
            Assert.Contains("English", File.ReadAllText(user));
            Assert.Throws<IOException>(() => PublicDemoProfile.ReserveVerificationDirectory(profile));
            Assert.Contains("English", File.ReadAllText(user));
            Assert.DoesNotContain("English", File.ReadAllText(Path.Combine(install, "Settings.json")));
            Assert.Throws<InvalidDataException>(() => PublicDemoProfile.ResolveRoot("relative", dir));
        }
        finally { Directory.Delete(dir, true); }
    }
}
