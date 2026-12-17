using DeepSpaceSaga.Client.Portraits.Packed;
using DeepSpaceSaga.Client.UI.Screens.Dialogue;
using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Engine.Content;
using Silk.NET.Input;
using SkiaSharp;

namespace DeepSpaceSaga.Client.Tests;

public sealed class ComicDialogueTests
{
    [Theory]
    [InlineData(1280, 720)]
    [InlineData(1400, 800)]
    [InlineData(1600, 900)]
    [InlineData(1920, 1080)]
    [InlineData(3440, 1440)]
    public void MoreAnswersKeepTheOneAnswerScenePixelIdentical(int w, int h)
    {
        string root = TestPaths.ClientOutput;
        using var background = SKBitmap.Decode(Path.Combine(root, "Scenarios/AuroraV2/Images/interrogation-room.png"));
        using var eimear = ContentImages.Decode(root, "Images/Persons/W10/Whole/Eimear_Doherty/ONYXWING/portrait/indifference.png");
        using var marek = ContentImages.Decode(root, "Images/Persons/M10/Whole/Marek_Havel/IVORYFLIGHT/portrait/indifference.png");
        Assert.NotNull(background);
        Assert.NotNull(eimear);
        Assert.NotNull(marek);
        using var bitmap = new SKBitmap(w, h);
        using var canvas = new SKCanvas(bitmap);
        var baseline = ComicPanel.Screen(SKRect.Create(1400, 800), w, h);
        string? sceneHash = null;
        ComicPanel.Answer[] labels = [new("1. Кто отдал приказ?"), new("2. Вы ждали нас?"), new("3. Завершить допрос")];
        for (int rows = 1; rows <= 3; rows++)
        {
            canvas.Clear(SKColors.Black);
            ComicPanel.Draw(canvas, w, h, "duo", background, new(eimear, "Eimear Doherty", "Prisoner"),
                new(marek, "Марек Гавел — капитан", "Captain"), "Мне нечего вам сказать, капитан.", 0,
                rows == 1 ? [new("Кто отдал приказ?")] : labels.AsSpan(0, rows), backgroundId: "asset:cell");
            int end = (int)ComicPanel.Screen(SKRect.Create(1400, 700), w, h).Bottom;
            var hash = Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(bitmap.GetPixelSpan()[..(end * bitmap.RowBytes)]));
            sceneHash ??= hash;
            Assert.Equal(sceneHash, hash);
            var panel = ComicPanel.Screen(SKRect.Create(1400, ComicPanel.PanelHeight(w, h, rows)), w, h);
            Assert.Equal((baseline.Left, baseline.Top, baseline.Width), (panel.Left, panel.Top, panel.Width));
            Assert.Equal(Math.Min(h, baseline.Bottom + (rows - 1) * 66 * ComicPanel.Scale(w, h)), panel.Bottom, 2);
            float previous = end;
            for (int i = 0; i < rows; i++)
            {
                var button = ComicPanel.ScreenButton(i, rows, w, h);
                Assert.True(panel.Contains(button) && button.Top > previous);
                if (h >= 1080) Assert.Equal(SKRect.Create(baseline.Left + 24, baseline.Top + 718 + i * 66, 1352, 57), button);
                previous = button.Bottom;
            }
            if (w is 1280 or 1920 && Environment.GetEnvironmentVariable("DSS_COMIC_EVIDENCE") is { } dir)
            {
                using var data = bitmap.Encode(SKEncodedImageFormat.Png, 100);
                File.WriteAllBytes(Path.Combine(dir, $"dialogue-{w}-{rows}.png"), data.ToArray());
            }
        }
    }

    [Theory]
    [InlineData("cell", 1774, 887, 324, false)]
    [InlineData("bridge", 1400, 800, 392, true)]
    [InlineData("office", 1672, 941, 350, true)]
    [InlineData("shuttle", 1672, 941, 300, false)]
    public void RoomHorizonMeetsBothEyesAcrossTheSplit(string id, int width, int height, int horizon, bool exchange)
    {
        using var room = new SKBitmap(width, height);
        using var actor = new SKBitmap(512, 512);
        using var paint = new SKPaint { Color = SKColors.Lime };
        using (var art = new SKCanvas(room))
        {
            art.Clear(SKColors.Blue);
            int floor = id switch { "bridge" => 615, "office" => 827, _ => height };
            paint.Color = SKColors.Magenta;
            art.DrawRect(0, floor, width, height - floor, paint);
            paint.Color = SKColors.Lime;
            art.DrawRect(0, 0, width / 2f, horizon, paint);
            paint.Color = SKColors.Cyan;
            art.DrawRect(width / 2f, 0, width / 2f, horizon, paint);
        }
        using (var portrait = new SKCanvas(actor))
        {
            portrait.Clear(SKColors.Transparent);
            paint.Color = SKColors.Red;
            portrait.DrawRect(220, 146, 72, 5, paint);
        }
        using var bitmap = new SKBitmap(1400, 800);
        using var canvas = new SKCanvas(bitmap);
        string? reply = exchange ? string.Join("\n", Enumerable.Repeat("Long reply", 8)) : null;
        ComicPanel.Draw(canvas, 1400, 800, "duo", room, new(actor, null, "Prisoner"), new(actor, null, "Captain"),
            "Hello", 0, [new("OK")], reply: reply, backgroundId: "asset:" + id);
        foreach (var (eyeX, wallX) in new[] { (274, 100), (1126, 1300) })
        {
            int[] eyes = Enumerable.Range(240, 250).Where(y => bitmap.GetPixel(eyeX, y) == SKColors.Red).ToArray();
            Assert.NotEmpty(eyes);
            int level = eyes[eyes.Length / 2];
            if (exchange) Assert.True(level > 380);
            Assert.True(bitmap.GetPixel(wallX, level - 3).Green > 150);
            Assert.True(bitmap.GetPixel(wallX, level + 3).Green < 80);
            var basePixel = bitmap.GetPixel(wallX, 695);
            Assert.True(basePixel.Blue > 150 && basePixel.Red < 80);
        }
        int sampleY = exchange ? 320 : 241;
        Assert.Equal(SKColors.Lime, bitmap.GetPixel(500, sampleY));
        Assert.True(bitmap.GetPixel(900, sampleY).Blue > 150);
    }

    [Fact]
    public void InterrogationShowsBothActorsToTheBottomOfOneFrame()
    {
        using var room = SKBitmap.Decode(Path.Combine(TestPaths.ClientOutput,
            "Scenarios/AuroraV2/Images/interrogation-room.png"));
        Assert.Equal((1774, 887), (room.Width, room.Height));
        using var actor = new SKBitmap(512, 512);
        using (var brush = new SKPaint { Color = SKColors.Lime })
        using (var silhouette = new SKCanvas(actor))
        {
            silhouette.Clear(SKColors.Transparent);
            silhouette.DrawRect(0, 200, 512, 312, brush);
        }
        using var frame = new SKBitmap(1400, 800);
        using var canvas = new SKCanvas(frame);
        foreach (bool captain in new[] { false, true })
        {
            ComicPanel.Actor left = new(actor, null, "Prisoner"), right = new(actor, null, "Captain");
            ComicPanel.Draw(canvas, 1400, 800, "duo", room, captain ? right : left, captain ? left : right,
                "Hello", 0, [new("OK")], backgroundId: "asset:cell");
            foreach (int x in new[] { 260, 1140 })
                Assert.All(Enumerable.Range(530, 166), y => Assert.Equal(SKColors.Lime, frame.GetPixel(x, y)));
            Assert.Equal(SKColors.Lime, frame.GetPixel(890, 538));
            Assert.Equal(SKColors.Lime, frame.GetPixel(932, 544));
            Assert.NotEqual(new SKColor(11, 23, 33), frame.GetPixel(665, 615));
        }
    }

    [Fact]
    public void SwitchingSpeakerKeepsPortraitSidesAndScale()
    {
        using var captain = new SKBitmap(128, 128);
        using var other = new SKBitmap(256, 256);
        static void Bust(SKBitmap image, SKColor color)
        {
            using var canvas = new SKCanvas(image);
            canvas.Clear(SKColors.Transparent);
            using var brush = new SKPaint { Color = color };
            canvas.DrawRect(image.Width / 4, image.Height / 8, image.Width / 2, image.Height * .5f, brush);
        }
        Bust(captain, SKColors.Red);
        Bust(other, SKColors.Blue);
        using var page = new SKBitmap(1400, 800);
        using var surface = new SKCanvas(page);
        ComicPanel.Actor commander = new(captain, "Captain", "Captain");
        ComicPanel.Actor captive = new(other, "Prisoner", "Prisoner");
        int HeightAt(int x, SKColor color) => Enumerable.Range(0, 700).Count(y => page.GetPixel(x, y) == color);
        int? height = null;
        foreach (string layout in new[] { "duo", "solo", "illustration", "exchange" })
        foreach (bool speaks in new[] { false, true })
        {
            bool exchange = layout == "exchange";
            bool pair = layout == "duo" || exchange;
            var speech = speaks ? "Short." : "A much longer report from the crew, wrapping over multiple lines in the panel.";
            var bubble = ComicPanel.Draw(surface, 1400, 800, exchange ? "duo" : layout, null,
                speaks ? commander : captive, pair ? speaks ? captive : commander : default,
                speech, 0, [new("OK")], reply: exchange ? "Yes." : null).Bubble;
            int left = HeightAt(exchange ? 320 : 250, SKColors.Blue);
            int right = HeightAt(exchange ? 1060 : 1150, SKColors.Red);
            height ??= left;
            // The painted square covers half the source in each dimension at both resolutions.
            Assert.InRange(height.Value, 330, 332);
            int width = Enumerable.Range(0, 1400).Count(x => page.GetPixel(x, 400) == (speaks ? SKColors.Red : SKColors.Blue));
            Assert.InRange(Math.Abs(width - height.Value), 0, 5);
            Assert.InRange(Math.Abs(left - (pair || !speaks ? height.Value : 0)), 0, 2);
            Assert.InRange(Math.Abs(right - (pair || speaks ? height.Value : 0)), 0, 2);
            if (layout == "solo") Assert.Equal(520f, speaks ? 1400 - bubble.Right : bubble.Left);
        }
        Assert.True(ComicPanel.OnRight("Player"));
        var officer = new ComicPanel.Actor(other, "Officer", "Security", "AR-SECURITY");
        Assert.NotEqual(ComicPanel.SpeakerOnRight(officer, captive), ComicPanel.SpeakerOnRight(captive, officer));
    }

    [Theory]
    [InlineData("Russian", 1280, 720)]
    [InlineData("English", 1920, 1080)]
    public void RenderChapterThroughContact(string language, int w, int h)
    {
        string root = TestPaths.ClientOutput;
        using var engine = EngineContentLoader.CreateEngineFromScenarioFile(Path.Combine(root, "Settings.json"),
            Path.Combine(root, "Scenarios/AuroraV2/scenario.json"));
        using var owner = new ScenarioResources(engine.CaptureScenarioResources()!);
        using var selected = owner.UseForTests();
        using var locale = Localization.UseLocaleForTests(language, language == "English" ? owner.View.English : owner.View.Russian);
        using var bitmap = new SKBitmap(w, h);
        using var canvas = new SKCanvas(bitmap);
        var buffer = new SnapshotBuffer();
        DialogueScreen? screen = null;
        foreach (string answer in new[] { "enter", "scan", "hail", "report", "launch" })
        {
            var snapshot = engine.CaptureSnapshot();
            var d = snapshot.ActiveDialogue!;
            Assert.NotNull(d.Frame);
            buffer.Update(snapshot);
            if (screen?.State.InstanceId != d.InstanceId)
            {
                screen?.OnDeactivated();
                screen = new(buffer, null, d);
            }
            canvas.Clear(SKColors.Black);
            screen.Render(canvas, w, h);
            Assert.Equal(d.CurrentNodeId, screen.State.CurrentNodeId);
            Assert.NotEmpty(screen.VisibleSpeechLines);
            Assert.False(screen.SpeechHasMoreBelow, d.CurrentNodeId);
            if (d.CurrentNodeId == "call")
            {
                string lines = string.Join(" ", screen.VisibleSpeechLines);
                Assert.Contains("800", lines);
                Assert.Contains(language == "Russian" ? "Лонгли" : "Longley", lines);
            }
            Assert.Contains(d.Choices, c => c.ChoiceId == answer);
            for (int i = 0; i < d.Choices.Length; i++)
            {
                var bounds = screen.ChoiceRect(i);
                Assert.True(SKRect.Create(w, h).Contains(bounds));
                Assert.True(screen.OnMouseMove(bounds.MidX, bounds.MidY));
                Assert.Equal(new SKColor(239, 185, 93), bitmap.GetPixel((int)screen.ChoiceRect(0).MidX, (int)screen.ChoiceRect(0).Top + 5));
            }
            if (Environment.GetEnvironmentVariable("DSS_COMIC_EVIDENCE") is { } dir)
            {
                using var data = bitmap.Encode(SKEncodedImageFormat.Png, 100);
                File.WriteAllBytes(Path.Combine(dir, language + "-" + d.CurrentNodeId + ".png"), data.ToArray());
            }
            engine.ReceiveDialogueCommand(new(answer, DialogueAction.Choose, d.InstanceId, d.Revision, answer));
        }
        screen!.OnDeactivated();
    }

    [Fact]
    public void ArchiveScrollReachesFinalLineAndResetsWhenSpeakerChanges()
    {
        string root = TestPaths.ClientOutput;
        using var engine = EngineContentLoader.CreateEngineFromScenarioFile(Path.Combine(root, "Settings.json"),
            Path.Combine(root, "Scenarios/AuroraV2/scenario.json"));
        using var owner = new ScenarioResources(engine.CaptureScenarioResources()!);
        using var selected = owner.UseForTests();
        using var locale = Localization.UseLocaleForTests("Russian", owner.View.Russian);
        var snapshot = engine.CaptureSnapshot();
        var d = snapshot.ActiveDialogue!;
        var archive = d with
        {
            DialogueDefinitionId = "security", CurrentNodeId = "archive", SpeakerRole = "Security",
            TextKey = "Aurora.security.archive",
            Choices = [new("home", "Aurora.security.archive.home", true), new("survivors", "Aurora.security.archive.survivors", true)],
            Frame = d.Frame! with
            {
                SceneId = "security", NodeId = "archive", SpeakerRole = "Security", ParticipantId = "AR-SECURITY",
                Caption = "Rafael Ibarra", Portrait = "asset:officer", Background = "asset:generation", TextKey = "Aurora.security.archive"
            }
        };
        var buffer = new SnapshotBuffer();
        buffer.Update(snapshot with { ActiveDialogue = archive });
        var screen = new DialogueScreen(buffer, null, archive);
        using var image = new SKBitmap(1280, 720);
        using var canvas = new SKCanvas(image);
        screen.Render(canvas, 1280, 720);
        Assert.True(screen.SpeechHasMoreBelow);
        screen.OnMouseWheel(920, 130, -1);
        Assert.Equal(1, screen.SpeechScroll);
        screen.OnKeyDown(Key.End);
        screen.Render(canvas, 1280, 720);
        Assert.False(screen.SpeechHasMoreBelow);
        Assert.EndsWith("поясе.", screen.VisibleSpeechLines[^1]);
        buffer.Update(snapshot with { SnapshotSequence = snapshot.SnapshotSequence + 1, ActiveDialogue = d with { Revision = d.Revision + 1 } });
        screen.Render(canvas, 1280, 720);
        Assert.Equal(0, screen.SpeechScroll);
        Assert.False(screen.SpeechHasMoreBelow);
        screen.OnDeactivated();
    }

    [Fact]
    public void LongComicSpeechCanBeReadToTheEndWithoutMovingAnswers()
    {
        using var image = new SKBitmap(1280, 720);
        using var canvas = new SKCanvas(image);
        string speech = new string('я', 900) + "\nFINAL";
        ComicPanel.Page Render(int offset) => ComicPanel.Draw(canvas, 1280, 720, "duo", null, default, default,
            speech, offset, [new("A"), new("B"), new("C")]);
        var first = Render(0);
        Assert.True(first.Count < first.Lines.Length);
        var last = Render(int.MaxValue);
        Assert.Equal("FINAL", last.Lines[last.Offset + last.Count - 1]);
        Assert.True(last.Bubble.Bottom < ComicPanel.Screen(ComicPanel.Button(0, 3), 1280, 720).Top);
    }
}
