using DeepSpaceSaga.Client.UI.Screens.Tutorial;
using Silk.NET.Input;
using SkiaSharp;

namespace DeepSpaceSaga.Client.Tests;

public class Alpha5815
{
    [Fact]
    public void CaptureHint()
    {
        using var bitmap = new SKBitmap(1280, 720);
        using var canvas = new SKCanvas(bitmap);
        var session = new TutorialSession(TutorialScript.Empty) { HintsEnabled = true };
        foreach (var phase in new[] { "Move", "Fire" })
        {
            session.DrawAmbushAction(canvas, phase, false);
            var box = Assert.Single(session.Bounds, r => !r.IsEmpty);
            SKPoint point = new(box.MidX, box.MidY);
            Assert.True(session.OnMouseDown(point, MouseButton.Left));
            Assert.False(session.OnMouseDown(point, MouseButton.Right));
            session.DrawAmbushAction(canvas, phase, true);
            Assert.False(session.OnMouseDown(point, MouseButton.Left));
        }
    }
}
