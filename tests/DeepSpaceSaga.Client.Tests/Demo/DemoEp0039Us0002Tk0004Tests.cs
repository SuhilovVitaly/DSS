using DeepSpaceSaga.Client.UI.Screens.Contracts;
using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Engine.Dialogue;
using DeepSpaceSaga.Engine.LocalClient;
using SkiaSharp;
using static DeepSpaceSaga.Client.Tests.Demo.DemoEp0037Us0001Tk0001Tests;

namespace DeepSpaceSaga.Client.Tests.Demo;

public sealed class DemoEp0039Us0002Tk0004Tests
{
    [Theory]
    [InlineData("English")]
    [InlineData("Russian")]
    public async Task SealedShipmentAndBothCoursesUsePublishedTermsOnReopen(string language)
    {
        using var locale = Localization.UseLocaleForTests(language);
        using var engine = StartDemo();
        AtDock(engine, Start);
        var save = engine.CaptureSaveState();
        var dialogue = save.GameState.DialogueState ?? new DialogueSaveState(null, DialogueProgressState.Empty, [], 0, 0, null);
        var progress = dialogue.Progress with { Flags = dialogue.Progress.Flags.Add("demo.main.survived-opening-loss") };
        engine.LoadScenario(save with { GameState = save.GameState with { DialogueState = dialogue with { Progress = progress } } }, true);
        Assert.True(engine.ExecuteDemoCampaign(new AcknowledgeIntroCommand("skip", engine.CaptureSnapshot().DemoCampaign!.Revision, true)).Applied);
        var first = engine.CaptureSnapshot().DemoCampaign!;
        Assert.True(engine.ExecuteDemoCampaign(new AcceptStoryJobCommand("first", first.Revision, first.Story!.FirstJob!.OfferId!, CampaignStoryIds.FirstJob)).Applied);
        Execute(engine, Quote(engine, TradeCommandTypes.Buy, Alloy, 3), 1);
        var active = engine.CaptureSaveState();
        var station = active.GameState.SpaceObjects.Single(o => o.ObjectId == Mining);
        engine.LoadScenario(active with
        {
            GameState = active.GameState with
            {
                VoyageState = null,
                SpaceObjects = active.GameState.SpaceObjects.Select(o => o.ObjectId == Ship ?
                    o with { DockedStationObjectId = Mining, PositionX = station.PositionX, PositionY = station.PositionY } : o).ToArray()
            }
        }, true);
        engine.CaptureSnapshot();
        Execute(engine, Quote(engine, TradeCommandTypes.Sell, Alloy, 3), 2);
        await using var connection = new LocalGameSessionConnection(engine);
        await using var handle = new GameSessionHandle(connection);
        await WaitFor(() => handle.DemoCampaign?.Story?.DangerousJob?.OfferId is not null);
        int actions = 0;
        ContractsScreen Open() => new(handle.Buffer, () => handle.DemoCampaign, command =>
        {
            Assert.Equal(CampaignStoryIds.DangerousJob, Assert.IsType<AcceptStoryJobCommand>(command).ObjectiveId);
            actions++;
            return handle.ExecuteDemoCampaignAsync(command);
        });
        using var image = new SKBitmap(1920, 1080);
        using var canvas = new SKCanvas(image);
        var screen = Open();
        screen.Render(canvas, 1920, 1080);
        var job = handle.DemoCampaign!.Story!.DangerousJob!;
        Assert.Equal(job.OfferId, screen.AcceptButtons.First().OfferId);
        Assert.Contains(Localization.Get("Demo.DangerousJob.Brief"), screen.DangerousJobLines);
        Assert.Contains(screen.DangerousJobLines, l => l.Contains(Localization.Get("Demo.Route.Detour")));
        Assert.Contains(screen.DangerousJobLines, l => l.Contains(Localization.Get("Demo.Route.Direct")));
        await screen.TryAcceptOffer(job.OfferId!)!;
        await WaitFor(() => handle.DemoCampaign?.Story?.DangerousJob?.ContractId is not null);
        var next = Open();
        next.Render(canvas, 1920, 1080);
        Assert.Contains(Localization.Get("Demo.DangerousJob.Loaded"), next.DangerousJobLines);
        Assert.Equal(1, actions);
    }

    private static async Task WaitFor(Func<bool> condition)
    {
        var deadline = DateTime.UtcNow.AddSeconds(10);
        while (!condition())
        {
            Assert.True(DateTime.UtcNow < deadline, "Session did not publish the shipment.");
            await Task.Delay(20);
        }
    }
}
