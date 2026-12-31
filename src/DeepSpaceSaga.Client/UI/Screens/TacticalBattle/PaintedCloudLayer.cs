using System.Collections.Immutable;
using DeepSpaceSaga.Contracts;
using SkiaSharp;

namespace DeepSpaceSaga.Client.UI.Screens.TacticalBattle;

/// <summary>Painted presentation of authoritative anomaly clumps, in design coordinates.</summary>
internal sealed partial class PaintedCloudLayer : IDisposable
{
    private sealed class CoverageCache
    {
        internal const int Margin = 32;
        internal TacticalBattleView View;
        internal bool Ready;
        internal readonly (SKImage? Image, SKRect Bounds)[] Layers = new (SKImage?, SKRect)[4];
        internal SKImage? Noise;
        internal void Clear() { ClearMasks(); Noise?.Dispose(); Noise = null; }
        internal void ClearMasks()
        {
            foreach (var item in Layers) item.Image?.Dispose();
            Array.Clear(Layers);
            Ready = false;
        }
    }
    private readonly CoverageCache _coverage = new();
    private SKImage? _image;
    private TacticalBattleView _view;
    private float _scale;
    private GRContext? _context;
    private ImmutableArray<TacticalAnomalySnapshot> _source = [];
    internal int BuildCount { get; private set; }
    internal bool HasImage => _image is not null;
    private readonly Func<SKImageInfo, GRContext?, SKSurface?> _createSurface;

    public PaintedCloudLayer() : this(CreateSurface) { }

    /// <summary>Test seam: SKSurface.Create returns null for a lost GRContext or an oversized texture.</summary>
    internal PaintedCloudLayer(Func<SKImageInfo, GRContext?, SKSurface?> createSurface) => _createSurface = createSurface;

    private static SKSurface? CreateSurface(SKImageInfo size, GRContext? context) =>
        context is null ? SKSurface.Create(size) : SKSurface.Create(context, false, size);

    public void Draw(SKCanvas canvas, TacticalBattleFrame frame, GRContext? context = null)
    {
        if (frame.Battle.Anomalies.IsDefaultOrEmpty) { Dispose(); return; }
        float scale = TacticalShipSprites.CanvasScale(canvas);
        if (!float.IsFinite(scale) || scale <= 0 || frame.View.PixelWidth <= 0 || frame.View.PixelHeight <= 0) return;
        if (_image is null || _view != frame.View || _scale != scale || !ReferenceEquals(_context, context) ||
            !AnomalyFieldLayer.Same(_source, frame.Battle.Anomalies))
        {
            var size = new SKImageInfo((int)MathF.Ceiling(frame.View.PixelWidth * scale), (int)MathF.Ceiling(frame.View.PixelHeight * scale), SKColorType.Rgba8888, SKAlphaType.Premul);
            using var surface = _createSurface(size, context);
            if (surface is null)
            {
                // Skip the rebuild and keep the cache state so the next frame retries; reuse the
                // previous image unless it is texture-backed by a different GPU context.
                if (_image is null || (_context is not null && !ReferenceEquals(_context, context))) return;
            }
            else
            {
                surface.Canvas.Clear(SKColors.Transparent);
                surface.Canvas.Scale(scale);
                if (_scale != scale || !ReferenceEquals(_context, context) || !AnomalyFieldLayer.Same(_source, frame.Battle.Anomalies))
                    _coverage.Clear();
                PaintLayers(surface.Canvas, frame, context, context is null ? null : _coverage);
                var next = surface.Snapshot();
                _image?.Dispose(); _image = next;
                _view = frame.View; _scale = scale; _context = context; _source = frame.Battle.Anomalies;
                BuildCount++;
            }
        }
        using var paint = new SKPaint { FilterQuality = SKFilterQuality.None };
        canvas.DrawImage(_image, SKRect.Create(frame.View.PixelWidth, frame.View.PixelHeight), paint);
    }

    public void Dispose()
    {
        _coverage.Clear();
        _image?.Dispose(); _image = null; _source = []; _context = null;
    }

    internal static SKColorFilter NoiseAlpha(float gain, float bias) => SKColorFilter.CreateColorMatrix([
        0, 0, 0, 0, 0,
        0, 0, 0, 0, 0,
        0, 0, 0, 0, 0,
        gain, 0, 0, 0, bias]);

    internal static void PaintReference(SKCanvas canvas, TacticalBattleFrame frame, GRContext? context) =>
        PaintLayers(canvas, frame, context, null);

