using DeepSpaceSaga.Engine.LocalClient;
using DeepSpaceSaga.Engine.Content;

namespace DeepSpaceSaga.Engine.Tests;

public sealed class Ep0048Us0001Tk0001CatalogTests
{
    [Fact]
    public void VerifyCatalog()
    {
        var dir = TestPaths.Repository + "/src/DeepSpaceSaga.Client/Scenarios";
        var temp = Directory.CreateTempSubdirectory();
        try
        {
            string Copy(string folder)
            {
                var path = Path.Combine(temp.CreateSubdirectory(folder).FullName, "scenario.json");
                File.Copy(Path.Combine(dir, "Aurora/scenario.json"), path); return path;
            }
            var ships = temp.CreateSubdirectory("Data/Ships");
            File.Copy(Path.Combine(dir, "../Data/Ships/demo-starter-carrier.json"), Path.Combine(ships.FullName, "demo-starter-carrier.json"));
            var first = Copy("Aurora");
            File.WriteAllText(Path.Combine(temp.FullName, "Aurora/ScenarioContent.json"), "{}");
            Assert.Equal(first, EngineContentLoader.ResolvePlayableScenario(temp.FullName, "aurora"));
            var second = Copy("Hidden");
            File.WriteAllText(second, File.ReadAllText(second).Replace("\"hidden\": false", "\"hidden\": true"));
            Assert.Throws<ContentException>(() => EngineContentLoader.ResolvePlayableScenario(temp.FullName, "aurora"));
        }
        finally { temp.Delete(true); }
        var choices = ScenarioRepository.ListScenarios(dir, working: true);
        Assert.Equal(new[] { "aurora", "default_500", "demo" }, choices.Select(c => c.ScenarioId));
        Assert.Equal(new int?[] { 7, 2, 7 }, choices.Select(c => c.CrewCount));
        foreach (var item in choices)
        {
            using var engine = EngineContentLoader.CreateEngineFromScenarioFile(Path.Combine(dir, "..", "Settings.json"), item.ScenarioPath);
            Assert.Equal(engine.CaptureSnapshot().CarrierOperations!.Crew.Length, item.CrewCount);
        }
        Assert.Equal(choices[0].ScenarioPath, ScenarioRepository.FindTutorialScenarioPath(dir, working: true));
        Assert.Equal(choices.Single(c => c.ScenarioId == "demo").ScenarioPath, ScenarioRepository.FindTutorialScenarioPath(dir, true));
        Assert.True(ScenarioRepository.ListScenarios(dir).Length > 2);
        Assert.Null(ScenarioRepository.FindTutorialScenarioPath(dir + "/Tutorial", working: true));
    }
}
