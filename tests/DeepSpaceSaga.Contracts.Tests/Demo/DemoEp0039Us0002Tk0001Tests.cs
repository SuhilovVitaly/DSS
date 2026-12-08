using System.Text.Json;
using DeepSpaceSaga.Contracts;

namespace DeepSpaceSaga.Contracts.Tests.Demo;

public sealed class DemoEp0039Us0002Tk0001Tests
{
    [Theory]
    [InlineData("offer", null)]
    [InlineData("active", "contract-1")]
    public void RestoresBindingAndFrozenTerms(string status, string? contract)
    {
        var source = new DemoStorySnapshot
        {
            DangerousJob = new("demo.main", "origin", "destination", "offer-1",
            contract, status, "direct:destination", "detour:destination", 560, 75000000, "Demo.DangerousJob.Brief")
        };
        var restored = JsonSerializer.Deserialize<DemoStorySnapshot>(JsonSerializer.Serialize(source));
        Assert.Equal(source.DangerousJob, restored!.DangerousJob);
        Assert.Null(new DemoStorySnapshot().DangerousJob);
    }
}
