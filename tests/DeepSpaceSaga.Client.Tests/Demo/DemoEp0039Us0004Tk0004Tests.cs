using DeepSpaceSaga.Client.UI.Screens;
using DeepSpaceSaga.Client.UI.Screens.Dialogue;
using DeepSpaceSaga.Client.UI.Screens.GameSession;
using DeepSpaceSaga.Engine.LocalClient;
using DeepSpaceSaga.Motion;
using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Engine.Dialogue;
using SkiaSharp;
using Silk.NET.Input;
using static DeepSpaceSaga.Client.Tests.Demo.DemoEp0037Us0001Tk0001Tests;

namespace DeepSpaceSaga.Client.Tests.Demo;

public sealed class DemoEp0039Us0004Tk0004Tests
{
    [Theory]
    [InlineData("Russian", true)]
    [InlineData("English", false)]
    public async Task MapRadioOpensDialogueAndCommitsThePlayersChoice(string language, bool accept)
    {
        using var locale = Localization.UseLocaleForTests(language);
        using var engine = StartDemo();
        AtDock(engine, Start);
        var save = engine.CaptureSaveState();
        var dialogue = save.GameState.DialogueState ?? new DialogueSaveState(null, DialogueProgressState.Empty, [], 0, 0, null);
        var progress = dialogue.Progress with { Flags = dialogue.Progress.Flags.Add("demo.main.survived-opening-loss") };
        engine.LoadScenario(save with { GameState = save.GameState with { DialogueState = dialogue with { Progress = progress } } }, true);
        Assert.True(engine.ExecuteDemoCampaign(new AcknowledgeIntroCommand("skip", engine.CaptureSnapshot().DemoCampaign!.Revision, true)).Applied);
        var quests = engine.CaptureSnapshot().DemoCampaign!;
        Assert.True(engine.ExecuteDemoCampaign(new AcceptStoryJobCommand("first", quests.Revision, quests.Story!.FirstJob!.OfferId!, CampaignStoryIds.FirstJob)).Applied);
        engine.ReceiveCommand(new("depart", 1, Ship, "MOD-PLAYER-BRIDGE-01", NavigationComputerCommandTypes.Undock, TargetObjectId: Mining));
        engine.CaptureSnapshot();
        await using var connection = new LocalGameSessionConnection(engine);
        await using var handle = new GameSessionHandle(connection);
        await Wait(() => handle.DemoCampaign?.Story?.OptionalEvents.Length == 1 && handle.Buffer.LatestPrediction is not null);
        var map = new GameSessionScreen(handle.Buffer, new LinearMotionPredictor(), handle);
        using var image = new SKBitmap(1600, 900);
        using var canvas = new SKCanvas(image);
        map.Render(canvas, 1600, 900);
        Assert.True(map.RadioBounds.Width > 0);
        Assert.Equal(ScreenEvent.None, map.OnMouseDown(map.RadioBounds.MidX, map.RadioBounds.MidY, MouseButton.Left));
        await Wait(() => handle.Buffer.Latest?.Snapshot.ActiveDialogue is not null);
        var active = handle.Buffer.Latest!.Snapshot.ActiveDialogue!;
        var screen = new DialogueScreen(handle.Buffer, handle, active);
        screen.Render(canvas, 1600, 900);
        var button = DialogueLayout.Choice(accept ? 0 : 1, 1600, 900);
        screen.OnMouseDown(button.MidX, button.MidY, MouseButton.Left);
        await Wait(() => handle.DemoCampaign?.Story?.OptionalEvents.Single().Consumed == true);
        Assert.Equal(accept ? "accept" : "decline", handle.DemoCampaign!.Story!.OptionalEvents.Single().ChosenId);
        await Wait(() => screen.Poll() == ScreenEvent.CloseDialogue);
        screen.OnDeactivated();
    }
    private static async Task Wait(Func<bool> condition)
    {
        var end = DateTime.UtcNow.AddSeconds(10);
        while (!condition()) { Assert.True(DateTime.UtcNow < end, "Radio state did not arrive."); await Task.Delay(20); }
    }
}
