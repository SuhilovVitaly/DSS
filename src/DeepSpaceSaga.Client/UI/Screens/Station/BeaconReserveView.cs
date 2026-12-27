using DeepSpaceSaga.Client.UI.Controls;
using DeepSpaceSaga.Contracts;
using SkiaSharp;

namespace DeepSpaceSaga.Client.UI.Screens.Station;

internal sealed record BeaconReserveView(string Outbound, string Round, string Available, string Note, bool Shortfall)
{
    internal string Values => string.Join("   ·   ", new[] { Outbound, Round, Available }.Where(s => s.Length > 0));

    internal static BeaconReserveView Create(ChapterBeaconRange? range, Func<string, string> translate)
    {
        string T(string key) => translate("Aurora.Alpha.reserve." + key);
        if (range == null) return new(T("unknown"), "", "", T("estimate"), false);
        string Kg(string key, decimal kg) => T(key).Replace("{kg}", kg is > 0 and < 0.01m ? "<0.01" : kg.ToString("0.##"));
        decimal missing = range.ViaCenterToPortKg - range.AvailableKg;
        string balance = Kg("available", range.AvailableKg);
        if (missing > 0) balance += "  ·  " + Kg("short", missing);
        return new(Kg("outbound", range.ToCenterKg), Kg("round", range.ViaCenterToPortKg), balance, T("estimate"), missing > 0);
    }

    internal void Draw(SKCanvas canvas, float x, float top, float width, bool compact = false)
    {
        if (compact)
        {
            TripSummary.Print(canvas, Round.Length == 0 ? Outbound : Outbound + "  ·  " + Round, x, top, width, TabletopStyle.Ink);
            TripSummary.Print(canvas, Available, x, top + 18, width, Shortfall ? TabletopStyle.Danger : TabletopStyle.Gold);
            TripSummary.Print(canvas, Note, x, top + 36, width, TabletopStyle.Secondary);
            return;
        }
        TripSummary.Print(canvas, Outbound, x, top, width, TabletopStyle.Ink);
        TripSummary.Print(canvas, Round, x, top + 19, width, TabletopStyle.Ink);
        TripSummary.Print(canvas, Available, x, top + 38, width, Shortfall ? TabletopStyle.Danger : TabletopStyle.Gold);
        TripSummary.Print(canvas, Note, x, top + 57, width, TabletopStyle.Secondary);
    }
}
