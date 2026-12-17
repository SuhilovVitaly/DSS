using DeepSpaceSaga.Client.Portraits.Packed;
using DeepSpaceSaga.Client.UI.Screens.Dialogue;
using DeepSpaceSaga.Engine.Content;
using SkiaSharp;

namespace DeepSpaceSaga.Client.Tests;

public sealed class StationCastTests
{
    [Fact]
    public void FreeportCastUsesOxbloodSuits()
    {
        string root = TestPaths.ClientOutput;
        string path = Path.Combine(root, "Scenarios/AuroraV2/scenario.json");
        var scope = ScenarioContent.Load(path, "aurora")!;
        var assets = scope.Manifest.Assets!;
        var security = scope.Manifest.Speakers.Single(s => s.Id == "AR-SECURITY");
        Assert.Equal("Rafael Ibarra", security.Name);
        Assert.Equal("Security", security.Role);
        Assert.Equal("asset:officer", security.Portrait);
        Assert.Equal("Images/officer.png", assets["officer"]);
        using var officer = SKBitmap.Decode(Path.Combine(Path.GetDirectoryName(path)!, assets["officer"]));
        Assert.NotNull(officer);
        Assert.Contains("/IVORYFLIGHT/", assets["vera"]);
        foreach (string key in new[] { "dispatch", "buyer", "collector" })
        {
            Assert.EndsWith("/OXBLOODAEGIS/portrait/indifference.png", assets[key]);
            using var portrait = ContentImages.Decode(root, assets[key]["shared:".Length..]);
            Assert.NotNull(portrait);
        }
        using var game = EngineContentLoader.CreateEngineFromScenarioFile(Path.Combine(root, "Settings.json"), path);
        var port = game.CaptureSnapshot().Objects.Single(o => o.ObjectId == "SPC-0002");
        Assert.Equal(assets["dispatch"], "shared:" + port.DockOperatorPortraitImage);
    }

    [Fact]
    public void SecurityWelcomeFitsWithTheNewPortrait()
    {
        string root = TestPaths.ClientOutput;
        string path = Path.Combine(root, "Scenarios/AuroraV2/scenario.json");
        using var game = EngineContentLoader.CreateEngineFromScenarioFile(Path.Combine(root, "Settings.json"), path);
        using var owner = new ScenarioResources(game.CaptureScenarioResources()!);
        using var selected = owner.UseForTests();
        using var locale = Localization.UseLocaleForTests("Russian", owner.View.Russian);
        var assets = ScenarioContent.Load(path, "aurora")!.Manifest.Assets!;
        var snapshot = game.CaptureSnapshot();
        var initial = snapshot.ActiveDialogue!;
        var welcome = initial with
        {
            DialogueDefinitionId = "security", CurrentNodeId = "welcome", SpeakerRole = "Security",
            TextKey = "Aurora.security.welcome", SpeakerDisplayName = "Rafael Ibarra",
            SpeakerPortraitImage = "asset:officer",
            Choices = [new("passage", "Aurora.security.welcome.passage", true), new("attack", "Aurora.security.welcome.attack", true)]
        };
        welcome = welcome with
        {
            Frame = new("security", "welcome", null, "Security", "AR-SECURITY", "Rafael Ibarra",
                welcome.SpeakerPortraitImage, "asset:office", welcome.TextKey, welcome.Choices)
        };
        var buffer = new SnapshotBuffer();
        buffer.Update(snapshot with
        {
            ActiveDialogue = welcome,
            Objects = [.. snapshot.Objects.Select(o => o.ObjectId == snapshot.PlayerShipObjectId
                ? o with { CaptainDisplayName = "Ева Ли", CaptainPortraitImage = assets["astrid"]["shared:".Length..] } : o)]
        });
        var screen = new DialogueScreen(buffer, null, welcome);
        using var image = new SKBitmap(1280, 720);
        using var canvas = new SKCanvas(image);
        screen.Render(canvas, 1280, 720);
        Assert.False(screen.SpeechHasMoreBelow);
        Assert.Contains("Рафаэль Ибарра", string.Join(" ", screen.VisibleSpeechLines));
        if (Environment.GetEnvironmentVariable("DSS_COMMS_CAPTURE") is { } directory)
        {
            using var file = File.Create(Path.Combine(directory, "rafael.png"));
            image.Encode(file, SKEncodedImageFormat.Png, 100);
        }
        screen.OnDeactivated();
    }
}
