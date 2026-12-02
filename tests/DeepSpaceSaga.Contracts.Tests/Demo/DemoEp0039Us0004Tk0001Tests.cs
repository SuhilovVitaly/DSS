using System.Text.Json;
using DeepSpaceSaga.Contracts;

namespace DeepSpaceSaga.Contracts.Tests.Demo;

public sealed class DemoEp0039Us0004Tk0001Tests
{
    [Theory]
    [InlineData(null, false)]
    [InlineData("decline", true)]
    public void RadioChoiceKeepsIdentityWithoutGrantingRewards(string? choice, bool consumed)
    {
        var source = new DemoStorySnapshot
        {
            OptionalEvents = [new("cargo", "radio", "brief", "mining", "industrial",
            300, [new("decline", "skip", "continue")], choice, choice is null ? null : "once", "offer")]
        };
        var result = JsonSerializer.Deserialize<DemoStorySnapshot>(JsonSerializer.Serialize(source));
        var item = Assert.Single(result!.OptionalEvents);
        Assert.Equal(consumed, item.Consumed);
        Assert.Equal("offer", item.BindingId);
        Assert.Equal("continue", Assert.Single(item.Choices).ConsequenceKey);
    }
}
