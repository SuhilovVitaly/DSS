using System.Collections.Concurrent;
using System.Reflection;
using System.Text.Json;
using DeepSpaceSaga.Client.UI;
using DeepSpaceSaga.Client.UI.Screens;
using DeepSpaceSaga.Client.UI.Screens.GameSession;
using DeepSpaceSaga.Client.UI.Screens.MainMenu;
using DeepSpaceSaga.Client.UI.Screens.ScenarioSelect;
using DeepSpaceSaga.Client.UI.Screens.TacticalBattle;
using DeepSpaceSaga.Client.UI.Screens.Tutorial;
using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Engine;
using DeepSpaceSaga.Engine.LocalClient;
using Silk.NET.Input;
using SkiaSharp;

namespace DeepSpaceSaga.Client.Tests.TacticalBattle;

/// <summary>EP-0027-US-0001-TK-0001: New game without saves opens the tutorial battle directly.</summary>
[Collection("InterfaceLog")]
public sealed class TutorialFlowTests
{
    private static string TutorialPath => Path.Combine(AppContext.BaseDirectory, "Scenarios", "Tutorial", "scenario.json");

    [Fact]
    public async Task NewGameWithoutSavesStartsTutorialBattleAndNeverShowsTheMap()
    {
        await using var fixture = new TutorialFixture();

        await fixture.Route(ScreenEvent.NewGame);

        var battle = Assert.IsType<TacticalBattleScreen>(fixture.Screens.Current);
        Assert.True(battle.Flow.IsTutorial);
        Assert.False(battle.IsSetup);
        Assert.Equal(TutorialPath, Assert.Single(fixture.CreatedPaths));
        Assert.Equal(TacticalBattlePhase.Move, battle.Flow.State!.Phase);
        Assert.Equal(SkiaWindow.TutorialBattleSeed, battle.Flow.State.Seed);
        Assert.Equal(TacticalBattleMetrics.DirectoryPath, battle.Tutorial!.MetricsDirectory); // step events next to the battle report
        Assert.True(fixture.Engine!.IsTacticalBattleActive);
        Assert.Equal(1, fixture.Proxy!.Starts);
        Assert.Equal(2, fixture.Screens.Count);
        Assert.IsType<GameSessionScreen>(fixture.Screens.UnderCurrent);
        Assert.Same(battle, Assert.Single(fixture.Screens.VisibleBottomToTop()));
        Assert.Equal(1, fixture.Depth);
        Assert.Equal(SimulationSpeed.Speed0, fixture.Engine.CurrentSpeed);
        // Every awaited engine call of the start sequence happened while the main menu was still on screen.
        Assert.NotEmpty(fixture.Proxy.ScreensAtCalls);
        Assert.All(fixture.Proxy.ScreensAtCalls, screen => Assert.Equal(typeof(MainMenuScreen), screen));
    }

    [Fact]
    public async Task NewGameWithSavesOpensScenarioSelectAsBefore()
    {
        await using var fixture = new TutorialFixture(saves: [new SaveSlotInfo("slot-1", "slot 1", DateTime.UtcNow)]);

        await fixture.Route(ScreenEvent.NewGame);

        Assert.IsType<ScenarioSelectScreen>(fixture.Screens.Current);
        Assert.Equal(1, fixture.Screens.Count);
        Assert.Empty(fixture.CreatedPaths);
        Assert.Null(fixture.Session);
    }

    [Theory]
    [InlineData(StartFailure.SessionThrows, "tutorial scenario is broken")]
    [InlineData(StartFailure.BattleRejected, "Tutorial battle was rejected: Unsupported")]
    public async Task TutorialStartFailureReturnsToMainMenuAndDisposesSession(StartFailure failure, string reason)
    {
        await using var fixture = new TutorialFixture(failure: failure);
        long logLength = File.Exists(InterfaceLog.FileName) ? new FileInfo(InterfaceLog.FileName).Length : 0;

        await fixture.Route(ScreenEvent.NewGame);

        Assert.IsType<MainMenuScreen>(fixture.Screens.Current);
        Assert.Equal(1, fixture.Screens.Count);
        Assert.Null(fixture.Session);
        Assert.Equal(0, fixture.Depth);
        await fixture.LastSessionDisposal.WaitAsync(TimeSpan.FromSeconds(10));
        if (fixture.Proxy is { } proxy)
        {
            Assert.True(proxy.Disposed);
            Assert.All(proxy.ScreensAtCalls, screen => Assert.Equal(typeof(MainMenuScreen), screen));
        }
        Assert.Contains("Tutorial start failed: " + reason, LogTailReader.ReadTail(logLength));
    }

