using DeepSpaceSaga.Client.UI.Screens.TacticalBattle;
using DeepSpaceSaga.Client.Tests.TacticalBattle.View;
using DeepSpaceSaga.Contracts;
using SkiaSharp;

namespace DeepSpaceSaga.Client.Tests.TacticalBattle;

[Collection("InterfaceLog")]
public sealed class TabletopCloudTests
{
    [Theory]
    [InlineData(1f)]
    [InlineData(1.5f)]
    public async Task Viewport_crop_preserves_rotated_offscreen_cloud_and_blur_tail(float scale)
    {
        await using var scene = await Ep0019Scenes.Create("1-move-no-hover");
        var anomaly = scene.Frame.Battle.Anomalies[0];
        var clump = anomaly.Clumps[0] with { X = -178, Y = 0, SigmaX = 30, SigmaY = 10, Rotation = Math.PI / 3, Amplitude = 150 };
        var frame = scene.Frame with
        {
            Battle = scene.Frame.Battle with { Anomalies = [anomaly with { Clumps = [clump] }] },
            View = new(320, 240, 0, 0, 1)
        };
        using var small = new SKBitmap((int)(320 * scale), (int)(240 * scale));
        using var large = new SKBitmap((int)(640 * scale), (int)(480 * scale));
        using var smallCanvas = new SKCanvas(small); using var largeCanvas = new SKCanvas(large);
        smallCanvas.Scale(scale); largeCanvas.Scale(scale);
        using var smallClouds = new PaintedCloudLayer(); using var largeClouds = new PaintedCloudLayer();
        smallClouds.Draw(smallCanvas, frame);
        // The larger viewport has exactly the same projection and screen-noise origin.
        largeClouds.Draw(largeCanvas, frame with { View = new(640, 480, 160, 120, 1) });
        Assert.True(small.Pixels.Max(c => c.Alpha) > 20);
        for (int y = 0; y < small.Height; y++)
            for (int x = 0; x < small.Width; x++)
                Assert.Equal(large.GetPixel(x, y), small.GetPixel(x, y));
        var before = small.Bytes;
        var distant = clump with { X = 10000, Y = 10000 };
        smallCanvas.Clear(SKColors.Transparent);
        smallClouds.Draw(smallCanvas, frame with { Battle = frame.Battle with { Anomalies = [anomaly with { Clumps = [clump, distant] }] } });
        Assert.Equal(before, small.Bytes);
    }

    [Theory]
    [InlineData(1.4f, -.25f, 0, 0)]
    [InlineData(1.4f, -.25f, 64, 26)]
    [InlineData(1.4f, -.25f, 128, 115)]
    [InlineData(1.4f, -.25f, 255, 255)]
    [InlineData(1.6f, -.35f, 64, 13)]
    [InlineData(1.6f, -.35f, 128, 116)]
    [InlineData(.45f, -.1f, 64, 3)]
    [InlineData(.45f, -.1f, 128, 32)]
    [InlineData(.45f, -.1f, 255, 89)]
    public void Noise_alpha_matches_normalized_spec_including_bias(float gain, float bias, byte red, int alpha)
    {
        using var bitmap = new SKBitmap(1, 1); using var canvas = new SKCanvas(bitmap);
        using var filter = PaintedCloudLayer.NoiseAlpha(gain, bias);
        using var paint = new SKPaint { Color = new SKColor(red, 0, 0), ColorFilter = filter, BlendMode = SKBlendMode.Src };
        canvas.DrawPaint(paint);
        Assert.InRange(bitmap.GetPixel(0, 0).Alpha, Math.Max(0, alpha - 1), Math.Min(255, alpha + 1));
    }

