using DeepSpaceSaga.Motion;
using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Client.UI.Screens.Dialogue;
using Silk.NET.Input;
using System.Collections.Immutable;
using SkiaSharp;
using DeepSpaceSaga.Engine.Content;

namespace DeepSpaceSaga.Client.Tests;

public sealed class Dock93Tests
{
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
