using System.Text.Json;
using DeepSpaceSaga.Contracts;
using static DeepSpaceSaga.Client.Tests.Demo.DemoEp0037Us0001Tk0001Tests;

namespace DeepSpaceSaga.Client.Tests.Demo;

public sealed class DemoEp0039Us0002Tk0002Tests
{
    [Fact]
    public void ReportedMidpointAndDeliveryWindowBelongToConnectedFarTradeRoute()
    {
        using var engine = StartDemo();
        var cluster = engine.CaptureSnapshot().DemoCampaign!.Start!;
        var binding = DemoContentProbe.Quest("demo.main").GetProperty("storyRoutes").GetProperty("dangerous-job");
        Assert.Equal("SPC-0005", binding.GetProperty("originStationId").GetString());
        Assert.Contains(cluster.Stations, s => s.StationId == binding.GetProperty("destinationStationId").GetString());
        Assert.Equal("SPC-0008", binding.GetProperty("destinationStationId").GetString());
        Assert.Equal("cargo", binding.GetProperty("type").GetString());
        Assert.True(binding.GetProperty("publishedCorridorRisk").GetBoolean());
        Assert.Equal(GameCalendar.DayMs, binding.GetProperty("detourGraceGameTimeMs").GetInt64());
        var definition = DemoContentProbe.Dialogue("dialogue.demo-dangerous-job");
        Assert.DoesNotContain("AddCredits", definition.GetRawText());
        Assert.Equal(binding.GetProperty("briefingDialogueId").GetString(), definition.GetProperty("dialogueId").GetString());
    }
}
