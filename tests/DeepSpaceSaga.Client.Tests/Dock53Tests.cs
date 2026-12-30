using DeepSpaceSaga.Motion;
using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Client.UI.Screens.Dialogue;
using Silk.NET.Input;
using DeepSpaceSaga.Engine.Content;
using SkiaSharp;
using static DeepSpaceSaga.Client.UI.Screens.Dialogue.DockingView;

namespace DeepSpaceSaga.Client.Tests;

public sealed class Dock53Tests
{
    [Theory]
    [InlineData("Russian")]
    [InlineData("English")]
    public void LocalizedLabelsStayVisibleInTheirOwnPanels(string language)
    {
        var pack = ScenarioContent.Load(Path.Combine(TestPaths.ClientOutput, "Scenarios/AuroraV2/scenario.json"), "aurora")!;
        using var locale = Localization.UseLocaleForTests(language, language == "Russian" ? pack.Russian : pack.English);
        foreach (var (w, h) in new[] { (1366, 768), (1920, 1080), (3440, 1440) })
        {
            var view = new DockingView(new("a", "s", "p", 4, 18, 1, 10000, 2, 0));
            view.KeyDown(Key.Space);
            view.Record(new(0, "c"));
            view.Record(new(0, "stop"));
            using var actual = new SKBitmap(w, h);
            using var canvas = new SKCanvas(actual);
            view.Draw(canvas, w, h, null, "Marina");
            float scale = Math.Min(w / 1280f, h / 720f);
            var panels = new List<SKRect>();
            using var expected = new SKBitmap(w, h);
            using var reference = new SKCanvas(expected);
            reference.Translate(w / 2f, h / 2f);
            reference.Scale(scale);
            void Check(float x, float y, string text, float size, SKColor color, float width)
            {
                var box = SKRect.Create(w / 2f + (x - width / 2) * scale, h / 2f + (y - .8f * size) * scale,
                    width * scale, 1.6f * size * scale);
                Assert.True(SKRect.Create(w, h).Contains(box), text);
                Assert.DoesNotContain(panels, other => other.IntersectsWith(box));
                panels.Add(box);
                // Compare solid glyph pixels with the same label drawn without any other HUD layers.
                Label(reference, x, y, text, size, color, width);
                int ink = 0, visible = 0;
                for (int j = (int)box.Top; j < box.Bottom; j++)
                    for (int i = (int)box.Left; i < box.Right; i++)
                        if (expected.GetPixel(i, j) == color)
                        {
                            // Allow subpixel antialiasing after the reticle's rotations.
                            var pixel = actual.GetPixel(i, j);
                            if (Math.Abs(color.Red - pixel.Red) <= 32 && Math.Abs(color.Green - pixel.Green) <= 32 &&
                                Math.Abs(color.Blue - pixel.Blue) <= 32) visible++;
                            ink++;
                        }
                Assert.True(ink > 5 && visible >= ink * .98, $"{language} {w}×{h} {text} {visible}/{ink}");
            }
            Check(0, -288, T("assigned").Replace("{dock}", "04"), 23, Mint, 344);
            Check(0, -331, T("matched"), 18, Mint, 260);
            Check(0, 240, T("eta") + "  —", 19, SKColors.White, 310);
            Check(0, 276, T("limit").Replace("{limit}", "0.65"), 18, Mint, 310);
            Check(-495, 205, "H · " + T("help") + "  ●", 18, Mint, 230);
            Check(-286, 205, T("menu"), 17, SKColors.White, 157);
            Check(-357, 265, "Marina", 17, Gold, 340);
            Check(-357, 303, T("turn").Replace("{key}", "E"), 19, Mint, 340);
            Check(450, 122, T("exit"), 22, Gold, 328);
            foreach (var button in DockControls.Buttons)
                Check(button.X, button.Y, button.Action == "c" ? T("unspin") :
                    button.Text == button.Action ? T(button.Text) : button.Text, 21, Mint, button.Width);
        }
    }

    [Fact]
    public void HelpToggleNeverStopsFlight()
    {
        var permit = new DockPermit("a", "s", "p", 4, 18, 1, 10000, 2, 0);
        var a = new DockingView(permit); var b = new DockingView(permit);
        foreach (var v in new[] { a, b })
        {
            v.KeyDown(Key.Space); v.Record(new(0, "d"));
            if (v == a) v.KeyDown(Key.H);
            v.Update(4000);
        }
        Assert.False(a.Help); Assert.True(b.Help);
        Assert.Equal(a.Pose, b.Pose); Assert.Equal(a.Inputs, b.Inputs);
        foreach (var (w, h) in new[] { (1366, 768), (1920, 1080), (3440, 1440) })
        {
            var corner = DockingView.Point(w, h, w, h);
            Assert.True(corner.X >= 639 && corner.Y >= 359);
            foreach (var button in DockControls.Buttons)
            {
                Assert.InRange(button.X - button.Width / 2, 200, corner.X);
                Assert.InRange(button.Y + 18, 0, corner.Y);
                Assert.DoesNotContain(DockControls.Buttons, other => other != button && Math.Abs(button.X - other.X) < (button.Width + other.Width) / 2 && Math.Abs(button.Y - other.Y) < 36);
            }
        }
    }
}
