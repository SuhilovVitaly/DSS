using System.Collections.Immutable;
using DeepSpaceSaga.Client.Portraits.Packed;
using DeepSpaceSaga.Client.UI.Controls;
using DeepSpaceSaga.Client.UI.Screens;
using DeepSpaceSaga.Client.UI.Screens.Dialogue;
using DeepSpaceSaga.Client.UI.Screens.GameSession;
using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Engine.Content;
using DeepSpaceSaga.Motion;
using Silk.NET.Input;
using SkiaSharp;

namespace DeepSpaceSaga.Client.Tests;

public class DialogueScreenTests
{
    private const string CustomCaptainPortrait = CharacterPortraits.MaleFolder + "/CHR-20260915-105946-BD904A.png";
    [Fact]
    public void Dialogue_names_use_authored_duties_and_support_legacy_crew()
    {
        using var locale = Localization.UseLocaleForTests("Russian");
        ImmutableArray<CrewMemberSnapshot> crew =
        [
            new("navigator", "Ada", CrewGender.Female, Role: CrewRole.Engineer, DialogueDuty: "Navigator"),
            new("pilot", "Evelyn Ward", CrewGender.Female, Role: CrewRole.Pilot)
        ];
        Assert.Equal("Ada — штурман", DialogueCrewCaption.For("Ada", "Engineer", crew).Text);
        Assert.Equal("Evelyn Ward — пилот", DialogueCrewCaption.For("Evelyn Ward", "Pilot", crew).Text);
        Assert.Equal("Астрид Линд — штурман", DialogueCrewCaption.For("Astrid Lind", "Engineer", default).Text);
        Assert.Equal("Вера Лисова — оператор сканера", DialogueCrewCaption.For("Vera Lisova", "Sensor Operator", default).Text);
        Assert.Equal("Дункан Су — капитан", DialogueCrewCaption.For("Dunkan Su", "Captain", default).Text);
    }
    private static DialogueState State(bool canAbort = true) => new("instance", "dialogue.station-docking", "station", "operator", "request_ship_id", 0, canAbort,
        [new("truthful_id", "Dialogue.Docking.AnswerTruthfulId", true), new("false_id", "Dialogue.Docking.AnswerFalseId", true)],
        "Dialogue.Docking.RequestShipId", "Dock Operator", "Operator", null, ImmutableDictionary<string, string>.Empty);
    private static AuthoritativeSnapshot Snapshot(DialogueState? state, ulong sequence = 1) =>
        new(sequence, 0, SimulationSpeed.Speed0, [new("player", 0, 0, 0, 0)], "player", ActiveDialogue: state);
    private static void Render(DialogueScreen screen)
    {
        using var bitmap = new SKBitmap(1600, 900);
        using var canvas = new SKCanvas(bitmap);
        screen.Render(canvas, 1600, 900);
    }

    private static SKBitmap BackgroundTile(string name)
    {
        using var source = SKBitmap.Decode(Path.Combine(AppContext.BaseDirectory, "Images/Persons/Background", name));
        Assert.NotNull(source);
        var tile = new SKBitmap(296, 296);
        using var canvas = new SKCanvas(tile);
        int side = Math.Min(source.Width, source.Height);
        canvas.DrawBitmap(source, SKRect.Create((source.Width - side) / 2, (source.Height - side) / 2, side, side),
            SKRect.Create(tile.Width, tile.Height));
        return tile;
    }

