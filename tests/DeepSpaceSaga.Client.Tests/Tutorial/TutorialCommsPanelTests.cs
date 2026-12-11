using DeepSpaceSaga.Client.UI.Controls;
using DeepSpaceSaga.Client.UI.Screens;
using DeepSpaceSaga.Client.UI.Screens.TacticalBattle;
using DeepSpaceSaga.Client.UI.Screens.Tutorial;
using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Engine.Content;
using Silk.NET.Input;
using SkiaSharp;

namespace DeepSpaceSaga.Client.Tests.Tutorial;

/// <summary>EP-0028-US-0002-TK-0002: the comms panel shows the officer's current line and drives the director by its own buttons.</summary>
[Collection("Battle localization")]
public sealed class TutorialCommsPanelTests
{
    internal const string OfficerPortrait = "Images/Persons/W10/Whole/Vera_Lisova/IVORYFLIGHT/portrait/indifference.png";

    // Existing UI keys stand in for the officer/lesson keys that US-0003 adds; the panel must resolve whatever keys the script names.
    internal static TutorialOfficer Officer(string portrait = OfficerPortrait) =>
        new("Tutorial.Journal.Title", "Tutorial.Panel.Title", portrait, "tutorial.officer");

    internal static TutorialStep Step(string id, string lineKey = "Tutorial.Journal.Empty", string phase = "Move",
        TutorialCompletion complete = TutorialCompletion.Acknowledged, int priority = 50, string? anchor = null) =>
        new(id, lineKey, new TutorialCondition(phase, null, null, null, TutorialSignal.None), complete, anchor, priority);

    internal static TutorialScript Script(TutorialOfficer? officer, params TutorialStep[] steps) =>
        new(1, officer, new TutorialLimits(), [.. steps]);

    internal static TutorialObservation Move(long now = 0, string? selected = null) =>
        new("Move", 1, TutorialTestBattle.Battle(TacticalBattlePhase.Move, 1), selected, null, null, now);

    /// <summary>Draws the session into a 1280x720 Tabletop canvas the way RenderFrame does and returns the recorded layout.</summary>
    internal static BattleLayout Draw(TutorialSession session, float designWidth = 1280, long now = 0,
        Action<SKBitmap, BattleLayout>? inspect = null)
    {
        using var skins = TacticalBattleSkinCatalog.Load(Path.Combine(AppContext.BaseDirectory, "Skins"));
        using var scope = TacticalBattleSkinRenderScope.Enter(skins.GetOrClassic("tabletop"));
        using var bitmap = new SKBitmap((int)designWidth, 720);
        using var canvas = new SKCanvas(bitmap);
        var layout = new BattleLayout();
        BattleDesign.Recording = layout;
        try { session.Draw(canvas, layout, designWidth, now); }
        finally { BattleDesign.Recording = null; }
        inspect?.Invoke(bitmap, layout);
        return layout;
    }

    private static SKPoint Center(SKRect r) => new(r.MidX, r.MidY);

