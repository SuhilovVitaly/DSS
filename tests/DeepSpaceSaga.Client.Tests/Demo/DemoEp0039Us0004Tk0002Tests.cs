using System.Text.Json;
using static DeepSpaceSaga.Client.Tests.Demo.DemoEp0037Us0001Tk0001Tests;
namespace DeepSpaceSaga.Client.Tests.Demo;

public sealed class DemoEp0039Us0004Tk0002Tests
{
    [Fact]
    public void BothBroadcastsHaveAnExplicitDeclineAndExistingJobOwners()
    {
        using var engine = StartDemo();
        var state = engine.CaptureSnapshot().DemoCampaign!;
        var quest = DemoContentProbe.Quest("demo.side");
        Assert.Equal(2, quest.GetProperty("radioCalls").EnumerateObject().Count());
        var route = quest.GetProperty("storyRoutes").GetProperty("freight");
        foreach (var key in new[] { "originStationId", "destinationStationId" }) Assert.Contains(state.Start!.Stations,
            s => s.StationId == route.GetProperty(key).GetString());
        Assert.NotEmpty(state.Rewards!.Bounties!.Orders);
        var items = quest.GetProperty("radioCalls").EnumerateObject()
            .Select(call => DemoContentProbe.Dialogue(call.Value.GetProperty("dialogueId").GetString()!)).ToArray();
        Assert.Equal(2, items.Length);
        foreach (var row in items)
        {
            var choices = row.GetProperty("nodes")[0].GetProperty("choices").EnumerateArray().ToArray();
            Assert.Equal(new[] { "accept", "decline" }, choices.Select(c => c.GetProperty("choiceId").GetString()).ToArray());
            Assert.All(choices, c => Assert.False(c.TryGetProperty("effects", out _)));
        }
    }
}
