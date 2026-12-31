using DeepSpaceSaga.Client.UI.Screens.Ship;
using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Motion.TacticalBattle;
using SkiaSharp;
using Skin = DeepSpaceSaga.Client.UI.Screens.TacticalBattle.TacticalBattleSkinRenderScope;

namespace DeepSpaceSaga.Client.UI.Screens.TacticalBattle;

internal static class TacticalShipSprites
{
    private static readonly Lazy<SKImage?> Wreck = new(() =>
        SKImage.FromEncodedData(Path.Combine(AppContext.BaseDirectory, "Images", "TacticalBattle", "drone-wreck.png")));

    internal static bool DrawWreck(SKCanvas canvas, SKPoint point, double course, float width)
    {
        var image = Wreck.Value;
        if (image is null || !double.IsFinite(course)) return false;
        float height = (float)(width * image.Height / (double)image.Width);
        using var paint = new SKPaint { FilterQuality = SKFilterQuality.None };
        canvas.Save();
        canvas.RotateDegrees((float)course, point.X, point.Y);
        canvas.DrawImage(image, SKRect.Create(point.X - width * .5f, point.Y - height * .5f, width, height), paint);
        canvas.Restore();
        return true;
    }

    /// <summary>Heading frames in every ship sheet (UiSpec EP-0024 section 2.1); 360 / 32 = 11.25 degrees each.</summary>
    internal const int Directions = 32;

    internal static int Frame(double course)
    {
        double angle = (course % 360 + 360) % 360;
        return (int)Math.Round((angle + 90) / 11.25) % Directions;
    }

    internal static int Factor(float scale) => (int)PyMath.Max(1, (int)MathF.Round((float)(scale * 4 / 3d)));
    internal static float CanvasScale(SKCanvas canvas) => MathF.Sqrt(
        canvas.TotalMatrix.ScaleX * canvas.TotalMatrix.ScaleX + canvas.TotalMatrix.SkewY * canvas.TotalMatrix.SkewY);

    internal static SKRect Bounds(SKPoint point, int cell, float scale, int factor)
    {
        float size = (float)(cell * factor / (double)scale);
        return SKRect.Create((float)(MathF.Round((point.X - size * .5f) * scale) / (double)scale),
            (float)(MathF.Round((point.Y - size * .5f) * scale) / (double)scale), size, size);
    }

    /// <summary>
    /// Sprite model for one unit: a carrier uses the world appearance resource key, drones keep the
    /// frame-id selection. Null/blank appearance keeps the default carrier sheet.
    /// </summary>
    internal static string ModelFor(TacticalUnitSnapshot unit, string? carrierAppearance) =>
        unit.Kind == TacticalUnitKind.Carrier
            ? CarrierAppearance.ResourceKey(carrierAppearance)
            : unit.FrameId is "light" or "heavy" or "thug" ? unit.FrameId : "heavy";

    internal static bool Draw(SKCanvas canvas, TacticalUnitSnapshot unit, SKPoint point, bool own,
        double course, byte alpha = 255, int? factor = null, bool shadow = true, float unitScale = 1,
        string? carrierAppearance = null)
    {
        string model = ModelFor(unit, carrierAppearance);
        string side = unit.Kind == TacticalUnitKind.Drone && unit.State is TacticalUnitState.Disabled or TacticalUnitState.Destroyed
            ? "disabled" : own ? "own" : "enemy";
        var sheet = Skin.ShipSheet(model, side);
        // A requested carrier resource that the pack does not define degrades to the default carrier
        // sheet; drones never borrow another model's sheet.
        if (sheet is null && unit.Kind == TacticalUnitKind.Carrier && model != CarrierAppearance.DefaultResourceKey)
            sheet = Skin.ShipSheet(CarrierAppearance.DefaultResourceKey, side);
        if (sheet is null || !double.IsFinite(course)) return false;
        int index = Frame(course) % sheet.Value.Frames;
        var source = SKRect.Create(index % sheet.Value.Columns * sheet.Value.Cell,
            (int)((double)index / sheet.Value.Columns) * sheet.Value.Cell, sheet.Value.Cell, sheet.Value.Cell);
        return DrawCell(canvas, sheet.Value.Image, source, point, alpha, factor, shadow, unitScale);
    }

    private static bool DrawCell(SKCanvas canvas, SKImage image, SKRect source, SKPoint point,
        byte alpha, int? factor, bool shadow, float unitScale = 1, float rotation = 0)
    {
        float scale = CanvasScale(canvas);
        if (!(scale > 0) || !float.IsFinite(scale)) return false;
        var destination = Bounds(point, (int)source.Width, scale, factor ?? Factor(scale));
        if (unitScale != 1)
            destination.Inflate(destination.Width * (unitScale - 1) * .5f, destination.Height * (unitScale - 1) * .5f);
        using var paint = new SKPaint
        {
            IsAntialias = false,
            FilterQuality = SKFilterQuality.None,
            Color = SKColors.White.WithAlpha(alpha)
        };
        if (shadow)
        {
            using var filter = SKColorFilter.CreateBlendMode(new SKColor(0, 0, 0, 140), SKBlendMode.SrcIn);
            using var blur = SKImageFilter.CreateBlur(2.2f, 2.2f);
            paint.ColorFilter = filter;
            paint.ImageFilter = blur;
            var offset = destination;
            offset.Offset(4, 6);
            canvas.DrawImage(image, source, offset, paint);
            paint.ColorFilter = null;
            paint.ImageFilter = null;
        }
        if (rotation == 0) canvas.DrawImage(image, source, destination, paint);
        else
        {
            canvas.Save();
            canvas.RotateDegrees(rotation, destination.MidX, destination.MidY);
            canvas.DrawImage(image, source, destination, paint);
            canvas.Restore();
        }
        return true;
    }

    internal static bool DrawTorpedo(SKCanvas canvas, SKPoint point, float directionDeg, bool own, float unitScale = 1)
    {
        var sheet = Skin.ShipSheet("torpedo", own ? "own" : "enemy");
        if (sheet is null || !float.IsFinite(directionDeg)) return false;
        // The horizontal frame points right. Rotate that frame along the projected flight.
        int frame = Frame(0) % sheet.Value.Frames;
        var source = SKRect.Create(frame % sheet.Value.Columns * sheet.Value.Cell,
            (int)((double)frame / sheet.Value.Columns) * sheet.Value.Cell, sheet.Value.Cell, sheet.Value.Cell);
        return DrawCell(canvas, sheet.Value.Image, source, point, 255, null, false, unitScale, directionDeg);
    }

    internal static int EffectFrames(string name) => Skin.EffectStrip(name)?.Frames ?? 0;

    internal static bool DrawEffect(SKCanvas canvas, string name, int frame, SKPoint point, byte alpha = 255)
    {
        var strip = Skin.EffectStrip(name);
        if (strip is null || frame < 0 || frame >= strip.Value.Frames) return false;
        var source = SKRect.Create(frame * strip.Value.Cell, 0, strip.Value.Cell, strip.Value.Cell);
        return DrawCell(canvas, strip.Value.Image, source, point, alpha, null, false);
    }
}
