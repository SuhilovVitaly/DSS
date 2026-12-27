using DeepSpaceSaga.Client.UI;
using DeepSpaceSaga.Client.UI.DebugConsole;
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
    public async Task ConsoleByChannel()
    {
        var factory = new Program.LocalGameSessionFactory();
        await using var handle = new GameSessionHandle(factory.CreateSession(), deferDebugTuningWrites: true);
        bool allowed = PublicDemoProfile.IsAlpha || !PublicDemoProfile.Enabled;
        Assert.Equal(allowed, DebugCommandCatalog.CreateDefault().TryGet("next", out _));
        Assert.Equal(allowed, SkiaWindow.CanToggleConsole(Key.P, KeyModifiers.Control | KeyModifiers.Alt, false));
        Assert.False(SkiaWindow.CanToggleConsole(Key.P, KeyModifiers.Control | KeyModifiers.Alt, true));
        if (!allowed)
        {
            await Assert.ThrowsAsync<InvalidOperationException>(() => handle.SendCommandAsync("", "", "DeBuG.skip").AsTask());
            Assert.Equal(ScenarioPointList.Unavailable(), await handle.ListScenarioPointsAsync(default));
        }
        else await handle.SendCommandAsync("", "", "debug.skip");
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task AlphaPointTransition(bool fight)
    {
        if (PublicDemoProfile.Enabled && !PublicDemoProfile.IsAlpha) return;
        var profile = Directory.CreateTempSubdirectory();
        try
        {
            var factory = new Program.LocalGameSessionFactory(TestPaths.ClientOutput, profile.FullName, alpha: true);
            await using (var fresh = factory.CreateSession())
            {
                Assert.Equal(11, (await fresh.ListScenarioPointsAsync()).Entries.Length);
                await fresh.SaveAsync("control");
            }

            await using var session = new GameSessionHandle(factory.CreateSessionFromSave("control"), true);
            using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(15));
            var token = timeout.Token;
            Assert.Equal(11, (await session.ListScenarioPointsAsync(token)).Entries.Length);
            while (session.Buffer.Latest?.Snapshot.ActiveDialogue == null) await Task.Delay(10, token);
            foreach (string id in new[] { "enter", "scan", "hail", "report", "launch" })
            {
                var dialogue = session.Buffer.Latest!.Snapshot.ActiveDialogue!;
                await session.SendDialogueCommandAsync(new(id, DialogueAction.Choose, dialogue.InstanceId, dialogue.Revision, id), token);
                while (session.Buffer.Latest!.Snapshot.ActiveDialogue is { } current &&
                    current.InstanceId == dialogue.InstanceId && current.Revision == dialogue.Revision)
                    await Task.Delay(10, token);
            }

            if (fight)
            {
                var world = session.Buffer.Latest!.Snapshot;
                var request = SkiaWindow.OpeningBattleRequest(world.DemoCampaign!.Opening!, world.CarrierOperations!)!;
                var started = await session.StartTacticalBattleAsync(request, token);
                Assert.True(started.Accepted);
                var battle = started.State!;
                var kill = new DebugDestroyTacticalUnitRequest("kill", battle.BattleId, battle.Revision, "") { AllEnemies = true };
                var end = await session.DebugDestroyTacticalUnitAsync(kill, token);
                Assert.True(end.Accepted);
                Assert.NotNull(end.State!.Outcome);
                return;
            }

            var result = await session.PrepareScenarioPointAsync(8, token);
            Assert.Null(result.Failure);
            await using var point = result.Prepared!;
            await point.CommitAsync(token);
            await using var candidate = point.Candidate;
            Assert.Equal(8, (await candidate.ListScenarioPointsAsync(token)).LastReached);
            await using var original = factory.CreateSessionFromSave("control");
            Assert.NotEqual(8, (await original.ListScenarioPointsAsync(token)).LastReached);
        }
        finally { profile.Delete(true); }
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
