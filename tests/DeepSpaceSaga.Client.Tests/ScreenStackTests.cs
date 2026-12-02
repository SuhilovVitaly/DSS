using DeepSpaceSaga.Client.UI;
using DeepSpaceSaga.Client.UI.Screens;
using Silk.NET.Input;
using SkiaSharp;

namespace DeepSpaceSaga.Client.Tests;

public class ScreenStackTests
{
    private sealed class TestScreen : IScreen
    {
        public int ActivatedCount;
        public int DeactivatedCount;
        public int RenderedCount;
        public int RemovedCount;
        public void OnRemoved() => RemovedCount++;
        public ScreenEvent? NextMouseEvent = null;
        public bool IsInteractive = false;
        public ScreenEvent? NextKeyEvent = null;

        public void Render(SKCanvas canvas, int width, int height) => RenderedCount++;

        public ScreenEvent OnMouseDown(float x, float y, MouseButton button) => NextMouseEvent ?? ScreenEvent.None;

        public bool OnMouseMove(float x, float y) { return IsInteractive; }

        public ScreenEvent OnMouseWheel(float x, float y, float delta) => ScreenEvent.None;

        public ScreenEvent OnKeyDown(Key key) => NextKeyEvent ?? ScreenEvent.None;

        public readonly List<char> ReceivedTextInput = new();

        public void OnTextInput(char c) => ReceivedTextInput.Add(c);

        public void OnActivated() => ActivatedCount++;

        public void OnDeactivated() => DeactivatedCount++;
    }

    [Fact]
    public void SetRoot_activates_the_screen()
    {
        var stack = new ScreenStack();
        var screen = new TestScreen();

        stack.SetRoot(screen);

        Assert.Equal(1, screen.ActivatedCount);
        Assert.Equal(0, screen.DeactivatedCount);
        Assert.Same(screen, stack.Current);
    }

    [Fact]
    public void Push_deactivates_previous_and_activates_new()
    {
        var stack = new ScreenStack();
        var root = new TestScreen();
        var overlay = new TestScreen();
        stack.SetRoot(root);

        stack.Push(overlay);

        Assert.Equal(1, root.ActivatedCount);
        Assert.Equal(1, root.DeactivatedCount);

        Assert.Equal(1, overlay.ActivatedCount);
        Assert.Equal(0, overlay.DeactivatedCount);

        Assert.Same(overlay, stack.Current);
    }

    [Fact]
    public void ReplacingOverlayStackReleasesBackgroundResourcesOnce()
    {
        var stack = new ScreenStack();
        var root = new TestScreen();
        var overlay = new TestScreen();
        stack.SetRoot(root);
        stack.Push(overlay);
        Assert.Equal(0, root.RemovedCount);
        stack.ReplaceAll(new TestScreen());
        Assert.Equal(1, root.RemovedCount);
        Assert.Equal(1, overlay.RemovedCount);
        stack.DeactivateAll();
        Assert.Equal(1, root.RemovedCount);
    }

    [Fact]
    public void Pop_restores_previous_screen()
    {
        var stack = new ScreenStack();
        var root = new TestScreen();
        var overlay = new TestScreen();
        stack.SetRoot(root);
        stack.Push(overlay);

        stack.Pop();

        Assert.Equal(1, overlay.DeactivatedCount);
        Assert.Equal(2, root.ActivatedCount); // SetRoot + Pop reactivation
        Assert.Same(root, stack.Current);
    }

    [Fact]
    public void Pop_at_root_does_nothing()
    {
        var stack = new ScreenStack();
        var root = new TestScreen();
        stack.SetRoot(root);

        stack.Pop();

        Assert.Equal(1, root.ActivatedCount);
        Assert.Equal(0, root.DeactivatedCount);
        Assert.Same(root, stack.Current);
    }

    [Fact]
    public void Replace_swaps_screen_and_deactivates_old()
    {
        var stack = new ScreenStack();
        var root = new TestScreen();
        var replacement = new TestScreen();
        stack.SetRoot(root);

        stack.Replace(replacement);

        Assert.Equal(1, root.DeactivatedCount);
        Assert.Equal(1, replacement.ActivatedCount);
        Assert.Same(replacement, stack.Current);
    }

