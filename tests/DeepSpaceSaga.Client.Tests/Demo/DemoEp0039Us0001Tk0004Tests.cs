using DeepSpaceSaga.Client.UI.Screens.Contracts;
using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Engine.Dialogue;
using SkiaSharp;
using static DeepSpaceSaga.Client.Tests.Demo.DemoEp0037Us0001Tk0001Tests;

namespace DeepSpaceSaga.Client.Tests.Demo;

public sealed class DemoEp0039Us0001Tk0004Tests
{
    [Fact]
    public async Task MarkedPassengerOfferUsesTheRealBoardAndDoesNotResubmitOnReopen()
    {
        using var locale = Localization.UseLocaleForTests("English");
        using var engine = StartDemo();
        AtDock(engine, Start);
        var save = engine.CaptureSaveState();
        var dialogue = save.GameState.DialogueState ?? new DialogueSaveState(null, DialogueProgressState.Empty, [], 0, 0, null);
        var progress = dialogue.Progress with { Flags = dialogue.Progress.Flags.Add("demo.main.survived-opening-loss") };
        engine.LoadScenario(save with { GameState = save.GameState with { DialogueState = dialogue with { Progress = progress } } }, true);
        Assert.True(engine.ExecuteDemoCampaign(new AcknowledgeIntroCommand("skip", engine.CaptureSnapshot().DemoCampaign!.Revision, true)).Applied);
        int actions = 0;
        ContractsScreen Open() => new(campaign: () => engine.CaptureSnapshot().DemoCampaign, execute: command =>
        {
            Assert.IsType<AcceptStoryJobCommand>(command);
            actions++;
            return ValueTask.FromResult(engine.ExecuteDemoCampaign(command));
        });
        var screen = Open();
        using var image = new SKBitmap(1920, 1080);
        using var canvas = new SKCanvas(image);
        screen.Render(canvas, 1920, 1080);
        Assert.Contains("Accept the marked passenger offer at its origin.", screen.FirstJobLines);
        var offer = engine.CaptureSnapshot().DemoCampaign!.Story!.FirstJob!.OfferId!;
        Assert.Equal(offer, screen.AcceptButtons.First().OfferId);
        await screen.TryAcceptOffer(offer)!;
        var reopened = Open();
        reopened.Render(canvas, 1920, 1080);
        Assert.Contains("Passengers are aboard.", reopened.FirstJobLines);
        Assert.Equal(1, actions);
    }
}
