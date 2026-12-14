using DeepSpaceSaga.Engine.Content;
using DeepSpaceSaga.Engine.Scenario;

namespace DeepSpaceSaga.Client.Tests;

public sealed class Ep0053Us0018Tk0001Tests
{
    [Fact]
    public void TargetAcceptance()
    {
        var path = Path.Combine(TestPaths.ClientOutput, "Scenarios/AuroraV2/scenario.json");
        var package = ScenarioContent.Load(path, "aurora")!;
        var jobs = AuroraJobsCatalog.Read(package)!;
        var target = Assert.Single(jobs.Targets, t => t.Kind == "base");
        Assert.Equal("AR-BELT", jobs.Base!.BeltId);
        Assert.Equal(target.Id, jobs.Base.TargetId);
        Assert.Equal("AR-BASE", target.Id);
        Assert.Throws<ScenarioException>(() => AuroraJobsCatalog.Read(package with
        {
            Manifest = package.Manifest with { BaseEncounter = package.Manifest.Jobs }
        }));
    }
}
