using DeepSpaceSaga.Client.UI.Screens.Ship;
using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Engine;
using SkiaSharp;
using static DeepSpaceSaga.Client.Tests.Demo.DemoEp0037Us0001Tk0001Tests;

namespace DeepSpaceSaga.Client.Tests.Demo;

public sealed class DemoEp0038Us0002Tk0003Tests
{
    internal static SimulationEngine WithPilot(out string id)
    {
        var engine = StartDemo();
        AtDock(engine, Start);
        var save = engine.CaptureSaveState();
        id = ShipViewModel.From(engine.CaptureSnapshot().CarrierOperations).Crew.First(c => c.Role == CrewRole.Pilot).Id;
        var state = save.GameState.DemoCampaign! with
        {
            PilotRankVersion = null,
            PilotRanks = null,
            PilotAwards = [
            new(id, "one", 20, PilotAwardReasons.Victory), new(id, "two", 20, PilotAwardReasons.Victory),
            new(id, "three", 10, PilotAwardReasons.Participation)]
        };
        engine.LoadScenario(save with { GameState = save.GameState with { DemoCampaign = state } }, true);
        return engine;
    }

    private static void Click(ShipScreen screen, int x, int y) =>
        screen.OnMouseDown(ShipLayout.PanelLeft(1920) + x, ShipLayout.PanelTop(1080) + y);

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task ConfirmedSnapshot_RendersOutcome_Or_RejectedCommand_ShowsReason(bool stale)
    {
        using var locale = Localization.UseLocaleForTests("English");
        using var engine = WithPilot(out var pilotId);
        var gate = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        int dispatched = 0;
        async ValueTask<DemoCampaignResponse> Send(DemoCampaignCommand command, CancellationToken cancellation)
        {
            dispatched++;
            await gate.Task;
            var choice = Assert.IsType<ChooseSpecializationCommand>(command);
            Assert.Equal(pilotId, choice.CrewId);
            return engine.ExecuteDemoCampaign(stale ? choice with { ExpectedRevision = choice.ExpectedRevision - 1 } : choice);
        }
        ShipScreen Open() => new(ShipViewModel.From(engine.CaptureSnapshot().CarrierOperations), 0, null,
            campaign: () => engine.CaptureSnapshot().DemoCampaign, service: Send);
        var screen = Open();
        using var bitmap = new SKBitmap(1920, 1080);
        using var canvas = new SKCanvas(bitmap);
        void Display(ShipScreen view)
        {
            view.Render(canvas, 1920, 1080);
            Click(view, 640, 105);
            view.Render(canvas, 1920, 1080);
        }
        Display(screen);
        Assert.Contains("Choose one permanent specialization.", screen.PilotLines);
        Click(screen, 900, 552);
        Click(screen, 900, 591);
        Assert.Equal("Assigning…", screen.PromotionFeedback);
        gate.SetResult();
        await screen.PromotionRequest!;
        screen.Render(canvas, 1920, 1080);
        Assert.Equal(stale ? "The roster changed. Check the pilot card." : "Specialization confirmed.", screen.PromotionFeedback);
        if (!stale) Assert.Contains("Specialization · Gunner", screen.PilotLines);
        screen.OnDeactivated();
        var reopened = Open();
        Display(reopened);
        if (!stale) Click(reopened, 900, 591);
        Assert.Equal(1, dispatched);
    }
}