    private static void CheckBackdrop(SKBitmap screen, SKBitmap tile, SKRect slot)
    {
        foreach (int x in new[] { 5, 85, 181, 289 })
            Assert.Equal(tile.GetPixel(x, 1), screen.GetPixel((int)slot.Left + 2 + x, (int)slot.Top + 3));
    }
    [Fact]
    public async Task Double_click_waits_for_acknowledgement_and_rejection_unlocks_choices()
    {
        var connection = new RecordingConnection();
        await using var handle = new GameSessionHandle(connection);
        var state = State(); handle.Buffer.Update(Snapshot(state));
        var screen = new DialogueScreen(handle.Buffer, handle, state); Render(screen);
        var rect = DialogueLayout.Choice(0, 1600, 900);
        screen.OnMouseDown(rect.MidX, rect.MidY, MouseButton.Left);
        screen.OnMouseDown(rect.MidX, rect.MidY, MouseButton.Left);
        var sent = Assert.Single(connection.Commands);
        Assert.True(screen.IsPending);
        // An unrelated snapshot does not count as an acknowledgement.
        handle.Buffer.Update(Snapshot(state, 2)); screen.Poll(); Assert.True(screen.IsPending);
        handle.Buffer.Update(Snapshot(state, 3) with
        {
            DialogueEvents = [new("event", state.InstanceId,
            "dialogue_condition_not_met", 0, state.Parameters, sent.CommandId)]
        });
        screen.Poll(); Assert.False(screen.IsPending);
        Assert.Equal("dialogue_condition_not_met", screen.Error);
        screen.OnDeactivated();
    }
    [Fact]
    public async Task Next_line_waits_for_durable_ack_and_retry_can_use_the_already_received_snapshot()
    {
        var save = new TaskCompletionSource();
        var connection = new RecordingConnection { SendTask = save.Task };
        await using var handle = new GameSessionHandle(connection);
        var state = State();
        handle.Buffer.Update(Snapshot(state));
        var screen = new DialogueScreen(handle.Buffer, handle, state);
        try
        {
            Render(screen);
            var button = DialogueLayout.Choice(0, 1600, 900);
            screen.OnMouseDown(button.MidX, button.MidY, MouseButton.Left);
            var next = state with { Revision = state.Revision + 1, CurrentNodeId = "next" };
            handle.Buffer.Update(Snapshot(next, 2));
            screen.Poll();
            Assert.Equal(state, screen.State);

            save.SetException(new IOException("checkpoint failed"));
            screen.Poll();
            Assert.Equal("send_failed", screen.Error);
            Assert.Equal(state, screen.State);

            connection.SendTask = Task.CompletedTask;
            screen.OnMouseDown(button.MidX, button.MidY, MouseButton.Left);
            screen.Poll();
            Assert.Equal(next, screen.State);
            Assert.Equal(2, connection.Commands.Count);
            Assert.Equal(connection.Commands[0], connection.Commands[1]);
        }
        finally { screen.OnDeactivated(); }
    }

