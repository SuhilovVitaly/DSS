using DeepSpaceSaga.Client.UI.Screens.Contracts;
using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Engine.Dialogue;
using SkiaSharp;
using static DeepSpaceSaga.Client.Tests.Demo.DemoEp0037Us0001Tk0001Tests;

namespace DeepSpaceSaga.Client.Tests.Demo;

public sealed class DemoEp0039Us0005Tk0004Tests
{
    [Fact]
    public void JournalTracksConfirmedObjectiveAfterActualBriefingAndReopen()
    {
        using var locale = Localization.UseLocaleForTests("English");
        using var engine = StartDemo();
        var save = engine.CaptureSaveState();
        var dialogue = save.GameState.DialogueState!;
        var progress = dialogue.Progress with { Flags = dialogue.Progress.Flags.Add("demo.main.survived-opening-loss") };
        engine.LoadScenario(save with
        {
            GameState = save.GameState with
            { DemoCampaign = save.GameState.DemoCampaign! with { Opening = null }, DialogueState = dialogue with { ActiveDialogue = null, Progress = progress } }
        }, true);
        var snapshot = engine.CaptureSnapshot();
        Assert.Equal("dialogue.demo-campaign-intro", snapshot.ActiveDialogue?.DialogueDefinitionId);
        ContractsScreen Open() => new(campaign: () => engine.CaptureSnapshot().DemoCampaign);
        var screen = Open();
        using var image = new SKBitmap(1920, 1080);
        using var canvas = new SKCanvas(image);
        screen.Render(canvas, 1920, 1080);
        Assert.Contains("Mari Lefeber", screen.CurrentStoryObjective);
        var command = new AcknowledgeIntroCommand("skip", snapshot.DemoCampaign!.Revision, true);
        Assert.True(engine.ExecuteDemoCampaign(command).Applied);
        var reopened = Open();
        reopened.Render(canvas, 1920, 1080);
        Assert.Contains("sell your own goods", reopened.CurrentStoryObjective);
        Assert.Equal(1, engine.CaptureSaveState().GameState.DemoCampaign!.CommittedCommandHashes.Count(k => k.Key == "skip"));
    }
}
