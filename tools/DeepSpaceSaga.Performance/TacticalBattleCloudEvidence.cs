using System.Diagnostics;
using System.Text.Json;
using DeepSpaceSaga.Client.UI.Screens.TacticalBattle;
using SkiaSharp;

internal static class TacticalBattleCloudEvidence
{
    /// <summary>Smallest world span framed by the all-clouds scene; one clump with zero sigma must not zoom to infinity.</summary>
    internal const double MinimumSpan = 1;

    internal static void BakeScreenNoise(GRContext context, string output)
    {
        const int width = 1280, height = 720;
        using var image = PaintedCloudLayer.ScreenNoise(context, new(width, height, 0, 0, 1), 1)
            ?? throw new InvalidOperationException("GPU noise surface unavailable");
        using var bitmap = new SKBitmap(width, height, SKColorType.Rgba8888, SKAlphaType.Premul);
        if (!image.ReadPixels(bitmap.Info, bitmap.GetPixels(), bitmap.RowBytes, 0, 0))
            throw new InvalidOperationException("GPU noise readback failed");
        var rgba = bitmap.Bytes;
        byte[] channels = new byte[width * height * 2];
        for (int i = 0; i < width * height; i++)
        {
            channels[i * 2] = rgba[i * 4];
            channels[i * 2 + 1] = rgba[i * 4 + 1];
        }
        File.WriteAllBytes(output, channels);
    }

    internal static void Measure(GRContext context, TacticalBattleFrame frame, string output) =>
        Measure(frame, output, context, size => SKSurface.Create(context, false, size));

    /// <summary>Test seam: a null context skips GPU flushes; the factory returns null like SKSurface.Create on a lost context.</summary>
    internal static void Measure(TacticalBattleFrame frame, string output, GRContext? context, Func<SKImageInfo, SKSurface?> createSurface,
        Func<SKImageInfo, GRContext?, SKSurface?>? createCacheSurface = null)
    {
        var clumps = frame.Battle.Anomalies.IsDefault ? [] : frame.Battle.Anomalies.SelectMany(a => a.Clumps).ToArray();
        object[] results;
        if (clumps.Length == 0)
        {
            results = [new { scene = "all", status = "skipped", reason = "no-anomaly-clumps", frame.Battle.Seed, frame.Battle.Turn, clumps = 0 }];
        }
        else
        {
            var strongest = clumps.MaxBy(c => c.Amplitude)!;
            double left = clumps.Min(c => c.X - 3 * Math.Max(c.SigmaX, c.SigmaY));
            double right = clumps.Max(c => c.X + 3 * Math.Max(c.SigmaX, c.SigmaY));
            double top = clumps.Min(c => c.Y - 3 * Math.Max(c.SigmaX, c.SigmaY));
            double bottom = clumps.Max(c => c.Y + 3 * Math.Max(c.SigmaX, c.SigmaY));
            double width = Math.Max(right - left, MinimumSpan), height = Math.Max(bottom - top, MinimumSpan);
            var views = new[]
            {
                (Name: "movement", View: frame.View),
                (Name: "cloud-center", View: frame.View with { CenterX = strongest.X, CenterY = strongest.Y }),
                (Name: "all-clouds", View: frame.View with { CenterX = (left + right) / 2, CenterY = (top + bottom) / 2,
                    PixelsPerUnit = Math.Min(frame.View.PixelWidth / width, frame.View.PixelHeight / height) })
            };
            results = views.Select(scene => MeasureScene(context, createSurface, createCacheSurface, frame with { View = scene.View }, scene.Name)).ToArray();
            if (context is not null && Environment.GetEnvironmentVariable("DSS_TACTICAL_CLOUD_COMPARE") == "1")
            {
                var pixels = views.Select(scene => CompareCoverage(context, frame with { View = scene.View }, scene.Name));
                File.WriteAllText(Path.ChangeExtension(output, "pixels.json"), JsonSerializer.Serialize(pixels));
            }
        }
        File.WriteAllText(output, JsonSerializer.Serialize(results, new JsonSerializerOptions { WriteIndented = true }));
    }