    [Fact]
    public async Task Disabled_choice_is_not_sent_and_escape_obeys_can_abort()
    {
        var connection = new RecordingConnection();
        await using var handle = new GameSessionHandle(connection);
        var state = State(false) with { Choices = [new("pay", "Dialogue.Docking.AcceptFee", false, "insufficient_player_credits")] };
        handle.Buffer.Update(Snapshot(state));
        var screen = new DialogueScreen(handle.Buffer, handle, state); Render(screen);
        var rect = DialogueLayout.Choice(0, 1600, 900);
        screen.OnMouseDown(rect.MidX, rect.MidY, MouseButton.Left);
        Assert.Equal(ScreenEvent.None, screen.OnKeyDown(Key.Escape));
        Assert.Empty(connection.Commands);
        state = state with { CanAbort = true }; handle.Buffer.Update(Snapshot(state, 2));
        Assert.Equal(ScreenEvent.None, screen.OnKeyDown(Key.Escape));
        Assert.Equal(DialogueAction.Abort, Assert.Single(connection.Commands).Action);
        Assert.True(screen.IsPending);
        handle.Buffer.Update(Snapshot(null, 3));
        Assert.Equal(ScreenEvent.CloseDialogue, screen.Poll());
        screen.OnDeactivated();
    }
    [Fact]
    public void Dialogue_precedes_station_transition_and_executed_dock_alone_cannot_open_station()
    {
        var buffer = new SnapshotBuffer(); var screen = new GameSessionScreen(buffer, new LinearMotionPredictor());
        buffer.Update(Snapshot(null) with { CommandResults = [new("dock", "player", "nav", NavigationComputerCommandTypes.Dock, CommandResultStatus.Executed, 0)] });
        Assert.Equal(ScreenEvent.None, screen.ConsumePendingAutoTransition());
        buffer.Update(Snapshot(State(), 2) with { Objects = [new("player", 0, 0, 0, 0, IsDocked: true)] });
        Assert.Equal(ScreenEvent.OpenDialogue, screen.ConsumePendingAutoTransition());
        buffer.Update(Snapshot(null, 3) with { Objects = [new("player", 0, 0, 0, 0, IsDocked: true)] });
        Assert.Equal(ScreenEvent.OpenStation, screen.ConsumePendingAutoTransition());
    }
    [Fact]
    public void Final_line_remains_visible_until_acknowledged()
    {
        var buffer = new SnapshotBuffer(); var state = State() with
        {
            CurrentNodeId = "pirate_warning",
            TextKey = "Dialogue.Docking.PirateWarning",
            Choices = [new("continue", "Dialogue.Continue", true)]
        };
        buffer.Update(Snapshot(state)); var screen = new DialogueScreen(buffer, null, state);
        Render(screen);
        Assert.Equal(ScreenEvent.None, screen.Poll());
        Assert.Equal("Dialogue.Docking.PirateWarning", screen.State.TextKey);
        screen.OnDeactivated();
    }
    [Fact]
    public void Renders_operator_and_captain_with_the_fee_offer()
    {
        var state = State() with
        {
            SpeakerDisplayName = "Mari Lefeber",
            SpeakerPortraitImage = CharacterPortraits.DefaultFemale,
            TextKey = "Dialogue.Docking.OfferPortFee",
            CurrentNodeId = "offer_port_fee",
            Parameters = ImmutableDictionary<string, string>.Empty.Add("portFeeCreditsPerDay", "100"),
            Choices = [new("accept_fee", "Dialogue.Docking.AcceptFee", true), new("refuse_fee", "Dialogue.Docking.RefuseFee", true)]
        };
        var buffer = new SnapshotBuffer();
        buffer.Update(Snapshot(state) with
        {
            Objects = [new("player", 0, 0, 0, 0,
            CaptainDisplayName: "Captain", CaptainPortraitImage: CustomCaptainPortrait)]
        });
        var screen = new DialogueScreen(buffer, null, state);
        using var bitmap = new SKBitmap(1600, 900); using var canvas = new SKCanvas(bitmap);
        canvas.Clear(SKColors.Black); screen.Render(canvas, 1600, 900);
        Assert.Equal(2, screen.State.Choices.Length);
        using var operatorImage = DeepSpaceSaga.Client.UI.Portraits.DialoguePortraitComposer.Compose(state.SpeakerPortraitImage,
            DeepSpaceSaga.Client.UI.Portraits.PersonSex.Female, "station/operator/Dock Operator");
        using var captainImage = DeepSpaceSaga.Client.UI.Portraits.DialoguePortraitComposer.Compose(CustomCaptainPortrait,
            DeepSpaceSaga.Client.UI.Portraits.PersonSex.Male, "player");
        Assert.NotNull(operatorImage); Assert.NotNull(captainImage);
        var left = DialogueLayout.Operator(1600, 900); var right = DialogueLayout.Captain(1600, 900);
        using var deck = BackgroundTile("background-command-deck.png");
        CheckBackdrop(bitmap, deck, left);
        CheckBackdrop(bitmap, deck, right);
        Assert.Equal(operatorImage.GetPixel(150, 150), bitmap.GetPixel((int)left.Left + 150, (int)left.Top + 152));
        Assert.Equal(captainImage.GetPixel(149, 150), bitmap.GetPixel((int)right.Left + 150, (int)right.Top + 152));
        if (Environment.GetEnvironmentVariable("DSS_DIALOGUE_PREVIEW") is { } path)
        {
            using var image = SKImage.FromBitmap(bitmap); using var data = image.Encode(SKEncodedImageFormat.Png, 100);
            using var stream = File.Create(path); data.SaveTo(stream);
        }
        screen.OnDeactivated();
    }
    [Theory]
    [InlineData("engineer")]
    [InlineData("scanner")]
    [InlineData("captain")]
    public void Beacon_bubble_expands_away_from_the_speaker_for_a_longer_line(string node)
    {
        using var owner = DemoContentProbe.Resources();
        using var selected = owner.UseForTests();
        using var storyboard = new BeaconStoryboard(owner.View.Storyboards.Keys.Single());
        using var bitmap = new SKBitmap(1400, 800);
        using var canvas = new SKCanvas(bitmap);
        var state = State() with { CurrentNodeId = node, SpeakerRole = node == "captain" ? "Captain" : node };
        var shortLine = PaperEdges("Да.");
        var longerLine = PaperEdges("Сигнал пропал.");
        if (node == "engineer")
        {
            Assert.Equal(shortLine.Left, longerLine.Left);
            Assert.True(longerLine.Right > shortLine.Right);
        }
        else
        {
            Assert.Equal(shortLine.Right, longerLine.Right);
            Assert.True(longerLine.Left < shortLine.Left);
        }

        (int Left, int Right) PaperEdges(string speech)
        {
            storyboard.Draw(canvas, bitmap.Width, bitmap.Height, state, null, [], speech, "OK",
                ButtonState.Normal, ButtonState.Normal, null);
            var paper = new SKColor(244, 229, 204);
            // Sample the top padding inside this shot's speech area, clear of lettering and panel borders.
            int left = node == "scanner" ? 620 : node == "captain" ? 92 : 518;
            int right = node == "engineer" ? 1308 : 985;
            var span = Enumerable.Range(left, right - left).Where(x => bitmap.GetPixel(x, 118) == paper).ToArray();
            Assert.NotEmpty(span);
            return (span[0], span[^1]);
        }
    }

