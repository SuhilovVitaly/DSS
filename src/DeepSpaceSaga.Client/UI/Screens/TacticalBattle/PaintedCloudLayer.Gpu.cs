using DeepSpaceSaga.Motion.TacticalBattle;
using SkiaSharp;

namespace DeepSpaceSaga.Client.UI.Screens.TacticalBattle;

internal sealed partial class PaintedCloudLayer
{
    // Integrate an isotropic Gaussian over an ellipse in its local coordinate system.
    // The horizontal integral is a difference of normal CDFs. Eight Gauss-Legendre
    // samples integrate it vertically over the intersection with the blur footprint.
    private static readonly Lazy<SKRuntimeEffect?> EllipseEffect = new(() => SKRuntimeEffect.Create("""
        uniform float2 radius;
        uniform float sigma;
        uniform float4 tint;
        float cdf(float x) {
            x = clamp(x, -5.0, 5.0);
            return 1.0 / (1.0 + exp(-1.59577 * (x + .044715*x*x*x)));
        }
        float strip(float2 p, float y) {
            float v = (p.y + y*sigma) / radius.y;
            float width = radius.x * sqrt(max(0.0, 1.0-v*v));
            return .39894228*exp(-.5*y*y)*(cdf((width-p.x)/sigma)-cdf((-width-p.x)/sigma));
        }
        half4 main(float2 p) {
            float distanceBound = (length(p/radius)-1.0)*min(radius.x,radius.y);
            if (distanceBound > 4.0*sigma) return half4(0);
            if (distanceBound < -4.0*sigma) return half4(tint);
            float lo = max(-4.0, (-radius.y-p.y)/sigma);
            float hi = min(4.0, (radius.y-p.y)/sigma);
            if (hi <= lo) return half4(0);
            float m = (lo+hi)*.5, d = (hi-lo)*.5;
            float coverage = d*(
                .362684*(strip(p,m-.183435*d)+strip(p,m+.183435*d)) +
                .313707*(strip(p,m-.525532*d)+strip(p,m+.525532*d)) +
                .222381*(strip(p,m-.796666*d)+strip(p,m+.796666*d)) +
                .101229*(strip(p,m-.960290*d)+strip(p,m+.960290*d)));
            return half4(tint * clamp(coverage,0.0,1.0));
        }
        """, out _));
    private static readonly Lazy<SKRuntimeEffect?> CompositeEffect = new(() => SKRuntimeEffect.Create("""
        uniform shader dustHalo; uniform shader dustCore; uniform shader heatHalo; uniform shader heatCore;
        uniform shader modulation; uniform shader grain;
        half4 over(half4 a, half4 b) { return a + b*(1-a.a); }
        half4 main(float2 p) {
            half4 noise = sample(modulation,p);
            half h = noise.r, c = noise.g, g = 1-sample(grain,p).a;
            half4 detail = half4(g,g,g,1)*c;
            half4 dust = over(sample(dustCore,p)*detail, sample(dustHalo,p)*h);
            half4 heat = over(sample(heatCore,p)*detail, sample(heatHalo,p)*h);
            return over(heat,dust);
        }
        """, out _));

    private static readonly Lazy<SKRuntimeEffect?> NoiseEffect = new(() => SKRuntimeEffect.Create("""
        uniform shader halo; uniform shader core;
        half4 main(float2 p) {
            return half4(sample(halo,p).a, sample(core,p).a, 0, 1);
        }
        """, out _));
    private static readonly Lazy<SKImage?> BakedNoise = new(() =>
    {
        using var stream = typeof(PaintedCloudLayer).Assembly.GetManifestResourceStream("TabletopScreenNoise");
        if (stream is null || stream.Length != 1280 * 720 * 2) return null;
        using var samples = SKData.Create(stream);
        return SKImage.FromPixels(new SKImageInfo(1280, 720, SKColorType.Rg88, SKAlphaType.Opaque), samples);
    });
    private static readonly Lazy<SKImage> TransparentPixel = new(() =>
    {
        using var pixel = new SKBitmap(1, 1);
        pixel.Erase(SKColors.Transparent);
        return SKImage.FromBitmap(pixel);
    });

