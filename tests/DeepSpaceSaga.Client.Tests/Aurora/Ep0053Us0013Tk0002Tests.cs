using DeepSpaceSaga.Client.UI.Screens.Station;
using DeepSpaceSaga.Contracts;

namespace DeepSpaceSaga.Client.Tests;

public sealed class Ep0053Us0013Tk0002Tests
{
    [Fact]
    public void ReportAcceptance()
    {
        JobObligation job = new("c", "o", "inspection", "port", "", 1, 0, 300, 0, 100, "active", "normal")
        { Target = new("survey", "point", "target", 10, 100, 5) };
        Assert.True(AuroraShopScreen.CanInspect(job));
        foreach (var blocker in new[] { "distance", "optics", "expired" })
            Assert.False(AuroraShopScreen.CanInspect(job with { Reason = blocker }));
        Assert.False(AuroraShopScreen.CanInspect(job with { Status = "completed" }));
    }
}
