using DeepSpaceSaga.Client.UI;
using DeepSpaceSaga.Client.UI.Screens.GameSession;
using DeepSpaceSaga.Motion;
using SkiaSharp;

namespace DeepSpaceSaga.Client.Tests;

public class Alpha5723
{
    [Fact]
    public void NoDiagnosticCapture()
    {
        var map = new GameSessionScreen(new SnapshotBuffer(), new LinearMotionPredictor());
        try
        {
            using var bitmap = new SKBitmap(1280, 720);
            using var canvas = new SKCanvas(bitmap);
            map.Render(canvas, 1280, 720);
            Assert.False(map.MapViewButtonRects[5].IsEmpty);
            Assert.Equal(PublicDemoProfile.IsAlpha, map.MapViewButtonRects[4].IsEmpty);
            if (PublicDemoProfile.IsAlpha)
            {
                Assert.False(PauseResumeDiagnostics.Enabled);
                Assert.True(map.NavigationSnapshotButton.IsEmpty);
                Assert.Equal(map.MapViewButtonRects[3].Right + 2, map.MapViewButtonRects[5].Left, 2);
            }
        }
        finally { map.OnRemoved(); }
    }
}
