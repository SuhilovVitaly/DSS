using DeepSpaceSaga.Engine.Content;

namespace DeepSpaceSaga.Engine.Tests;

public sealed class Ep0053Us0021Tk0004Tests
{
    [Fact]
    public void SchemaAcceptance()
    {
        using var legacy = AuroraFlow.Start();
        Assert.Equal(1, legacy.PointCatalog.StoryVersion);
        var steps = ScenarioPointReader.ChapterSteps;
        Assert.Equal(11, steps.Length);
        Assert.Equal(steps.Length, steps.DistinctBy(p => (p.Node, p.Fact)).Count());
        Assert.NotEqual(steps[9].Steps[0], steps[10].Steps[0]);
        Assert.NotEqual(steps[10].Steps[0].Args, new PointArguments(ModuleId: "bay-1", TargetId: "aurora-17b"));
        Assert.DoesNotContain(steps.SelectMany(p => p.Steps), s => s.Op is "capture" or "advanceMotion");
    }
}