    [Fact]
    public void FirstLessonFramesVerasFaceFromTheShippedPortrait()
    {
        using var locale = Localization.UseLocaleForTests("Russian");
        string root = AppContext.BaseDirectory;
        using var engine = EngineContentLoader.CreateEngineFromScenarioFile(Path.Combine(root, "Settings.json"),
            Path.Combine(root, "Scenarios/Tutorial/scenario.json"));
        var carrier = engine.CaptureSnapshot().CarrierOperations!;
        Assert.Equal(OfficerPortrait, carrier.Crew.Single(m => m.Id == "CHR-PLAYER-DEFENSE").PortraitAssetId);
        var session = new TutorialSession(TutorialContentTests.Shipped(), carrier);
        try
        {
            session.Observe(Move());
            Draw(session, inspect: (screen, layout) =>
            {
                var face = layout.Rects["tutorial:portrait"];
                using var source = DeepSpaceSaga.Client.Portraits.Packed.ContentImages.Decode(AppContext.BaseDirectory, OfficerPortrait)!;
                Assert.Equal(source.Bytes, session.Portrait!.Bytes);
                using var expected = new SKBitmap((int)face.Width, (int)face.Height);
                using var canvas = new SKCanvas(expected);
                using var paint = new SKPaint { IsAntialias = true, FilterQuality = SKFilterQuality.High };
                canvas.DrawBitmap(source, new SKRect(76.8f, 512f / 30, 435.2f, 512f / 30 + 358.4f),
                    SKRect.Create(face.Width, face.Height), paint);
                for (int y = 16; y < 48; y += 4)
                for (int x = 24; x < 49; x += 4)
                {
                    var actual = screen.GetPixel((int)face.Left + x, (int)face.Top + y);
                    var reference = expected.GetPixel(x, y);
                    if (reference.Alpha < 250) continue;
                    Assert.InRange(Math.Abs(actual.Red - reference.Red), 0, 5);
                    Assert.InRange(Math.Abs(actual.Green - reference.Green), 0, 5);
                    Assert.InRange(Math.Abs(actual.Blue - reference.Blue), 0, 5);
                }
                if (Environment.GetEnvironmentVariable("DSS_TUTORIAL_PANEL_PREVIEW") is { } path)
                {
                    using var panel = new SKBitmap();
                    Assert.True(screen.ExtractSubset(panel, SKRectI.Ceiling(layout.Rects["tutorial:panel"])));
                    using var file = File.Create(path);
                    panel.Encode(file, SKEncodedImageFormat.Png, 100);
                }
            });
        }
        finally { session.Release(); }
    }

    [Theory]
    [InlineData("Russian")]
    [InlineData("English")]
    public void ExpandedPanelShowsOfficerLineAndButtonsInCurrentLanguage(string language)
    {
        using var locale = Localization.UseLocaleForTests(language);
        var session = new TutorialSession(Script(Officer(), Step("hello")));
        session.Observe(Move());
        var layout = Draw(session);

        var panel = layout.Rects["tutorial:panel"];
        Assert.Equal(new SKRect(TutorialCommsPanel.Left, TutorialCommsPanel.Bottom - TutorialCommsPanel.Height,
            TutorialCommsPanel.Left + TutorialCommsPanel.Width, TutorialCommsPanel.Bottom), panel);
        Assert.Equal([panel], session.Bounds);
        Assert.True(panel.Contains(layout.Rects["tutorial:ack"]));
        Assert.True(panel.Contains(layout.Rects["tutorial:hints"]));
        Assert.True(panel.Contains(layout.Rects["tutorial:portrait"]));
        Assert.False(layout.Rects.ContainsKey("tutorial:chip"));

        var texts = layout.Texts.Select(t => t.Text).ToArray();
        Assert.Contains(ControlText.SafeSymbols(Localization.Get("Tutorial.Journal.Title") + " · " + Localization.Get("Tutorial.Panel.Title")), texts);
        Assert.Contains(Localization.Get("Tutorial.Journal.Empty"), texts);
        Assert.Contains(Localization.Get("Tutorial.Panel.Acknowledge"), texts);
        Assert.Contains(Localization.Get("Tutorial.Panel.HintsOff"), texts);
        Assert.DoesNotContain(texts, t => t.StartsWith("Tutorial.", StringComparison.Ordinal));
        Assert.NotNull(session.Portrait);
        session.Release();
        Assert.Null(session.Portrait);
        Draw(session);
        Assert.Null(session.Portrait); // US-0006-TK-0004: a render frame never composes the portrait (placeholder instead)
        session.Prepare();             // screen activation (a transition) composes it again
        Assert.NotNull(session.Portrait);
        var composed = session.Portrait;
        session.Prepare();
        Draw(session);
        Assert.Same(composed, session.Portrait); // kept: no second composition
        session.Release();
    }

