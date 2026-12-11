using DeepSpaceSaga.Client.UI.Demo;
using DeepSpaceSaga.Contracts;
using static DeepSpaceSaga.Client.Tests.Demo.DemoEp0037Us0001Tk0001Tests;

namespace DeepSpaceSaga.Client.Tests.Demo;

public sealed class DemoEp0040Us0002Tk0001Tests
{
    [Fact]
    public void PortGuidanceUsesTheCurrentShipWithoutChangingResourcesOrClock()
    {
        using var engine = StartDemo();
        AtDock(engine, Start);
        var world = engine.CaptureSnapshot();
        var destination = ThreatGuidance.NearestServicePort(world);
        Assert.Equal(world.Objects.Single(o => o.ObjectId == Start).DisplayName, destination);
        Assert.Null(ThreatGuidance.NearestServicePort(null));
        Assert.Empty(ThreatGuidance.Journal(world.DemoCampaign, world, false));
        engine.LoadScenario(engine.CaptureSaveState(), true);
        var continued = engine.CaptureSnapshot();
        Assert.Equal(destination, ThreatGuidance.NearestServicePort(continued));
        Assert.Equal(world.PlayerCredits, continued.PlayerCredits);
        Assert.Equal(world.DemoCampaign!.Revision, continued.DemoCampaign!.Revision);
    }
}
