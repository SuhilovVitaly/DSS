using DeepSpaceSaga.Client.UI.Demo;
using DeepSpaceSaga.Client.UI.Screens;
using DeepSpaceSaga.Client.UI.Screens.Contracts;
using DeepSpaceSaga.Client.UI.Screens.TacticalBattle;
using DeepSpaceSaga.Contracts;
using Silk.NET.Input;
using SkiaSharp;
using static DeepSpaceSaga.Client.Tests.Demo.DemoEp0037Us0001Tk0001Tests;
namespace DeepSpaceSaga.Client.Tests.Demo;

public sealed class DemoEp0039Us0003Tk0004Tests
{
    [Theory]
    [InlineData("Russian", true)]
    [InlineData("English", false)]
    public void ScaledTerminalScreenReportsOutcomeAndExitsToMenu(string language, bool victory)
    {
        using var locale = Localization.UseLocaleForTests(language);
        string outcome = victory ? CaptainFinaleOutcomes.Victory : CaptainFinaleOutcomes.CarrierLost;
        var report = new DemoFinaleSnapshot(outcome, "battle", 100000, 1234, ["a"], ["b"], victory ? 3 : 2,
            victory ? "receipt" : null, CaptainFinalePresentation.OutcomeKey(outcome), victory ? 1000 : 0);
        var screen = new CampaignFinaleScreen(report);
        using var image = new SKBitmap(540, 350);
        using var canvas = new SKCanvas(image);
        screen.Render(canvas, 540, 350);
        Assert.Contains(CaptainFinalePresentation.Rows(report), s => s.Contains("1234"));
        Assert.Equal(victory ? 5 : 4, CaptainFinalePresentation.Rows(report).Count());
        Assert.Equal(ScreenEvent.MainMenu, screen.OnKeyDown(Key.Enter));
        Assert.Equal(ScreenEvent.MainMenu, screen.OnMouseDown(screen.MenuBounds.MidX, screen.MenuBounds.MidY, MouseButton.Left));
    }

    [Fact]
    public async Task ReadinessSignalRejectsDoubleInputAndShowsConfirmedReceipt()
    {
        using var engine = StartDemo();
        var snapshot = engine.CaptureSnapshot().DemoCampaign!;
        var captain = new CaptainChallengeSnapshot("rook", Mining, "tancred", 10, "Demo.Captain.Brief", false, null);
        snapshot = snapshot with { Story = new() { Captain = captain } };
        var pending = new TaskCompletionSource<DemoCampaignResponse>();
        int calls = 0;
        var screen = new ContractsScreen(campaign: () => snapshot, execute: command =>
        {
            calls++;
            Assert.IsType<ChallengeCaptainCommand>(command);
            return new(pending.Task);
        });
        var first = screen.SignalCaptainAsync();
        await screen.SignalCaptainAsync();
        Assert.Equal(1, calls);
        Assert.True(screen.IsAcceptPending);
        pending.SetResult(new("signal", true, null, snapshot.Revision + 1));
        await first;
        Assert.False(screen.IsAcceptPending);
        Assert.Equal(Localization.Get("Demo.Captain.SignalSent"), screen.JobsFeedback);
    }
}
