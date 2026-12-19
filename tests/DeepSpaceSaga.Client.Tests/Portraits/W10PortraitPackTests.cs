using System.IO.Compression;
using DeepSpaceSaga.Client.Portraits.Packed;
using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Engine.Content;
using DeepSpaceSaga.Engine.Scenario;
using SkiaSharp;

namespace DeepSpaceSaga.Client.Tests.Portraits;

/// <summary>EP-0046: lossless per-character W10 bust packs, their reader and the shipped set.</summary>
[Collection("InterfaceLog")]
public sealed class W10PortraitPackTests : IDisposable
{
    private const int Width = 64, Height = 48;
    private const string Prefix = "Images/Persons/W10/";
    private readonly string _root = Path.Combine(
        Environment.GetEnvironmentVariable("DSS_VALIDATION_ROOT") ?? Path.GetTempPath(), "ep-0046-" + Guid.NewGuid().ToString("N"));

    public void Dispose()
    {
        if (Directory.Exists(_root)) Directory.Delete(_root, true);
    }

    [Theory]
    [InlineData(PortraitEdition.W11)]
    [InlineData(PortraitEdition.M11)]
    public void RegisteredMastersProduceBothViewsAndRejectIncompleteUpdates(PortraitEdition edition)
    {
        string source = Path.Combine(_root, "library");
        string content = Path.Combine(_root, "release");
        string full = Path.Combine(source, edition.ToString(), "Whole", "Pilot", "Flight", "full");
        Directory.CreateDirectory(full);
        using var bitmap = new SKBitmap(1024, 2048);
        bitmap.Erase(SKColors.Transparent);
        foreach (var (name, color) in new[] { ("indifference", SKColors.Red), ("fear", SKColors.Blue), ("rage", SKColors.Green) })
        {
            bitmap.SetPixel(241, 247, color);
            bitmap.SetPixel(752, 758, color);
            bitmap.SetPixel(511, 1800, SKColors.White);
            using var png = bitmap.Encode(SKEncodedImageFormat.Png, 100);
            File.WriteAllBytes(Path.Combine(full, name + ".png"), png.ToArray());
        }
        var report = W10PortraitPackBuilder.Build(source, content, edition: edition);
        Assert.Equal(6, report.Frames);
        Assert.Equal(0, report.Mismatches);
        string path = PackedPortraitCatalog.ManifestPath(content, edition);
        byte[] original = File.ReadAllBytes(path);
        string id = $"Images/Persons/{edition}/Whole/Pilot/Flight/portrait/fear.png";
        using var crop = ContentImages.Decode(content, id);
        Assert.NotNull(crop);
        Assert.Equal(SKColors.Blue, crop.GetPixel(0, 0));
        Assert.Equal(SKColors.Blue, crop.GetPixel(511, 511));
        using var master = ContentImages.Decode(content, id.Replace("/portrait/", "/full/"));
        Assert.NotNull(master);
        Assert.Equal(SKColors.White, master.GetPixel(511, 1800));
        File.Delete(Path.Combine(full, "rage.png"));
        Assert.Throws<InvalidDataException>(() => W10PortraitPackBuilder.Build(source, content, edition: edition));
        Assert.Equal(original, File.ReadAllBytes(path));
    }

