using DeepSpaceSaga.Client.UI.Screens.GameSession;
using DeepSpaceSaga.Client.UI.Screens.Station;
using DeepSpaceSaga.Contracts;

namespace DeepSpaceSaga.Client.Tests;

public class Alpha5954
{
    [Fact]
    public void FiftySixVsOneTen()
    {
        foreach (string language in new[] { "Russian", "English" })
        {
            var locale = Alpha5811.Read(language);
            var low = BeaconReserveView.Create(new(53.2m, 106.4m, 56), k => locale[k]);
            Assert.True(low.Shortfall);
            Assert.Contains(53.2m.ToString("0.##"), low.Outbound);
            Assert.Contains(106.4m.ToString("0.##"), low.Round);
            Assert.Contains(50.4m.ToString("0.##"), low.Available);
            Assert.False(BeaconReserveView.Create(new(53.2m, 106.4m, 110), k => locale[k]).Shortfall);
        }
    }

    [Fact]
    public void FractionalShortfall()
    {
        var text = Alpha5811.Read("English");
        var result = BeaconReserveView.Create(new(53.2m, 106.4m, 106.3999m), k => text[k]);
        Assert.True(result.Shortfall);
        Assert.Contains("<0.01", result.Available);
        Assert.False(BeaconReserveView.Create(new(53.2m, 106.4m, 106.4m), k => text[k]).Shortfall);
    }

    [Fact]
    public void UnknownIsNotSafe()
    {
        var view = BeaconReserveView.Create(null, k => k);
        Assert.Equal("Aurora.Alpha.reserve.unknown", view.Values);
        Assert.Empty(view.Available);
    }

    [Fact]
    public void SmallViewport()
    {
        const float width = 1280 / 1.5f, height = 720 / 1.5f;
        for (int points = 1; points <= 16; points++)
        {
            var (bounds, pageSize) = GameSessionScreen.DraftLayout(width, height, points, true);
            Assert.True(bounds.Bottom + 74 + 110 <= height);
            Assert.Equal(points == 1 ? 6 : 2, pageSize);
            Assert.Equal(GameSessionScreen.EditorBounds(width, Math.Min(2, points)).Bottom + (points == 1 ? 80 : 56), bounds.Bottom);
            var normal = GameSessionScreen.EditorBounds(width, points);
            Assert.Equal((normal, 6), GameSessionScreen.DraftLayout(width, height, points, false));
            Assert.Equal(normal.Bottom + 80, GameSessionScreen.DraftLayout(width, 720, points, true).Bounds.Bottom);
        }
    }

    [Fact]
    public void SinglePointBoundary()
    {
        Assert.Equal(6, GameSessionScreen.DraftLayout(854, 478, 1, true).PageSize);
        Assert.Equal(2, GameSessionScreen.DraftLayout(854, 477, 1, true).PageSize);
    }

    [Fact]
    public void NoForcedReturn()
    {
        var range = new ChapterBeaconRange(0, 53.2m, 2);
        Assert.True(BeaconReserveView.Create(range, k => k).Shortfall);
        WreckScan scan = new("17b", "module", null, null, false);
        Assert.NotNull(AuroraShopScreen.ScanCommand(scan, 2));
        Assert.Null(AuroraShopScreen.ScanCommand(scan with { Blocker = "distance" }, 2));
        Assert.Null(AuroraShopScreen.ScanCommand(scan with { ChapterComplete = true }, 2));
    }
}
