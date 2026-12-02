using DeepSpaceSaga.Client.UI.Screens;
using DeepSpaceSaga.Client.UI.Screens.Contracts;
using DeepSpaceSaga.Contracts;
using Silk.NET.Input;
using SkiaSharp;
using static DeepSpaceSaga.Client.Tests.Demo.DemoEp0037Us0001Tk0001Tests;

namespace DeepSpaceSaga.Client.Tests.Demo;

public sealed class DemoEp0040Us0005Tk0002Tests
{
    [Theory]
    [InlineData("English", 1280, 720)]
    [InlineData("Russian", 1024, 768)]
    public void VisibleScaledButtonAcceptsExactlyItsOfferInEitherLocale(string language, int width, int height)
    {
        using var locale = Localization.UseLocaleForTests(language);
        using var engine = StartDemo();
        AtDock(engine, Start);
        var snapshot = engine.CaptureSnapshot().DemoCampaign!;
        var board = snapshot.Transport!.StationJobs!;
        string? clicked = null;
        var screen = new ContractsScreen(campaign: () => snapshot, execute: command =>
        {
            clicked = Assert.IsAssignableFrom<AcceptJobOfferCommand>(command).OfferId;
            return ValueTask.FromResult(engine.ExecuteDemoCampaign(command));
        }, hintsEnabled: true, persistHints: _ => true);
        using var bitmap = new SKBitmap(width, height);
        using var canvas = new SKCanvas(bitmap);
        screen.Render(canvas, width, height);
        var button = screen.AcceptButtons.First(b => StationJobReasons.AcceptBlocker(board, b.OfferId) is null);
        float scale = Math.Min(1, Math.Min(width / 1600f, height / 800f));
        float x = button.Rect.MidX * scale, y = button.Rect.MidY * scale;
        Assert.InRange(x, 0, width);
        Assert.InRange(y, 0, height);
        screen.OnMouseDown(x, y, MouseButton.Left);
        Assert.Equal(button.OfferId, clicked);
        screen.OnKeyDown(Key.End);
        screen.Render(canvas, width, height);
        screen.OnKeyDown(Key.Home);
        screen.Render(canvas, width, height);
        Assert.Equal(ScreenEvent.CloseContracts, screen.OnKeyDown(Key.Escape));
    }
}
