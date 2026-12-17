using DeepSpaceSaga.Client.UI.Screens;
using DeepSpaceSaga.Client.UI.Screens.GameSession;
using DeepSpaceSaga.Motion;
using DeepSpaceSaga.Contracts;
using Silk.NET.Input;
using SkiaSharp;

namespace DeepSpaceSaga.Client.Tests;

/// <summary>
/// Bottom-right Mechanics panel on GameSessionScreen: the "F" button opens Finance
/// (DB/Documentation/02-FirstRelease/Screens/Finance.md) and the "S" button opens Ship
/// (DB/Documentation/02-FirstRelease/Screens/Ship.md). Pause-on-open/resume-on-close is generic
/// SkiaWindow modal behavior (already covered by ModalPauseTests / ModalTransitionTests
/// for Settings/Save/Load) — not re-tested here. The FinanceScreen/ShipScreen overlays
/// themselves are covered in FinanceScreenTests.cs / ShipScreenTests.cs.
/// </summary>
public class MechanicsPanelTests
{
    private const int ScreenWidth = 1920;
    private const int ScreenHeight = 1080;

    private static GameSessionScreen CreateScreen()
    {
        var buffer = new SnapshotBuffer();
        var predictor = new LinearMotionPredictor();
        return new GameSessionScreen(buffer, predictor);
    }

    private static void RenderScreen(GameSessionScreen screen)
    {
        using var bitmap = new SKBitmap(ScreenWidth, ScreenHeight);
        using var canvas = new SKCanvas(bitmap);
        screen.Render(canvas, ScreenWidth, ScreenHeight);
    }

    // ── Layout ───────────────────────────────────────────────────

    [Fact]
    public void Finance_button_rect_is_populated_after_render()
    {
        var screen = CreateScreen();

        Assert.True(screen.LastFinanceButtonRect.Width == 0);

        RenderScreen(screen);

        Assert.True(screen.LastFinanceButtonRect.Width > 0);
        Assert.True(screen.LastFinanceButtonRect.Height > 0);
        Assert.True(screen.LastMechanicsPanelRect.Contains(screen.LastFinanceButtonRect));
    }

    [Fact]
    public void Ship_button_rect_is_populated_after_render()
    {
        var screen = CreateScreen();

        Assert.True(screen.LastShipButtonRect.Width == 0);

        RenderScreen(screen);

        Assert.True(screen.LastShipButtonRect.Width > 0);
        Assert.True(screen.LastShipButtonRect.Height > 0);
        Assert.True(screen.LastMechanicsPanelRect.Contains(screen.LastShipButtonRect));
    }

    [Fact]
    public void Finance_and_ship_buttons_sit_side_by_side_without_overlapping()
    {
        var screen = CreateScreen();
        RenderScreen(screen);

        var finance = screen.LastFinanceButtonRect;
        var ship = screen.LastShipButtonRect;

        Assert.Equal(finance.Top, ship.Top);
        Assert.Equal(finance.Bottom, ship.Bottom);
        Assert.True(finance.Right <= ship.Left, "F button should be to the left of the S button");
    }

    [Fact]
    public void Mechanics_panel_is_above_the_clock_at_the_right_edge()
    {
        var screen = CreateScreen();
        RenderScreen(screen);

        var rect = screen.LastMechanicsPanelRect;
        Assert.Equal(ScreenWidth - 8, rect.Right);
        Assert.Equal(screen.LastSpeedPanelRect.Right, rect.Right);
        Assert.Equal(screen.LastGameTimeRect.Top - 8, rect.Bottom);
    }

