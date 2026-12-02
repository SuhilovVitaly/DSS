using System.Text.Json;
using DeepSpaceSaga.Contracts;

namespace DeepSpaceSaga.Contracts.Tests.Demo;

public sealed class DemoEp0039Us0003Tk0001Tests
{
    [Theory]
    [InlineData(CaptainFinaleOutcomes.Victory)]
    [InlineData(CaptainFinaleOutcomes.CarrierLost)]
    public void FinalReportPreservesActualOutcomeAndLosses(string outcome)
    {
        var story = new DemoStorySnapshot { Finale = new(outcome, "battle:rook", 400000, 250, ["pilot"], ["wing"], 2, null) };
        var json = JsonSerializer.Serialize(story);
        var restored = JsonSerializer.Deserialize<DemoStorySnapshot>(json)!.Finale!;
        Assert.Equal(outcome, restored.Outcome);
        Assert.Equal("pilot", Assert.Single(restored.LostCrewIds));
        Assert.Equal("wing", Assert.Single(restored.LostDroneIds));
        Assert.Equal(250, restored.EarnedTokens);
        Assert.Null(restored.FinalRewardReceipt);
    }
}
