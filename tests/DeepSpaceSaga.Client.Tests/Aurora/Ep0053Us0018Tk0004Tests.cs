using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Client.UI.Screens.Station;

namespace DeepSpaceSaga.Client.Tests;

public sealed class Ep0053Us0018Tk0004Tests
{
    [Fact]
    public void ShowAcceptance()
    {
        var job = new JobObligation("id", "offer", "base", "station", "", 1, 0, 700, 1, 99, "active", "elevated")
        { ObjectiveId = "AR-BASE" };
        Assert.True(AuroraShopScreen.CanLaunch(job));
        Assert.False(AuroraShopScreen.CanLaunch(job with { Reason = "distance" }));
        Assert.False(AuroraShopScreen.CanLaunch(job with { Status = "failed" }));
        Assert.False(AuroraShopScreen.CanLaunch(job with { ObjectiveId = "AR-WRECKS" }));
    }
}
