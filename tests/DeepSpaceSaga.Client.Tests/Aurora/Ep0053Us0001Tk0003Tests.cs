using System.Text.Json;
using DeepSpaceSaga.Engine.LocalClient;

namespace DeepSpaceSaga.Client.Tests;

public sealed class Ep0053Us0001Tk0003Tests
{
    [Fact]
    public void BundleAcceptance()
    {
        var dir = Directory.CreateTempSubdirectory();
        try
        {
            string Choose(string folder)
            {
                File.WriteAllText(Path.Combine(dir.FullName, "Settings.json"),
                    JsonSerializer.Serialize(new { defaultScenario = $"Scenarios/{folder}/scenario.json" }));
                return PublicDemoProfile.StartPath(dir.FullName, false);
            }
            foreach (string package in new[] { "Aurora", "AuroraV2" })
            {
                Assert.Equal(Path.Combine(dir.FullName, "Scenarios", package, "scenario.json"), Choose(package));
                Assert.Equal(Path.Combine(dir.FullName, "Scenarios", "Demo", "scenario.json"),
                    PublicDemoProfile.StartPath(dir.FullName, true));
            }
            Assert.Throws<InvalidDataException>(() => Choose("Aurora/../Demo"));
            string scenarios = Path.Combine(TestPaths.ClientOutput, "Scenarios");
            Assert.True(File.Exists(Path.Combine(scenarios, "Demo", "ScenarioContent.json")));
            Assert.Equal(!PublicDemoProfile.Enabled, File.Exists(Path.Combine(scenarios, "Aurora", "ScenarioContent.json")));
            if (!PublicDemoProfile.Enabled)
            {
                var choice = Assert.Single(ScenarioRepository.ListScenarios(scenarios, working: true), x => x.ScenarioId == "aurora");
                Assert.Equal(PublicDemoProfile.StartPath(TestPaths.ClientOutput, false), Path.GetFullPath(choice.ScenarioPath));
            }
        }
        finally { dir.Delete(true); }
    }
}
