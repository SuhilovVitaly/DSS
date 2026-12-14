using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Client.UI.Screens.Station;

namespace DeepSpaceSaga.Client.Tests;

public sealed class Ep0053Us0019Tk0003Tests
{
    [Fact]
    public void EndAcceptance()
    {
        var scan = new WreckScan("17b", "platform-1", "distance", RadiusKm: 10);
        Assert.Null(AuroraShopScreen.ScanCommand(scan, 4));
        var command = AuroraShopScreen.ScanCommand(scan with { Blocker = null }, 5);
        Assert.Equal("platform-1", command!.ModuleId);
        Assert.Equal(5, command.ExpectedRevision);
        Assert.Null(AuroraShopScreen.ScanCommand(scan with { Blocker = null, ChapterComplete = true, FieldId = "field" }, 6));
    }
}
