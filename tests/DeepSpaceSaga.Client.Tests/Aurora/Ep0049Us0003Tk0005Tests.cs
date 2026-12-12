using DeepSpaceSaga.Engine.Content;
using DeepSpaceSaga.Contracts;
using System.Text.Json.Nodes;
using SkiaSharp;
using DeepSpaceSaga.Motion;
using DeepSpaceSaga.Client.UI.Screens.GameSession;
using Silk.NET.Input;
using DeepSpaceSaga.Client.UI.Screens.Dialogue;
using DeepSpaceSaga.Client.UI.Controls;
using DeepSpaceSaga.Client.UI.Portraits;

namespace DeepSpaceSaga.Client.Tests;

public sealed class Ep0049Us0003Tk0005Tests
{
    [Fact]
    public void FrameIdentity()
    {
        var buffer = new SnapshotBuffer();
        buffer.Update(new AuthoritativeSnapshot(1, 0, SimulationSpeed.Speed0, [], "carrier", DemoCampaign: new DemoCampaignSnapshot(1, 1) { Aurora = new("course", "SPC-0002") }));
        var map = new GameSessionScreen(buffer, new LinearMotionPredictor());
        using (var surface = new SKBitmap(1920, 1080))
        using (var display = new SKCanvas(surface)) map.Render(display, 1920, 1080);
        var rect = map.SpeedButtonRects[2]; map.OnMouseDown(rect.MidX, rect.MidY);
        Assert.Equal(SimulationSpeed.SpeedDouble, buffer.CurrentSpeed);
        buffer.CurrentSpeed = SimulationSpeed.Speed0;
        map.OnKeyDown(Key.Number2);
        Assert.Equal(SimulationSpeed.SpeedDouble, buffer.CurrentSpeed);
        map.OnRemoved();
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
