using DeepSpaceSaga.Client.UI;
using DeepSpaceSaga.Client.UI.Screens;
using DeepSpaceSaga.Client.UI.Screens.GameSession;
using DeepSpaceSaga.Client.UI.Screens.Station;
using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Engine.Content;
using DeepSpaceSaga.Motion;
using Silk.NET.Input;
using SkiaSharp;

namespace DeepSpaceSaga.Client.Tests;

public class Alpha5721
{
    [Fact]
    public async Task NoDebugEntry()
    {
        var factory = new Program.LocalGameSessionFactory();
        await using var handle = new GameSessionHandle(factory.CreateSession(), deferDebugTuningWrites: true);
        Assert.Equal(!PublicDemoProfile.Enabled, SkiaWindow.CanToggleConsole(Key.P, KeyModifiers.Control | KeyModifiers.Alt, false));
        Assert.False(SkiaWindow.CanToggleConsole(Key.P, KeyModifiers.Control | KeyModifiers.Alt, true));
        if (PublicDemoProfile.Enabled)
        {
            await Assert.ThrowsAsync<InvalidOperationException>(() => handle.SendCommandAsync("", "", "DeBuG.skip").AsTask());
            Assert.Equal(ScenarioPointList.Unavailable(), await handle.ListScenarioPointsAsync(default));
        }
        else await handle.SendCommandAsync("", "", "debug.skip");
    }

    [Fact]
    public void AmbushAndBaseRemain()
    {
        string dir = TestPaths.ClientOutput;
        using var engine = EngineContentLoader.CreateEngineFromScenarioFile(Path.Combine(dir, "Settings.json"),
            Path.Combine(dir, "Scenarios/AuroraV2/scenario.json"));
        foreach (string choice in new[] { "enter", "scan", "hail", "report", "launch" })
        {
            var dialogue = engine.CaptureSnapshot().ActiveDialogue!;
            engine.ReceiveDialogueCommand(new(choice, DialogueAction.Choose, dialogue.InstanceId, dialogue.Revision, choice));
        }
        var snap = engine.CaptureSnapshot();
        Assert.True(GameSessionScreen.BattleAvailable(false, false, true, snap.DemoCampaign!.Opening!.Phase));
        var request = SkiaWindow.OpeningBattleRequest(snap.DemoCampaign.Opening, snap.CarrierOperations!)!;
        var started = engine.StartTacticalBattle(request);
        Assert.True(started.Accepted);
        engine.StartTacticalBattle(request);
        Assert.Equal(started.State!.BattleId, engine.GetTacticalBattleState()!.BattleId);

        var job = new JobObligation("id", "offer", "base", "station", "", 1, 0, 700, 1, 99, "active", "elevated")
        { ObjectiveId = "AR-BASE" };
        Assert.True(GameSessionScreen.BattleAvailable(false, AuroraShopScreen.CanLaunch(job), true, null));
        Assert.False(GameSessionScreen.BattleAvailable(false, AuroraShopScreen.CanLaunch(job with { Reason = "distance" }), true, null));
        Assert.False(GameSessionScreen.BattleAvailable(true, true, true, null));
    }

    [Fact]
    public void NoInvisibleHit()
    {
        var map = new GameSessionScreen(new SnapshotBuffer(), new LinearMotionPredictor());
        try
        {
            using var bitmap = new SKBitmap(1280, 720);
            using var canvas = new SKCanvas(bitmap);
            map.Render(canvas, 1280, 720);
            Assert.True(map.TacticalBattleEntryBounds.IsEmpty);
            Assert.NotEqual(ScreenEvent.OpenTacticalBattle, map.OnMouseDown(1150, 690, MouseButton.Left));
            Assert.NotEqual(ScreenEvent.OpenTacticalBattle, map.OnKeyDown(Key.F8));
            map.OnKeyDown(Key.F12);
            if (PublicDemoProfile.Enabled)
            {
                Assert.False(map.DebugPanel.Visible);
                Assert.True(map.LastTempCharacterImageButtonRect.IsEmpty);
            }
        }
        finally { map.OnRemoved(); }
    }
}
