using DeepSpaceSaga.Client.UI.Controls;
using DeepSpaceSaga.Contracts;
using SkiaSharp;

namespace DeepSpaceSaga.Client;

internal sealed record AlphaContinueNotice(SaveSlotInfo? Slot, bool Skipped, ScenarioView? Owner, string? Version)
{
    internal string ErrorKey => Slot != null || Skipped ? "Alpha.recovery.invalid" : "Alpha.recovery.empty";

    internal string? Message => Skipped && Slot != null
        ? Localization.Get("Alpha.recovery.previous")
            .Replace("{date}", Slot.SavedAtUtc.ToLocalTime().ToString("yyyy-MM-dd HH:mm:ss", System.Globalization.CultureInfo.InvariantCulture))
            .Replace("{slot}", Slot.DisplayName)
        : null;

    internal async Task ValidateAsync(GameSessionHandle candidate, ScenarioResources? resources, CancellationToken token)
    {
        if (Slot == null || Owner == null || resources?.View.Owner != Owner)
            throw new InvalidDataException("Continuation owner changed.");
        using var timeout = CancellationTokenSource.CreateLinkedTokenSource(token);
        timeout.CancelAfter(TimeSpan.FromSeconds(10));
        while (candidate.Buffer.Latest == null) await Task.Delay(10, timeout.Token);
        var first = candidate.Buffer.Latest.Snapshot;
        if (first.Scenario != Owner || first.DemoCampaign?.Aurora?.Terminal == true || candidate.IsPlayerShipDestroyed)
            throw new InvalidDataException("Continuation unavailable.");
    }

    internal static void Draw(SKCanvas canvas, int width, string message)
    {
        var box = SKRect.Create(12, 12, width - 24, 46);
        TabletopStyle.Field(canvas, box);
        using var paint = new SKPaint
        {
            Typeface = XenonStyle.FooterLeftText.Typeface,
            Color = TabletopStyle.Gold,
            TextSize = 18,
            TextAlign = SKTextAlign.Center,
            IsAntialias = true
        };
        float span = paint.MeasureText(message);
        if (span > box.Width - 22) paint.TextSize *= (box.Width - 22) / span;
        canvas.DrawText(message, box.MidX, MenuStyle.VerticalCenterBaseline(box, paint), paint);
    }
}
