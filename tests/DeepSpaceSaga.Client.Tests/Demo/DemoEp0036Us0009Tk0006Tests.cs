using DeepSpaceSaga.Client.UI.Portraits;
using DeepSpaceSaga.Contracts;

namespace DeepSpaceSaga.Client.Tests.Demo;

public sealed class DemoEp0036Us0009Tk0006Tests
{
    private static LootPilotSnapshot Pilot(string suffix = "JFG71U", bool captured = true) =>
        new("battle/drone/" + suffix, "Pilot", "Images/Persons/W4/Portraits/CHR-20261117-011947-" + suffix + ".png", true, null, captured);
    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void SelectedPilotUsesTheirOriginalPortrait(bool captured)
    {
        using var portraits = new PrisonerPortraits(AppContext.BaseDirectory);
        foreach (var suffix in new[] { "JFG71U", "SFGMKX" })
        {
            var pilot = Pilot(suffix, captured);
            using var expected = DeepSpaceSaga.Client.Portraits.Packed.ContentImages.Decode(AppContext.BaseDirectory, pilot.PortraitAssetId!);
            var image = portraits.Get(pilot);
            Assert.NotNull(expected);
            Assert.NotNull(image);
            Assert.Equal(expected.Bytes, image.Bytes);
            Assert.Same(image, portraits.Get(pilot));
        }
    }

    [Theory]
    [InlineData("Images/Persons/missing.png")]
    [InlineData("../foreign.png")]
    [InlineData(null)]
    public void InvalidOrMissingAssetClearsPreviousPortrait(string? asset)
    {
        using var portraits = new PrisonerPortraits(AppContext.BaseDirectory);
        Assert.NotNull(portraits.Get(Pilot()));
        Assert.Null(portraits.Get(Pilot() with { PortraitAssetId = asset }));
    }
}