    /// <summary>
    /// EP-maintenance-US-0022-TK-0002: when the tutorial itself is unavailable (no tutorial scenario, or the engine refuses the
    /// battle as <see cref="TacticalBattleRejectionCode.Unavailable"/>, which is also what a transport failure maps to), New Game
    /// without saves logs the reason and opens the scenario picker instead of leaving the player on the main menu.
    /// </summary>
    [Theory]
    [InlineData(StartFailure.NoTutorial, "Tutorial scenario is not available.")]
    [InlineData(StartFailure.BattleUnavailable, "Tutorial battle was rejected: Unavailable")]
    [InlineData(StartFailure.BattleThrows, "Tutorial battle was rejected: Unavailable")]
    public async Task UnavailableTutorialFallsBackToScenarioSelect(StartFailure failure, string reason)
    {
        await using var fixture = new TutorialFixture(failure: failure);
        long logLength = File.Exists(InterfaceLog.FileName) ? new FileInfo(InterfaceLog.FileName).Length : 0;

        await fixture.Route(ScreenEvent.NewGame);

        Assert.IsType<ScenarioSelectScreen>(fixture.Screens.Current);
        Assert.Equal(1, fixture.Screens.Count);
        Assert.Null(fixture.Session);
        Assert.Equal(0, fixture.Depth);
        await fixture.LastSessionDisposal.WaitAsync(TimeSpan.FromSeconds(10));
        if (failure == StartFailure.NoTutorial)
        {
            Assert.Empty(fixture.CreatedPaths);
            Assert.Null(fixture.Proxy);
        }
        else
        {
            Assert.Equal(1, fixture.Proxy!.Starts);
            Assert.True(fixture.Proxy.Disposed);
            Assert.False(fixture.Engine!.IsTacticalBattleActive);
        }
        Assert.Contains("Tutorial start failed: " + reason, LogTailReader.ReadTail(logLength));
    }

    /// <summary>
    /// EP-maintenance-US-0022-TK-0004: New Game asks only whether any save exists (never lists/parses the saves) and looks the
    /// tutorial scenario up off the window thread: while the lookup is still running the dispatching call has already returned
    /// with the main menu on screen, and the tutorial battle opens once the lookup completes.
    /// </summary>
    [Fact]
    public async Task NewGameChecksSavesWithoutParsingAndLooksUpTutorialOffTheWindowThread()
    {
        await using var fixture = new TutorialFixture();
        using var lookupGate = new ManualResetEventSlim(false);
        fixture.TutorialLookupGate = lookupGate;

        var start = fixture.Route(ScreenEvent.NewGame);
        bool menuShownDuringLookup = fixture.Screens.Current is MainMenuScreen;
        lookupGate.Set();
        await start.WaitAsync(TimeSpan.FromSeconds(30));

        Assert.False(fixture.TutorialLookupBlockedCaller);
        Assert.True(menuShownDuringLookup);
        var battle = Assert.IsType<TacticalBattleScreen>(fixture.Screens.Current);
        Assert.True(battle.Flow.IsTutorial);
        Assert.Equal(TutorialPath, Assert.Single(fixture.CreatedPaths));
        Assert.Equal(1, fixture.HasAnySaveSlotCalls);
        Assert.Equal(0, fixture.ListSaveSlotsCalls);
    }

    /// <summary>
    /// EP-maintenance-US-0022-TK-0004: an I/O error while checking for saves is logged and treated as «no saves», so New Game
    /// still starts the tutorial instead of doing nothing.
    /// </summary>
    [Fact]
    public async Task NewGameTreatsSaveCheckIoErrorAsNoSavesAndStartsTutorial()
    {
        await using var fixture = new TutorialFixture(failure: StartFailure.SaveListThrows);
        long logLength = File.Exists(InterfaceLog.FileName) ? new FileInfo(InterfaceLog.FileName).Length : 0;

        await fixture.Route(ScreenEvent.NewGame);

        var battle = Assert.IsType<TacticalBattleScreen>(fixture.Screens.Current);
        Assert.True(battle.Flow.IsTutorial);
        Assert.Equal(TutorialPath, Assert.Single(fixture.CreatedPaths));
        Assert.Equal(0, fixture.ListSaveSlotsCalls);
        Assert.Contains("New Game: save list unavailable, treating as no saves: saves directory unavailable",
            LogTailReader.ReadTail(logLength));
    }

    /// <summary>
    /// EP-maintenance-US-0022-TK-0003: a second New Game clicked while the tutorial is still starting is a stale main-menu
    /// command; it is dropped instead of reaching the opened battle's gate, so no «world actions blocked» notice appears.
    /// </summary>
    [Fact]
    public async Task DoubleNewGameDuringTutorialStartOpensOneBattleWithoutBlockedNotice()
    {
        await using var fixture = new TutorialFixture();
        var menu = Assert.IsType<MainMenuScreen>(fixture.Screens.Current);

        var first = fixture.Route(ScreenEvent.NewGame);
        var second = fixture.Route(ScreenEvent.NewGame);
        await Task.WhenAll(first, second).WaitAsync(TimeSpan.FromSeconds(30));

        var battle = Assert.IsType<TacticalBattleScreen>(fixture.Screens.Current);
        Assert.True(battle.Flow.IsTutorial);
        Assert.Equal("", battle.BlockedNotice);
        Assert.Equal(1, fixture.Proxy!.Starts);
        Assert.Single(fixture.CreatedPaths);
        Assert.Equal(2, fixture.Screens.Count);
        Assert.DoesNotContain(menu, fixture.Screens.VisibleBottomToTop());
        Assert.False(fixture.ExitRequested);
    }