    [Fact]
    public void Pack_restores_every_frame_exactly_and_picks_the_smaller_encoding()
    {
        string source = CreateSource();
        string content = Path.Combine(_root, "content");
        var report = W10PortraitPackBuilder.Build(source, content);

        var catalog = PackedPortraitCatalog.Load(content)!;
        var frames = catalog.Frames.ToDictionary(f => f.Id);
        Assert.Equal(9, report.Frames);
        Assert.Equal(0, report.Mismatches);
        Assert.Equal(["Main/Test_Main.zip", "Whole/Test_Whole.zip"], catalog.Manifest.Packs.Select(p => p.File));
        // Only portrait folders are packed: poses and other files of the artist library stay outside.
        Assert.DoesNotContain(frames.Keys, id => id.Contains("/standing/", StringComparison.Ordinal));

        string costume = Prefix + "Whole/Test_Whole/ALPHA/portrait/";
        Assert.Equal(PackedPortraitCatalog.FullKind, frames[costume + "indifference.png"].Kind);
        Assert.Equal(PackedPortraitCatalog.DiffKind, frames[costume + "fear.png"].Kind);   // corner and edge changes
        Assert.Equal(PackedPortraitCatalog.DiffKind, frames[costume + "rage.png"].Kind);   // erased pixels
        Assert.Equal(PackedPortraitCatalog.DiffKind, frames[costume + "pain.png"].Kind);   // unchanged frame
        Assert.Equal(PackedPortraitCatalog.FullKind, frames[costume + "joy.png"].Kind);    // full frame smaller than its diff
        Assert.Equal(costume + "indifference.png", frames[costume + "fear.png"].Base);
        // A costume without a neutral frame keeps self-contained frames.
        Assert.Equal(PackedPortraitCatalog.FullKind, frames[Prefix + "Whole/Test_Whole/NOBASE/portrait/fear.png"].Kind);
        Assert.True(report.DiffsWithErase >= 1);
        Assert.True(report.HybridZipBytes < report.FullWebpZipBytes);

        // Every ID in a shuffled order matches the decoded PNG byte for byte, BGRA8888 premultiplied.
        var ids = frames.Keys.ToArray();
        new Random(7).Shuffle(ids);
        foreach (string id in ids)
        {
            using var expected = SKBitmap.Decode(Path.Combine(source, id[("Images/Persons/").Length..]));
            using var actual = ContentImages.Decode(content, id);
            Assert.NotNull(actual);
            Assert.Equal(SKColorType.Bgra8888, actual!.ColorType);
            Assert.Equal(SKAlphaType.Premul, actual.AlphaType);
            Assert.Equal(W10PortraitCodec.PixelsOf(expected), W10PortraitCodec.PixelsOf(actual));
        }
    }

    [Fact]
    public void Repacking_the_same_inputs_reproduces_identical_bytes()
    {
        string source = CreateSource();
        W10PortraitPackBuilder.Build(source, Path.Combine(_root, "a"));
        W10PortraitPackBuilder.Build(source, Path.Combine(_root, "b"));
        string a = Path.Combine(_root, "a", PackedPortraitCatalog.Folder), b = Path.Combine(_root, "b", PackedPortraitCatalog.Folder);
        var files = Directory.EnumerateFiles(a, "*", SearchOption.AllDirectories).Select(f => Path.GetRelativePath(a, f)).Order().ToArray();
        Assert.Equal(files, Directory.EnumerateFiles(b, "*", SearchOption.AllDirectories).Select(f => Path.GetRelativePath(b, f)).Order());
        Assert.All(files, f => Assert.Equal(File.ReadAllBytes(Path.Combine(a, f)), File.ReadAllBytes(Path.Combine(b, f))));
        Assert.Contains(W10PortraitPackBuilder.PinFile, files);
    }

    [Fact]
    public void Repacking_follows_added_changed_and_removed_frames()
    {
        string source = CreateSource();
        string content = Path.Combine(_root, "content");
        W10PortraitPackBuilder.Build(source, content);
        string costume = Path.Combine(source, "W10", "Whole", "Test_Whole", "ALPHA", "portrait");
        File.Delete(Path.Combine(costume, "joy.png"));
        WritePng(Path.Combine(costume, "fear.png"), (x, y) => Neutral(x, y).WithRed(7));
        WritePng(Path.Combine(costume, "surprise.png"), (x, y) => x < 10 ? new SKColor(1, 2, 3, 200) : Neutral(x, y));
        Directory.Delete(Path.Combine(source, "W10", "Main"), true);

        W10PortraitPackBuilder.Build(source, content);

        var catalog = PackedPortraitCatalog.Load(content)!;
        Assert.False(catalog.TryGetFrame(Prefix + "Whole/Test_Whole/ALPHA/portrait/joy.png", out _));
        Assert.True(catalog.TryGetFrame(Prefix + "Whole/Test_Whole/ALPHA/portrait/surprise.png", out _));
        Assert.Equal(["Whole/Test_Whole.zip"], catalog.Manifest.Packs.Select(p => p.File));
        Assert.False(File.Exists(Path.Combine(content, PackedPortraitCatalog.Folder, "Main", "Test_Main.zip")));
        foreach (string name in new[] { "fear.png", "surprise.png" })
        {
            using var expected = SKBitmap.Decode(Path.Combine(costume, name));
            using var actual = ContentImages.Decode(content, Prefix + "Whole/Test_Whole/ALPHA/portrait/" + name);
            Assert.Equal(W10PortraitCodec.PixelsOf(expected), W10PortraitCodec.PixelsOf(actual!));
        }
    }

