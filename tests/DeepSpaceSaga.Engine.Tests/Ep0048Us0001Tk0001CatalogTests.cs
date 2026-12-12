using DeepSpaceSaga.Engine.LocalClient;

namespace DeepSpaceSaga.Engine.Tests;

public sealed class Ep0048Us0001Tk0001CatalogTests
{
    [Fact]
    public void VerifyCatalog()
    {
        var dir = TestPaths.Repository + "/src/DeepSpaceSaga.Client/Scenarios";
        var choices = ScenarioRepository.ListScenarios(dir, working: true);
        Assert.Equal(new[] { "aurora", "demo" }, choices.Select(c => c.ScenarioId));
        Assert.Equal(choices[0].ScenarioPath, ScenarioRepository.FindTutorialScenarioPath(dir, working: true));
        Assert.Equal(choices[1].ScenarioPath, ScenarioRepository.FindTutorialScenarioPath(dir, true));
        Assert.True(ScenarioRepository.ListScenarios(dir).Length > 2);
        Assert.Null(ScenarioRepository.FindTutorialScenarioPath(dir + "/Tutorial", working: true));
    }
}