    /// <summary>
    /// EP-maintenance-US-0022-TK-0003: Exit clicked while the tutorial is still starting is executed (not lost behind the transition
    /// lock and not swallowed by the battle gate); the tutorial battle is never opened and its session is disposed.
    /// </summary>
    [Fact]
    public async Task ExitDuringTutorialStartIsExecutedAndNoBattleOpens()
    {
        await using var fixture = new TutorialFixture();
        var menu = Assert.IsType<MainMenuScreen>(fixture.Screens.Current);

        var start = fixture.Route(ScreenEvent.NewGame);
        var exit = fixture.Route(ScreenEvent.Exit);
        await Task.WhenAll(start, exit).WaitAsync(TimeSpan.FromSeconds(30));

        Assert.True(fixture.ExitRequested);
        Assert.Same(menu, fixture.Screens.Current);
        Assert.Equal(1, fixture.Screens.Count);
        Assert.DoesNotContain(fixture.Screens.VisibleBottomToTop(), screen => screen is TacticalBattleModalScreen);
        Assert.Null(fixture.Session);
        Assert.Equal(0, fixture.Depth);
        await fixture.LastSessionDisposal.WaitAsync(TimeSpan.FromSeconds(10));
        Assert.True(fixture.Proxy!.Disposed);
    }

    [Fact]
    public async Task TutorialMainMenuEventEndsTheBattleSessionCleanly()
    {
        await using var fixture = new TutorialFixture();
        await fixture.Route(ScreenEvent.NewGame);
        Assert.IsType<TacticalBattleScreen>(fixture.Screens.Current);
        Assert.True(fixture.Engine!.IsTacticalBattleActive);

        await fixture.Route(ScreenEvent.MainMenu).WaitAsync(TimeSpan.FromSeconds(10));

        Assert.IsType<MainMenuScreen>(fixture.Screens.Current);
        Assert.Equal(1, fixture.Screens.Count);
        Assert.Null(fixture.Session);
        Assert.Equal(0, fixture.Depth);
        await fixture.LastSessionDisposal.WaitAsync(TimeSpan.FromSeconds(10));
        Assert.True(fixture.LastSessionDisposal.IsCompletedSuccessfully);
        Assert.True(fixture.Proxy!.Disposed);
    }

    [Fact]
    public async Task RegularBattleStillBlocksMainMenu()
    {
        await using var fixture = await BattleNavigationTests.Fixture.Create();
        await fixture.Route(ScreenEvent.OpenTacticalBattle);
        var setup = (TacticalBattleModalScreen)fixture.Screens.Current;
        await setup.Flow.OptionsTask!;
        await fixture.Route(setup.OnKeyDown(Key.Enter));
        var battle = Assert.IsType<TacticalBattleScreen>(fixture.Screens.Current);
        Assert.False(battle.Flow.IsTutorial);

        await fixture.Route(ScreenEvent.MainMenu);

        Assert.Same(battle, fixture.Screens.Current);
        Assert.True(fixture.Engine.IsTacticalBattleActive);
        Assert.Equal(BattleFormat.Localize("WorldActionBlocked"), battle.BlockedNotice);
        Assert.Equal(BattleFormat.Localize("ConfirmExit"), battle.ExitConfirmationText);
        battle.OnKeyDown(Key.Escape);
        Assert.Equal(ScreenEvent.CloseTacticalBattle, battle.OnKeyDown(Key.Enter));
    }

    [Fact]
    public async Task TutorialBattleBlocksSavingAndEngineRefusesToSave()
    {
        await using var fixture = new TutorialFixture();
        await fixture.Route(ScreenEvent.NewGame);
        var battle = Assert.IsType<TacticalBattleScreen>(fixture.Screens.Current);

        await fixture.PressKey(Key.F5);
        Assert.Equal(ScreenEvent.None, battle.OnKeyDown(Key.S, KeyModifiers.Control, false));
        await fixture.Route(ScreenEvent.QuickSave);
        await fixture.Route(ScreenEvent.OpenSaveWindow);

        Assert.Same(battle, fixture.Screens.Current);
        Assert.Equal(BattleFormat.Localize("WorldActionBlocked"), battle.BlockedNotice);
        Assert.Empty(Directory.GetFiles(fixture.SaveDirectory));
        await Assert.ThrowsAnyAsync<Exception>(() => fixture.Proxy!.Inner.SaveAsync("tutorial-manual").AsTask());
        Assert.Empty(Directory.GetFiles(fixture.SaveDirectory));
    }