    [Theory]
    [InlineData(1600, 900, "Russian")]
    [InlineData(1024, 640, "English")]
    public async Task Beacon_storyboard_keeps_seats_and_only_the_footer_advances_the_real_demo(int width, int height, string language)
    {
        using var locale = Localization.UseLocaleForTests(language);
        string root = AppContext.BaseDirectory;
        using var engine = EngineContentLoader.CreateEngineFromScenarioFile(Path.Combine(root, "Settings.json"),
            Path.Combine(root, "Scenarios/Demo/scenario.json"));
        using var owner = new ScenarioResources(engine.CaptureScenarioResources()!);
        using var selected = owner.UseForTests();
        var first = engine.CaptureSnapshot();
        var connection = new RecordingConnection();
        await using var handle = new GameSessionHandle(connection);
        handle.Buffer.Update(first);
        var screen = new DialogueScreen(handle.Buffer, handle, first.ActiveDialogue!);
        using var bitmap = new SKBitmap(width, height);
        using var canvas = new SKCanvas(bitmap);
        try
        {
            screen.Render(canvas, width, height);
            CheckBust("Astrid_Lind", "indifference", false);
            CheckRoom("bridge", new(23, 22, 1376, 677), 1150, 480);
            SavePreview("engineer");
            screen.OnMouseDown(width / 2, height / 2, MouseButton.Left);
            Assert.Empty(connection.Commands);
            Choose("engineer", "continue");
            var second = engine.CaptureSnapshot();
            handle.Buffer.Update(second);
            screen.Render(canvas, width, height);
            CheckBust("Astrid_Lind", "indifference", false);
            CheckBust("Vera_Lisova", "fear", true);
            CheckRoom("bridge", new(23, 22, 602, 677), 535, 352);
            CheckRoom("scanner", new(522, 22, 1376, 677), 748, 485);
            SavePreview("scanner");

            // Continue from the second snapshot without the first shot's cached bitmaps.
            screen.OnDeactivated();
            screen = new DialogueScreen(handle.Buffer, handle, second.ActiveDialogue!);
            screen.Render(canvas, width, height);
            CheckBust("Astrid_Lind", "indifference", false);
            CheckBust("Vera_Lisova", "fear", true);
            Choose("scanner", "sound-alarm");
            var third = engine.CaptureSnapshot();
            Assert.Equal(DemoOpeningPhase.Intro, third.DemoCampaign!.Opening!.Phase);
            Assert.Equal("Captain", third.ActiveDialogue!.SpeakerRole);
            handle.Buffer.Update(third);
            // The window redraws the world below each overlay before rendering a new shot.
            canvas.Clear(SKColors.Black);
            screen.Render(canvas, width, height);
            CheckBust("Marek_Havel", "indifference", true);
            SavePreview("captain");
            // A second click in the old alarm button cannot dismiss the announcement.
            var alarm = BeaconStoryboard.Button("scanner", width, height);
            Assert.Equal(ScreenEvent.None, screen.OnMouseDown(alarm.MidX, alarm.MidY, MouseButton.Left));
            var leave = BeaconStoryboard.MenuButton(width, height);
            var fight = BeaconStoryboard.Button("captain", width, height);
            Assert.Equal(fight.Left, leave.Left);
            Assert.Equal(fight.Right, leave.Right);
            Assert.Equal(alarm.Width, fight.Width);
            Assert.True(fight.Width >= Math.Min(1400, width) * .95f);
            Assert.True(fight.Bottom < leave.Top && leave.Bottom < alarm.Top);
            var normal = bitmap.GetPixel((int)leave.MidX, (int)leave.Top + 5);
            Assert.True(screen.OnMouseMove(leave.MidX, leave.MidY));
            screen.Render(canvas, width, height);
            Assert.NotEqual(normal, bitmap.GetPixel((int)leave.MidX, (int)leave.Top + 5));
            Assert.Equal(ScreenEvent.MainMenu, screen.OnMouseDown(leave.MidX, leave.MidY, MouseButton.Left));
            Assert.Equal(ScreenEvent.None, screen.OnMouseDown(fight.MidX, fight.MidY, MouseButton.Left));
            Assert.Equal(2, connection.Commands.Count);
            Assert.Equal(DemoOpeningPhase.Intro, engine.CaptureSnapshot().DemoCampaign!.Opening!.Phase);

            screen.OnDeactivated();
            screen = new DialogueScreen(handle.Buffer, handle, third.ActiveDialogue!);
            screen.Render(canvas, width, height);
            var next = BeaconStoryboard.Button("captain", width, height, 1);
            Assert.Equal(fight.Width, next.Width);
            Assert.True(leave.Bottom < next.Top && next.Bottom < alarm.Top);
            Choose("captain", "talk-to-astrid", 1);
            foreach (var (node, role, split, advance) in new[]
            {
                ("probe-greeting", "Captain", 460, "listen"),
                ("probe-reply", "Engineer", 996, "ask-about-probes"),
                ("probe-question", "Captain", 460, "return-to-alarm")
            })
            {
                if (node == "probe-reply")
                {
                    engine.LoadScenario(engine.CaptureSaveState());
                    screen.OnDeactivated();
                    screen = new DialogueScreen(handle.Buffer, handle, engine.CaptureSnapshot().ActiveDialogue!);
                }
                var conversation = engine.CaptureSnapshot();
                Assert.Equal(node, conversation.ActiveDialogue!.CurrentNodeId);
                Assert.Equal(role, conversation.ActiveDialogue.SpeakerRole);
                Assert.Equal(DemoOpeningPhase.Intro, conversation.DemoCampaign!.Opening!.Phase);
                handle.Buffer.Update(conversation);
                screen.Render(canvas, width, height);
                CheckBust("Astrid_Lind", "indifference", false, split);
                CheckBust("Marek_Havel", "indifference", true, split);
                if (width == 1600)
                    Assert.Equal(new SKColor(11, 23, 33), bitmap.GetPixel(100 + split - 40, 50 + 350));
                SavePreview(node);
                Choose(node, advance);
            }
            handle.Buffer.Update(engine.CaptureSnapshot());
            screen.Render(canvas, width, height);
            Assert.Equal("captain", screen.State.CurrentNodeId);
            Choose("captain", "enter-battle");
            Assert.Equal(ScreenEvent.None, screen.OnMouseDown(leave.MidX, leave.MidY, MouseButton.Left));
            Assert.Equal(DemoOpeningPhase.ReadyForAmbush, engine.CaptureSnapshot().DemoCampaign!.Opening!.Phase);
        }
        finally { screen.OnDeactivated(); }

        void Choose(string node, string id, int index = 0)
        {
            var button = BeaconStoryboard.Button(node, width, height, index);
            Assert.True(button.Bottom <= height && button.Top > height * .65f);
            Assert.True(screen.OnMouseMove(button.MidX, button.MidY));
            int before = connection.Commands.Count;
            screen.OnMouseDown(button.MidX, button.MidY, MouseButton.Left);
            screen.OnMouseDown(button.MidX, button.MidY, MouseButton.Left);
            var sent = Assert.Single(connection.Commands.Skip(before));
            Assert.Equal(id, sent.ChoiceId);
            engine.ReceiveDialogueCommand(sent);
        }

        void CheckBust(string who, string emotion, bool right, int? split = null)
        {
            if (width != 1600) return;
            using var sprite = ContentImages.Decode(root, $"Images/Persons/{(who == "Marek_Havel" ? "M11" : "W11")}/Whole/{who}/IVORYFLIGHT/portrait/{emotion}.png")!;
            using var scaled = sprite.Resize(new SKImageInfo(624, 624), SKFilterQuality.None);
            int checkedPixels = 0;
            // Sample above the captain's nameplate in the shorter, three-choice shot.
            for (int y = 195; y < (who == "Marek_Havel" ? 400 : 508); y += 17)
                for (int x = 194; x < 410; x += 19)
                {
                    int portraitX = (right ? 820 : -16) + x;
                    if (split is { } top)
                    {
                        float divider = top - 93f * (82 + y - 22) / 655;
                        if (right ? portraitX < divider + 16 : portraitX > divider - 3) continue;
                    }
                    var pixel = scaled.GetPixel(right ? 623 - x : x, y);
                    // Portrait edges can include near-opaque pixels.
                    if (pixel.Alpha < 253) continue;
                    var actual = bitmap.GetPixel(100 + portraitX, 50 + 82 + y);
                    int tolerance = 255 - pixel.Alpha + 1;
                    Assert.InRange(Math.Abs(actual.Red - pixel.Red), 0, tolerance);
                    Assert.InRange(Math.Abs(actual.Green - pixel.Green), 0, tolerance);
                    Assert.InRange(Math.Abs(actual.Blue - pixel.Blue), 0, tolerance);
                    checkedPixels++;
                }
            Assert.True(checkedPixels > 50);
        }

        void CheckRoom(string name, SKRect bounds, int x, int y)
        {
            if (width != 1600) return;
            using var room = SKBitmap.Decode(Path.Combine(root, $"Images/Persons/Background/Tetrarch-Comic/{name}.png"));
            using var expected = new SKBitmap(1400, 800);
            using var reference = new SKCanvas(expected);
            reference.DrawBitmap(room, SKRect.Create(room.Width, room.Height).AspectFit(bounds.Size), bounds);
            Assert.Equal(expected.GetPixel(x, y), bitmap.GetPixel(100 + x, 50 + y));
        }

        void SavePreview(string node)
        {
            if (Environment.GetEnvironmentVariable("DSS_OPENING_PREVIEW_DIR") is not { } dir) return;
            using var file = File.Create(Path.Combine(dir, $"{node}-{language}.png"));
            bitmap.Encode(file, SKEncodedImageFormat.Png, 100);
        }
    }

