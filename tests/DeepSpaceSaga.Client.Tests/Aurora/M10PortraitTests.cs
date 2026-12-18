using DeepSpaceSaga.Client.Portraits.Packed;
using DeepSpaceSaga.Client.UI.Portraits;
using DeepSpaceSaga.Client.UI.Screens.Dialogue;
using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Engine.Content;
using Silk.NET.Input;
using SkiaSharp;

namespace DeepSpaceSaga.Client.Tests;

public sealed class M10PortraitTests
{
    private static readonly string[] People = ["Marek_Havel", "Luca_Bellini", "Owen_Bennett", "Etienne_Morel", "Erik_Solberg"];

    [Fact]
    public void AllMaleFramesDecodeFromTheirOwnArchives()
    {
        string root = TestPaths.ClientOutput;
        var catalog = PackedPortraitCatalog.Load(root, PortraitEdition.M10)!;
        foreach (string person in People)
        foreach (string suit in new[] { "IVORYFLIGHT", "ONYXWING", "OXBLOODAEGIS" })
        {
            var hashes = new HashSet<string>();
            foreach (string emotion in new[] { "indifference", "rage", "fear" })
            {
                string id = $"Images/Persons/M10/Whole/{person}/{suit}/portrait/{emotion}.png";
                Assert.False(File.Exists(Path.Combine(root, id)));
                Assert.True(PackedPortraitCatalog.ContentImageExists(root, id));
                Assert.True(catalog.TryGetFrame(id, out var frame));
                Assert.Equal($"Whole/{person}.zip", frame.Pack);
                Assert.True(hashes.Add(frame.Pixels));
                Assert.Equal(PersonSex.Male, DialoguePortraitComposer.SexFor(id));
                using var bitmap = DialoguePortraitComposer.Compose(id, PersonSex.Male, person, root);
                Assert.NotNull(bitmap);
                Assert.Equal((512, 512), (bitmap.Width, bitmap.Height));
                Assert.Equal(frame.Pixels, W10PortraitCodec.PixelHash(W10PortraitCodec.PixelsOf(bitmap)));
            }
        }
        var original = W10PortraitStore.For(root)!;
        var men = W10PortraitStore.For(root, PortraitEdition.M10)!;
        Assert.Same(original, W10PortraitStore.For(root));
        Assert.Same(men, W10PortraitStore.For(root, PortraitEdition.M10));
        Assert.True(original.Catalog.TryGetFrame(CharacterPortraits.LegacyCaptain, out var previous));
        Assert.True(catalog.TryGetFrame(CharacterPortraits.LegacyCaptain.Replace("/W10/", "/M10/"), out var current));
        Assert.NotEqual(previous.Pixels, current.Pixels);
        Assert.False(original.Contains(current.Id));
        Assert.False(men.Contains(previous.Id));
        Assert.Throws<InvalidDataException>(() => PackedPortraitCatalog.Validate(catalog.Manifest, PortraitEdition.W10));
    }

    [Fact]
    public void ShuttleFormCyclesThroughFiveMenAndExistingWomen()
    {
        var package = ScenarioContent.Load(Path.Combine(TestPaths.ClientOutput, "Scenarios/AuroraV2/scenario.json"), "aurora")!;
        var options = package.Manifest.Lieutenant!;
        Assert.NotEqual(package.Manifest.Assets!["captain"], "shared:" + options.Portraits[0]);
        using var form = new LieutenantForm(options);
        for (int i = 0; i < 3; i++) form.KeyDown(Key.Tab);
        using var locale = Localization.UseLocaleForTests("Russian", package.Russian);
        using var bitmap = new SKBitmap(1280, 720);
        using var canvas = new SKCanvas(bitmap);
        var previews = new HashSet<string>();
        var seen = new HashSet<string>();
        foreach (var path in options.Portraits)
        {
            Assert.Equal(path, form.Validate()!.PortraitId);
            Assert.True(seen.Add(path));
            using var preview = DialoguePortraitComposer.Compose(path, DialoguePortraitComposer.SexFor(path), "preview", TestPaths.ClientOutput);
            Assert.NotNull(preview);
            canvas.Clear(SKColors.Black);
            form.Draw(canvas, bitmap.Width, bitmap.Height, package.Russian["Aurora.shuttle.identity"]);
            using var slot = new SKBitmap(300, 300);
            Assert.True(bitmap.ExtractSubset(slot, SKRectI.Create(200, 165, 300, 300)));
            Assert.True(previews.Add(W10PortraitCodec.PixelHash(W10PortraitCodec.PixelsOf(slot))));
            if (Environment.GetEnvironmentVariable("DSS_COMIC_EVIDENCE") is { } dir)
            {
                using var data = bitmap.Encode(SKEncodedImageFormat.Png, 100);
                File.WriteAllBytes(Path.Combine(dir, $"profile-{seen.Count}.png"), data.ToArray());
            }
            form.KeyDown(Key.Right);
        }
        Assert.Equal(options.Portraits[0], form.Validate()!.PortraitId);
        foreach (string person in People)
            Assert.Contains($"Images/Persons/M11/Whole/{person}/IVORYFLIGHT/portrait/indifference.png", seen);
        foreach (string person in new[] { "Astrid_Lind", "Vera_Lisova", "Ada_Ferrer" })
            Assert.Contains($"Images/Persons/W11/Whole/{person}/IVORYFLIGHT/portrait/indifference.png", seen);
    }
}
