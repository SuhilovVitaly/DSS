using System.Collections.Immutable;
using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Motion;
using SkiaSharp;
using DeepSpaceSaga.Client.UI;
using DeepSpaceSaga.Client.UI.Screens.GameSession;
using DeepSpaceSaga.Engine.Scenario;
using DeepSpaceSaga.Engine.Content;

namespace DeepSpaceSaga.Client.Tests;

[Collection("InterfaceLog")]
public sealed class Ep0053Us0008Tk0004Tests
{
    [Theory]
    [InlineData(2560, 1440)]
    [InlineData(1920, 1080)]
    [InlineData(1280, 720)]
    public void M100ShowsSeparateArrivalSignals(int width, int height)
    {
        var scope = ScenarioContent.Load(Path.Combine(TestPaths.ClientOutput, "Scenarios/AuroraV2/scenario.json"), "aurora")!;
        using var locale = Localization.UseLocaleForTests("Russian", scope.Russian);
        var system = AuroraSystem.Create(320032);
        var knowledge = new AuroraKnowledge("opening", [.. system.Bodies.Select(b => b.Id)],
            new("aurora-17b", system.BeaconX, system.BeaconY, SurveySource.FleetBeacon),
            new("SPC-0002", system.StationX, system.StationY, SurveySource.StationEmission));
        var objects = ImmutableArray.CreateBuilder<ObjectMotionSnapshot>();
        double course = (Math.Atan2(system.StationX - system.BeaconX, system.BeaconY - system.StationY) * 180 / Math.PI + 360) % 360;
        objects.Add(new("Rescue", system.BeaconX, system.BeaconY, 1, course, DisplayName: "Rescue", RenderObjectType: SpaceObjectType.PlayerShip));
        objects.Add(new("SPC-0002", system.StationX, system.StationY, 0, 0, ObjectType: SpaceObjectType.Station,
            RenderObjectType: SpaceObjectType.Station, DisplayName: "Aurora"));
        var (map, survey) = system.Project(knowledge, objects, 0);
        var buffer = new SnapshotBuffer(() => 0);
        buffer.Update(new AuthoritativeSnapshot(1, 0, SimulationSpeed.Speed0, objects.ToImmutable(), "Rescue",
            SolarSystemMap: map, DemoCampaign: new(1, 1) { Survey = survey }));
        var screen = new GameSessionScreen(buffer, new LinearMotionPredictor(),
            mapSettings: TacticalMapSettings.Load(Path.Combine(TestPaths.ClientOutput, "Settings.json")));
        using var bitmap = new SKBitmap(width, height);
        using var canvas = new SKCanvas(bitmap);
        screen.Render(canvas, bitmap.Width, bitmap.Height);
        var preset = screen.ScaleButtonRects[3];
        screen.OnMouseDown(preset.MidX, preset.MidY);
        screen.Render(canvas, bitmap.Width, bitmap.Height);
        if (width == 2560 && Environment.GetEnvironmentVariable("DSS_M100_CAPTURE") is { } path)
        {
            using var file = File.Create(path);
            bitmap.Encode(file, SKEncodedImageFormat.Png, 100);
        }
        var port = new FutureTrajectoryPoint(system.StationX, system.StationY);
        Assert.Equal(port, screen.DisplayedPlayerTrajectoryEnd);
        Assert.Equal(port, screen.ExternalPlayerTrajectory[^1]);
        double ppu = screen.CameraPixelsPerWorldUnit;
        Assert.InRange(system.BeaconY * ppu, 860, 864);
        if (height == 1440) Assert.InRange(bitmap.Height / 2 - screen.CameraFocusY * ppu, 100, 250);
        Assert.DoesNotContain(survey.LocalBeacon.Id, screen.OffscreenMarkerIds);
        Assert.DoesNotContain(survey.StationSignal.Id, screen.OffscreenMarkerIds);
        Assert.False(screen.OpeningStationLabel.IsEmpty);
        Assert.False(screen.BeaconLabel.IsEmpty);
        Assert.False(screen.OpeningStationLabel.IntersectsWith(screen.BeaconLabel));
    }

    [Fact]
    public void MapAcceptance()
    {
        var package = ScenarioContent.Load(Path.Combine(TestPaths.ClientOutput, "Scenarios/AuroraV2/scenario.json"), "aurora")!;
        foreach (var locale in new[] { package.Russian, package.English })
        {
            Assert.NotEqual(locale["Aurora.Map.StationEmission"], locale["Aurora.Map.FleetBeacon"]);
            Assert.DoesNotContain("AR-WRECKS", locale["Aurora.Map.FleetBeacon"]);
        }
        var system = AuroraSystem.Create(320032);
        var settings = new TacticalMapSettings();
        var overview = settings.ForAurora(82640 * 16).Validate();
        double ppu = overview.ScaleTargets[3];
        Assert.InRange(system.BeaconX * ppu, 280, 283);
        Assert.InRange(system.BeaconY * ppu, 860, 864);
        Assert.InRange(system.Bodies.Single(b => b.Id == "AR-TERRA").Elements.SemiMajorAxis * ppu, 230, 232);
        Assert.InRange(double.Hypot(system.StationX - system.BeaconX, system.StationY - system.BeaconY) * ppu, 18, 19);
        Assert.Equal(settings.MaximumPpu, overview.MaximumPpu);
        Assert.Equal(GameSessionScreen.SignalDistance(system.StationX, system.StationY, system.BeaconX, system.BeaconY),
            GameSessionScreen.SignalDistance(10640, 0, 0, 0));
        Assert.NotEqual(GameSessionScreen.SignalDistance(0, 0, 0, 0), GameSessionScreen.SignalDistance(10640, 0, 0, 0));
    }
}
