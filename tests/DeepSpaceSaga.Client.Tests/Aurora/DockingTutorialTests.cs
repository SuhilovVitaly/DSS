using DeepSpaceSaga.Client.UI;
using DeepSpaceSaga.Client.UI.Screens;
using DeepSpaceSaga.Client.UI.Screens.GameSession;
using DeepSpaceSaga.Client.UI.Screens.TacticalBattle;
using DeepSpaceSaga.Client.UI.Screens.Tutorial;
using DeepSpaceSaga.Client.Tests.Tutorial;
using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Engine.Content;
using DeepSpaceSaga.Motion;
using Silk.NET.Input;
using SkiaSharp;

namespace DeepSpaceSaga.Client.Tests;

[Collection("InterfaceLog")]
public sealed class DockingTutorialTests
{
    [Fact]
    public void DispatchPortraitMatchesTheStationBeforeAndAfterFirstContact()
    {
        string root = TestPaths.ClientOutput;
        using var game = EngineContentLoader.CreateEngineFromScenarioFile(Path.Combine(root, "Settings.json"),
            Path.Combine(root, "Scenarios/AuroraV2/scenario.json"));
        using var owner = new ScenarioResources(game.CaptureScenarioResources()!);
        using var selected = owner.UseForTests();
        using var expected = owner.Copy("asset:dispatch");
        Assert.NotNull(expected);
        using var tutorial = new DockingTutorial(null);
        tutorial.Activate(null);
        Assert.Equal(expected.Bytes, tutorial.Portrait!.Bytes);
        var station = game.CaptureSnapshot().Objects.Single(o => o.ObjectId == "SPC-0002");
        tutorial.Activate(station);
        Assert.Equal("Marina Ayala", station.DockOperatorDisplayName);
        Assert.Equal(station.DockOperatorPortraitImage, tutorial.Operator.Portrait);
        Assert.Equal(expected.Bytes, tutorial.Portrait!.Bytes);
    }