    private static object CompareCoverage(GRContext context, TacticalBattleFrame frame, string scene)
    {
        var info = new SKImageInfo(1920, 1080, SKColorType.Rgba8888, SKAlphaType.Premul);
        byte[] Capture(bool reduced)
        {
            using var surface = SKSurface.Create(context, false, info) ?? throw new InvalidOperationException("GPU comparison surface unavailable");
            surface.Canvas.Clear(SKColors.Transparent);
            surface.Canvas.Scale(1.5f);
            if (reduced)
            {
                using var clouds = new PaintedCloudLayer();
                clouds.Draw(surface.Canvas, frame with { View = frame.View with { CenterX = frame.View.CenterX - 3 / frame.View.PixelsPerUnit } }, context);
                surface.Canvas.Clear(SKColors.Transparent);
                clouds.Draw(surface.Canvas, frame, context);
            }
            else PaintedCloudLayer.PaintReference(surface.Canvas, frame, context);
            using var pixels = new SKBitmap(info);
            if (!surface.ReadPixels(info, pixels.GetPixels(), pixels.RowBytes, 0, 0)) throw new InvalidOperationException("GPU readback failed");
            return pixels.Bytes;
        }
        var reference = Capture(false);
        var current = Capture(true);
        long total = 0;
        int peak = 0, changed = 0;
        for (int i = 0; i < current.Length; i++)
        {
            int error = Math.Abs(current[i] - reference[i]);
            total += error;
            peak = Math.Max(peak, error);
            if (error > 8) changed++;
        }
        return new { scene, meanAbsoluteChannelError = (double)total / current.Length, peakChannelError = peak, fractionAboveEight = (double)changed / current.Length };
    }

    private static object MeasureScene(GRContext? context, Func<SKImageInfo, SKSurface?> createSurface,
        Func<SKImageInfo, GRContext?, SKSurface?>? createCacheSurface, TacticalBattleFrame frame, string name)
    {
        using var surface = createSurface(new SKImageInfo(1920, 1080));
        if (surface is null)
            return new { scene = name, status = "skipped", reason = "surface-unavailable", width = 1920, height = 1080,
                frame.Battle.Seed, frame.Battle.Turn, frame.View };
        using var layer = createCacheSurface is null ? new PaintedCloudLayer() : new PaintedCloudLayer(createCacheSurface);
        surface.Canvas.Scale(1.5f);
        List<double> rebuildMs = [];
        List<double> submitMs = [];
        double originalCenterX = frame.View.CenterX;
        int[] offsets = [0, 1, 2, 3, 48, 49, 50, 51, 0];
        for (int i = 0; i < offsets.Length; i++)
        {
            frame = frame with { View = frame.View with { CenterX = originalCenterX + offsets[i] / frame.View.PixelsPerUnit } };
            context?.Flush(true, true);
            long start = Stopwatch.GetTimestamp();
            layer.Draw(surface.Canvas, frame, context);
            submitMs.Add(Stopwatch.GetElapsedTime(start).TotalMilliseconds);
            context?.Flush(true, true);
            rebuildMs.Add(Stopwatch.GetElapsedTime(start).TotalMilliseconds);
            if (!layer.HasImage || layer.BuildCount != i + 1)
                return new { scene = name, status = "skipped", reason = "cloud-cache-rebuild-unavailable", sample = i, layer.BuildCount, frame.View };
        }
        int before = layer.BuildCount;
        long reuse = Stopwatch.GetTimestamp();
        layer.Draw(surface.Canvas, frame, context);
        context?.Flush(true, true);
        double reuseMs = Stopwatch.GetElapsedTime(reuse).TotalMilliseconds;
        return new
        {
            scene = name,
            status = "measured",
            width = 1920,
            height = 1080,
            frame.Battle.Seed,
            frame.Battle.Turn,
            clumps = frame.Battle.Anomalies.Sum(a => a.Clumps.Length),
            visibleCenters = frame.Battle.Anomalies.SelectMany(a => a.Clumps).Count(c =>
                SKRect.Create(frame.View.PixelWidth, frame.View.PixelHeight).Contains(frame.View.Project(c.X, c.Y))),
            frame.View,
            gpuCompletionWait = context is not null,
            panOffsetsDesignPixels = offsets,
            coldMs = rebuildMs[0],
            submitMs,
            warmRebuildMs = rebuildMs.Skip(1),
            maxWarmMs = rebuildMs.Skip(1).Max(),
            budgetMs = 12,
            warmBudgetPassed = rebuildMs.Skip(1).All(ms => ms <= 12),
            budgetPassed = rebuildMs.All(ms => ms <= 12),
            reuseMs,
            reused = before == layer.BuildCount,
            layer.BuildCount
        };
    }
}
