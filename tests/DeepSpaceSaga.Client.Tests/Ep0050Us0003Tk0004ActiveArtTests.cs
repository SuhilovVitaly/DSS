using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Engine.LocalClient;
using SkiaSharp;
using System.Collections.Immutable;

namespace DeepSpaceSaga.Client.Tests;

public sealed class Ep0050Us0003Tk0004ActiveArtTests
{
    [Fact]
    public async Task VerifyActiveArt()
    {
        var root = AppContext.BaseDirectory;
        string dir = Directory.CreateTempSubdirectory().FullName;
        try
        {
            await using var session = LocalGameSessionConnection.CreateFromScenarioFile(
                Path.Combine(root, "Settings.json"), Path.Combine(root, "Scenarios/Demo/scenario.json"), dir);
            var view = session.ScenarioResources!;
            ScenarioResourcesView World(string id, SKColor color)
            {
                string package = Directory.CreateDirectory(Path.Combine(dir, id)).FullName;
                using var bmp = new SKBitmap(4, 4);
                bmp.Erase(color);
                using var png = bmp.Encode(SKEncodedImageFormat.Png, 100);
                File.WriteAllBytes(Path.Combine(package, "x.png"), png.ToArray());
                return view with
                {
                    Owner = new(id, 1, Guid.NewGuid().ToString("N")),
                    PackageRoot = package,
                    English = view.English.SetItem("line", id + " hello"),
                    Russian = view.Russian.SetItem("line", id + " привет"),
                    Assets = view.Assets.Add("x", "x.png")
                };
            }
            var first = World("A", SKColors.Red);
            var second = World("B", SKColors.Blue);
            using var a = new ScenarioResources(first);
            using var initial = a.UseForTests();
            using var english = Localization.UseLocaleForTests("English");
            Assert.Equal("A hello", Localization.Get("line"));
            using var red = a.Copy("asset:x");
            Assert.Equal(SKColors.Red, red!.GetPixel(0, 0));
            using var portrait = a.Copy("asset:astrid");
            using (var b = new ScenarioResources(second))
            using (b.UseForTests())
            {
                Assert.Equal("B hello", Localization.Get("line"));
                using var ru = Localization.UseLocaleForTests("Russian");
                Assert.Equal("B привет", Localization.Get("line"));
                using var blue = b.Copy("asset:x");
                Assert.Equal(SKColors.Blue, blue!.GetPixel(0, 0));
                using var shared = b.Copy("asset:astrid");
                Assert.Equal(portrait!.Bytes, shared!.Bytes);
            }
            File.WriteAllText(Path.Combine(second.PackageRoot, "x.png"), "broken");
            Assert.Throws<InvalidDataException>(() => new ScenarioResources(second));
            Assert.Throws<InvalidDataException>(() => Program.LocalGameSessionFactory.ValidateResources(second));
            Program.LocalGameSessionFactory.ValidateResources(first);
            Assert.Equal("A hello", Localization.Get("line"));
            Assert.Same(a, ScenarioResources.Current);
            a.Dispose();
            Assert.Null(a.Copy("asset:x"));
        }
        finally { Directory.Delete(dir, true); }
    }
}
