using DeepSpaceSaga.Engine.Content;

namespace DeepSpaceSaga.Client.Tests;

public sealed class Ep0053Us0021Tk0001Tests
{
    [Fact]
    public void RecipesAcceptance()
    {
        var scope = ScenarioContent.Load(Path.Combine(TestPaths.ClientOutput, "Scenarios/AuroraV2/scenario.json"), "aurora")!;
        var list = ScenarioPointReader.Read(scope);
        Assert.Equal(2, list.StoryVersion);
        var points = list.Points;
        Assert.Equal(Enumerable.Range(1, 11), points.Select(p => p.Number));
        Assert.Equal("chapterComplete", points[^1].When);
        Assert.Equal(53, list.Seed);
        Assert.Equal("victory", points[0].Recipe.Single().Op);
        Assert.DoesNotContain(points, p => p.When == "arrivalReached");
    }
}
