using DeepSpaceSaga.Client.UI.Screens;
using DeepSpaceSaga.Client.UI.Screens.Finance;
using DeepSpaceSaga.Contracts;
using Silk.NET.Input;
using SkiaSharp;
using static DeepSpaceSaga.Client.Tests.Demo.DemoEp0037Us0001Tk0001Tests;

namespace DeepSpaceSaga.Client.Tests.Demo;

public sealed class DemoEp0037Us0002Tk0003Tests
{
    private static void Render(FinanceScreen screen)
    {
        using var bitmap = new SKBitmap(1920, 1080);
        using var canvas = new SKCanvas(bitmap);
        screen.Render(canvas, 1920, 1080);
    }

    [Fact]
    public void ConfirmedSnapshot_RendersOutcome()
    {
        using var locale = Localization.UseLocaleForTests("English");
        using var engine = StartDemo();
        AtDock(engine, Start);
        var buffer = new SnapshotBuffer();
        var world = engine.CaptureSnapshot();
        var result = new VoyageFinanceSnapshot("v", Start, Mining, 0, 4, VoyageFinanceStates.Finalized,
            0, null, true, 20, 3, 1, 2, 0, 0, 0, null, [])
        { Profit = new("v", [new("w", "wages", 32)], -19, 55, 2, 80, true, false) };
        buffer.Update(world with { VoyageFinances = [result] });
        var screen = new FinanceScreen(buffer);
        Render(screen);
        Assert.Contains(screen.VoyageRows, row => row.Label == "Change in cash" && row.Value.Contains("-19"));
        Assert.Contains(screen.VoyageRows, row => row.Label == "Crew wages accrued" && row.Value.Contains("32"));
        Assert.Contains(screen.VoyageRows, row => row.Label == "Cost basis unknown");
    }

    [Fact]
    public void RejectedCommand_ShowsReason()
    {
        using var locale = Localization.UseLocaleForTests("English");
        using var engine = StartDemo();
        AtDock(engine, Start);
        var state = engine.CaptureSnapshot().DemoCampaign!;
        var screen = new FinanceScreen(null, (command, _) => ValueTask.FromResult(engine.ExecuteDemoCampaign(command)),
            () => state with { Revision = state.Revision - 1 });
        screen.OnKeyDown(Key.Right);
        Assert.Contains("changed", screen.EstimateStatus);
        Assert.Equal(state.VoyageReadiness!.SelectedStationId, engine.CaptureSnapshot().DemoCampaign!.VoyageReadiness!.SelectedStationId);
    }

    [Fact]
    public void Reopen_DoesNotResubmit()
    {
        using var locale = Localization.UseLocaleForTests("English");
        using var engine = StartDemo();
        AtDock(engine, Start);
        int count = 0;
        FinanceScreen Open() => new(null, (command, _) =>
        {
            count++;
            return ValueTask.FromResult(engine.ExecuteDemoCampaign(command));
        }, () => engine.CaptureSnapshot().DemoCampaign);
        var original = engine.CaptureSnapshot().DemoCampaign!.VoyageReadiness!.SelectedStationId;
        var screen = Open();
        Render(screen);
        screen.OnMouseDown(FinanceLayout.PanelLeft(1920) + 1400, FinanceLayout.PanelTop(1080) + 160);
        Assert.Contains("updated", screen.EstimateStatus);
        var blocked = engine.CaptureSnapshot().DemoCampaign!.VoyageReadiness!.Routes[0] with
            { CanDepart = false, BlockReason = CommandReasonCodes.InsufficientVoyageFuel };
        Assert.Contains("fuel", screen.EstimateFeedback(blocked), StringComparison.OrdinalIgnoreCase);
        Assert.Contains("updated", screen.EstimateFeedback(blocked));
        Assert.NotEqual(original, engine.CaptureSnapshot().DemoCampaign!.VoyageReadiness!.SelectedStationId);
        Assert.Equal(ScreenEvent.CloseFinance, screen.OnKeyDown(Key.Escape));
        Render(Open());
        Assert.Equal(1, count);
    }
}
