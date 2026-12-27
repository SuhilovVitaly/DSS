using DeepSpaceSaga.Client.UI.Controls;
using DeepSpaceSaga.Contracts;
using SkiaSharp;

namespace DeepSpaceSaga.Client.UI.Screens.Station;

internal static class TripSummary
{
    internal static int Rows(int lines) => 7 - (lines * 22 + 51) / 52;

    internal static string[] Lines(StationJobsSnapshot board, Func<string, string> translate)
    {
        string T(string key) => translate("Aurora.Alpha.trip." + key);
        if (board.DockedStationId == null || board.TripEstimate is not { } trip) return [];
        if (trip.Reason == "mixed") return [T("mixed")];
        if (trip is not { Gross: long gross, Net: long net, Withheld: long debt, Refill: long refill,
            FuelKg: decimal fuel, PersonDays: decimal days }) return [];
        string Amount(string key, long value) => T(key).Replace("{tokens}", value.ToString());
        string risk = trip.Reason is "fuel" or "food" ? T(trip.Reason) + "  ·  " : "";
        return [
            risk + string.Join("  ·  ", Amount("gross", gross), Amount("withheld", debt),
                Amount("replenishment", refill).Replace("{kg}", fuel.ToString("0.##")).Replace("{days}", days.ToString("0.##")),
                T("net").Replace("{tokens}", net.ToString("+0;-0;0"))),
            T("estimate")
        ];
    }

    internal static void Print(SKCanvas canvas, string text, float x, float baseline, float width, SKColor color)
    {
        using var paint = new SKPaint { TextSize = 16, Typeface = MenuStyle.TypefaceRegular, Color = color, IsAntialias = true };
        float measured = paint.MeasureText(text);
        if (measured > width) paint.TextSize *= width / measured;
        canvas.DrawText(text, x, baseline, paint);
    }
}