    internal static SKImage? ScreenNoise(GRContext context, TacticalBattleView view, float scale)
    {
        using var surface = CreateSurface(new SKImageInfo((int)Math.Ceiling(view.PixelWidth * scale), (int)Math.Ceiling(view.PixelHeight * scale),
            SKColorType.Rgba8888, SKAlphaType.Premul), context);
        if (surface is null) return null;
        var effect = NoiseEffect.Value!;
        using var halo = Modulate(.033f, 3, 5, 1.4f, -.25f);
        using var core = Modulate(.075f, 3, 8, 1.6f, -.35f);
        var children = new SKRuntimeEffectChildren(effect) { ["halo"] = halo, ["core"] = core };
        using var shader = effect.ToShader(true, new SKRuntimeEffectUniforms(effect), children);
        using var paint = new SKPaint { Shader = shader };
        surface.Canvas.Scale(scale);
        surface.Canvas.DrawPaint(paint);
        return surface.Snapshot();
    }

    private static SKShader Modulate(float frequency, int octaves, float seed, float gain, float bias)
    {
        using var noise = SKShader.CreatePerlinNoiseFractalNoise(frequency, frequency, octaves, seed);
        using var filter = NoiseAlpha(gain, bias);
        return noise.WithColorFilter(filter);
    }

    private static void DrawRetainedMasks(SKCanvas canvas, GRContext context, TacticalBattleView view, SKRect viewport,
        CoverageCache cache, SKPoint shift, SKMatrix matrix, SKRuntimeEffect combined)
    {
        var area = SKRect.Empty;
        foreach (var layer in cache.Layers)
        {
            if (layer.Image is not null) area = area.IsEmpty ? layer.Bounds : SKRect.Union(area, layer.Bounds);
        }
        area.Offset(shift);
        if (area.IntersectsWith(viewport))
        {
            float scale = (float)PyMath.Min(1f, TacticalShipSprites.CanvasScale(canvas));
            var noise = scale == 1 && view.PixelWidth <= 1280 && view.PixelHeight <= 720 ? BakedNoise.Value : null;
            noise ??= cache.Noise ??= ScreenNoise(context!, view, scale);
            if (noise is null)
            {
                for (int i = 0; i < cache.Layers.Length; i++)
                {
                    var entry = cache.Layers[i];
                    var moved = entry.Bounds;
                    moved.Offset(shift);
                    if (entry.Image is not null && moved.IntersectsWith(viewport)) DrawComposite(canvas, entry.Image, SKRect.Intersect(moved, viewport), matrix, i % 2 == 1);
                }
                return;
            }
            SKShader Mask(int index) => (cache.Layers[index].Image ?? TransparentPixel.Value).ToShader(SKShaderTileMode.Clamp, SKShaderTileMode.Clamp, matrix);
            using var dh = Mask(0); using var dc = Mask(1); using var hh = Mask(2); using var hc = Mask(3);
            using var modulation = noise.ToShader(SKShaderTileMode.Clamp, SKShaderTileMode.Clamp, SKMatrix.CreateScale((float)(1d / scale), (float)(1d / scale)));
            using var grain = Modulate(.75f, 1, 2, .45f, -.1f);
            var children = new SKRuntimeEffectChildren(combined)
            {
                ["dustHalo"] = dh,
                ["dustCore"] = dc,
                ["heatHalo"] = hh,
                ["heatCore"] = hc,
                ["modulation"] = modulation,
                ["grain"] = grain
            };
            using var shader = combined.ToShader(false, new SKRuntimeEffectUniforms(combined), children);
            using var paint = new SKPaint { Shader = shader, FilterQuality = SKFilterQuality.Low };
            canvas.DrawRect(SKRect.Intersect(area, viewport), paint);
        }
    }

    private static void DrawComposite(SKCanvas canvas, SKImage coverage, SKRect bounds, SKMatrix matrix, bool core)
    {
        using var color = coverage.ToShader(SKShaderTileMode.Clamp, SKShaderTileMode.Clamp, matrix);
        using var modulation = Modulate(core ? .075f : .033f, 3, core ? 8 : 5, core ? 1.6f : 1.4f, core ? -.35f : -.25f);
        using var modulated = SKShader.CreateCompose(color, modulation, SKBlendMode.DstIn);
        using var grain = core ? Modulate(.75f, 1, 2, .45f, -.1f) : null;
        using var finished = core ? SKShader.CreateCompose(modulated, grain, SKBlendMode.SrcATop) : null;
        using var paint = new SKPaint { Shader = finished ?? modulated, FilterQuality = SKFilterQuality.Low };
        canvas.DrawRect(bounds, paint);
    }
}
