using DeepSpaceSaga.Engine.Content;
using DeepSpaceSaga.Contracts;
using System.Text.Json.Nodes;

namespace DeepSpaceSaga.Client.Tests;

public sealed class Ep0051Us0005Tk0001Tests
{
    [Fact]
    public void SevenRecipesAndLocales()
    {

        var root = TestPaths.ClientOutput;
        var settings = Path.Combine(root, "Settings.json");
        using var demo = EngineContentLoader.CreateEngineFromScenarioFile(settings, Path.Combine(root, "Scenarios/Demo/scenario.json"));
        Assert.Empty(demo.ListScenarioPoints().Entries);
        if (PublicDemoProfile.Enabled) return;
        using var e = EngineContentLoader.CreateEngineFromScenarioFile(settings, Path.Combine(root, "Scenarios/Aurora/scenario.json"));
        var list = e.ListScenarioPoints();
        Assert.Equal(Enumerable.Range(1, 7), list.Entries.Select(p => p.Number));
        var package = e.CaptureScenarioResources()!;
        foreach (var item in list.Entries)
        {
            Assert.NotEqual(package.Russian[item.TitleKey], package.English[item.TitleKey]);
            Assert.NotEqual(package.Russian[item.DescriptionKey], package.English[item.DescriptionKey]);
        }
    }
}
