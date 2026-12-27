using DeepSpaceSaga.Client.UI.Controls;
using DeepSpaceSaga.Client.UI.Screens.Station;
using DeepSpaceSaga.Contracts;
using SkiaSharp;

namespace DeepSpaceSaga.Client.Tests;

public class Alpha5914
{
    private static readonly StationJobsSnapshot Board = new([], [], 0, "port")
    {
        TripEstimate = new("pier", 600, 25, 20, 2, 50, 525, null)
    };

    [Theory]
    [InlineData("Russian", "Чистыми", "До погашения долга")]
    [InlineData("English", "Net", "Before debt repayment")]
    public void OfferLabelsNetBeforeDebtRepayment(string language, string net, string beforeDebt)
    {
        var locale = Alpha5811.Read(language);
        var budget = new RouteBudget(500, 1000, 20, 50, 250, null);
        string Line(long debt) => AuroraShopScreen.OfferBudget(Board with { Debt = debt }, budget, k => locale[k]);

        Assert.EndsWith($" · {net} 250 ₮", Line(0));
        string withDebt = Line(25);
        Assert.EndsWith($" · {beforeDebt} 250 ₮", withDebt);
        // TripSummary.Print fits the line to 684 logical pixels. Keep at least 14 of its nominal 16 px.
        const float scale = 1.5f;
        using var paint = new SKPaint { TextSize = 14 * scale, Typeface = MenuStyle.TypefaceRegular };
        Assert.InRange(paint.MeasureText(withDebt), 1f, 684 * scale);
    }

    [Fact]
    public void OneTotalAndRisk()
    {
        var locale = Alpha5811.Read("Russian");
        string Line(StationJobsSnapshot b) => TripSummary.Lines(b, k => locale[k])[0];
        Assert.Contains("+525", Line(Board));
        var changed = Board with { TripEstimate = Board.TripEstimate! with { Gross = 30, Net = -45, Reason = "food" } };
        Assert.Contains("-45", Line(changed));
        Assert.Contains(locale["Aurora.Alpha.trip.food"], Line(changed));
        Assert.DoesNotContain("525", Line(changed));
    }

    [Fact]
    public void NoStaleEstimate()
    {
        Assert.Empty(TripSummary.Lines(Board with { DockedStationId = null }, k => k));
        Assert.Empty(TripSummary.Lines(Board with { TripEstimate = null }, k => k));
        var mixed = Board with { TripEstimate = Board.TripEstimate! with { Reason = "mixed" } };
        Assert.Equal("Aurora.Alpha.trip.mixed", Assert.Single(TripSummary.Lines(mixed, k => k)));
    }

    [Fact]
    public void NarrowBothLanguages()
    {
        using var paint = new SKPaint { TextSize = 16 };
        foreach (var language in new[] { "English", "Russian" })
        {
            var locale = Alpha5811.Read(language);
            var lines = TripSummary.Lines(Board, k => locale[k]);
            Assert.Equal(2, lines.Length);
            Assert.All(lines, line => Assert.InRange(paint.MeasureText(line), 1f, 956f));
            Assert.Equal(6, TripSummary.Rows(lines.Length));
            Assert.Equal(7, TripSummary.Rows(0));
        }
    }
}