    [Theory]
    [InlineData("Russian")]
    [InlineData("English")]
    public void WithoutLineThePanelCollapsesToTheCommsChip(string language)
    {
        using var locale = Localization.UseLocaleForTests(language);
        var session = new TutorialSession(Script(null, Step("later", phase: "Fire")));
        session.Observe(Move());
        var layout = Draw(session);

        var chip = layout.Rects["tutorial:chip"];
        Assert.Equal(new SKRect(TutorialCommsPanel.Left, TutorialCommsPanel.Bottom - 30, TutorialCommsPanel.Left + 190,
            TutorialCommsPanel.Bottom), chip);
        // US-0006-TK-0004: a small «Hints: off» button right of the chip; US-0022-TK-0025: chip and button capture separately.
        var off = layout.Rects["tutorial:hints"];
        Assert.True(off.Left > chip.Right && off.Top >= chip.Top && off.Bottom <= chip.Bottom, off.ToString());
        Assert.Equal([chip, off], session.Bounds);
        Assert.False(layout.Rects.ContainsKey("tutorial:panel"));
        Assert.Contains(ControlText.SafeSymbols(Localization.Get("Tutorial.Panel.Title") + " · " + Localization.Get("Tutorial.Panel.JournalHint")),
            layout.Texts.Select(t => t.Text));
        Assert.Contains(Localization.Get("Tutorial.Panel.HintsOff"), layout.Texts.Select(t => t.Text));
    }

    /// <summary>
    /// US-0006-TK-0004: only the left button acts on the comms areas; right/middle presses inside the panel, the chip or the
    /// open journal are not captured, so the battle starts its right-drag camera pan there.
    /// </summary>
    [Fact]
    public void NonLeftButtonsPassThroughPanelChipAndJournal()
    {
        using var locale = Localization.UseLocaleForTests("Russian");
        var session = new TutorialSession(Script(null, Step("hello")));
        session.Observe(Move());
        var layout = Draw(session);
        var panel = layout.Rects["tutorial:panel"];
        var ack = layout.Rects["tutorial:ack"];
        foreach (var button in new[] { MouseButton.Right, MouseButton.Middle })
        {
            Assert.False(session.OnMouseDown(Center(panel), button));
            Assert.False(session.OnMouseDown(Center(ack), button));
            Assert.False(session.OnMouseDown(Center(layout.Rects["tutorial:hints"]), button));
        }
        Assert.Equal("hello", session.Director.Current?.Step.Id); // nothing acted
        Assert.True(session.Director.Enabled);

        session.OnKeyDown(Key.H, KeyModifiers.None, false);
        layout = Draw(session);
        var journal = layout.Rects["tutorial:journal"];
        var close = layout.Rects["tutorial:journal-close"];
        Assert.False(session.OnMouseDown(Center(journal), MouseButton.Right));
        Assert.False(session.OnMouseDown(Center(close), MouseButton.Middle));
        Assert.True(session.Journal.IsOpen);
        Assert.True(session.OnMouseDown(Center(close), MouseButton.Left)); // left still acts
        Assert.False(session.Journal.IsOpen);

        Assert.True(session.OnMouseDown(Center(ack), MouseButton.Left));
        Assert.Equal(TutorialStepState.Completed, session.Director.StateOf("hello"));
        layout = Draw(session);
        var chip = layout.Rects["tutorial:chip"];
        Assert.False(session.OnMouseDown(Center(chip), MouseButton.Right));
        Assert.False(session.OnMouseDown(Center(layout.Rects["tutorial:hints"]), MouseButton.Right));
        Assert.True(session.Director.Enabled);
    }