    [Theory]
    [InlineData(1280, 720, 1f, "Russian")]
    [InlineData(1920, 1080, 1f, "Russian")]
    [InlineData(1920, 1080, 1.5f, "English")]
    [InlineData(1280, 720, 1.5f, "Russian")]
    [InlineData(2560, 1440, 1.2f, "Russian")]
    [InlineData(1920, 1080, 2f, "English")]
    [InlineData(1600, 900, .8f, "Russian")]
    public void ShuttleLessonTracksFlightAndDoesNotStealMapInput(int w, int h, float scale, string language)
    {
        var scope = ScenarioContent.Load(Path.Combine(TestPaths.ClientOutput, "Scenarios/AuroraV2/scenario.json"), "aurora")!;
        using var locale = Localization.UseLocaleForTests(language, language == "Russian" ? scope.Russian : scope.English);
        var station = new ObjectMotionSnapshot("SPC-0002", -2000, 0, 0, 0, DisplayName: "Aurora",
            DockOperatorDisplayName: "Marina Ayala", DockOperatorPortraitImage: scope.Manifest.Assets!["dispatch"]["shared:".Length..],
            RenderObjectType: SpaceObjectType.Station) { DockingRangeKm = 200 };
        var ship = new ObjectMotionSnapshot("Rescue", 0, 0, 1, 270, DisplayName: "Rescue",
            RenderObjectType: SpaceObjectType.PlayerShip);
        var survey = new AuroraSurvey([], new("beacon", 10000, 0, SurveySource.FleetBeacon),
            new(station.ObjectId, station.X, station.Y, SurveySource.StationEmission));
        var campaign = new DemoCampaignSnapshot(1, 1) { Survey = survey, Aurora = new("rescued", station.ObjectId) };
        var commands = new[] { ShipEngineCommandTypes.SpeedSynchronization, ShipEngineCommandTypes.DirectionSynchronization,
            NavigationComputerCommandTypes.Dock };
        var module = new InstalledModuleSnapshot("nav", "nav", "Navigation", 1, [.. commands], "On", StructurePoints: 80,
            Commands: [.. commands.Select(id => new ModuleCommandSnapshot(id, id, "object"))]);
        var buffer = new SnapshotBuffer(() => 0);
        ulong sequence = 0;
        void Publish(SimulationSpeed speed = SimulationSpeed.Speed0, bool hasThrust = true) =>
            buffer.Update(new(++sequence, 0, speed, [ship, station], ship.ObjectId,
                InstalledModules: [module], DemoCampaign: campaign)
            {
                RescueShuttle = new(ship.ObjectId, 1, 125, 1000, hasThrust)
            });
        Publish();
        string? settings = Environment.GetEnvironmentVariable("DSS_VALIDATION_ROOT") is { } root
            ? Path.Combine(root, $"dock-{Guid.NewGuid():N}.json") : null;
        var screen = new GameSessionScreen(buffer, new LinearMotionPredictor(), timestampProvider: () => 0, uiScale: scale)
        {
            TutorialSettingsPath = settings
        };
        screen.OnActivated();
        using var bitmap = new SKBitmap(w, h);
        using var canvas = new SKCanvas(bitmap);
        void Draw() => screen.Render(canvas, w, h);
        Draw();
        var tutorial = Assert.IsType<DockingTutorial>(screen.ActiveDockTutorial);
        Assert.Equal("Approach", tutorial.Step);
        Assert.Equal(language == "Russian" ? "Марина Айяла" : "Marina Ayala", Localization.Get(tutorial.Operator.NameKey));
        Assert.Equal("Dialogue.Duty.DockOperator", tutorial.Operator.RoleKey);
        Assert.Contains("/Marina_Ayala/OXBLOODAEGIS/", tutorial.Operator.Portrait);
        Assert.NotNull(tutorial.Portrait);
        AssertBattleSize(tutorial, w, h, scale);
        var maximum = screen.SpeedButtonRects[^1];
        Assert.Equal(SimulationSpeed.Speed4, screen.SpeedOptions[^1]);
        Assert.True(tutorial.Bounds("highlight").Contains(maximum.MidX, maximum.MidY));
        if (Environment.GetEnvironmentVariable("DSS_COMMS_CAPTURE") is { } capture)
        {
            using var file = File.Create(Path.Combine(capture, $"approach-{w}-{scale * 100}.png"));
            bitmap.Encode(file, SKEncodedImageFormat.Png, 100);
        }
        Publish(SimulationSpeed.Speed3);
        Draw();
        Assert.Equal("Approach", tutorial.Step);
        screen.OnMouseDown(maximum.MidX * scale, maximum.MidY * scale);
        Assert.Equal(SimulationSpeed.Speed4, buffer.CurrentSpeed);
        Publish(SimulationSpeed.Speed4);
        Draw();
        Assert.Equal("Cruise", tutorial.Step);
        Assert.True(tutorial.Bounds("highlight").IsEmpty);
        Publish(hasThrust: false);
        Draw();
        Assert.Null(screen.ActiveDockTutorial);
        var preset = screen.ScaleButtonRects[1];
        screen.OnMouseDown(preset.MidX * scale, preset.MidY * scale);
        campaign = campaign with { Aurora = new("rescued", station.ObjectId, ArrivalReached: true) };
        Publish();
        Draw();
        Assert.Equal("Speed", tutorial.Step);
        Assert.True(tutorial.Expanded);
        Assert.True(screen.IsModuleCommandEnabled(commands[0]));
        Assert.False(tutorial.Bounds("portrait").IsEmpty);
        Assert.True(tutorial.Bounds("panel").Left >= screen.CommandsPanel.CaptionRect.Right);
        Assert.False(tutorial.Bounds("panel").IntersectsWith(screen.ObjectInfoPanel.CaptionRect));
        if (Environment.GetEnvironmentVariable("DSS_COMMS_CAPTURE") is { } directory)
        {
            using var file = File.Create(Path.Combine(directory, $"dock-{w}-{scale * 100}.png"));
            bitmap.Encode(file, SKEncodedImageFormat.Png, 100);
        }
        void Click(string key)
        {
            var rect = tutorial.Bounds(key);
            Assert.False(rect.IsEmpty);
            screen.OnMouseDown(rect.MidX * scale, rect.MidY * scale);
            Draw();
        }
        Click("ack");
        Assert.False(tutorial.Expanded);
        Click("chip");
        Assert.True(tutorial.Expanded);
        Click("hints");
        Assert.False(tutorial.Enabled);
        if (settings != null) Assert.False(TutorialHintsPreference.Read(settings));
        Assert.Equal(ScreenEvent.None, screen.OnKeyDown(Key.H));
        Draw();
        Assert.True(tutorial.JournalOpen);
        var log = tutorial.Bounds("journal");
        Assert.True(log.Top > tutorial.Bounds("chip").Bottom && log.Bottom * scale <= h);
        Assert.True(tutorial.Wheel(log.MidX, log.MidY, 1));
        Click("journal-close");
        Assert.False(tutorial.JournalOpen);
        screen.OnKeyDown(Key.H);
        Assert.Equal(ScreenEvent.None, screen.OnKeyDown(Key.Escape));
        Assert.False(tutorial.JournalOpen);
        Click("chip");
        Assert.True(tutorial.Enabled);
        if (settings != null)
        {
            Assert.True(TutorialHintsPreference.Read(settings));
            File.Delete(settings);
        }
        Assert.Equal(station.ObjectId, screen.SelectedObjectId);
        ship = ship with { ActiveEngineCommandType = commands[0] };
        Publish();
        Draw();
        Assert.Equal("Resume", tutorial.Step);
        var normal = screen.SpeedButtonRects[1];
        Assert.True(tutorial.Bounds("highlight").Contains(normal.MidX, normal.MidY));
        ship = ship with { ActiveEngineCommandType = null, SpeedKmS = 0 };
        Publish();
        Draw();
        Assert.Equal("Direction", tutorial.Step);
        ship = ship with { Direction = 0 };
        Publish();
        Draw();
        Assert.Equal("Request", tutorial.Step);
        campaign = campaign with { Aurora = new("freeport", station.ObjectId, AutoDock: true) };
        Publish();
        Draw();
        Assert.Equal("Running", tutorial.Step);
        Assert.Equal(station.DockOperatorPortraitImage, tutorial.Operator.Portrait);
        ship = ship with { IsDocked = true, DockedStationObjectId = station.ObjectId };
        Publish();
        Draw();
        Assert.Null(screen.ActiveDockTutorial);
        Assert.Equal(ScreenEvent.OpenGameMenu, screen.OnKeyDown(Key.Escape));
        screen.OnDeactivated();
        screen.OnRemoved();
    }

    private static void AssertBattleSize(DockingTutorial tutorial, int width, int height, float uiScale)
    {
        var viewport = BattleViewport.From(width, height);
        var battle = new TutorialSession(TutorialContentTests.Shipped());
        try
        {
            battle.Observe(TutorialCommsPanelTests.Move());
            var layout = TutorialCommsPanelTests.Draw(battle, viewport.Wd);
            foreach (string key in new[] { "portrait", "panel", "ack", "hints" })
            {
                var expected = layout.Rects["tutorial:" + key];
                var map = tutorial.Bounds(key);
                Assert.InRange(Math.Abs(expected.Width * viewport.S - map.Width * uiScale), 0, .01f);
                Assert.InRange(Math.Abs(expected.Height * viewport.S - map.Height * uiScale), 0, .01f);
            }
        }
        finally { battle.Release(); }
    }
}
