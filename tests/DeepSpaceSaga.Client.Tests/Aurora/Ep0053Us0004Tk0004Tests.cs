using DeepSpaceSaga.Client.UI.Screens.Dialogue;
using SkiaSharp;

namespace DeepSpaceSaga.Client.Tests;

public sealed class Ep0053Us0004Tk0004Tests
{
    [Fact]
    public void ArtAcceptance()
    {
        foreach (var name in new[] { "survey", "beacon", "transit" })
        {
            using var picture = SKBitmap.Decode(Path.Combine(TestPaths.ClientOutput, "Scenarios/AuroraV2/Images", name + ".png"));
            Assert.True(picture.Width >= 1280 && picture.Height >= 720);
            foreach (var (w, h) in new[] { (1280, 720), (1920, 1080) })
            {
                var art = DialogueLayout.Illustration(w, h);
                Assert.True(SKRect.Create(w, h).Contains(art));
                Assert.True(art.Right < DialogueLayout.FrameSpeech(w, h).Left);
                Assert.True(art.Bottom < DialogueLayout.Choice(0, w, h).Top);
            }
        }
    }
}