    [Fact]
    public void Unreadable_source_stops_packing_and_keeps_the_previous_set()
    {
        string source = CreateSource();
        string content = Path.Combine(_root, "content");
        W10PortraitPackBuilder.Build(source, content);
        string manifest = PackedPortraitCatalog.ManifestPath(content);
        byte[] before = File.ReadAllBytes(manifest);

        string broken = Path.Combine(source, "W10", "Whole", "Test_Whole", "ALPHA", "portrait", "broken.png");
        File.WriteAllText(broken, "not a png");
        var error = Assert.Throws<InvalidDataException>(() => W10PortraitPackBuilder.Build(source, content));
        Assert.Contains("broken.png", error.Message);
        Assert.Equal(before, File.ReadAllBytes(manifest));

        File.Delete(broken);
        File.WriteAllBytes(Path.Combine(source, "W10", "Whole", "Test_Whole", "ALPHA", "portrait", "two words.png"), File.ReadAllBytes(
            Path.Combine(source, "W10", "Whole", "Test_Whole", "ALPHA", "portrait", "fear.png")));
        Assert.Throws<InvalidDataException>(() => W10PortraitPackBuilder.Build(source, content));
        Assert.Equal(before, File.ReadAllBytes(manifest));
    }

    [Fact]
    public void Reader_reads_only_addressed_entries_and_bounds_its_base_cache()
    {
        string content = Path.Combine(_root, "content");
        W10PortraitPackBuilder.Build(CreateSource(), content);
        var store = new W10PortraitStore(PackedPortraitCatalog.Load(content)!, baseCacheCapacity: 1);
        string costume = Prefix + "Whole/Test_Whole/ALPHA/portrait/";

        using (store.Decode(costume + "fear.png")) Assert.Equal(2, store.EntryReads);        // diff + uncached base
        using (store.Decode(costume + "rage.png")) Assert.Equal(3, store.EntryReads);        // diff only, base cached
        using (store.Decode(costume + "indifference.png")) Assert.Equal(3, store.EntryReads); // cached base copy

        // The handed-out bitmap is a copy: changing it never alters the cached base.
        using (var first = store.Decode(costume + "indifference.png"))
            first.Erase(SKColors.Red);
        using (var again = store.Decode(costume + "indifference.png"))
        using (var expected = ContentImages.Decode(content, costume + "indifference.png"))
            Assert.Equal(W10PortraitCodec.PixelsOf(expected!), W10PortraitCodec.PixelsOf(again));

        using (store.Decode(Prefix + "Whole/Test_Whole/NOBASE/portrait/fear.png")) { }
        using (store.Decode(Prefix + "Main/Test_Main/BETA/portrait/indifference.png")) { }
        Assert.Equal(1, store.CachedBases);
    }

    [Fact]
    public void Damaged_entries_and_unknown_IDs_never_show_another_face()
    {
        string content = Path.Combine(_root, "content");
        W10PortraitPackBuilder.Build(CreateSource(), content);
        string costume = Prefix + "Whole/Test_Whole/ALPHA/portrait/";
        string pack = Path.Combine(content, PackedPortraitCatalog.Folder, "Whole", "Test_Whole.zip");

        byte[] payload;
        using (var zip = ZipFile.OpenRead(pack))
        using (var stream = zip.GetEntry(costume + "fear.png")!.Open())
        using (var copy = new MemoryStream())
        {
            stream.CopyTo(copy);
            payload = copy.ToArray();
        }
        byte[] bytes = File.ReadAllBytes(pack);
        int offset = bytes.AsSpan().IndexOf(payload);
        Assert.True(offset > 0);
        bytes[offset + payload.Length - 3] ^= 0x5A;
        File.WriteAllBytes(pack, bytes);

        Assert.Null(ContentImages.Decode(content, costume + "fear.png"));
        // The failure does not leak into other frames of the pack.
        Assert.NotNull(ContentImages.Decode(content, costume + "rage.png"));
        Assert.Null(ContentImages.Decode(content, costume + "missing.png"));
        Assert.Null(ContentImages.Decode(content, "../" + costume + "rage.png"));
    }