    [Fact]
    public void Portraits_refresh_when_speaker_changes_and_when_window_reopens()
    {
        var buffer = new SnapshotBuffer();
        var initial = State() with { SpeakerPortraitImage = CharacterPortraits.DefaultFemale };
        var snapshot = Snapshot(initial) with
        {
            Objects = [new("player", 0, 0, 0, 0,
            CaptainDisplayName: "Captain", CaptainPortraitImage: CustomCaptainPortrait)]
        };
        buffer.Update(snapshot);
        var screen = new DialogueScreen(buffer, null, initial);
        using var bitmap = new SKBitmap(1600, 900); using var canvas = new SKCanvas(bitmap);
        var left = DialogueLayout.Operator(1600, 900); var right = DialogueLayout.Captain(1600, 900);
        bitmap.Erase(SKColors.Black);
        screen.Render(canvas, 1600, 900);
        var before = bitmap.GetPixel((int)left.Left + 150, (int)left.Top + 150);
        var speakingCaptain = initial with
        {
            Revision = 1,
            SpeakerRole = "Captain",
            SpeakerPortraitImage = CustomCaptainPortrait,
            PortraitBackground = "station-flight-docking-control-cente.png"
        };
        buffer.Update(snapshot with { SnapshotSequence = 2, ActiveDialogue = speakingCaptain });
        screen.Render(canvas, 1600, 900);
        using var station = BackgroundTile(speakingCaptain.PortraitBackground);
        CheckBackdrop(bitmap, station, right);
        Assert.NotEqual(before, bitmap.GetPixel((int)left.Left + 150, (int)left.Top + 150));
        // The captain's opaque uniform mirrors while the room behind him keeps its orientation.
        for (int y = 230; y < 270; y++)
            for (int x = 130; x < 170; x++)
                Assert.Equal(bitmap.GetPixel((int)left.Left + x, (int)left.Top + y), bitmap.GetPixel((int)right.Right - 1 - x, (int)right.Top + y));
        var rendered = bitmap.Bytes;
        screen.OnDeactivated(); screen.OnActivated();
        bitmap.Erase(SKColors.Black); screen.Render(canvas, 1600, 900);
        Assert.Equal(rendered, bitmap.Bytes);
        screen.OnDeactivated();
    }