    [Theory]
    [InlineData(1f)]
    [InlineData(1.5f)]
    public async Task HeadlessCachePreservesFullResolutionCoverageAndNoise(float scale)
    {
        await using var scene = await Ep0019Scenes.Create("1-move-no-hover");
        var anomaly = scene.Frame.Battle.Anomalies.First(a => a.Clumps.Length > 0);
        var clump = anomaly.Clumps[0] with { X = 0, Y = 0, SigmaX = 27, SigmaY = 9, Rotation = .8, Amplitude = 150 };
        var frame = scene.Frame with
        {
            Battle = scene.Frame.Battle with { Anomalies = [anomaly with { Clumps = [clump, clump with { X = 20 }] }] },
            View = new(240, 180, 0, 0, 1)
        };
        byte[] Pixels(bool cached)
        {
            using var bitmap = new SKBitmap((int)(240 * scale), (int)(180 * scale));
            using var canvas = new SKCanvas(bitmap);
            canvas.Clear(SKColors.Transparent);
            canvas.Scale(scale);
            if (cached)
            {
                using var layer = new PaintedCloudLayer();
                layer.Draw(canvas, frame);
            }
            else
            {
                using var reference = SKSurface.Create(new SKImageInfo(bitmap.Width, bitmap.Height, SKColorType.Rgba8888, SKAlphaType.Premul));
                reference.Canvas.Clear(SKColors.Transparent);
                reference.Canvas.Scale(scale);
                PaintedCloudLayer.PaintReference(reference.Canvas, frame, null);
                using var image = reference.Snapshot();
                canvas.DrawImage(image, SKRect.Create(240, 180));
            }
            return bitmap.Bytes;
        }
        var original = Pixels(false);
        Assert.True(original.Max() > 40);
        Assert.Equal(original, Pixels(true));
    }

    [Fact]
    public async Task Screen_owns_and_releases_cloud_cache_on_exit()
    {
        await using var scene = await Ep0019Scenes.Create("1-move-no-hover");
        using var catalog = TacticalBattleSkinCatalog.Load(Path.Combine(AppContext.BaseDirectory, "Skins"));
        var screen = new TacticalBattleScreen(scene.Screen.Flow, 1, catalog.GetOrClassic("tabletop"));
        using var bitmap = new SKBitmap(1280, 720);
        using var canvas = new SKCanvas(bitmap);
        var field = typeof(TacticalBattleScreen).GetField("_paintedClouds", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)!;
        try
        {
            screen.Render(canvas, 1280, 720);
            var clouds = Assert.IsType<PaintedCloudLayer>(field.GetValue(screen));
            screen.Render(canvas, 1280, 720);
            Assert.Equal(1, clouds.BuildCount);
            screen.OnDeactivated();
            Assert.Null(field.GetValue(screen));
            Assert.False(clouds.HasImage);
        }
        finally { screen.OnDeactivated(); }
    }

    [Fact]
    public async Task Cache_tracks_view_scale_and_clumps_and_disposes_its_image()
    {
        await using var scene = await Ep0019Scenes.Create("1-move-no-hover");
        var frame = scene.Frame with { View = new(320, 240, 0, 0, 1) };
        using var bitmap = new SKBitmap(640, 480);
        using var canvas = new SKCanvas(bitmap);
        using var clouds = new PaintedCloudLayer();
        clouds.Draw(canvas, frame);
        clouds.Draw(canvas, frame);
        Assert.Equal(1, clouds.BuildCount);
        frame = frame with { View = frame.View with { CenterX = 1 } };
        clouds.Draw(canvas, frame); Assert.Equal(2, clouds.BuildCount);
        canvas.Scale(2);
        clouds.Draw(canvas, frame); Assert.Equal(3, clouds.BuildCount);
        var anomaly = frame.Battle.Anomalies[0];
        var changed = anomaly with { Clumps = anomaly.Clumps.SetItem(0, anomaly.Clumps[0] with { Amplitude = anomaly.Clumps[0].Amplitude + 1 }) };
        frame = frame with { Battle = frame.Battle with { Anomalies = frame.Battle.Anomalies.SetItem(0, changed) } };
        clouds.Draw(canvas, frame); Assert.Equal(4, clouds.BuildCount);
        clouds.Draw(canvas, frame); Assert.Equal(4, clouds.BuildCount);
        Assert.True(clouds.HasImage);
        clouds.Dispose(); Assert.False(clouds.HasImage);
        clouds.Draw(canvas, frame); Assert.Equal(5, clouds.BuildCount);
        clouds.Draw(canvas, frame with { Battle = frame.Battle with { Anomalies = [] } });
        Assert.False(clouds.HasImage);
    }

