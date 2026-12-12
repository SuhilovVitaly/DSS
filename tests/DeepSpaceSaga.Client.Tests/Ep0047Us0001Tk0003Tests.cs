using SkiaSharp;
using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Client.UI.Screens.GameSession;
namespace DeepSpaceSaga.Client.Tests;

public sealed class Ep0047Us0001Tk0003Tests
{
    [Fact]
    public void GlyphTracksCourse()
    {
        var shuttle = new CarrierOperationsSnapshot("player", "ship.rescue-shuttle", "Rescue", 1, 60, 60, false);
        Assert.True(GameSessionScreen.IsRescueMarker(shuttle, "player"));
        Assert.False(GameSessionScreen.IsRescueMarker(shuttle, "other"));
        Assert.False(GameSessionScreen.IsRescueMarker(shuttle with { ShipClassId = "ship.tetrarch" }, "player"));
        foreach (int r in new[] { 5, 20 })
        {
            SKColor[] Frame(int angle)
            {
                using var bitmap = new SKBitmap(64, 64);
                using var c = new SKCanvas(bitmap);
                c.Clear(SKColors.Transparent);
                using var rim = new SKPaint { Color = SKColors.Yellow, Style = SKPaintStyle.Stroke, StrokeWidth = 2 };
                c.DrawCircle(32, 32, 26, rim);
                GameSessionScreen.DrawRescueGlyph(c, 32, 32, angle, r);
                Assert.Equal(SKColors.Yellow, bitmap.GetPixel(58, 32));
                return bitmap.Pixels;
            }
            var north = Frame(0); var east = Frame(90);
            Assert.Equal(north, Frame(0));
            Assert.NotEqual(north, east);
            Assert.True(north[(32 - r) * 64 + 32].Alpha > east[(32 - r) * 64 + 32].Alpha);
            Assert.True(east[32 * 64 + 31 + r].Alpha > north[32 * 64 + 31 + r].Alpha);
        }
    }
}