    [Fact]
    public void Long_speech_shows_overflow_and_its_last_word_is_reachable_by_wheel_and_keys()
    {
        // A parameterized line far longer than the ~9 lines the speech field holds.
        string longText = string.Join(' ', Enumerable.Range(1, 160).Select(i => $"word{i:D3}")) + " FINALWORD";
        var state = State() with
        {
            TextKey = "{speech}",
            Parameters = ImmutableDictionary<string, string>.Empty.Add("speech", longText)
        };
        var buffer = new SnapshotBuffer(); buffer.Update(Snapshot(state));
        var screen = new DialogueScreen(buffer, null, state);
        using var bitmap = new SKBitmap(1600, 900); using var canvas = new SKCanvas(bitmap);
        var field = DialogueScreen.SpeechField(1600, 900);
        var marker = (X: (int)field.Right - 24, Y: (int)field.Bottom - 8);
        bitmap.Erase(SKColors.Black); screen.Render(canvas, 1600, 900);
        Assert.True(screen.SpeechLineCount > screen.VisibleSpeechLines.Length);
        Assert.DoesNotContain(screen.VisibleSpeechLines, line => line.Contains("FINALWORD"));
        Assert.True(screen.SpeechHasMoreBelow); Assert.False(screen.SpeechHasMoreAbove);
        var markerShown = bitmap.GetPixel(marker.X, marker.Y);

        // Wheel over the choices still scrolls only the choices.
        var choice = DialogueLayout.Choice(0, 1600, 900);
        screen.OnMouseWheel(choice.MidX, choice.MidY, -1);
        Assert.Equal(0, screen.SpeechScroll);
        // Wheel over the speech field scrolls the text down to its end and clamps there.
        for (int i = 0; i < screen.SpeechLineCount + 5; i++) screen.OnMouseWheel(field.MidX, field.MidY, -1);
        bitmap.Erase(SKColors.Black); screen.Render(canvas, 1600, 900);
        Assert.Contains("FINALWORD", screen.VisibleSpeechLines[^1]);
        Assert.Equal(screen.SpeechLineCount - screen.VisibleSpeechLines.Length, screen.SpeechScroll);
        Assert.False(screen.SpeechHasMoreBelow); Assert.True(screen.SpeechHasMoreAbove);
        Assert.NotEqual(markerShown, bitmap.GetPixel(marker.X, marker.Y));

        // Keys reach both ends as well.
        Assert.Equal(ScreenEvent.None, screen.OnKeyDown(Key.Home));
        Assert.Equal(0, screen.SpeechScroll);
        screen.OnKeyDown(Key.Down); Assert.Equal(1, screen.SpeechScroll);
        screen.OnKeyDown(Key.Up); Assert.Equal(0, screen.SpeechScroll);
        screen.OnKeyDown(Key.End); screen.Render(canvas, 1600, 900);
        Assert.Contains("FINALWORD", screen.VisibleSpeechLines[^1]);
        screen.OnDeactivated();
    }
    [Fact]
    public void Short_speech_fits_without_overflow_marker()
    {
        var state = State() with { TextKey = "Dialogue.Docking.PirateWarning" };
        var buffer = new SnapshotBuffer(); buffer.Update(Snapshot(state));
        var screen = new DialogueScreen(buffer, null, state);
        Render(screen);
        Assert.Equal(screen.SpeechLineCount, screen.VisibleSpeechLines.Length);
        Assert.False(screen.SpeechHasMoreBelow); Assert.False(screen.SpeechHasMoreAbove);
        screen.OnMouseWheel(DialogueScreen.SpeechField(1600, 900).MidX, DialogueScreen.SpeechField(1600, 900).MidY, -1);
        Assert.Equal(0, screen.SpeechScroll);
        screen.OnDeactivated();
    }

