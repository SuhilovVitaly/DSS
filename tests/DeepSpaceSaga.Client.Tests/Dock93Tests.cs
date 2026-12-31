using DeepSpaceSaga.Motion;
using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Client.UI.Screens.Dialogue;
using Silk.NET.Input;
using System.Collections.Immutable;
using SkiaSharp;
using DeepSpaceSaga.Engine.Content;
using DeepSpaceSaga.Engine.LocalClient;

namespace DeepSpaceSaga.Client.Tests;

public sealed class Dock93Tests
{
    internal static async Task<AuthoritativeSnapshot> WaitFor(GameSessionHandle handle, Func<AuthoritativeSnapshot, bool> matches)
    {
        using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(15));
        while (true)
        {
            Assert.Null(handle.Failure);
            if (handle.Buffer.Latest?.Snapshot is { } snapshot && matches(snapshot)) return snapshot;
            await Task.Delay(10, timeout.Token);
        }
    }

    [Fact]
    public async Task ReloadDuringApproachReturnsToReadyWithTheSamePermit()
    {
        var root = Directory.CreateTempSubdirectory();
        try
        {
            var game = Alpha5813.Opening(true);
            Assert.True(game.ExecuteDemoCampaign(Alpha6012.Profile(game)).Applied);
            Alpha6012.Arrive(game);
            DockPermit permit;
            AuthoritativeSnapshot before;
            await using (var handle = new GameSessionHandle(new LocalGameSessionConnection(game, root.FullName)))
            {
                before = await WaitFor(handle, s => s.ActiveDialogue?.CurrentNodeId == "permit");
                var screen = new DialogueScreen(handle.Buffer, handle, before.ActiveDialogue!);
                screen.OnKeyDown(Key.Number1);
                await WaitFor(handle, s => s.ActiveDialogue?.Docking != null && !Pending(screen));
                permit = screen.Sight!.Permit;
                screen.OnKeyDown(Key.Space);
                screen.OnKeyDown(Key.D);
                Assert.Single(screen.Sight.Inputs);
                await handle.Connection.SaveAsync("midflight");
                screen.OnDeactivated();
            }
            string file = Path.Combine(root.FullName, SaveSlotNaming.ToFileName("midflight"));
            await using var resumed = new GameSessionHandle(LocalGameSessionConnection.CreateFromSaveFile(Alpha6012.Settings, file));
            var after = await WaitFor(resumed, s => s.ActiveDialogue != null);
            var restored = new DialogueScreen(resumed.Buffer, resumed, after.ActiveDialogue!);
            Assert.Equal(permit, restored.Sight!.Permit);
            Assert.False(restored.Sight.Started);
            Assert.Empty(restored.Sight.Inputs);
            Assert.Equal((before.GameTimeMs, before.PlayerCredits), (after.GameTimeMs, after.PlayerCredits));
            Assert.False(after.Objects.Single(o => o.ObjectId == after.PlayerShipObjectId).IsDocked);
            restored.OnKeyDown(Key.Space);
            Assert.True(restored.Sight.Started);
            Assert.Equal(permit.AngleMilliDeg / 1000d, restored.Sight.Pose.Angle);
            restored.OnDeactivated();
        }
        finally { root.Delete(true); }
    }

    internal static bool Pending(DialogueScreen screen)
    {
        screen.Poll();
        return screen.IsPending;
    }

    [Fact]
    public void ContinueShowsOnePlayableState()
    {
        var pack = ScenarioContent.Load(Path.Combine(TestPaths.ClientOutput, "Scenarios/AuroraV2/scenario.json"), "aurora")!;
        var d = new DialogueState("id", "freeport", "SPC-0002", "p", "permit", 1, false, [], "ask", "operator", "Operator", null, ImmutableDictionary<string, string>.Empty) { Docking = new("a", "s", "SPC-0002", 4, 18, -1, 123456, 2, 0) };
        var buffer = new SnapshotBuffer();
        buffer.Update(new(1, 0, SimulationSpeed.Speed0, [], ActiveDialogue: d));
        var screen = new DialogueScreen(buffer, null, d);
        screen.OnKeyDown(Key.Space);
        screen.Poll();
        Assert.True(screen.Sight!.Started);
        foreach (var lang in new[] { "Russian", "English" })
        {
            using var locale = Localization.UseLocaleForTests(lang, lang == "Russian" ? pack.Russian : pack.English);
            using (var ready = new SKBitmap(1280, 720))
            using (var canvas = new SKCanvas(ready))
            {
                var edge = new DockingView(d.Docking! with { Dock = 1, BusyMask = 24 });
                edge.Draw(canvas, 1280, 720, null, "Marina");
                foreach (int n in new[] { 4, 5 })
                {
                    int x = 640 + (int)edge.Station.Center(n).X;
                    Assert.Equal(new SKColor(0xffc7ccd2), ready.GetPixel(x, 374));
                }
            }
            var restored = new DialogueScreen(buffer, null, d);
            var view = restored.Sight!;
            Assert.Equal(d.Docking, view.Permit);
            Assert.False(view.Started);
            foreach (var (w, h) in new[] { (1366, 768), (1920, 1080), (3440, 1440) })
            {
                using var bmp = new SKBitmap(w, h); using var canvas = new SKCanvas(bmp);
                view.Draw(canvas, w, h, null, "Marina");
                Assert.NotEqual(bmp.GetPixel(0, 0), bmp.GetPixel(w / 2, h / 2));
                view.KeyDown(Key.Space); view.Draw(canvas, w, h, null, "Marina");
            }
        }
        buffer.Update(new(2, 0, SimulationSpeed.Speed0, [], ActiveDialogue: d with { InstanceId = "security", Docking = null }));
        Assert.Equal(UI.Screens.ScreenEvent.CloseDialogue, screen.Poll());
    }
}
