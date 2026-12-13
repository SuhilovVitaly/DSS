using System.Text.Json;
using DeepSpaceSaga.Contracts;
using static DeepSpaceSaga.Client.Tests.Demo.DemoEp0037Us0001Tk0001Tests;

namespace DeepSpaceSaga.Client.Tests.Demo;

public sealed class DemoEp0039Us0001Tk0002Tests
{
    [Fact]
    public void RouteUsesActualPassengerMarketAndNoDialoguePayment()
    {
        using var engine = StartDemo();
        var cluster = engine.CaptureSnapshot().DemoCampaign!.Start!;
        var binding = DemoContentProbe.Quest("demo.main").GetProperty("storyRoutes").GetProperty("first-job");
        Assert.Equal(cluster.StartStationId, binding.GetProperty("originStationId").GetString());
        Assert.Contains(cluster.Stations, s => s.StationId == binding.GetProperty("destinationStationId").GetString());
        Assert.Equal(Alloy, binding.GetProperty("tradeItemId").GetString());
        var definition = DemoContentProbe.Dialogue("dialogue.demo-first-job");
        Assert.DoesNotContain("AddCredits", definition.GetRawText());
        Assert.Equal(binding.GetProperty("briefingDialogueId").GetString(), definition.GetProperty("dialogueId").GetString());
    }
}
