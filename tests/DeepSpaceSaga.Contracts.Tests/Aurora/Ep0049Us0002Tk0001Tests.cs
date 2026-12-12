using System.Text.Json;
using DeepSpaceSaga.Contracts;

namespace DeepSpaceSaga.Contracts.Tests;

public sealed class Ep0049Us0002Tk0001Tests
{
    [Fact]
    public void OpeningRoundtrip()
    {
        Assert.Null(JsonSerializer.Deserialize<DemoCampaignSnapshot>("{}")!.Aurora);
        foreach (var phase in new[] { "report", "course" })
        {
            var original = new DemoCampaignSnapshot(2, 3) { Aurora = new(phase, "SPC-0002", "captive", 1, 2) };
            string json = JsonSerializer.Serialize(original);
            Assert.DoesNotContain("timer", json, StringComparison.OrdinalIgnoreCase);
            var restored = JsonSerializer.Deserialize<DemoCampaignSnapshot>(json)!;
            Assert.Equal(original.Aurora, restored.Aurora); Assert.Null(restored.Aurora!.FrameId); Assert.False(restored.Aurora.Terminal);
        }
    }
}
