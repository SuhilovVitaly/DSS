using System.Collections.Immutable;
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
        handle.Buffer.Update(Snapshot(state, 3) with { DialogueEvents = [new("event", state.InstanceId,
            "dialogue_condition_not_met", 0, state.Parameters, sent.CommandId)] });
        screen.Poll(); Assert.False(screen.IsPending);
        Assert.Equal("dialogue_condition_not_met", screen.Error);
        screen.OnDeactivated();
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
        var buffer = new SnapshotBuffer(); var state = State() with { CurrentNodeId = "pirate_warning", TextKey = "Dialogue.Docking.PirateWarning",
            Choices = [new("continue", "Dialogue.Continue", true)] };
        buffer.Update(Snapshot(state)); var screen = new DialogueScreen(buffer, null, state);
        Render(screen);
        Assert.Equal(ScreenEvent.None, screen.Poll());
        Assert.Equal("Dialogue.Docking.PirateWarning", screen.State.TextKey);
        screen.OnDeactivated();
    }
    [Fact]
    public void Renders_operator_and_captain_with_the_fee_offer()
    {
        var state = State() with { SpeakerDisplayName = "Mari Lefeber",
            SpeakerPortraitImage = CharacterPortraits.DefaultFemale,
            TextKey = "Dialogue.Docking.OfferPortFee", CurrentNodeId = "offer_port_fee",
            Parameters = ImmutableDictionary<string, string>.Empty.Add("portFeeCreditsPerDay", "100"),
            Choices = [new("accept_fee", "Dialogue.Docking.AcceptFee", true), new("refuse_fee", "Dialogue.Docking.RefuseFee", true)] };
        var buffer = new SnapshotBuffer();
        buffer.Update(Snapshot(state) with { Objects = [new("player", 0, 0, 0, 0,
            CaptainDisplayName: "Captain", CaptainPortraitImage: CustomCaptainPortrait)] });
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
    [Fact]
    public void Opening_demo_renders_both_ivoryflight_portraits_and_reflects_the_previous_speaker()
    {
        string root = AppContext.BaseDirectory;
        using var engine = EngineContentLoader.CreateEngineFromScenarioFile(Path.Combine(root, "Settings.json"),
            Path.Combine(root, "Scenarios/Demo/scenario.json"));
        var first = engine.CaptureSnapshot();
        var state = first.ActiveDialogue!;
        var buffer = new SnapshotBuffer();
        buffer.Update(first);
        var screen = new DialogueScreen(buffer, null, state);
        using var bitmap = new SKBitmap(1600, 900);
        using var canvas = new SKCanvas(bitmap);
        var left = DialogueLayout.Operator(1600, 900);
        var right = DialogueLayout.Captain(1600, 900);
        using var station = BackgroundTile("station-flight-control-pixel.png");
        try
        {
            screen.Render(canvas, 1600, 900);
            CheckBackdrop(bitmap, station, left);
            CheckBackdrop(bitmap, station, right);
            CheckPortrait("Astrid_Lind", left, false);
            CheckPortrait("Marek_Havel", right, true);
            SavePreview("engineer");
            engine.ReceiveDialogueCommand(new("next", DialogueAction.Choose, state.InstanceId, state.Revision, "continue"));
            buffer.Update(engine.CaptureSnapshot());
            screen.Render(canvas, 1600, 900);
            CheckBackdrop(bitmap, station, left);
            CheckBackdrop(bitmap, station, right);
            CheckPortrait("Vera_Lisova", left, false);
            CheckPortrait("Astrid_Lind", right, true);
            SavePreview("scanner");
        }
        finally { screen.OnDeactivated(); }

        void CheckPortrait(string character, SKRect slot, bool mirrored)
        {
            using var source = SKBitmap.Decode(Path.Combine(root, $"Images/Persons/W10/Whole/{character}/IVORYFLIGHT/portrait/indifference.png"));
            Assert.NotNull(source);
            using var scaled = source.Resize(new SKImageInfo(292, 292), SKFilterQuality.None);
            int lastPixel = Array.FindLastIndex(source.Pixels, pixel => pixel.Alpha > 16);
            Assert.True(lastPixel >= 0);
            int lastCostumeRow = (int)Math.Round((lastPixel / source.Width + 1) * scaled.Height / (double)source.Height) - 1;
            Assert.InRange(lastCostumeRow, 0, scaled.Height - 1);
            using var expected = station.Copy();
            using var referenceCanvas = new SKCanvas(expected);
            if (mirrored) referenceCanvas.Scale(-1, 1, 148, 148);
            int top = expected.Height - 1 - lastCostumeRow;
            referenceCanvas.DrawBitmap(scaled, 2, top);
            int lastInteriorRow = (int)slot.Bottom - 3;
            Assert.NotEqual(station.GetPixel(148, 295), bitmap.GetPixel((int)slot.MidX, lastInteriorRow));
            Assert.Equal(bitmap.GetPixel((int)slot.Left + 5, lastInteriorRow + 1), bitmap.GetPixel((int)slot.MidX, lastInteriorRow + 1));
            for (int y = 10; y <= lastCostumeRow; y += 17)
            for (int x = 10; x < 292; x += 17)
            {
                Assert.Equal(expected.GetPixel(x + 2, top + y),
                    bitmap.GetPixel((int)slot.Left + 4 + x, lastInteriorRow - lastCostumeRow + y));
            }
        }

        void SavePreview(string node)
        {
            if (Environment.GetEnvironmentVariable("DSS_OPENING_PREVIEW_DIR") is not { } dir) return;
            using var file = File.Create(Path.Combine(dir, node + ".png"));
            bitmap.Encode(file, SKEncodedImageFormat.Png, 100);
        }
    }

    [Fact]
    public void Portraits_refresh_when_speaker_changes_and_when_window_reopens()
    {
        var buffer = new SnapshotBuffer();
        var initial = State() with { SpeakerPortraitImage = CharacterPortraits.DefaultFemale };
        var snapshot = Snapshot(initial) with { Objects = [new("player", 0, 0, 0, 0,
            CaptainDisplayName: "Captain", CaptainPortraitImage: CustomCaptainPortrait)] };
        buffer.Update(snapshot);
        var screen = new DialogueScreen(buffer, null, initial);
        using var bitmap = new SKBitmap(1600, 900); using var canvas = new SKCanvas(bitmap);
        var left = DialogueLayout.Operator(1600, 900); var right = DialogueLayout.Captain(1600, 900);
        bitmap.Erase(SKColors.Black);
        screen.Render(canvas, 1600, 900);
        var before = bitmap.GetPixel((int)left.Left + 150, (int)left.Top + 150);
        var speakingCaptain = initial with { Revision = 1, SpeakerRole = "Captain", SpeakerPortraitImage = CustomCaptainPortrait,
            PortraitBackground = "station-flight-docking-control-cente.png" };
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
        var state = State() with { TextKey = "{speech}",
            Parameters = ImmutableDictionary<string, string>.Empty.Add("speech", longText) };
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

    private sealed class RecordingConnection : IGameSessionConnection
    {
        public List<DialogueCommand> Commands { get; } = [];
        public ValueTask SendDialogueCommandAsync(DialogueCommand command, CancellationToken cancellationToken = default)
        { Commands.Add(command); return ValueTask.CompletedTask; }
        public ValueTask SendCommandAsync(PlayerCommand command, CancellationToken cancellationToken = default) => ValueTask.CompletedTask;
        public ValueTask SetSimulationSpeedAsync(SimulationSpeed speed, CancellationToken cancellationToken = default) => ValueTask.CompletedTask;
        public ValueTask SetObjectInteractionStateAsync(string? activeObjectId, string? selectedObjectId, CancellationToken cancellationToken = default) => ValueTask.CompletedTask;
        public async IAsyncEnumerable<AuthoritativeSnapshot> ReadSnapshotsAsync([System.Runtime.CompilerServices.EnumeratorCancellation] CancellationToken cancellationToken = default)
        { await Task.CompletedTask; yield break; }
        public ValueTask SaveAsync(string slotId, CancellationToken cancellationToken = default) => ValueTask.CompletedTask;
        public ValueTask DisposeAsync() => ValueTask.CompletedTask;
    }
}
