using DeepSpaceSaga.Client.UI;
using DeepSpaceSaga.Client.UI.Screens.GameSession;
using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Engine.Content;
using DeepSpaceSaga.Motion;
using SkiaSharp;

namespace DeepSpaceSaga.Client.Tests;

[Collection("InterfaceLog")]
public sealed class DockingZoneTests
{
    private const int Width = 1920, Height = 1080;

    [Theory]
    [InlineData("Rescue")]
    [InlineData("SPC-0002")]
    public void OpenStationFadesToTransparentAtTwoHundredKm(string selected)
    {
        var scope = ScenarioContent.Load(Path.Combine(TestPaths.ClientOutput, "Scenarios/AuroraV2/scenario.json"), "aurora")!;
        using var locale = Localization.UseLocaleForTests("Russian", scope.Russian);
        using var open = Render(200, selected);
        using var closed = Render(null, selected);
        // At 0.1 px per world unit the station is 300 px left of the ship and the radius is 200 px.
        int GreenGain(int dy) => open.GetPixel(671, 540 - dy).Green - closed.GetPixel(671, 540 - dy).Green;
        Assert.True(GreenGain(30) > GreenGain(110));
        Assert.True(GreenGain(110) > GreenGain(180));
        Assert.True(GreenGain(180) > 0);
        Assert.Equal(0, GreenGain(200));
        Assert.Equal(0, GreenGain(230));
        if (selected == "Rescue" && Environment.GetEnvironmentVariable("DSS_DOCKING_CAPTURE") is { } path)
        {
            using var file = File.Create(path);
            open.Encode(file, SKEncodedImageFormat.Png, 100);
        }
    }

    [Fact]
    public void DockedShipAndDestroyedStationHaveNoZone()
    {
        using var closed = Render(null);
        using var docked = Render(200, docked: true);
        using var destroyed = Render(200, destroyed: true);
        Assert.Equal(closed.GetPixel(671, 430), docked.GetPixel(671, 430));
        Assert.Equal(closed.GetPixel(671, 430), destroyed.GetPixel(671, 430));
    }

    [Fact]
    public void ZoomedInZoneCanEnterViewBeforeStationMarker()
    {
        using var open = Render(200, overview: false);
        using var closed = Render(null, overview: false);
        // At 1 px per world unit the centre is at (-290,540) and the rim at x=1710.
        Assert.True(open.GetPixel(1350, 580).Green > closed.GetPixel(1350, 580).Green);
        Assert.Equal(closed.GetPixel(1720, 580), open.GetPixel(1720, 580));
    }

    private static SKBitmap Render(double? km, string selected = "Rescue", bool docked = false,
        bool destroyed = false, bool overview = true)
    {
        var ship = new ObjectMotionSnapshot("Rescue", 0, 0, 1, 270, DisplayName: "Rescue",
            RenderObjectType: SpaceObjectType.PlayerShip, IsDocked: docked);
        var station = new ObjectMotionSnapshot("SPC-0002", overview ? -3000 : -1250, 0, 0, 0,
            DisplayName: "Aurora", RenderObjectType: SpaceObjectType.Station, IsDestroyed: destroyed)
        { DockingRangeKm = km };
        var survey = new AuroraSurvey([], new("beacon", 10000, 0, SurveySource.FleetBeacon),
            new(station.ObjectId, station.X, station.Y, SurveySource.StationEmission));
        var buffer = new SnapshotBuffer(() => 0);
        buffer.Update(new AuthoritativeSnapshot(1, 0, SimulationSpeed.Speed0, [ship, station], ship.ObjectId,
            SelectedObjectId: selected, DemoCampaign: new(1, 1) { Survey = survey }));
        var screen = new GameSessionScreen(buffer, new LinearMotionPredictor(), timestampProvider: () => 0);
        var bitmap = new SKBitmap(Width, Height);
        using var canvas = new SKCanvas(bitmap);
        screen.Render(canvas, Width, Height);
        if (overview)
        {
            var scale = screen.ScaleButtonRects[1];
            screen.OnMouseDown(scale.MidX, scale.MidY);
            screen.Render(canvas, Width, Height);
            if (!destroyed && !docked)
                Assert.Equal(new FutureTrajectoryPoint(station.X, station.Y), screen.DisplayedPlayerTrajectoryEnd);
        }
        Assert.Equal(overview ? .1 : 1, screen.CameraPixelsPerWorldUnit, 6);
        screen.OnDeactivated();
        return bitmap;
    }
}