    [Fact]
    public async Task TutorialEscapeConfirmationLeadsToMainMenu()
    {
        await using var fixture = new TutorialFixture();
        await fixture.Route(ScreenEvent.NewGame);
        var battle = Assert.IsType<TacticalBattleScreen>(fixture.Screens.Current);

        Assert.Equal(ScreenEvent.None, battle.OnKeyDown(Key.Escape));
        Assert.True(battle.ConfirmExit);
        Assert.Equal(BattleFormat.Localize("ConfirmExitToMenu"), battle.ExitConfirmationText);
        using (Localization.UseLocaleForTests("Russian"))
            Assert.Equal("Выйти в главное меню? Прогресс обучения будет потерян.", battle.ExitConfirmationText);
        Assert.Equal(ScreenEvent.None, battle.OnKeyDown(Key.Escape));
        Assert.False(battle.ConfirmExit);
        battle.OnKeyDown(Key.Escape);

        using (var bitmap = new SKBitmap(1280, 720))
        using (var canvas = new SKCanvas(bitmap))
            battle.Render(canvas, 1280, 720);
        // The confirm button of the tabletop exit dialog (left button of the centred 520x180 box at 1280x720).
        Assert.Equal(ScreenEvent.MainMenu, battle.OnMouseDown(380 + 24 + 110, 270 + 180 - 68 + 20, MouseButton.Left));
        string battleId = battle.Flow.State!.BattleId;

        await fixture.PressKey(Key.Enter);

        Assert.IsType<MainMenuScreen>(fixture.Screens.Current);
        Assert.Equal(1, fixture.Screens.Count);
        Assert.Null(fixture.Session);
        await fixture.LastSessionDisposal.WaitAsync(TimeSpan.FromSeconds(10));
        Assert.True(fixture.Proxy!.Disposed);

        // US-0022-TK-0005: the abandoned tutorial battle is told apart from a crash — the report says "exited"
        // and the tutorial journal ends with an "abandoned" event.
        string report = TacticalBattleMetrics.ReportPath(battleId, TacticalBattleMetrics.DirectoryPath);
        using (var json = JsonDocument.Parse(File.ReadAllText(report)))
            Assert.Equal("exited", json.RootElement.GetProperty("status").GetString());
        var tutorial = battle.Tutorial!;
        using (var journal = JsonDocument.Parse(File.ReadAllText(tutorial.Metrics!.FilePath)))
        {
            var last = journal.RootElement.GetProperty("events").EnumerateArray().Last();
            Assert.Equal("abandoned", last.GetProperty("kind").GetString());
            Assert.Equal(JsonValueKind.Null, last.GetProperty("step").ValueKind);
        }
        Assert.Equal(battleId, tutorial.Metrics.BattleId);
    }

    [Fact]
    public async Task FinishedTutorialOffersOnlyTheMapThenTheMapIsNormal()
    {
        await using var fixture = new TutorialFixture();
        await fixture.Route(ScreenEvent.NewGame);
        var battle = Assert.IsType<TacticalBattleScreen>(fixture.Screens.Current);
        for (int i = 0; battle.Flow.State!.Phase != TacticalBattlePhase.Over && i < 100; i++)
        {
            fixture.FinishPresentation();
            await fixture.Route(battle.OnKeyDown(Key.Enter));
        }
        fixture.FinishPresentation();
        Assert.Equal(TacticalBattlePhase.Over, battle.Flow.State!.Phase);

        using (Localization.UseLocaleForTests("Russian"))
        using (var bitmap = new SKBitmap(1280, 720))
        using (var canvas = new SKCanvas(bitmap))
        {
            battle.Render(canvas, 1280, 720);
            Assert.False(battle.Layout.Rects.ContainsKey("button:new"));
            Assert.DoesNotContain(battle.Layout.Texts, t => t.Text == "Новый бой");
            Assert.Contains(battle.Layout.Texts, t => t.Text == "На карту");
            var primary = battle.Layout.Rects["button:primary"];
            Assert.Equal(ScreenEvent.CloseTacticalBattle, battle.OnMouseDown(primary.MidX, primary.MidY, MouseButton.Left));
        }
        Assert.False(battle.CanStartNewBattle);
        Assert.True(battle.NewBattleBounds.IsEmpty);
        await fixture.Route(ScreenEvent.NewTacticalBattle);
        Assert.Same(battle, fixture.Screens.Current);

        await fixture.PressKey(Key.Escape);

        var map = Assert.IsType<GameSessionScreen>(fixture.Screens.Current);
        Assert.Equal(1, fixture.Screens.Count);
        Assert.Equal(0, fixture.Depth);
        Assert.False(fixture.Engine!.IsTacticalBattleActive);
        Assert.NotNull(fixture.Session);

        await fixture.Route(ScreenEvent.OpenTacticalBattle);
        var setup = Assert.IsType<TacticalBattleSetupScreen>(fixture.Screens.Current);
        Assert.False(setup.Flow.IsTutorial);
        await setup.Flow.OptionsTask!;
        await fixture.Route(ScreenEvent.CloseTacticalBattle);
        Assert.Same(map, fixture.Screens.Current);

        await fixture.Route(ScreenEvent.QuickSave);
        Assert.True(File.Exists(Path.Combine(fixture.SaveDirectory, SaveSlotNaming.ToFileName(SaveSlots.Quicksave))));
    }

