using DeepSpaceSaga.Engine.Content;
using DeepSpaceSaga.Contracts;
using System.Text.Json.Nodes;
using SkiaSharp;
using DeepSpaceSaga.Client.UI.Screens.Dialogue;
using DeepSpaceSaga.Client.UI.Controls;
using DeepSpaceSaga.Client.UI.Portraits;

namespace DeepSpaceSaga.Client.Tests;

public sealed class Ep0049Us0003Tk0005Tests
{
    [Fact]
    public void FrameIdentity()
    {
        var dir = Path.Combine(TestPaths.ClientOutput, "Scenarios/Aurora");
        var package = ScenarioContent.Load(Path.Combine(dir, "scenario.json"), "aurora")!;
        using var story = new SabotageStoryboard(SKBitmap.Decode(Path.Combine(dir, "Images/sabotage.png")));
        using var portraits = new PrisonerPortraits(TestPaths.ClientOutput);
        foreach (var (w, h) in new[] { (1280, 720), (1920, 1080) })
            foreach (var lang in new[] { package.English, package.Russian })
            {
                using var image = new SKBitmap(w, h); using var canvas = new SKCanvas(image);
                var button = SabotageStoryboard.Button(w, h);
                Assert.True(button.Left > 0 && button.Right < w && button.Bottom < h);
                string Render(string id, string path, string frame)
                {
                    var pilot = new LootPilotSnapshot(id, id, path, true, null);
                    var face = portraits.Get(pilot); Assert.NotNull(face);
                    story.Draw(canvas, w, h, frame.ToLowerInvariant(), face, "Pilot", lang["Aurora.Sabotage." + frame], "OK", ButtonState.Normal);
                    return Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(image.Bytes));
                }
                var vera = "Images/Persons/W10/Whole/Vera_Lisova/IVORYFLIGHT/portrait/fear.png";
                var astrid = "Images/Persons/W10/Whole/Astrid_Lind/IVORYFLIGHT/portrait/indifference.png";
                Assert.NotEqual(Render("1", vera, "Captive"), Render("2", astrid, "Captive"));
                Assert.Equal(Render("1", vera, "Captive"), Render("escape-pod/1", vera, "Captive"));
                Assert.Equal(Render("1", vera, "Escape"), Render("2", astrid, "Escape"));
                Assert.NotEqual(Render("1", vera, "Explosion"), Render("1", vera, "Escape"));
            }
    }
}