    [Theory]
    [InlineData(1280, 720, 1f)]
    [InlineData(1280, 720, 1.2f)]
    [InlineData(1280, 720, 1.5f)]
    [InlineData(1920, 1080, 1.5f)]
    [InlineData(2560, 1440, 1f)]
    [InlineData(2560, 1440, 1f, true)]
    public void ActiveRouteLeavesOnlyMechanicsAboveTheClockAndKeepsNavigationAvailable(int width, int height, float scale, bool approach = false)
    {
        var ship = new ObjectMotionSnapshot("p", 0, 0, .7, 54, RenderObjectType: SpaceObjectType.PlayerShip);
        var point = approach ? new FlightPoint(null, null, "port") : new FlightPoint(250, -500);
        var request = new FlightRequest(FlightModes.Route, Points: [point], FinalMode: FlightFinal.Pass, PilotSpeed: true);
        var order = RoutePlan.Select(new("flight", "p", "engine", request), 0);
        var buffer = new SnapshotBuffer();
        buffer.Update(new AuthoritativeSnapshot(1, 0, SimulationSpeed.Speed0,
            [ship, new("port", 800, -600, 0, 0, RenderObjectType: SpaceObjectType.Station)], "p",
            InstalledModules: [new("engine", "module.engine.drive", "motor", 0,
                [ShipEngineCommandTypes.FlightOrder], PowerState: "On", StructurePoints: 100, EngineMotion: new(6, .4, 4))],
            Flight: order));
        var screen = new GameSessionScreen(buffer, new LinearMotionPredictor(), uiScale: scale);
        using var bitmap = new SKBitmap(width, height);
        using var canvas = new SKCanvas(bitmap);
        screen.Render(canvas, width, height);
        Assert.True(screen.SpeedStripRect.IsEmpty);
        Assert.False(screen.SpeedDial.IsEmpty);
        Assert.False(screen.CourseDial.IsEmpty);
        Assert.False(screen.ApproachToButton.IsEmpty);
        Assert.False(screen.NavigationSnapshotButton.IsEmpty);
        Assert.True(screen.LastMechanicsPanelRect.Contains(screen.NavigationSnapshotButton));
        Assert.False(screen.NavigationSnapshotButton.IntersectsWith(screen.LastTempCharacterImageButtonRect));
        Assert.False(screen.NavigationSnapshotButton.IntersectsWith(screen.LastJournalButtonRect));
        Assert.False(screen.LastMechanicsPanelRect.IntersectsWith(screen.SyncCourseButton));
        Assert.False(screen.LastMechanicsPanelRect.IntersectsWith(screen.CourseDial));
        Assert.False(screen.LastMechanicsPanelRect.IntersectsWith(screen.HoldCourseButton));
        Assert.Equal(order, screen.CurrentFlightCard.Active);
        var stack = new[] { screen.LastMechanicsPanelRect, screen.LastGameTimeRect, screen.MapToolbarRect, screen.LastSpeedPanelRect };
        foreach (var rect in stack)
        {
            Assert.False(rect.IsEmpty);
            Assert.Equal(width / scale - 8, rect.Right, 2);
            Assert.InRange(rect.Top, 0, height / scale);
            Assert.False(rect.IntersectsWith(screen.ObjectInfoPanel.BodyRect));
            Assert.False(rect.IntersectsWith(screen.CommandsPanel.BodyRect));
        }
        for (int i = 1; i < stack.Length; i++) Assert.True(stack[i - 1].Bottom < stack[i].Top);
        ScreenEvent Click(SKRect r) => screen.OnMouseDown(r.MidX * scale, r.MidY * scale);
        Assert.Equal(ScreenEvent.OpenFinance, Click(screen.LastFinanceButtonRect));
        Assert.Equal(ScreenEvent.OpenShip, Click(screen.LastShipButtonRect));
        Assert.Equal(ScreenEvent.OpenContracts, Click(screen.LastJournalButtonRect));
        if (!screen.LastTempCharacterImageButtonRect.IsEmpty)
            Assert.Equal(ScreenEvent.OpenTempCharacterImage, Click(screen.LastTempCharacterImageButtonRect));
        if (width == 2560)
        {
            // The old speed presets, flight card and pause button must not consume map input.
            foreach (float offset in new[] { 60f, 148f, 256f })
            {
                double before = screen.CameraPixelsPerWorldUnit;
                screen.OnMouseWheel(width - 385, screen.LastMechanicsPanelRect.Top - offset, -1);
                Assert.NotEqual(before, screen.CameraPixelsPerWorldUnit);
            }
        }
    }

    // ── Click opens Finance ──────────────────────────────────────

    [Fact]
    public void Click_on_finance_button_returns_OpenFinance()
    {
        var screen = CreateScreen();
        RenderScreen(screen);

        float bx = screen.LastFinanceButtonRect.MidX;
        float by = screen.LastFinanceButtonRect.MidY;

        var result = screen.OnMouseDown(bx, by);
        Assert.Equal(ScreenEvent.OpenFinance, result);
    }

    [Fact]
    public void Click_on_finance_button_does_not_pan_camera()
    {
        var screen = CreateScreen();
        RenderScreen(screen);

        double focusXBefore = screen.CameraFocusX;
        double focusYBefore = screen.CameraFocusY;

        float bx = screen.LastFinanceButtonRect.MidX;
        float by = screen.LastFinanceButtonRect.MidY;
        screen.OnMouseDown(bx, by);

        Assert.Equal(focusXBefore, screen.CameraFocusX);
        Assert.Equal(focusYBefore, screen.CameraFocusY);
    }

    // ── Click opens Ship ─────────────────────────────────────────

    [Fact]
    public void Click_on_ship_button_returns_OpenShip()
    {
        var screen = CreateScreen();
        RenderScreen(screen);

        float bx = screen.LastShipButtonRect.MidX;
        float by = screen.LastShipButtonRect.MidY;

        var result = screen.OnMouseDown(bx, by);
        Assert.Equal(ScreenEvent.OpenShip, result);
    }

    [Fact]
    public void Click_on_ship_button_does_not_pan_camera()
    {
        var screen = CreateScreen();
        RenderScreen(screen);

        double focusXBefore = screen.CameraFocusX;
        double focusYBefore = screen.CameraFocusY;

        float bx = screen.LastShipButtonRect.MidX;
        float by = screen.LastShipButtonRect.MidY;
        screen.OnMouseDown(bx, by);

        Assert.Equal(focusXBefore, screen.CameraFocusX);
        Assert.Equal(focusYBefore, screen.CameraFocusY);
    }

    // ── Ctrl+F opens Finance / Ctrl+S opens Ship ──────────────────

    [Fact]
    public void Ctrl_F_key_returns_OpenFinance()
    {
        var screen = CreateScreen();

        screen.OnKeyDown(Key.ControlLeft);
        var result = screen.OnKeyDown(Key.F);
        Assert.Equal(ScreenEvent.OpenFinance, result);
    }

    [Fact]
    public void Ctrl_S_key_returns_OpenShip()
    {
        var screen = CreateScreen();

        screen.OnKeyDown(Key.ControlLeft);
        var result = screen.OnKeyDown(Key.S);
        Assert.Equal(ScreenEvent.OpenShip, result);
    }

    // ── Escape still works alongside the new buttons ─────────────

    [Fact]
    public void Escape_still_returns_OpenGameMenu_with_mechanics_panel_present()
    {
        var screen = CreateScreen();
        RenderScreen(screen);

        var result = screen.OnKeyDown(Key.Escape);
        Assert.Equal(ScreenEvent.OpenGameMenu, result);
    }
}
