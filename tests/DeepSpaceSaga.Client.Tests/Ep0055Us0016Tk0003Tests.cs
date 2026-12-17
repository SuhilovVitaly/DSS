using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Client.UI.Screens.GameSession;
using static DeepSpaceSaga.Client.UI.Screens.GameSession.GameSessionScreen;
using SkiaSharp;
using DeepSpaceSaga.Client.UI.Screens.GameSession.Controls;
using static DeepSpaceSaga.Client.Tests.Ep0055Us0001Tk0002Tests;

namespace DeepSpaceSaga.Client.Tests;

public sealed class Ep0055Us0016Tk0003Tests
{
    private static void CheckLabels(string lang)
    {
        using var paint = new SKPaint { TextSize = 10 };
        var words = Strings(lang);
        string[] keys = ["Route", "Intercept", "Escort", "MatchVelocity", "Dock", "Left", "Right", "Brake", "Accelerate", "SetSpeed", "SyncSpeed", "SyncHeading", "Rendezvous", "KeepDistance", "OrbitObject", "Follow", "Resume", "Cancel"];
        foreach (var key in keys)
        {
            var label = words["Flight." + key];
            Assert.NotEmpty(label);
            float w = paint.MeasureText(label);
            Assert.InRange(w * CommandsPanel.LabelScale(w, 84), .1f, 76.01f);
        }
    }
    [Fact]
    public void RussianBounds()
    {
        CheckLabels("Russian");
    }

    [Fact]
    public void EnglishBounds()
    {
        CheckLabels("English");
    }

    [Fact]
    public void ConfirmEditCancelHitTests()
    {
        var r = EditorBounds(1280, 16);
        var confirm = EditorAction(r, 0, 2, r.Bottom - 55, 42);
        var cancel = EditorAction(r, 1, 2, r.Bottom - 55, 42);
        Assert.True(confirm.Contains(confirm.MidX, confirm.MidY)); Assert.False(cancel.Contains(confirm.MidX, confirm.MidY));
        Assert.True(cancel.Right < r.Right && confirm.Right < cancel.Left);
        Assert.True(r.Bottom + 74 + 110 <= 612 - 142);
        var strip = SpeedBounds(1280, 612, 460); var card = CardBounds(1280, 612, 450, true);
        Assert.True(card.Bottom < strip.Top && strip.Bottom == 612 && strip.Right == 1272 && card.Right == strip.Right);
    }

    [Fact]
    public void TwoBlocksView()
    {
        foreach (bool lesson in new[] { true, false }) foreach (var p in CommandsPanel.ForLesson(lesson).Take(2))
        {
            var body = SKRect.Create(8, 100, 360, 164);
            var list = Enumerable.Range(0, p.CommandTypeIds.Length).Select(i => CommandsPanel.CommandBounds(body, p, i)).ToList();
            foreach (var a in list)
            {
                Assert.True(body.Contains(a.MidX, a.MidY));
                Assert.Single(list.Where(b => b.Contains(a.MidX, a.MidY))); Assert.True(a.Bottom <= body.Bottom - 36);
            }
        }
    }
}
