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
        using var quest = JsonDocument.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Data/Quests/demo-main.json")));
        var binding = quest.RootElement.GetProperty("quests")[0].GetProperty("storyRoutes").GetProperty("first-job");
        Assert.Equal(cluster.StartStationId, binding.GetProperty("originStationId").GetString());
        Assert.Contains(cluster.Stations, s => s.StationId == binding.GetProperty("destinationStationId").GetString());
        Assert.Equal(Alloy, binding.GetProperty("tradeItemId").GetString());
        var script = File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Data/Dialogues/demo-first-job.json"));
        Assert.DoesNotContain("AddCredits", script);
        Assert.Contains(binding.GetProperty("briefingDialogueId").GetString()!, script);
    }
}