    /// <summary>EP-0028-US-0001-TK-0004: only the tutorial battle gets a tutorial session, an F8 battle after it does not.</summary>
    [Fact]
    public async Task TutorialBattleCarriesTutorialSessionAndF8BattleDoesNot()
    {
        await using var fixture = new TutorialFixture();
        await fixture.Route(ScreenEvent.NewGame);
        var battle = Assert.IsType<TacticalBattleScreen>(fixture.Screens.Current);
        Assert.True(battle.Flow.IsTutorial);
        Assert.NotNull(battle.Tutorial);
        for (int i = 0; battle.Flow.State!.Phase != TacticalBattlePhase.Over && i < 100; i++)
        {
            fixture.FinishPresentation();
            await fixture.Route(battle.OnKeyDown(Key.Enter));
        }
        fixture.FinishPresentation();
        Assert.Equal(TacticalBattlePhase.Over, battle.Flow.State!.Phase);
        await fixture.PressKey(Key.Escape);
        Assert.Same(battle, fixture.Screens.Current);
        await fixture.PressKey(Key.Enter);
        var results = Assert.IsType<BattleResultsScreen>(fixture.Screens.Current);
        await fixture.Route(results.OnKeyDown(Key.Enter));
        Assert.IsType<GameSessionScreen>(fixture.Screens.Current);

        await fixture.Route(ScreenEvent.OpenTacticalBattle);
        var setup = Assert.IsType<TacticalBattleSetupScreen>(fixture.Screens.Current);
        await setup.Flow.OptionsTask!;
        await fixture.Route(ScreenEvent.StartTacticalBattle);

        var regular = Assert.IsType<TacticalBattleScreen>(fixture.Screens.Current);
        Assert.False(regular.Flow.IsTutorial);
        Assert.Null(regular.Tutorial);
    }

    /// <summary>
    /// EP-0028-US-0004-TK-0003: «Подсказки: выкл» in the tutorial battle saves <c>tutorialHints: false</c> (other keys kept), the next
    /// tutorial starts silent with the «Подсказки: вкл» chip, and the chip saves <c>true</c> again.
    /// </summary>
    [Fact]
    public async Task HintsDisabledInBattleStayDisabledForNextTutorialStart()
    {
        await using var fixture = new TutorialFixture();
        await fixture.Route(ScreenEvent.NewGame);
        var battle = Assert.IsType<TacticalBattleScreen>(fixture.Screens.Current);
        var session = battle.Tutorial!;
        Assert.True(session.HintsEnabled);
        for (int i = 0; session.Director.Current is null && i < 20; i++)
        {
            fixture.Advance(session.Script.Limits.MinGapMs);
            Render(battle);
        }
        Assert.NotNull(session.Director.Current);
        var off = battle.Layout.Rects["tutorial:hints"];
        Assert.Equal(ScreenEvent.None, battle.OnMouseDown(off.MidX, off.MidY, MouseButton.Left));
        Assert.False(session.HintsEnabled);
        Assert.False(TutorialHintsPreference.Read(fixture.SettingsPath));
        Assert.Equal("classic", TacticalBattleSkinPreference.Read(fixture.SettingsPath));

        Assert.Equal(ScreenEvent.None, battle.OnKeyDown(Key.Escape));
        Assert.True(battle.ConfirmExit);
        await fixture.PressKey(Key.Enter);
        Assert.IsType<MainMenuScreen>(fixture.Screens.Current);
        await fixture.LastSessionDisposal.WaitAsync(TimeSpan.FromSeconds(10));

        await fixture.Route(ScreenEvent.NewGame);
        var next = Assert.IsType<TacticalBattleScreen>(fixture.Screens.Current);
        Assert.NotSame(battle, next);
        var silent = next.Tutorial!;
        Assert.False(silent.HintsEnabled);
        Assert.False(silent.Director.Enabled);
        for (int i = 0; i < 5; i++)
        {
            fixture.Advance(silent.Script.Limits.MinGapMs);
            Render(next);
        }
        Assert.Null(silent.Director.Current);
        Assert.Empty(silent.Director.Heard);
        var chip = next.Layout.Rects["tutorial:chip"];
        Assert.Equal("hints-on", silent.Panel.Hit(new SKPoint(chip.MidX, chip.MidY)));
        Assert.Equal(ScreenEvent.None, next.OnMouseDown(chip.MidX, chip.MidY, MouseButton.Left));
        Assert.True(silent.HintsEnabled);
        Assert.True(TutorialHintsPreference.Read(fixture.SettingsPath));
        Assert.Equal("classic", TacticalBattleSkinPreference.Read(fixture.SettingsPath));

        static void Render(TacticalBattleScreen screen)
        {
            using var bitmap = new SKBitmap(1280, 720);
            using var canvas = new SKCanvas(bitmap);
            screen.Render(canvas, 1280, 720);
        }
    }

