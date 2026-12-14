using SkiaSharp;
using System.Text.Json;

namespace DeepSpaceSaga.Client.Tests;

public sealed class Ep0053Us0005Tk0001Tests
{
    [Fact]
    public void VisualAcceptance()
    {
        var names = new[] { "contact", "trail", "collapse" };
        var root = Path.Combine(TestPaths.ClientOutput, "Scenarios/AuroraV2");
        using var doc = JsonDocument.Parse(File.ReadAllText(Path.Combine(root, "ScenarioContent.json")));
        var images = new HashSet<string>();
        foreach (string key in names)
        {
            string path = doc.RootElement.GetProperty("assets").GetProperty(key).GetString()!;
            Assert.DoesNotContain("lair", path, StringComparison.OrdinalIgnoreCase);
            var bytes = File.ReadAllBytes(Path.Combine(root, path));
            using var image = SKBitmap.Decode(bytes);
            Assert.True(image.Width > image.Height && image.Height >= 720);
            Assert.True(images.Add(Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(bytes))));
            if (key == "trail")
                Assert.True(image.Pixels.Count(p => p.Green > 220 && p.Green > p.Red && p.Green > p.Blue + 24) > 1000);
        }
    }
}
