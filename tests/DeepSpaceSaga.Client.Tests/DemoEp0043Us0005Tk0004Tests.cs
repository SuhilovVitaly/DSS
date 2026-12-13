using DeepSpaceSaga.Client.UI.Screens.Contracts;
using DeepSpaceSaga.Client.UI.Screens.GameSession;
using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Motion;
using SkiaSharp;

namespace DeepSpaceSaga.Client.Tests;

public class DemoEp0043Us0005Tk0004Tests
{
    private static DemoCampaignSnapshot Campaign => new(1, 1)
    {
        Story = new() { OpeningInvestigation = new(12000, 100, DemoOpeningPhase.Guidance, "station", "Transit", "Demo.Opening.FindPilots", "Demo.Opening.RefuelAt") }
    };

    private static AuthoritativeSnapshot World(double stationX) => new(1, 0, SimulationSpeed.Speed0,
        [new("ship", 0, 0, 0, 0, RenderObjectType: "PlayerShip"), new("station", stationX, 0, 0, 0, RenderObjectType: "Station")], "ship",
        InstalledModules: [new("engine", "engine", "Engine", 0, [NavigationComputerCommandTypes.Approach], "On", "Ready", 100,
            Commands: [new(NavigationComputerCommandTypes.Approach, "Approach", "object")])], DemoCampaign: Campaign);

    [Fact]
    public async Task MapShowsBothTargetsWithoutSubmittingRoute()
    {
        var connection = new PoiMapSelectionTests.RecordingConnection();
        await using var handle = new GameSessionHandle(connection);
        var snapshot = World(10000);
        handle.Buffer.Update(snapshot);
        var map = new GameSessionScreen(handle.Buffer, new LinearMotionPredictor(), handle);
        using var bitmap = new SKBitmap(1920, 1080);
        using var canvas = new SKCanvas(bitmap);
        map.Render(canvas, bitmap.Width, bitmap.Height);
        Assert.Contains("demo-opening-outpost", map.OffscreenMarkerIds);
        Assert.Contains("station", map.OffscreenMarkerIds);
        Assert.Equal(0, connection.Actions);
        handle.Buffer.Update(snapshot with { SnapshotSequence = 2, DemoCampaign = null });
        map.Render(canvas, bitmap.Width, bitmap.Height);
        Assert.DoesNotContain("demo-opening-outpost", map.OffscreenMarkerIds);
    }

    [Theory]
    [InlineData("English", "captured pilots", "Refuel")]
    [InlineData("Russian", "пленных пилотов", "Заправиться")]
    public void JournalShowsRescueAndRefuelMilestone(string language, string rescue, string fuel)
    {
        using var locale = DemoContentProbe.UseLanguage(language);
        Assert.Null(new ContractsScreen().OpeningJournal);
        var journal = new ContractsScreen(campaign: () => Campaign).OpeningJournal!.Value;
        Assert.Contains(rescue, journal.Goal);
        Assert.Contains(fuel, journal.NextStep);
        Assert.Contains("Transit", journal.NextStep);
        Assert.DoesNotContain("{stationName}", journal.NextStep);
    }

    [Fact]
    public async Task RecommendedStationRemainsSelectableInSystemView()
    {
        var connection = new PoiMapSelectionTests.RecordingConnection();
        await using var handle = new GameSessionHandle(connection);
        var world = LocalClusterMapTests.Snapshot(12);
        var story = Campaign.Story!;
        var snapshot = world with
        {
            DemoCampaign = Campaign with
            {
                Story = story with
                { OpeningInvestigation = story.OpeningInvestigation! with { RecommendedStationId = "s8" } }
            },
            SolarSystemMap = new(2, 42, 1000000, [new("belt", 650000, 750000, 42)], [], []),
            ClusterMap = world.ClusterMap! with { RulesVersion = 2, Geography = new(4, 1, 1, 3) }
        };
        handle.Buffer.Update(snapshot);
        var map = new GameSessionScreen(handle.Buffer, new LinearMotionPredictor(), handle);
        using var bitmap = new SKBitmap(1920, 1080);
        using var canvas = new SKCanvas(bitmap);
        map.Render(canvas, bitmap.Width, bitmap.Height);
        Assert.True(map.FitMapView(MapFitMode.System));
        map.Render(canvas, bitmap.Width, bitmap.Height);
        Assert.DoesNotContain("s8", map.AggregatedMapObjectIds);
        var label = map.OpeningStationLabel;
        Assert.False(label.IsEmpty);
        map.OnMouseDown(label.MidX, label.MidY);
        map.OnMouseUp(label.MidX, label.MidY);
        Assert.Equal("s8", map.SelectedObjectId);
        Assert.Equal(0, connection.Actions);
    }

    [Fact]
    public async Task PlayerCanSelectStationAndPlotRoute()
    {
        var connection = new PoiMapSelectionTests.RecordingConnection();
        await using var handle = new GameSessionHandle(connection);
        handle.Buffer.Update(World(200));
        var map = new GameSessionScreen(handle.Buffer, new LinearMotionPredictor(), handle);
        using var bitmap = new SKBitmap(1920, 1080);
        using var canvas = new SKCanvas(bitmap);
        void Frame() => map.Render(canvas, bitmap.Width, bitmap.Height);
        void Click(float x, float y) { map.OnMouseMove(x, y); map.OnMouseDown(x, y); map.OnMouseUp(x, y); Frame(); }
        Frame();
        Click(1160, 540);
        Assert.Equal("station", map.SelectedObjectId);
        var navigation = Assert.Single(map.CommandsPanel.CommandPanelRows, row => row.Name == "Navigation");
        if (!navigation.Opened) Click(navigation.CaptionRect.MidX, navigation.CaptionRect.MidY);
        var button = Assert.Single(map.CommandsPanel.AllCommandButtons, b => b.CommandTypeId == NavigationComputerCommandTypes.Approach);
        Assert.True(button.Enabled);
        Assert.Equal(0, connection.Actions);
        Click(button.Rect.MidX, button.Rect.MidY);
        Assert.Equal(1, connection.Actions);
    }
}
