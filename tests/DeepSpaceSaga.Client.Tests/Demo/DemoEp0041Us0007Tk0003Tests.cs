using static DeepSpaceSaga.Client.Tests.Demo.DemoEp0041Us0007Tk0002Tests;
namespace DeepSpaceSaga.Client.Tests.Demo;

public sealed class DemoEp0041Us0007Tk0003Tests
{
    [Fact]
    public void CombatAndRewardEffectsAreDistinctAndWithinHeadroom()
    {
        var hashes = new[] { "battle-fire", "battle-hit", "drone-destroyed", "reward-paid" }
            .Select(id => Convert.ToHexString(CheckWav(id))).ToArray();
        Assert.Equal(4, hashes.Distinct().Count());
    }
}
