using DeepSpaceSaga.Engine.Content;
using DeepSpaceSaga.Contracts;
using System.Text.Json.Nodes;
using SkiaSharp;
using Silk.NET.Input;
using DeepSpaceSaga.Client.UI.Screens;
using DeepSpaceSaga.Client.UI.Screens.ShipDestroyed;

namespace DeepSpaceSaga.Client.Tests;

public sealed class Ep0049Us0005Tk0004Tests
{
    [Fact]
    public void LossActions()
    {
        var dir = Path.Combine(TestPaths.ClientOutput, "Scenarios/Aurora");
        var package = ScenarioContent.Load(Path.Combine(dir, "scenario.json"), "aurora")!;
        foreach (string lang in new[] { "English", "Russian" })
        {
            var strings = lang == "Russian" ? package.Russian : package.English;
            using var scope = Localization.UseLocaleForTests(lang, strings);
            var screen = new ShipDestroyedScreen(1, true);
            Assert.Equal(strings["Aurora.Defeat"], screen.Title); Assert.NotEqual(new ShipDestroyedScreen().Title, screen.Title);
            using var bmp = new SKBitmap(1280, 720); using var canvas = new SKCanvas(bmp);
            screen.OnActivated(); screen.ShowStatus("Demo.Save.LoadFailed"); screen.Render(canvas, 1280, 720);
            foreach (var action in new[] { ScreenEvent.OpenLoadWindow, ScreenEvent.MainMenu, ScreenEvent.ContinueCheckpoint, ScreenEvent.NewGame })
            {
                Assert.Equal(action, screen.OnKeyDown(Key.Enter)); screen.OnKeyDown(Key.Tab);
            }
            Assert.Equal(ScreenEvent.NewGame, screen.OnMouseDown(screen.Layout.NewGame.MidX, screen.Layout.NewGame.MidY, MouseButton.Left));
        }
    }
}