    [Fact]
    public async Task Null_surface_without_previous_image_draws_nothing_and_does_not_throw()
    {
        await using var scene = await Ep0019Scenes.Create("1-move-no-hover");
        var frame = scene.Frame with { View = new(320, 240, 0, 0, 1) };
        using var bitmap = new SKBitmap(320, 240);
        using var canvas = new SKCanvas(bitmap);
        canvas.Clear(SKColors.Transparent);
        int calls = 0;
        using var clouds = new PaintedCloudLayer((_, _) => { calls++; return null; });
        clouds.Draw(canvas, frame);
        clouds.Draw(canvas, frame);
        Assert.Equal(2, calls);
        Assert.Equal(0, clouds.BuildCount);
        Assert.False(clouds.HasImage);
        Assert.All(bitmap.Pixels, c => Assert.Equal(0, c.Alpha));
    }

    [Fact]
    public async Task Null_surface_keeps_previous_image_and_retries_on_next_frame()
    {
        await using var scene = await Ep0019Scenes.Create("1-move-no-hover");
        var frame = scene.Frame with { View = new(320, 240, 0, 0, 1) };
        using var bitmap = new SKBitmap(320, 240);
        using var canvas = new SKCanvas(bitmap);
        bool fail = false;
        using var clouds = new PaintedCloudLayer((size, _) => fail ? null : SKSurface.Create(size));
        canvas.Clear(SKColors.Transparent);
        clouds.Draw(canvas, frame);
        var built = bitmap.Bytes;
        Assert.Equal(1, clouds.BuildCount);
        fail = true;
        canvas.Clear(SKColors.Transparent);
        var moved = frame with { View = frame.View with { CenterX = 1 } };
        clouds.Draw(canvas, moved);
        Assert.Equal(1, clouds.BuildCount);
        Assert.True(clouds.HasImage);
        Assert.Equal(built, bitmap.Bytes);
        fail = false;
        clouds.Draw(canvas, moved);
        Assert.Equal(2, clouds.BuildCount);
    }

    [Fact]
    public async Task Raster_rebuild_timing_is_recorded_separately_from_native_gpu_acceptance()
    {
        await using var scene = await Ep0019Scenes.Create("2-anomaly-absorption");
        using var bitmap = new SKBitmap(1920, 1080);
        using var canvas = new SKCanvas(bitmap);
        canvas.Scale(1.5f);
        using var clouds = new PaintedCloudLayer();
        clouds.Draw(canvas, scene.Frame);
        var values = new List<double>();
        for (int i = 1; i <= 3; i++)
        {
            var frame = scene.Frame with { View = scene.Frame.View with { CenterX = scene.Frame.View.CenterX + i } };
            var watch = System.Diagnostics.Stopwatch.StartNew();
            clouds.Draw(canvas, frame);
            values.Add(watch.Elapsed.TotalMilliseconds);
        }
        Assert.Equal(4, clouds.BuildCount);
        var folder = Environment.GetEnvironmentVariable("DSS_VALIDATION_ROOT");
        if (!string.IsNullOrEmpty(folder)) File.WriteAllText(Path.Combine(folder, "cloud-raster-timing.json"),
            System.Text.Json.JsonSerializer.Serialize(new { backend = "CPU raster", width = 1920, height = 1080, samplesMs = values, budgetMs = 12, nativeGpu = "NOT RUN" }));
    }

