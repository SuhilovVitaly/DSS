
namespace DeepSpaceSaga.Client.Tests;

public sealed class Ep0048Us0001Tk0003PublicDefaultTests
{
    [Fact]
    public void VerifyPublicDefault()
    {
        var install = TestPaths.ClientOutput;
        var profile = Directory.CreateTempSubdirectory().FullName;
        try
        {
            var settings = Path.Combine(profile, "Settings.json");
            File.WriteAllText(settings, "{\"defaultScenario\":\"Scenarios/Aurora/scenario.json\"}");
            var before = File.ReadAllBytes(settings);
            PublicDemoProfile.Prepare(install, profile);
            Assert.Equal(before, File.ReadAllBytes(settings));
            Assert.False(File.Exists(Path.Combine(install, "Settings.Public.json")));
            var factory = new Program.LocalGameSessionFactory();
            Assert.Equal(PublicDemoProfile.StartPath(AppContext.BaseDirectory, PublicDemoProfile.Enabled), factory.GetTutorialScenarioPath());
            Assert.Equal(!PublicDemoProfile.Enabled, factory.OffersScenarioChoice);
            if (PublicDemoProfile.Enabled) Assert.Throws<InvalidOperationException>(() => factory.CreateSessionFromScenario(PublicDemoProfile.StartPath(install, false)));
        }
        finally { Directory.Delete(profile, true); }
    }
}