    [Fact]
    public void ReplaceAll_clears_entire_stack()
    {
        var stack = new ScreenStack();
        var root = new TestScreen();
        var overlay = new TestScreen();
        var mainMenu = new TestScreen();
        stack.SetRoot(root);
        stack.Push(overlay); // deactivates root (1st)

        stack.ReplaceAll(mainMenu);

        // root deactivated once by Push; ReplaceAll only deactivates Current (overlay)
        Assert.Equal(1, root.DeactivatedCount);
        Assert.Equal(1, overlay.DeactivatedCount);
        Assert.Equal(1, mainMenu.ActivatedCount);
        Assert.Same(mainMenu, stack.Current);
    }

    [Fact]
    public void DeactivateAll_deactivates_all_without_reactivation()
    {
        var stack = new ScreenStack();
        var root = new TestScreen();
        var overlay = new TestScreen();
        stack.SetRoot(root);
        stack.Push(overlay); // deactivates root (1st)

        stack.DeactivateAll();

        // root deactivated once by Push; DeactivateAll only deactivates Current (overlay)
        Assert.Equal(1, root.DeactivatedCount);
        Assert.Equal(1, overlay.DeactivatedCount);
        Assert.Equal(1, root.ActivatedCount);
        Assert.Equal(1, overlay.ActivatedCount);
    }

    [Fact]
    public void SetRoot_on_non_empty_stack_clears_first()
    {
        var stack = new ScreenStack();
        var root = new TestScreen();
        var overlay = new TestScreen();
        var newRoot = new TestScreen();
        stack.SetRoot(root);
        stack.Push(overlay); // deactivates root (1st)

        stack.SetRoot(newRoot);

        // root deactivated once by Push; SetRoot only deactivates Current (overlay)
        Assert.Equal(1, root.DeactivatedCount);
        Assert.Equal(1, overlay.DeactivatedCount);
        Assert.Equal(1, newRoot.ActivatedCount);
        Assert.Same(newRoot, stack.Current);
    }

    [Fact]
    public void UnderCurrent_returns_screen_below_overlay()
    {
        var stack = new ScreenStack();
        var root = new TestScreen();
        var overlay = new TestScreen();

        stack.SetRoot(root);
        stack.Push(overlay);

        Assert.Same(root, stack.UnderCurrent);
        Assert.Same(overlay, stack.Current);
    }

    [Fact]
    public void UnderCurrent_is_null_with_one_screen()
    {
        var stack = new ScreenStack();
        var root = new TestScreen();

        stack.SetRoot(root);

        Assert.Null(stack.UnderCurrent);
    }

    [Fact]
    public void OnTextInput_dispatched_via_Current_reaches_only_the_top_screen()
    {
        // Mirrors what SkiaWindow's IKeyboard.KeyChar handler does: forward the char
        // to _screens.Current.OnTextInput. A screen beneath a modal overlay must not
        // receive characters typed while the overlay is on top.
        var stack = new ScreenStack();
        var root = new TestScreen();
        var overlay = new TestScreen();
        stack.SetRoot(root);
        stack.Push(overlay);

        stack.Current.OnTextInput('a');
        stack.Current.OnTextInput('b');

        Assert.Equal(['a', 'b'], overlay.ReceivedTextInput);
        Assert.Empty(root.ReceivedTextInput);
    }

    [Fact]
    public void OnTextInput_reaches_new_top_screen_after_pop()
    {
        var stack = new ScreenStack();
        var root = new TestScreen();
        var overlay = new TestScreen();
        stack.SetRoot(root);
        stack.Push(overlay);
        stack.Current.OnTextInput('x'); // goes to overlay

        stack.Pop();
        stack.Current.OnTextInput('y'); // now root is current

        Assert.Equal(['x'], overlay.ReceivedTextInput);
        Assert.Equal(['y'], root.ReceivedTextInput);
    }
}