    [Fact]
    public async Task PendingCancelBlocksNativeManeuversAndFocusResume()
    {
        var save = new TaskCompletionSource();
        var connection = new RecordingConnection { SendTask = save.Task };
        await using var handle = new GameSessionHandle(connection);
        var state = State() with
        {
            DialogueDefinitionId = "freeport",
            StationObjectId = "SPC-0002",
            CurrentNodeId = "permit",
            Docking = new("a", "s", "SPC-0002", 4, 18, 1, 10000, 2, 0)
        };
        handle.Buffer.Update(Snapshot(state));
        var screen = new DialogueScreen(handle.Buffer, handle, state);
        using var bitmap = new SKBitmap(1280, 720);
        using var canvas = new SKCanvas(bitmap);
        screen.Render(canvas, 1280, 720);
        Assert.NotNull(screen.ActiveSight);
        screen.OnMouseDown(1090, 552, MouseButton.Left);
        Assert.Equal("cancel", Assert.Single(connection.Commands).Docking?.Operation);
        Assert.Null(screen.ActiveSight);
        save.SetException(new IOException("checkpoint failed"));
        screen.Poll();
        screen.OnActivated();
        screen.OnKeyDown(Key.Space);
        Assert.Null(screen.ActiveSight);
        Assert.False(screen.Sight!.Started);
        screen.OnDeactivated();
    }