    [Fact]
    public void WrapKeepsLinesInsideTheTextWidthAndTheDrawnLineIsAtMostTwoRows()
    {
        string longText = string.Join(' ', Enumerable.Repeat("Курс прокладывается стрелками, конец пути можно тянуть мышью.", 4));
        var lines = TutorialCommsPanel.Wrap(longText);
        Assert.True(lines.Length > 2);
        using var paint = BattleTypography.TextPaint(TutorialCommsPanel.FontSize, false);
        Assert.All(lines, line => Assert.True(paint.MeasureText(line) <= TutorialCommsPanel.TextWidth, line));

        var rows = TutorialCommsPanel.Rows(longText);
        Assert.Equal(2, rows.Length);
        Assert.Equal(lines[0], rows[0]);
        Assert.EndsWith(ControlText.SafeSymbols("…"), rows[1]);
        Assert.True(paint.MeasureText(rows[1]) <= TutorialCommsPanel.TextWidth);
        Assert.Equal("Коротко.", Assert.Single(TutorialCommsPanel.Rows("Коротко.")));
    }

    [Fact]
    public void AcknowledgeAndHintsButtonsDriveTheDirector()
    {
        using var locale = Localization.UseLocaleForTests("Russian");
        var session = new TutorialSession(Script(null,
            Step("first", priority: 60), Step("second", complete: TutorialCompletion.PhaseLeft, priority: 50)));
        session.Observe(Move(0));
        var layout = Draw(session);
        Assert.Equal("first", session.Director.Current?.Step.Id);

        Assert.True(session.OnMouseDown(Center(layout.Rects["tutorial:ack"]), MouseButton.Left));
        Assert.Equal(TutorialStepState.Completed, session.Director.StateOf("first"));
        session.Observe(Move(new TutorialLimits().MinGapMs)); // the next line waits for the minimum gap (US-0002-TK-0004)
        layout = Draw(session);
        Assert.Equal("second", session.Director.Current?.Step.Id);

        Assert.True(session.OnMouseDown(Center(layout.Rects["tutorial:ack"]), MouseButton.Left));
        Assert.Equal(TutorialStepState.Dismissed, session.Director.StateOf("second")); // action step: "got it" dismisses it

        var again = new TutorialSession(Script(null, Step("only", complete: TutorialCompletion.PilotSelected)));
        again.Observe(Move());
        layout = Draw(again);
        Assert.True(again.OnMouseDown(Center(layout.Rects["tutorial:hints"]), MouseButton.Left));
        Assert.False(again.Director.Enabled);
        Assert.Equal(TutorialStepState.Dismissed, again.Director.StateOf("only"));
        layout = Draw(again);
        Assert.False(layout.Rects.ContainsKey("tutorial:panel"));
        var chip = layout.Rects["tutorial:chip"];
        Assert.Contains(Localization.Get("Tutorial.Panel.HintsOn"), layout.Texts.Select(t => t.Text));
        Assert.Equal("hints-on", again.Panel.Hit(Center(chip)));

        Assert.False(again.OnMouseDown(Center(chip), MouseButton.Right)); // passes through (camera pan); only the left button acts
        Assert.False(again.Director.Enabled);
        Assert.True(again.OnMouseDown(Center(chip), MouseButton.Left));
        Assert.True(again.Director.Enabled);
        Assert.False(again.OnMouseDown(new SKPoint(chip.Right + 5, chip.MidY), MouseButton.Left));
    }

    [Fact]
    public void ClicksInsidePanelAreCapturedOutsideAreNot()
    {
        var session = new TutorialSession(Script(null, Step("hello")));
        Assert.Empty(session.Bounds); // nothing drawn yet
        Assert.False(session.OnMouseDown(new SKPoint(300, 680), MouseButton.Left));
        session.Observe(Move());
        var layout = Draw(session);
        var panel = layout.Rects["tutorial:panel"];
        var portrait = layout.Rects["tutorial:portrait"];

        Assert.True(session.OnMouseDown(Center(portrait), MouseButton.Left));
        Assert.False(session.OnMouseDown(Center(panel), MouseButton.Right)); // passes through to the battle (camera pan)
        Assert.Equal("hello", session.Director.Current?.Step.Id); // a click on the body changes nothing
        Assert.False(session.OnMouseDown(new SKPoint(panel.Left - 1, panel.MidY), MouseButton.Left));
        Assert.False(session.OnMouseDown(new SKPoint(panel.MidX, panel.Top - 1), MouseButton.Left));
        Assert.False(session.OnMouseDown(new SKPoint(640, 300), MouseButton.Left));
    }