    [Fact]
    public void Diff_outside_the_canvas_and_unknown_tags_are_rejected()
    {
        var basePixels = new byte[4 * 4 * 4];
        byte[] diff = [W10PortraitCodec.DiffTag, 3, 0, 0, 0, 2, 0, 1, 0, 0];
        Assert.Throws<InvalidDataException>(() => W10PortraitCodec.Decode(diff, 4, 4, basePixels));
        Assert.Throws<InvalidDataException>(() => W10PortraitCodec.Decode([(byte)'X', 1, 2], 4, 4, basePixels));
        Assert.Throws<InvalidDataException>(() => W10PortraitCodec.Decode([W10PortraitCodec.DiffTag, 0, 0, 0, 0, 0, 0, 0, 0], 4, 4, null));
    }

    [Fact]
    public void Unknown_manifest_version_is_refused_but_ordinary_images_still_open()
    {
        string content = Path.Combine(_root, "content");
        W10PortraitPackBuilder.Build(CreateSource(), content);
        string manifest = PackedPortraitCatalog.ManifestPath(content);
        File.WriteAllText(manifest, File.ReadAllText(manifest).Replace("\"version\": 1", "\"version\": 2"));
        WritePng(Path.Combine(content, "Images", "Persons", "W4", "plain.png"), Neutral);

        Assert.Throws<InvalidDataException>(() => PackedPortraitCatalog.Load(content));
        Assert.Null(ContentImages.Decode(content, Prefix + "Whole/Test_Whole/ALPHA/portrait/fear.png"));
        Assert.NotNull(ContentImages.Decode(content, "Images/Persons/W4/plain.png"));
    }

