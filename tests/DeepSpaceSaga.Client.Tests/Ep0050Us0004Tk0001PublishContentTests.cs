using DeepSpaceSaga.Engine.LocalClient;
using DeepSpaceSaga.Contracts;

namespace DeepSpaceSaga.Client.Tests;

public sealed class Ep0050Us0004Tk0001PublishContentTests
{
    [Fact]
    public async Task VerifyPublishContent()
    {
        string install = TestPaths.ClientOutput;
        string root = Path.Combine(install, "Scenarios");
        var packages = Directory.EnumerateDirectories(root).Where(p => Path.GetFileName(p) != "_Shared").ToArray();
        Assert.Contains(packages, p => Path.GetFileName(p) == "Demo");
        if (PublicDemoProfile.Enabled)
        {
            Assert.Single(packages);
            Assert.DoesNotContain(Directory.EnumerateFiles(root, "*", SearchOption.AllDirectories),
                file => file.Contains("DebugPoints", StringComparison.OrdinalIgnoreCase) || file.EndsWith(".test.json"));
        }
        else Assert.Contains(packages, p => Path.GetFileName(p) == "PlayerShipOnly");

        var dir = Directory.CreateTempSubdirectory();
        try
        {
            var settings = Path.Combine(dir.FullName, "Settings.json");
            const string old = """{"defaultScenario":"missing.json","gameSettings":{"language":"Russian"}}""";
            File.WriteAllText(settings, old);
            PublicDemoProfile.Prepare(install, dir.FullName);
            Assert.Equal(old, File.ReadAllText(settings));
            Assert.Equal("Russian", Localization.ReadLanguageSetting(settings));
            string content = PublicDemoProfile.ContentSettings(install);
            await using var game = LocalGameSessionConnection.CreateFromSettingsFile(content, dir.FullName);
            Assert.Equal(PublicDemoProfile.Enabled ? "demo" : "aurora", game.ScenarioResources!.Owner.ScenarioId);
            using var art = new ScenarioResources(game.ScenarioResources);
            using var scope = art.UseForTests();
            using var ru = Localization.UseLocaleForTests(Localization.ReadLanguageSetting(settings));
            Assert.Contains("маяк", Localization.Get("Demo.Opening.BeaconLost"), StringComparison.OrdinalIgnoreCase);
            using var bitmap = art.Copy("asset:vera");
            Assert.NotNull(bitmap);
            if (!PublicDemoProfile.Enabled)
            {
                await using var other = LocalGameSessionConnection.CreateFromScenarioFile(content,
                    Path.Combine(root, "PlayerShipOnly/scenario.json"), dir.FullName);
                Assert.NotEqual(game.ScenarioResources.Owner.ScenarioId, other.ScenarioResources!.Owner.ScenarioId);
                Assert.Empty(other.ScenarioResources.Assets);
            }
        }
        finally { dir.Delete(true); }
    }
}
