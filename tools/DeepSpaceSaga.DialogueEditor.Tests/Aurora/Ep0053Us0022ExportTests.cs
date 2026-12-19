using DialogueEditor;

namespace DeepSpaceSaga.DialogueEditor.Tests;

public sealed class Ep0053Us0022ExportTests
{
    [Fact]
    public void ChapterPreviewSurvivesExport()
    {
        var root = Environment.GetEnvironmentVariable("DSS_EP0053_PACKAGES")
            ?? throw new InvalidOperationException("Set DSS_EP0053_PACKAGES to the release pair.");
        var source = Path.Combine(root, "working");
        var temp = Directory.CreateTempSubdirectory();
        try
        {
            foreach (var folder in new[] { "Scenarios/AuroraV2", "Scenarios/_Shared", "Images/Persons/Background/Tetrarch-Comic", "Images/Persons/W10.pack", "Images/Persons/M10.pack", "Images/Persons/W11.pack", "Images/Persons/M11.pack" })
            {
                var src = Path.Combine(source, folder);
                if (!Directory.Exists(src)) continue;
                foreach (var file in Directory.EnumerateFiles(src, "*", SearchOption.AllDirectories))
                {
                    var dest = Path.Combine(temp.FullName, Path.GetRelativePath(source, file));
                    Directory.CreateDirectory(Path.GetDirectoryName(dest)!);
                    File.Copy(file, dest);
                    File.SetAttributes(dest, FileAttributes.Normal);
                }
            }
            var path = Path.Combine(temp.FullName, "Scenarios/AuroraV2");
            var workspace = new ScenarioWorkspace(path);
            Assert.Equal(6, workspace.Scenes.Count);
            var call = workspace.Scenes.FindIndex(s => s["dialogueId"]!.ToString() == "arrival");
            foreach (string language in new[] { "ru", "en" })
            {
                var hail = ScenePreview.At(workspace, call, "hail", language);
                Assert.Equal("Marina Ayala", hail.Name);
                Assert.Contains("Джерард Дин", hail.Reply);
                Assert.NotEmpty(hail.Comic!);
                foreach (string node in new[] { "hail", "protocol", "guide", "steps" })
                    Assert.False(ScenePreview.At(workspace, call, node, language).Overflow);
            }
            Assert.Contains("buyers", workspace.Services);
            Assert.Contains("collector", workspace.Services);
            var log = ScenePreview.At(workspace, 0, "bridge", "ru");
            Assert.Empty(log.Name);
            Assert.Empty(log.Portrait);
            Assert.Contains("12:23", log.Text);
            Assert.Contains("Лонгли", ScenePreview.At(workspace, 1, "call", "ru").Reply);
            var invalid = new ScenarioWorkspace(path);
            var nodes = invalid.Scenes.Single(s => s["dialogueId"]!.ToString() == "shuttle")["nodes"]!;
            nodes[1]!["choices"]![0]!["choiceId"] = "skip";
            Assert.Throws<DeepSpaceSaga.Engine.Content.ContentException>(() => PackageWriter.Save(invalid));
            nodes[1]!["choices"]![0]!["choiceId"] = "confirm";
            var link = nodes[2]!["choices"]![0]!.DeepClone();
            link["choiceId"] = "again";
            link["nextNodeId"] = "identity";
            nodes[2]!["choices"]!.AsArray().Add(link);
            Assert.Throws<DeepSpaceSaga.Engine.Content.ContentException>(() => PackageWriter.Save(invalid));
            invalid = new ScenarioWorkspace(path);
            invalid.Scenes[0]["nodes"]![0]!["speakerRole"] = "Prisoner";
            Assert.Throws<DeepSpaceSaga.Engine.Content.ContentException>(() => PackageWriter.Save(invalid));
            var index = workspace.Scenes.FindIndex(s => s["dialogueId"]!.ToString() == "interrogation");
            new DialogueGraph(workspace).Apply(new(index, "reply", "target", 1, "question"));
            foreach (string lang in new[] { "ru", "en" })
            {
                var frame = ScenePreview.At(workspace, index, "reply", lang);
                Assert.Equal("question", frame.Answers[1].Next);
                using var image = SkiaSharp.SKBitmap.Decode(frame.Comic!);
                Assert.Equal((1400, 866), (image.Width, image.Height));
                Assert.Equal(2, frame.AnswerTops.Length);
                Assert.Equal(71800f / 866, frame.AnswerTops[0], 3);
                Assert.Equal(78400f / 866, frame.AnswerTops[1], 3);
                Assert.Equal(5700f / 866, frame.AnswerHeight, 3);
                PackageWriter.Save(workspace);
                workspace = new ScenarioWorkspace(path);
                var exported = ScenePreview.At(workspace, index, "reply", lang);
                Assert.Equal((frame.Name, frame.Portrait, frame.Background, frame.Text),
                    (exported.Name, exported.Portrait, exported.Background, exported.Text));
                Assert.Equal(frame.Answers, exported.Answers);
            }
        }
        finally { temp.Delete(true); }
    }
}