    /// <summary>
    /// EP-0028-US-0005-TK-0001: with the «classic» preference and the Tabletop pack installed, the tutorial battle is Tabletop,
    /// the saved preference stays «classic» and the next F8 battle uses it.
    /// </summary>
    [Fact]
    public async Task TutorialBattleAlwaysUsesTabletopAndKeepsSkinPreference()
    {
        await using var fixture = new TutorialFixture(installTabletop: true);
        string before = File.ReadAllText(fixture.SettingsPath);
        await fixture.Route(ScreenEvent.NewGame);
        var battle = Assert.IsType<TacticalBattleScreen>(fixture.Screens.Current);
        Assert.True(battle.Flow.IsTutorial);
        Assert.Equal(SkiaWindow.TutorialSkinId, battle.SkinId);
        Assert.Equal("tabletop", battle.SkinId);
        Assert.Equal("classic", TacticalBattleSkinPreference.Read(fixture.SettingsPath));

        for (int i = 0; battle.Flow.State!.Phase != TacticalBattlePhase.Over && i < 100; i++)
        {
            fixture.FinishPresentation();
            await fixture.Route(battle.OnKeyDown(Key.Enter));
        }
        fixture.FinishPresentation();
        Assert.Equal(TacticalBattlePhase.Over, battle.Flow.State!.Phase);
        await fixture.PressKey(Key.Escape);
        Assert.Same(battle, fixture.Screens.Current);
        await fixture.PressKey(Key.Enter);
        var results = Assert.IsType<BattleResultsScreen>(fixture.Screens.Current);
        await fixture.Route(results.OnKeyDown(Key.Enter));
        Assert.IsType<GameSessionScreen>(fixture.Screens.Current);

        await fixture.Route(ScreenEvent.OpenTacticalBattle);
        var setup = Assert.IsType<TacticalBattleSetupScreen>(fixture.Screens.Current);
        await setup.Flow.OptionsTask!;
        fixture.Session!.Buffer.Update(fixture.Engine!.CaptureSnapshot());
        Assert.True(setup.CanStart, $"Owned drones: {fixture.Session.CarrierOperations?.OwnedDrones.Length}, ready: {setup.WingComposition.Length}, error: {setup.Flow.Error}");
        await fixture.Route(ScreenEvent.StartTacticalBattle);
        var regular = Assert.IsType<TacticalBattleScreen>(fixture.Screens.Current);
        Assert.False(regular.Flow.IsTutorial);
        Assert.Equal("classic", regular.SkinId);
        Assert.Equal("classic", TacticalBattleSkinPreference.Read(fixture.SettingsPath));
        Assert.Equal(before, File.ReadAllText(fixture.SettingsPath)); // the tutorial never wrote the profile
    }

    /// <summary>EP-0028-US-0005-TK-0001 / A-07: without the Tabletop pack the tutorial opens in the preferred skin and logs why.</summary>
    [Fact]
    public async Task TutorialWithoutTabletopPackFallsBackToPreferredSkin()
    {
        await using var fixture = new TutorialFixture();
        long logLength = File.Exists(InterfaceLog.FileName) ? new FileInfo(InterfaceLog.FileName).Length : 0;
        await fixture.Route(ScreenEvent.NewGame);
        var battle = Assert.IsType<TacticalBattleScreen>(fixture.Screens.Current);
        Assert.True(battle.Flow.IsTutorial);
        Assert.Equal("classic", battle.SkinId);
        Assert.NotNull(battle.Tutorial);
        Assert.Contains("TUTORIAL: skin 'tabletop' unavailable, using 'classic'", LogTailReader.ReadTail(logLength));
        using (var bitmap = new SKBitmap(1280, 720))
        using (var canvas = new SKCanvas(bitmap))
            battle.Render(canvas, 1280, 720); // renders without the pack
        Assert.Equal("classic", TacticalBattleSkinPreference.Read(fixture.SettingsPath));
    }