    private sealed class RecordingConnection : IGameSessionConnection
    {
        public List<DialogueCommand> Commands { get; } = [];
        public Task SendTask { get; set; } = Task.CompletedTask;
        public ValueTask SendDialogueCommandAsync(DialogueCommand command, CancellationToken cancellationToken = default)
        { Commands.Add(command); return new(SendTask); }
        public ValueTask SendCommandAsync(PlayerCommand command, CancellationToken cancellationToken = default) => ValueTask.CompletedTask;
        public ValueTask SetSimulationSpeedAsync(SimulationSpeed speed, CancellationToken cancellationToken = default) => ValueTask.CompletedTask;
        public ValueTask SetObjectInteractionStateAsync(string? activeObjectId, string? selectedObjectId, CancellationToken cancellationToken = default) => ValueTask.CompletedTask;
        public async IAsyncEnumerable<AuthoritativeSnapshot> ReadSnapshotsAsync([System.Runtime.CompilerServices.EnumeratorCancellation] CancellationToken cancellationToken = default)
        { await Task.CompletedTask; yield break; }
        public ValueTask SaveAsync(string slotId, CancellationToken cancellationToken = default) => ValueTask.CompletedTask;
        public ValueTask DisposeAsync() => ValueTask.CompletedTask;
    }
}