    /// <summary>
    /// US-0022-TK-0025: the collapsed panel captures only the chip and its «Hints: off» button; the gap between them and the
    /// strips above and below the shorter button pass the click (and hover) through to the battle.
    /// </summary>
    [Fact]
    public void CollapsedChipCapturesOnlyChipAndHintsButtonNotTheGapAround()
    {
        using var locale = Localization.UseLocaleForTests("Russian");
        var session = new TutorialSession(Script(null, Step("later", phase: "Fire")));
        session.Observe(Move());
        var layout = Draw(session);
        var chip = layout.Rects["tutorial:chip"];
        var off = layout.Rects["tutorial:hints"];
        Assert.True(off.Left > chip.Right + 2 && off.Top > chip.Top + 2 && off.Bottom < chip.Bottom - 2, off.ToString());

        var gap = new SKPoint((chip.Right + off.Left) / 2, chip.MidY);
        var above = new SKPoint(off.MidX, (chip.Top + off.Top) / 2);
        var below = new SKPoint(off.MidX, (off.Bottom + chip.Bottom) / 2);
        foreach (var point in new[] { gap, above, below })
        {
            Assert.DoesNotContain(session.Bounds, b => b.Contains(point));
            Assert.False(session.OnMouseDown(point, MouseButton.Left), point.ToString());
        }
        Assert.True(session.Director.Enabled);
        Assert.Equal(TutorialStepState.Waiting, session.Director.StateOf("later"));

        Assert.True(session.OnMouseDown(Center(chip), MouseButton.Left)); // the chip itself is still captured
        Assert.True(session.Director.Enabled);
        Assert.True(session.OnMouseDown(Center(off), MouseButton.Left)); // and the button still acts
        Assert.False(session.Director.Enabled);
    }

    [Fact]
    public void MissingPortraitDrawsPlaceholder()
    {
        using var locale = Localization.UseLocaleForTests("English");
        var missing = new TutorialSession(Script(Officer("Images/Persons/W4/Portraits/missing-head.png"), Step("hello")));
        Assert.Null(missing.Portrait);
        missing.Observe(Move());
        var layout = Draw(missing);
        Assert.True(layout.Rects.ContainsKey("tutorial:portrait"));
        Assert.Contains(Localization.Get("Tutorial.Journal.Title")[..1], layout.Texts.Select(t => t.Text));

        var anonymous = new TutorialSession(Script(null, Step("hello")));
        Assert.Null(anonymous.Portrait);
        anonymous.Observe(Move());
        layout = Draw(anonymous);
        Assert.Contains(Localization.Get("Tutorial.Panel.Title")[..1], layout.Texts.Select(t => t.Text));
        Assert.Contains(Localization.Get("Tutorial.Panel.Title"), layout.Texts.Select(t => t.Text));
        missing.Release();
        anonymous.Release();
    }

    [Fact]
    public void NarrowWindowShrinksThePanelBetweenPilotColumnAndRightPanel()
    {
        var session = new TutorialSession(Script(null, Step("hello")));
        session.Observe(Move());
        var wide = Draw(session, 1707);
        Assert.Equal(TutorialCommsPanel.Width, wide.Rects["tutorial:panel"].Width);
        var narrow = Draw(session, 900); // 900 - 246 - 206 = 448
        Assert.Equal(448, narrow.Rects["tutorial:panel"].Width);
        Assert.True(narrow.Rects["tutorial:panel"].Contains(narrow.Rects["tutorial:ack"]));
    }
}
