using System.Collections.Immutable;
using DeepSpaceSaga.Client.UI.Screens.Ship;
using DeepSpaceSaga.Contracts;
using Silk.NET.Input;
using SkiaSharp;
using static DeepSpaceSaga.Client.Tests.Demo.DemoEp0037Us0001Tk0001Tests;

namespace DeepSpaceSaga.Client.Tests.Demo;

public sealed class DemoEp0038Us0001Tk0004Tests
{
    [Fact]
    public void ConfirmedSnapshot_RendersOutcome()
    {
        using var locale = Localization.UseLocaleForTests("English");
        using var engine = StartDemo();
        var snapshot = engine.CaptureSnapshot();
        var state = snapshot.DemoCampaign!;
        var xp = state.Progression!.Experience.Select(p => p with
        { TotalXp = 20, EarnedDelta = 20, LastAwardBattleId = "finished", AwardReason = PilotAwardReasons.Victory, NextThreshold = 50 }).ToImmutableArray();
        var screen = new ShipScreen(ShipViewModel.From(snapshot.CarrierOperations), 0, null,
            campaign: () => state with { Progression = state.Progression with { Experience = xp } });
        using var bitmap = new SKBitmap(1920, 1080);
        using var canvas = new SKCanvas(bitmap);
        screen.Render(canvas, 1920, 1080);
        screen.OnMouseDown(ShipLayout.PanelLeft(1920) + 640, ShipLayout.PanelTop(1080) + 105, MouseButton.Left);
        screen.Render(canvas, 1920, 1080);
        Assert.Contains("Last victory: +20 XP", screen.PilotLines);
        Assert.Contains("Next promotion at 50 XP", screen.PilotLines);
        var first = screen.SelectedPilotId;
        screen.OnMouseDown(ShipLayout.PanelLeft(1920) + 950, ShipLayout.PanelTop(1080) + 175, MouseButton.Left);
        screen.Render(canvas, 1920, 1080);
        Assert.NotEqual(first, screen.SelectedPilotId);
        Assert.Equal(state.Revision, engine.CaptureSnapshot().DemoCampaign!.Revision);
    }
}
