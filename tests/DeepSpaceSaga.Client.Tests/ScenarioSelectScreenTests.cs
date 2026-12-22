using DeepSpaceSaga.Client.UI;
using DeepSpaceSaga.Client.UI.Controls;
using DeepSpaceSaga.Client.UI.Screens;
using DeepSpaceSaga.Contracts;
using Silk.NET.Input;
using DeepSpaceSaga.Client.UI.Screens.ScenarioSelect;
using SkiaSharp;

namespace DeepSpaceSaga.Client.Tests;

/// <summary>
/// ScenarioSelect's Generic Type A shell and action-button presentation. Behavior is
/// covered by ScreenEventTests.cs.
/// </summary>
public class ScenarioSelectScreenTests
{
    [Fact]
    public void OpeningQueriesOnceAndReturningRefreshesOnce()
    {
        int calls = 0;
        var screen = new ScenarioSelectScreen(() => new ScenarioInfo[] { new($"file-{++calls}", "a", "A", "") });
        var stack = new ScreenStack();
        stack.Replace(screen);
        Assert.Equal(1, calls);
        Assert.Equal(ScreenEvent.ScenarioSelected, screen.OnKeyDown(Key.Enter));
        Assert.Equal("file-1", screen.LastSelectedScenarioPath);
        stack.Push(new ScenarioSelectScreen(() => Array.Empty<ScenarioInfo>()));
        stack.Pop();
        Assert.Equal(2, calls);
        Assert.Null(screen.LastSelectedScenarioPath);
        Assert.Equal(ScreenEvent.ScenarioSelected, screen.OnKeyDown(Key.Enter));
        Assert.Equal("file-2", screen.LastSelectedScenarioPath);
    }

    [Fact]
    public void LoadingAllowsBackButCannotLaunchAnUnseenOrSupersededRow()
    {
        var stale = new TaskCompletionSource<IReadOnlyList<ScenarioInfo>>();
        var current = new TaskCompletionSource<IReadOnlyList<ScenarioInfo>>();
        int calls = 0;
        var screen = new ScenarioSelectScreen(() => ++calls == 1 ? stale.Task : current.Task);
        var stack = new ScreenStack();
        stack.Replace(screen);
        using var surface = SKSurface.Create(new SKImageInfo(1280, 720));
        screen.Render(surface.Canvas, 1280, 720);
        Assert.Equal(ScreenEvent.None, screen.OnKeyDown(Key.Enter));
        Assert.Equal(ScreenEvent.MainMenu, screen.OnKeyDown(Key.Escape));
        stack.Push(new ScenarioSelectScreen(() => Array.Empty<ScenarioInfo>()));
        stack.Pop();
        stale.SetResult([new("old", "a", "A", "")]);
        screen.Render(surface.Canvas, 1280, 720);
        Assert.Equal(ScreenEvent.None, screen.OnKeyDown(Key.Enter));
        current.SetResult([new("new", "b", "B", "")]);
        screen.Render(surface.Canvas, 1280, 720);
        Assert.Equal(ScreenEvent.ScenarioSelected, screen.OnKeyDown(Key.Enter));
        Assert.Equal("new", screen.LastSelectedScenarioPath);
        Assert.Equal(2, calls);
    }

    [Fact]
    public void Generic_Type_A_assets_are_loaded()
    {
        Assert.True(GenericWindowTypeA.HasAssets);
        Assert.True(GenericButtonTypeA.HasAssets);
    }

    [Fact]
    public void Window_shell_draws_the_Type_A_frame_at_ScenarioSelect_bounds()
    {
        using var bitmap = new SKBitmap(920, 640);
        bitmap.Erase(SKColors.Transparent);
        using var canvas = new SKCanvas(bitmap);
        var panel = new SKRect(10, 10, 910, 630);

        ScenarioSelectScreen.DrawWindowShell(canvas, panel);
        canvas.Flush();

        Assert.True(bitmap.GetPixel((int)panel.MidX, (int)panel.Top + 2).Alpha > 0);
        Assert.True(bitmap.GetPixel((int)panel.Left + 2, (int)panel.MidY).Alpha > 0);
    }

    [Theory]
    [InlineData("English")]
    [InlineData("Russian")]
    public void Localized_action_labels_fit_Type_A_buttons(string language)
    {
        var strings = Localization.LoadLocaleFile(language);
        Assert.NotNull(strings);
        Assert.False(string.IsNullOrWhiteSpace(strings!["ScenarioSelect.Loading"]));
        Assert.False(string.IsNullOrWhiteSpace(strings["ScenarioSelect.Empty"]));
        Assert.True(XenonStyle.ButtonText.MeasureText(strings["ScenarioSelect.Back"])
            <= ScenarioSelectLayout.ActionButtonWidth - 80f);
        Assert.True(XenonStyle.ButtonText.MeasureText(strings["ScenarioSelect.Play"])
            <= ScenarioSelectLayout.ActionButtonWidth - 80f);
    }
}