    [Fact]
    public void Demo_recruitment_accepts_packed_portraits_and_names_a_missing_one()
    {
        string content = Path.Combine(_root, "demo");
        Directory.CreateDirectory(Path.Combine(content, "Data", "Demo"));
        foreach (string file in Directory.EnumerateFiles(Path.Combine(AppContext.BaseDirectory, "Data", "Demo")))
            File.Copy(file, Path.Combine(content, "Data", "Demo", Path.GetFileName(file)));
        string folder = PackedPortraitCatalog.FolderFor(PortraitEdition.W11);
        string shipped = Path.Combine(AppContext.BaseDirectory, folder);
        string packs = Path.Combine(content, folder);
        foreach (string file in Directory.EnumerateFiles(shipped, "*", SearchOption.AllDirectories))
        {
            string target = Path.Combine(packs, Path.GetRelativePath(shipped, file));
            Directory.CreateDirectory(Path.GetDirectoryName(target)!);
            File.Copy(file, target);
        }
        // Only the archive carries the portraits: no PNG of a recruitment candidate is present.
        Assert.False(Directory.Exists(Path.Combine(content, "Images", "Persons", "W11")));
        var definitions = DemoCampaignDefinitions.Load(content);
        Assert.All(definitions.Services!.Recruitment!.Portraits, p => Assert.True(PackedPortraitCatalog.ContentImageExists(content, p), p));

        File.Delete(Path.Combine(packs, "Whole", "Haruka_Senda.zip"));
        var missing = Assert.Throws<ScenarioException>(() => DemoCampaignDefinitions.Load(content));
        Assert.Contains("Haruka_Senda", missing.Message);

        File.WriteAllText(Path.Combine(packs, PackedPortraitCatalog.ManifestFile), "{");
        var unreadable = Assert.Throws<ScenarioException>(() => DemoCampaignDefinitions.Load(content));
        Assert.Contains("manifest", unreadable.Message, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void Shipped_set_holds_every_bust_frame_and_no_loose_W9_or_W10_bust_files()
    {
        string root = AppContext.BaseDirectory;
        var catalog = PackedPortraitCatalog.Load(root);
        Assert.NotNull(catalog);
        var store = new W10PortraitStore(catalog!);
        foreach (var frame in catalog!.Frames)
            Assert.Equal(frame.Pixels, W10PortraitCodec.PixelHash(store.Pixels(frame)));
        // Every portrait reference of the shipped data resolves to a packed frame.
        foreach (string id in new[] { CharacterPortraits.LegacyCaptain,
                     "Images/Persons/W10/Whole/Astrid_Lind/IVORYFLIGHT/portrait/indifference.png",
                     "Images/Persons/W10/Whole/Vera_Lisova/IVORYFLIGHT/portrait/fear.png" })
            Assert.True(catalog.IsAvailable(id), id);

        string persons = Path.Combine(root, "Images", "Persons");
        Assert.Empty(Directory.Exists(Path.Combine(persons, "W9")) ? Directory.EnumerateFiles(Path.Combine(persons, "W9"), "*", SearchOption.AllDirectories) : []);
        Assert.DoesNotContain(Directory.EnumerateFiles(Path.Combine(persons, "W10"), "*.png", SearchOption.AllDirectories),
            f => f.Replace('\\', '/').Contains("/portrait/", StringComparison.Ordinal));
        Assert.False(File.Exists(Path.Combine(root, PackedPortraitCatalog.Folder, W10PortraitPackBuilder.PinFile)));
    }

    private static SKColor Neutral(int x, int y)
    {
        // Semi-transparent fringe around an opaque body, like the exported busts.
        bool edge = x < 3 || y < 3 || x >= Width - 3 || y >= Height - 3;
        return new SKColor((byte)(x * 4), (byte)(y * 5), (byte)((x + y) * 2), edge ? (byte)(40 + x) : (byte)255);
    }

    private string CreateSource()
    {
        string source = Path.Combine(_root, "source-" + Guid.NewGuid().ToString("N"));
        string alpha = Path.Combine(source, "W10", "Whole", "Test_Whole", "ALPHA", "portrait");
        WritePng(Path.Combine(alpha, "indifference.png"), Neutral);
        WritePng(Path.Combine(alpha, "fear.png"), (x, y) =>
            (x == 0 && y == 0) || (x >= Width - 6 && y >= Height - 6) ? new SKColor(250, 10, 10, 128) : Neutral(x, y));
        WritePng(Path.Combine(alpha, "rage.png"), (x, y) => x is >= 20 and < 30 && y is >= 10 and < 20 ? SKColors.Transparent : Neutral(x, y));
        WritePng(Path.Combine(alpha, "pain.png"), Neutral);
        var noise = new Random(1);
        var colors = Enumerable.Range(0, Width * Height).Select(_ => new SKColor((uint)noise.Next() | 0xFF000000)).ToArray();
        WritePng(Path.Combine(alpha, "joy.png"), (x, y) => colors[y * Width + x]);
        WritePng(Path.Combine(source, "W10", "Whole", "Test_Whole", "ALPHA", "standing", "fear.png"), Neutral);
        WritePng(Path.Combine(source, "W10", "Whole", "Test_Whole", "NOBASE", "portrait", "fear.png"), (x, y) => Neutral(y % Width, x % Height));
        string beta = Path.Combine(source, "W10", "Main", "Test_Main", "BETA", "portrait");
        WritePng(Path.Combine(beta, "indifference.png"), (x, y) => Neutral(Width - 1 - x, y));
        WritePng(Path.Combine(beta, "neutral-alt.png"), (x, y) => x < 5 ? SKColors.Transparent : Neutral(Width - 1 - x, y));
        WritePng(Path.Combine(beta, "ready.png"), (x, y) => Neutral(Width - 1 - x, y).WithBlue(9));
        return source;
    }

    private static void WritePng(string path, Func<int, int, SKColor> color)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        using var bitmap = new SKBitmap(new SKImageInfo(Width, Height, SKColorType.Bgra8888, SKAlphaType.Premul));
        for (int y = 0; y < Height; y++)
        for (int x = 0; x < Width; x++)
            bitmap.SetPixel(x, y, color(x, y));
        using var image = SKImage.FromBitmap(bitmap);
        using var data = image.Encode(SKEncodedImageFormat.Png, 100);
        File.WriteAllBytes(path, data.ToArray());
    }
}