    private static void PaintLayers(SKCanvas canvas, TacticalBattleFrame frame, GRContext? context, CoverageCache? cache)
    {
        if (frame.Battle.Anomalies.IsDefaultOrEmpty) return;
        // GPU coverage is smooth at quarter design resolution. Halo/core noise
        // samples stay in design coordinates and fine grain uses the final screen resolution.
        const float maskScale = .25f;
        int margin = cache is null ? 0 : CoverageCache.Margin;
        var view = frame.View;
        var viewport = SKRect.Create(view.PixelWidth, view.PixelHeight);
        var padded = viewport;
        padded.Inflate(margin, margin);
        var shift = SKPoint.Empty;
        bool reuse = false;
        if (cache is not null)
        {
            var origin = view.Project(cache.View.CenterX, cache.View.CenterY);
            shift = new(origin.X - view.PixelWidth * .5f, origin.Y - view.PixelHeight * .5f);
            reuse = cache.Ready && cache.View with { CenterX = view.CenterX, CenterY = view.CenterY } == view &&
                Math.Abs(shift.X) <= margin && Math.Abs(shift.Y) <= margin;
            if (cache.View.PixelWidth != view.PixelWidth || cache.View.PixelHeight != view.PixelHeight) cache.Clear();
            if (!reuse) { cache.ClearMasks(); cache.View = view; shift = SKPoint.Empty; }
        }
        var matrix = SKMatrix.CreateScaleTranslation((float)(1d / maskScale), (float)(1d / maskScale), shift.X - margin, shift.Y - margin);
        var combined = cache is not null && NoiseEffect.Value is not null ? CompositeEffect.Value : null;
        if (reuse && combined is not null)
        {
            DrawRetainedMasks(canvas, context!, view, viewport, cache!, shift, matrix, combined);
            return;
        }
        int maskWidth = (int)Math.Ceiling(padded.Width * maskScale);
        int maskHeight = (int)Math.Ceiling(padded.Height * maskScale);
        var maskSurface = new Lazy<SKSurface?>(() =>
        {
            var result = CreateSurface(new SKImageInfo(maskWidth, maskHeight, SKColorType.Rgba8888, SKAlphaType.Premul), context);
            result?.Canvas.Scale(maskScale);
            result?.Canvas.Translate(margin, margin);
            return result;
        });
        try
        {
            foreach (var kind in new[] { TacticalAnomalyKindCode.Dust, TacticalAnomalyKindCode.Heat })
            {
                var clumps = frame.Battle.Anomalies.Where(a => a.Kind == kind).SelectMany(a => a.Clumps).ToArray();
                if (clumps.Length == 0) continue;
                var tones = kind == TacticalAnomalyKindCode.Dust
                    ? new[] { SKColor.Parse("#4E3E72"), SKColor.Parse("#8A70B4"), SKColor.Parse("#B8A4DC") }
                    : new[] { SKColor.Parse("#9A3A2A"), SKColor.Parse("#D0684A"), SKColor.Parse("#F0A070") };
                Layer(false); Layer(true);

                void Layer(bool core)
                {
                    // Include the rotated ellipse and the complete finite blur footprint.
                    // Keep noise in screen coordinates; clipping must not re-anchor it.
                    int slot = (kind == TacticalAnomalyKindCode.Dust ? 0 : 2) + (core ? 1 : 0);
                    if (reuse)
                    {
                        var retained = cache!.Layers[slot];
                        var moved = retained.Bounds;
                        moved.Offset(shift);
                        if (combined is null && retained.Image is not null && moved.IntersectsWith(viewport))
                            DrawComposite(canvas, retained.Image, SKRect.Intersect(moved, viewport), matrix, core);
                        return;
                    }
                    var visible = clumps.Select(clump => (Clump: clump, Bounds: Bounds(clump, core)))
                        .Where(item => item.Bounds.IntersectsWith(padded)).ToArray();
                    if (visible.Length == 0) return;
                    var mask = cache is null ? null : maskSurface.Value;
                    var bounds = visible[0].Bounds;
                    foreach (var item in visible) bounds = SKRect.Union(bounds, item.Bounds);
                    bounds = SKRect.Intersect(bounds, padded);
                    canvas.Save();
                    canvas.ClipRect(bounds);
                    bool composeCoverage = mask is not null;
                    if (!composeCoverage) canvas.SaveLayer(bounds, null);
                    try
                    {
                        var ellipses = mask?.Canvas ?? canvas;
                        mask?.Canvas.Clear(SKColors.Transparent);
                        using var blur = SKMaskFilter.CreateBlur(SKBlurStyle.Normal, core ? 11 : 23);
                        var effect = mask is null || context is null ? null : EllipseEffect.Value;
                        using var paint = new SKPaint { IsAntialias = true, MaskFilter = effect is null ? blur : null };
                        var uniforms = effect is null ? null : new SKRuntimeEffectUniforms(effect);
                        foreach (var item in visible)
                        {
                            var clump = item.Clump;
                            var point = frame.View.Project(clump.X, clump.Y);
                            ellipses.Save();
                            ellipses.Translate(point);
                            ellipses.RotateRadians((float)clump.Rotation);
                            Ellipse(core ? .75f : 1.25f, tones[core ? 1 : 0], core ? .75f : .55f);
                            if (core && clump.Amplitude > 110) Ellipse(.35f, tones[2], .55f);
                            ellipses.Restore();
                            void Ellipse(float factor, SKColor color, float alpha)
                            {
                                float rx = (float)(2 * clump.SigmaX * factor * frame.View.PixelsPerUnit);
                                float ry = (float)(2 * clump.SigmaY * factor * frame.View.PixelsPerUnit);
                                if (rx <= 0 || ry <= 0) return;
                                if (uniforms is null)
                                {
                                    paint.Color = color.WithAlpha((byte)MathF.Round(alpha * 255));
                                    ellipses.DrawOval(0, 0, rx, ry, paint);
                                    return;
                                }
                                float sigma = core ? 11 : 23;
                                uniforms["radius"] = new float[] { rx, ry };
                                uniforms["sigma"] = sigma;
                                uniforms["tint"] = new float[] { (float)(color.Red * alpha / 255d), (float)(color.Green * alpha / 255d), (float)(color.Blue * alpha / 255d), alpha };
                                using var shader = effect!.ToShader(false, uniforms);
                                paint.Shader = shader;
                                ellipses.DrawRect(-rx - 4 * sigma, -ry - 4 * sigma, 2 * rx + 8 * sigma, 2 * ry + 8 * sigma, paint);
                            }
                        }
                        if (mask is not null)
                        {
                            var retained = mask.Snapshot();
                            cache!.Layers[slot] = (retained, bounds);
                            if (combined is null) DrawComposite(canvas, retained, SKRect.Intersect(bounds, viewport), matrix, core);
                            return;
                        }
                        Noise(core ? .075f : .033f, 3, core ? 8 : 5, core ? 1.6f : 1.4f, core ? -.35f : -.25f, SKBlendMode.DstIn, bounds);
                        if (core) Noise(.75f, 1, 2, .45f, -.1f, SKBlendMode.SrcATop, bounds);
                    }
                    finally { if (!composeCoverage) canvas.Restore(); canvas.Restore(); }
                }
                SKRect Bounds(TacticalClumpSnapshot clump, bool core)
                {
                    var point = frame.View.Project(clump.X, clump.Y);
                    double factor = core ? .75 : 1.25;
                    double x = 2 * clump.SigmaX * factor * frame.View.PixelsPerUnit;
                    double y = 2 * clump.SigmaY * factor * frame.View.PixelsPerUnit;
                    double cos = Math.Cos(clump.Rotation), sin = Math.Sin(clump.Rotation);
                    double padding = 4 * (core ? 11 : 23) + 2;
                    float dx = (float)(Math.Sqrt(x * x * cos * cos + y * y * sin * sin) + padding);
                    float dy = (float)(Math.Sqrt(x * x * sin * sin + y * y * cos * cos) + padding);
                    return new(MathF.Floor(point.X - dx), MathF.Floor(point.Y - dy), MathF.Ceiling(point.X + dx), MathF.Ceiling(point.Y + dy));
                }
                void Noise(float frequency, int octaves, float seed, float gain, float bias, SKBlendMode blend, SKRect bounds)
                {
                    using var noise = SKShader.CreatePerlinNoiseFractalNoise(frequency, frequency, octaves, seed);
                    using var filter = NoiseAlpha(gain, bias);
                    using var paint = new SKPaint { Shader = noise, ColorFilter = filter, BlendMode = blend };
                    canvas.DrawRect(bounds, paint);
                }
            }
            if (cache is not null && !reuse) cache.Ready = !maskSurface.IsValueCreated || maskSurface.Value is not null;
            if (combined is not null && cache!.Ready)
                DrawRetainedMasks(canvas, context!, view, viewport, cache, shift, matrix, combined);
        }
        finally { if (maskSurface.IsValueCreated) maskSurface.Value?.Dispose(); }
    }
}
