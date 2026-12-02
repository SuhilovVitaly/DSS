using DeepSpaceSaga.Client.UI.Demo;
using DeepSpaceSaga.Client.UI.Screens.Contracts;
using SkiaSharp;
using static DeepSpaceSaga.Client.Tests.Demo.DemoEp0037Us0001Tk0001Tests;

namespace DeepSpaceSaga.Client.Tests.Demo;

public sealed class DemoEp0040Us0001Tk0002Tests
{
    [Theory]
    [InlineData("English")]
    [InlineData("Russian")]
    public void BothLocalesExplainOfferPricesAndWhereToContinue(string language)
    {
        using var locale = Localization.UseLocaleForTests(language);
        using var engine = StartDemo();
        AtDock(engine, Start);
        var campaign = engine.CaptureSnapshot().DemoCampaign!;
        var catalog = CampaignHintCatalog.Read("FirstVoyageGuidance");
        Assert.Equal(8, catalog.Steps.Length);
        foreach (var step in catalog.Steps)
        {
            string line = catalog.Text(step.Trigger, "Mining", 1, 800, "06:00");
            Assert.DoesNotContain("Demo.", line);
            Assert.DoesNotContain("{", line);
        }
        Assert.True(FirstVoyageGuidance.Lines(campaign, true, _ => "Mining").Count() >= 2);
        Assert.Empty(FirstVoyageGuidance.Lines(campaign, false, _ => "Mining"));
        var journal = new ContractsScreen(campaign: () => campaign, hintsEnabled: false);
        using var bitmap = new SKBitmap(1600, 900);
        using var canvas = new SKCanvas(bitmap);
        journal.Render(canvas, 1600, 900);
        Assert.NotEmpty(journal.AcceptButtons);
    }
}
