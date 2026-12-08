using DeepSpaceSaga.Client.UI.Screens.TacticalBattle;
using SkiaSharp;

namespace DeepSpaceSaga.Client.Tests.TacticalBattle;

[Collection("InterfaceLog")]
public sealed class PilotPortraitCatalogTests
{
    [Fact]
    public void Loads_reference_pilots()
    {
        using var c = PilotPortraitCatalog.Load(AppContext.BaseDirectory);
        foreach (var (id, filename) in new[]
        {
            ("vera", "CHR-20260915-102445-3C5C5D"), ("yun", "CHR-20260915-102448-E2757F"),
            ("marta", "CHR-20260915-104315-4DF131"), ("oleg", "CHR-20260915-102447-5F3DEF")
        })
        {
            Assert.True(c.TryGet(id, out var image));
            using var expected = SKBitmap.Decode(Path.Combine(AppContext.BaseDirectory, "Images", "Persons", "W4", "Portraits", filename + ".png"));
            Assert.NotNull(expected);
            Assert.Equal(expected.Bytes, image.Bytes);
        }
        Assert.True(c.IsFemale("vera"));
        Assert.False(c.TryGet("unknown", out _));
    }
    [Fact]
    public void Missing_or_broken_file_falls_back()
    {
        string root = Path.Combine(Environment.GetEnvironmentVariable("DSS_VALIDATION_ROOT")!, "broken");
        Directory.CreateDirectory(Path.Combine(root, "Data", "UI"));
        using (var c = PilotPortraitCatalog.Load(root)) Assert.False(c.TryGet("vera", out _));
        File.WriteAllText(Path.Combine(root, "Data", "UI", "tactical-battle-pilots.json"), "{");
        using (var c = PilotPortraitCatalog.Load(root)) Assert.False(c.TryGet("vera", out _));
        Directory.Delete(root, true);
    }
}