    [Theory]
    [InlineData("Russian", "Выйти в главное меню? Прогресс обучения будет потерян.")]
    [InlineData("English", "Exit to the main menu? Tutorial progress will be lost.")]
    public void ConfirmExitToMenuIsLocalized(string language, string expected)
    {
        string path = Path.Combine(AppContext.BaseDirectory, "Data", "Locale", language + ".json");
        using var json = JsonDocument.Parse(File.ReadAllText(path));
        Assert.Equal(expected, json.RootElement.GetProperty("TacticalBattle.ConfirmExitToMenu").GetString());
    }

    public enum StartFailure { None, NoTutorial, SessionThrows, BattleRejected, BattleUnavailable, BattleThrows, SaveListThrows }

    public class TutorialProxy : DispatchProxy
    {
        internal LocalGameSessionConnection Inner { get; set; } = null!;
        internal Func<IScreen>? CurrentScreen { get; set; }
        internal StartFailure Failure { get; set; }
        internal ConcurrentQueue<Type> ScreensAtCalls { get; } = new();
        internal int Starts { get; private set; }
        internal bool Disposed { get; private set; }
        protected override object? Invoke(MethodInfo? method, object?[]? args)
        {
            string name = method!.Name;
            if (name is nameof(IGameSessionConnection.SetSimulationSpeedAsync) or nameof(IGameSessionConnection.StartTacticalBattleAsync)
                or nameof(IGameSessionConnection.GetTacticalBattleOptionsAsync) && CurrentScreen is { } current)
                ScreensAtCalls.Enqueue(current().GetType());
            if (name == nameof(IGameSessionConnection.StartTacticalBattleAsync))
            {
                Starts++;
                var request = (StartTacticalBattleRequest)args![0]!;
                if (Failure == StartFailure.BattleRejected)
                    return ValueTask.FromResult(new TacticalBattleResponse(request.CommandId, false, TacticalBattleRejectionCode.Unsupported, null, null, []));
                if (Failure == StartFailure.BattleUnavailable)
                    return ValueTask.FromResult(new TacticalBattleResponse(request.CommandId, false, TacticalBattleRejectionCode.Unavailable, null, null, []));
                if (Failure == StartFailure.BattleThrows)
                    return ValueTask.FromException<TacticalBattleResponse>(new InvalidOperationException("tutorial battle start failed"));
            }
            if (name == nameof(IAsyncDisposable.DisposeAsync)) Disposed = true;
            return method.Invoke(Inner, args);
        }
    }

    private sealed class TutorialFixture : IGameSessionFactory, IAsyncDisposable
    {
        private readonly SaveSlotInfo[] _saves;
        private readonly StartFailure _failure;
        private readonly string _directory;
        private long _clockMilliseconds;
        internal readonly SkiaWindow Window;
        internal SimulationEngine? Engine { get; private set; }
        internal TutorialProxy? Proxy { get; private set; }
        internal List<string> CreatedPaths { get; } = [];
        internal string SaveDirectory { get; }
        internal ScreenStack Screens => Field<ScreenStack>(Window, "_screens");
        internal int Depth => Field<int>(Window, "_modalDepth");
        internal GameSessionHandle? Session => Field<GameSessionHandle?>(Window, "_session");
        internal Task LastSessionDisposal => Field<Task>(Window, "_lastSessionDisposal");
        internal bool ExitRequested => Field<bool>(Window, "_exitRequested");

        /// <param name="installTabletop">Copies the shipped <c>Skins/tabletop</c> pack next to the profile (otherwise the profile has no packs).</param>
        internal TutorialFixture(SaveSlotInfo[]? saves = null, StartFailure failure = StartFailure.None, bool? tutorialHints = null,
            bool installTabletop = false)
        {
            _saves = saves ?? [];
            _failure = failure;
            string validationRoot = Environment.GetEnvironmentVariable("DSS_VALIDATION_ROOT") ?? Path.GetTempPath();
            _directory = Path.Combine(validationRoot, $"tutorial-flow-{Guid.NewGuid():N}");
            SaveDirectory = Path.Combine(_directory, "Saves");
            Directory.CreateDirectory(SaveDirectory);
            SettingsPath = Path.Combine(_directory, "Settings.json");
            string hints = tutorialHints is { } value ? $",\"tutorialHints\":{(value ? "true" : "false")}" : "";
            File.WriteAllText(SettingsPath, "{\"gameSettings\":{\"tacticalBattleSkinId\":\"classic\"" + hints + "}}");
            if (installTabletop)
                CopyDirectory(Path.Combine(AppContext.BaseDirectory, "Skins", "tabletop"), Path.Combine(_directory, "Skins", "tabletop"));
            Window = new SkiaWindow(new MainMenuScreen(), this, null, createNativeWindow: false, SettingsPath);
        }

