using DeepSpaceSaga.Client.UI.Screens.Station;
using DeepSpaceSaga.Contracts;

namespace DeepSpaceSaga.Client.Tests;

public sealed class Ep0053Us0011Tk0004Tests
{
    [Fact]
    public void MarkersAcceptance()
    {
        JobOffer offer = new("id", "base", "SPC-0002", "", 1, 0, 40, 10, 0, 10, "elevated", 50, new(40, 0, 0, 1000, 1000));
        StationJobsSnapshot board = new([offer], [], 0, "SPC-0002", [new("id", "wing")]);
        Assert.False(AuroraShopScreen.Acceptable(offer, board));
        Assert.False(AuroraShopScreen.Acceptable(offer, board with { Availability = [] }));
        Assert.True(AuroraShopScreen.Acceptable(offer, board with { Availability = [new("id", null)] }));
    }
}
