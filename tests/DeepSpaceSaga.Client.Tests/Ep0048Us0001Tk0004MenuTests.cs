using DeepSpaceSaga.Client.UI.Screens;
using DeepSpaceSaga.Client.UI.Screens.MainMenu;
using DeepSpaceSaga.Client.UI.Screens.ScenarioSelect;
using DeepSpaceSaga.Contracts;
using Silk.NET.Input;

namespace DeepSpaceSaga.Client.Tests;

public sealed class Ep0048Us0001Tk0004MenuTests
{
    [Fact]
    public void VerifyMenu()
    {
        using var english = Localization.UseLocaleForTests("English");
        var menu = new MainMenuScreen(true, true);
        Assert.Equal(PublicDemoProfile.Enabled ? "New demo campaign" : "NEW GAME", menu.NewGameLabel);
        var factory = new Program.LocalGameSessionFactory();
        if (PublicDemoProfile.Enabled) { Assert.True(UI.SkiaWindow.DirectStart(factory.IsDemoProfile, () => true)); Assert.Empty(factory.ListScenarios()); Assert.Equal(ScreenEvent.None, menu.OnKeyDown(Key.Down)); return; }
        foreach (int slots in new[] { 0, 1 })
        {
            menu.OnActivated();
            Assert.Equal(ScreenEvent.NewGame, menu.OnKeyDown(Key.Enter));
            menu.OnKeyDown(Key.Down);
            Assert.Equal(ScreenEvent.OpenScenarioSelect, menu.OnKeyDown(Key.Enter));
            var choices = new[] { new ScenarioInfo("a", "aurora", "Aurora", ""), new ScenarioInfo("b", "demo", "Demo", "") };
            var screen = new ScenarioSelectScreen(() => choices);
            Assert.Equal(ScreenEvent.MainMenu, screen.OnKeyDown(Key.Escape));
            Assert.Null(screen.LastSelectedScenarioPath);
            screen.OnKeyDown(Key.Down);
            Assert.Equal(ScreenEvent.ScenarioSelected, screen.OnKeyDown(Key.Enter));
            Assert.Equal("b", screen.LastSelectedScenarioPath);
            Assert.True(UI.SkiaWindow.DirectStart(factory.IsDemoProfile, () => slots > 0));
            Assert.Equal(slots == 0, UI.SkiaWindow.DirectStart(false, () => slots > 0));
        }
    }
}
