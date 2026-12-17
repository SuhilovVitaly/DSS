using DeepSpaceSaga.Engine.Content;

namespace DeepSpaceSaga.Client.Tests;

public sealed class Ep0053Us0011Tk0003Tests
{
    [Fact]
    public void PointsAcceptance()
    {
        var scope = ScenarioContent.Load(Path.Combine(TestPaths.ClientOutput, "Scenarios/AuroraV2/scenario.json"), "aurora")!;
        var jobs = AuroraJobsCatalog.Read(scope)!;
        Assert.Equal(4, jobs.Offers.Select(o => o.Type).Distinct().Count());
        Assert.Contains(jobs.Offers, o => o.ObjectiveId == "pier" && o.MassKg == 1000);
        Assert.Contains(jobs.Offers, o => o.ObjectiveId == "pier" && o.Type == "passenger");
        Assert.All(jobs.Targets, target =>
        {
            Assert.Equal(5, target.RadiusKm);
            Assert.NotEmpty(scope.English[target.NameKey]);
            Assert.NotEmpty(scope.Russian[target.NameKey]);
        });
    }
}