        private static void CopyDirectory(string source, string target)
        {
            Directory.CreateDirectory(target);
            foreach (string file in Directory.EnumerateFiles(source))
                File.Copy(file, Path.Combine(target, Path.GetFileName(file)));
            foreach (string directory in Directory.EnumerateDirectories(source))
                CopyDirectory(directory, Path.Combine(target, Path.GetFileName(directory)));
        }

        internal string SettingsPath { get; }

        internal void Advance(long ms) => Interlocked.Add(ref _clockMilliseconds, ms);

        internal void FinishPresentation()
        {
            Interlocked.Add(ref _clockMilliseconds, TacticalBattleMovementAnimation.FireTransitionDurationMs);
            if (Screens.Current is not TacticalBattleScreen { HasSalvoPresentation: true } battle) return;
            battle.OnKeyDown(Key.Enter);
            if (battle.HasSalvoPresentation) battle.OnKeyDown(Key.Enter);
        }

        internal async Task Route(ScreenEvent evt)
        {
            if (evt is ScreenEvent.MoveTacticalBattle or ScreenEvent.FireTacticalBattle) FinishPresentation();
            else Interlocked.Add(ref _clockMilliseconds, TacticalBattleMovementAnimation.FireTransitionDurationMs);
            await (Task)typeof(SkiaWindow).GetMethod("HandleScreenEvent", BindingFlags.Instance | BindingFlags.NonPublic)!
                .Invoke(Window, new object?[] { evt, null })!;
            AttachClock();
        }

        internal async Task PressKey(Key key)
        {
            typeof(SkiaWindow).GetMethod("HandleKeyboardEdge", BindingFlags.Instance | BindingFlags.NonPublic)!.Invoke(Window, new object[] { key });
            if (Field<Task?>(Window, "_pendingKeyboardTransition") is { } task) await task;
            AttachClock();
        }

        private void AttachClock()
        {
            if (Screens.Current is TacticalBattleScreen battle)
                battle.ClockMilliseconds = () => Interlocked.Read(ref _clockMilliseconds);
        }

        /// <summary>When set, the tutorial lookup waits for it (bounded) so a test can observe where the lookup runs.</summary>
        internal ManualResetEventSlim? TutorialLookupGate { get; set; }

        /// <summary>True when the gated lookup timed out, i.e. it blocked the caller that was supposed to release the gate.</summary>
        internal bool TutorialLookupBlockedCaller { get; private set; }

        private int _hasAnySaveSlotCalls;
        private int _listSaveSlotsCalls;
        internal int HasAnySaveSlotCalls => Volatile.Read(ref _hasAnySaveSlotCalls);
        internal int ListSaveSlotsCalls => Volatile.Read(ref _listSaveSlotsCalls);

        public string? GetTutorialScenarioPath()
        {
            if (TutorialLookupGate is { } gate && !gate.Wait(TimeSpan.FromSeconds(5)))
                TutorialLookupBlockedCaller = true;
            return _failure == StartFailure.NoTutorial ? null : TutorialPath;
        }

        public bool HasAnySaveSlot()
        {
            Interlocked.Increment(ref _hasAnySaveSlotCalls);
            if (_failure == StartFailure.SaveListThrows) throw new IOException("saves directory unavailable");
            return _saves.Length > 0;
        }

        public IGameSessionConnection CreateSessionFromScenario(string scenarioPath)
        {
            CreatedPaths.Add(scenarioPath);
            if (_failure == StartFailure.SessionThrows) throw new InvalidDataException("tutorial scenario is broken");
            Engine = SimulationEngine.CreateFromScenarioFile(Path.Combine(AppContext.BaseDirectory, "Settings.json"), scenarioPath);
            var connection = DispatchProxy.Create<IGameSessionConnection, TutorialProxy>();
            Proxy = (TutorialProxy)(object)connection;
            Proxy.Inner = new LocalGameSessionConnection(Engine, SaveDirectory);
            Proxy.Failure = _failure;
            Proxy.CurrentScreen = () => Screens.Current;
            return connection;
        }

        public IGameSessionConnection CreateSession() => throw new NotSupportedException();
        public IGameSessionConnection CreateSessionFromSave(string slotId) => throw new NotSupportedException();
        public ScenarioInfo[] ListScenarios() => [];
        public SaveSlotInfo[] ListSaveSlots()
        {
            Interlocked.Increment(ref _listSaveSlotsCalls);
            if (_failure == StartFailure.SaveListThrows) throw new IOException("saves directory unavailable");
            return _saves;
        }
        public bool HasQuickSave() => false;
        public void DeleteSaveSlot(string slotId) { }

        public async ValueTask DisposeAsync()
        {
            try
            {
                Window.Dispose();
                if (Proxy is { } proxy) await proxy.Inner.DisposeAsync();
            }
            finally
            {
                try { Directory.Delete(_directory, recursive: true); }
                catch (IOException) { }
            }
        }
    }

    private static T Field<T>(object owner, string name) => (T)owner.GetType().GetField(name, BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(owner)!;
}