    [Theory]
    [InlineData("2-anomaly-absorption")]
    [InlineData("1-anomaly-move-dust")]
    public async Task Actual_scenes_use_painted_clouds_without_starting_legacy_refinement(string name)
    {
        await using var scene = await Ep0019Scenes.Create(name);
        using var catalog = TacticalBattleSkinCatalog.Load(Path.Combine(AppContext.BaseDirectory, "Skins"));
        using var scope = TacticalBattleSkinRenderScope.Enter(catalog.GetOrClassic("tabletop"));
        using var bitmap = new SKBitmap(1920, 1080);
        using var canvas = new SKCanvas(bitmap);
        using var legacy = new InteractiveAnomalyField();
        canvas.Scale(1.5f);
        TacticalBattleMapRenderer.Draw(canvas, scene.Frame, legacy);
        if (name == "2-anomaly-absorption")
        {
            // The global strongest clump can lie beyond this battle camera. Probe the
            // strongest visible clump, as required by UiSpec's actual-scene calibration.
            var clump = scene.Frame.Battle.Anomalies.Where(a => a.Kind == TacticalAnomalyKindCode.Heat)
                .SelectMany(a => a.Clumps).Where(c => new SKRect(20, 20, 1260, 700).Contains(scene.Frame.View.Project(c.X, c.Y)))
                .MaxBy(c => c.Amplitude)!;
            var point = scene.Frame.View.Project(clump.X, clump.Y);
            var color = bitmap.GetPixel((int)(point.X * 1.5f), (int)(point.Y * 1.5f));
            static double Distance(SKColor a, SKColor b) => Math.Pow(a.Red - b.Red, 2) + Math.Pow(a.Green - b.Green, 2) + Math.Pow(a.Blue - b.Blue, 2);
            Assert.True(Distance(color, SKColor.Parse("#D0684A")) < Distance(color, SKColor.Parse("#141C28")), color.ToString());
        }
        Assert.Null(typeof(InteractiveAnomalyField).GetField("_pending", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)!.GetValue(legacy));
        Assert.Null(typeof(InteractiveAnomalyField).GetField("_displayed", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)!.GetValue(legacy));
        var folder = Environment.GetEnvironmentVariable("DSS_VALIDATION_ROOT");
        if (!string.IsNullOrEmpty(folder))
        {
            using var png = bitmap.Encode(SKEncodedImageFormat.Png, 100);
            using var output = File.Create(Path.Combine(folder, "cloud-" + name + ".png"));
            png.SaveTo(output);
        }
    }

    [Theory]
    [InlineData(TacticalAnomalyKindCode.Dust)]
    [InlineData(TacticalAnomalyKindCode.Heat)]
    public async Task Cloud_center_has_expected_tone_and_transparent_surroundings(TacticalAnomalyKindCode kind)
    {
        await using var scene = await Ep0019Scenes.Create("1-move-no-hover");
        var frame = scene.Frame;
        var anomaly = frame.Battle.Anomalies.First(a => a.Kind == kind);
        var clump = anomaly.Clumps.OrderByDescending(c => c.Amplitude).First();
        frame = frame with
        {
            Battle = frame.Battle with { Anomalies = [anomaly with { Clumps = [clump] }] },
            View = new(320, 240, clump.X, clump.Y, 2)
        };
        using var bitmap = new SKBitmap(320, 240);
        using var canvas = new SKCanvas(bitmap);
        canvas.Clear(SKColors.Transparent);
        using var clouds = new PaintedCloudLayer();
        clouds.Draw(canvas, frame);
        var color = bitmap.GetPixel(160, 120);
        Assert.True(color.Alpha > 20, color.ToString());
        if (kind == TacticalAnomalyKindCode.Dust) Assert.True(color.Blue > color.Red && color.Red > color.Green, color.ToString());
        else Assert.True(color.Red > color.Green && color.Green > color.Blue, color.ToString());
        Assert.True(bitmap.GetPixel(0, 0).Alpha < color.Alpha);
        Assert.True(bitmap.Pixels.Distinct().Count() > 100);
        var first = bitmap.Bytes;
        canvas.Clear(SKColors.Transparent);
        clouds.Draw(canvas, frame);
        Assert.Equal(first, bitmap.Bytes);
    }
}
