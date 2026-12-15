using DeepSpaceSaga.Client.UI.Screens.Dialogue;
using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Engine.Content;
using Silk.NET.Input;
using SkiaSharp;

namespace DeepSpaceSaga.Client.Tests;

public sealed class ComicDialogueTests
{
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
