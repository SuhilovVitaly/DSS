using DeepSpaceSaga.Client.UI.Screens.TacticalBattle;
using DeepSpaceSaga.Client.Portraits.Packed;
using SkiaSharp;

namespace DeepSpaceSaga.Client.Tests.TacticalBattle;

[Collection("InterfaceLog")]
public sealed class PilotPortraitCatalogTests
{
    [Fact]
    public void Loads_reference_pilots()
    {
        using var c = PilotPortraitCatalog.Load(AppContext.BaseDirectory);
        foreach (var (id, outfit) in new[]
        {
            ("vera", "Eleanor_Pike/IVORYFLIGHT"), ("yun", "Haruka_Senda/ONYXWING"),
            ("marta", "Milagros_Vidal/IVORYFLIGHT"), ("oleg", "Eleanor_Pike/OXBLOODAEGIS")
        })
        {
            Assert.True(c.TryGet(id, out var image));
            using var expected = ContentImages.Decode(AppContext.BaseDirectory, $"Images/Persons/W10/Whole/{outfit}/portrait/indifference.png")!;
            Assert.NotNull(expected);
            Assert.Equal(expected.Bytes, image.Bytes);
            Assert.Equal(new SKRect(85, 35, 427, 377), PilotPortraitCatalog.SourceRect(image));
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
