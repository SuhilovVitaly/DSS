using DeepSpaceSaga.Engine.Content;
using DeepSpaceSaga.Contracts;
using System.Text.Json.Nodes;
using SkiaSharp;
using Silk.NET.Input;
using DeepSpaceSaga.Client.UI.Screens;
using DeepSpaceSaga.Client.UI.Screens.GameMenu;

namespace DeepSpaceSaga.Client.Tests;

public sealed class Ep0049Us0006Tk0005Tests
{
    [Fact]
    public void RetryChoice()
    {
        var dir = Path.Combine(TestPaths.ClientOutput, "Scenarios/Aurora");
        var package = ScenarioContent.Load(Path.Combine(dir, "scenario.json"), "aurora")!;
        foreach (var lang in new[] { "Russian", "English" })
        {
            using var scope = Localization.UseLocaleForTests(lang, lang == "Russian" ? package.Russian : package.English);
            var status = RescueCheckpointStatus.Ready;
            var menu = new GameMenuScreen(() => status);
            using var image = new SKBitmap(1280, 720); using var canvas = new SKCanvas(image);
            menu.Render(canvas, 1280, 720);
            var box = GameMenuLayout.ButtonRect(GameMenuButton.Settings, 1280, 720);
            ScreenEvent Select() => menu.OnMouseDown(box.MidX, box.MidY);
            Assert.Equal(ScreenEvent.None, Select()); menu.Render(canvas, 1280, 720);
            Assert.Equal(ScreenEvent.None, menu.OnKeyDown(Key.Escape));
            Assert.Equal(ScreenEvent.None, Select()); Assert.Equal(ScreenEvent.ConfirmRescueLoad, menu.OnKeyDown(Key.Enter));
            Assert.Equal(ScreenEvent.None, Select()); menu.CompleteRescue(true);
            status = RescueCheckpointStatus.Failed; Assert.Equal(ScreenEvent.RetryRescueWrite, Select());
            Assert.Equal(ScreenEvent.None, Select()); menu.CompleteRescue(false); status = RescueCheckpointStatus.Pending; Assert.Equal(ScreenEvent.None, Select());
        }
    }
}
