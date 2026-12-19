using DeepSpaceSaga.Client.Portraits.Packed;
using DeepSpaceSaga.Client.UI.Portraits;
using DeepSpaceSaga.Client.UI.Screens.Dialogue;
using DeepSpaceSaga.Contracts;
using SkiaSharp;

namespace DeepSpaceSaga.Client.Tests;

public sealed class Crew11Tests
{
    [Theory]
    [InlineData(PortraitEdition.W11, PersonSex.Female)]
    [InlineData(PortraitEdition.M11, PersonSex.Male)]
    public void EveryDialogueFrameIsTheExactMasterCrop(PortraitEdition edition, PersonSex sex)
    {
        string root = TestPaths.ClientOutput;
        var catalog = PackedPortraitCatalog.Load(root, edition)!;
        Assert.NotEmpty(catalog.Frames);
        foreach (var pack in catalog.Manifest.Packs)
        {
            var portraits = catalog.Frames.Where(f => f.Pack == pack.File && f.Id.Contains("/portrait/")).ToArray();
            Assert.Equal(9, portraits.Length);
            Assert.Equal(18, catalog.Frames.Count(f => f.Pack == pack.File));
            Assert.Equal(9, portraits.Select(f => f.Pixels).Distinct().Count());
            foreach (var frame in portraits)
            {
                string full = frame.Id.Replace("/portrait/", "/full/");
                Assert.False(File.Exists(Path.Combine(root, frame.Id)));
                Assert.Equal(sex, DialoguePortraitComposer.SexFor(frame.Id, sex == PersonSex.Male ? PersonSex.Female : PersonSex.Male));
                using var source = ContentImages.Decode(root, full);
                using var portrait = DialoguePortraitComposer.Compose(frame.Id, sex, "crew", root);
                Assert.NotNull(source);
                Assert.NotNull(portrait);
                Assert.Equal((1024, 2048), (source.Width, source.Height));
                Assert.Equal((512, 512), (portrait.Width, portrait.Height));
                for (int y = 0; y < 512; y++)
                    Assert.True(source.GetPixelSpan().Slice((247 + y) * source.RowBytes + 241 * 4, 2048)
                        .SequenceEqual(portrait.GetPixelSpan().Slice(y * portrait.RowBytes, 2048)), frame.Id);
            }
        }
    }

    [Theory]
    [InlineData(1280, 720)]
    [InlineData(1920, 1080)]
    [InlineData(3440, 1440)]
    public void BothActorsAppearInComicDialogue(int w, int h)
    {
        string root = TestPaths.ClientOutput;
        using var background = SKBitmap.Decode(Path.Combine(root, "Scenarios/AuroraV2/Images/interrogation-room.png"));
        using var vera = DialoguePortraitComposer.Compose("Images/Persons/W11/Whole/Vera_Lisova/IVORYFLIGHT/portrait/indifference.png", PersonSex.Female, "vera", root);
        using var marek = DialoguePortraitComposer.Compose("Images/Persons/M11/Whole/Marek_Havel/IVORYFLIGHT/portrait/indifference.png", PersonSex.Male, "captain", root);
        Assert.NotNull(vera);
        Assert.NotNull(marek);
        Assert.NotNull(background);
        using var bitmap = new SKBitmap(w, h);
        using var canvas = new SKCanvas(bitmap);
        byte[] Render(SKBitmap? left, SKBitmap? right)
        {
            canvas.Clear(SKColors.Black);
            ComicPanel.Draw(canvas, w, h, "duo", background, new(left, "Вера Лисова", "Officer"),
                new(right, "Марек Гавел", "Captain"), "Капитан, экипаж на борту.", 0,
                [new("1. Продолжить")], backgroundId: "asset:cell");
            return bitmap.GetPixelSpan().ToArray();
        }
        var leftOnly = Render(vera, null);
        var rightOnly = Render(null, marek);
        var both = Render(vera, marek);
        int changedLeft = 0, changedRight = 0;
        for (int i = 0; i < both.Length; i += 4)
        {
            if (i % bitmap.RowBytes < w * 2 && both[i] != rightOnly[i]) changedLeft++;
            if (i % bitmap.RowBytes >= w * 2 && both[i] != leftOnly[i]) changedRight++;
        }
        Assert.True(changedLeft > 10000 && changedRight > 10000);
        if (Environment.GetEnvironmentVariable("DSS_VALIDATION_ROOT") is { } output)
        {
            using var data = bitmap.Encode(SKEncodedImageFormat.Png, 100);
            File.WriteAllBytes(Path.Combine(output, $"crew11-{w}.png"), data.ToArray());
        }
    }
}
