using DeepSpaceSaga.Client.UI;
using DeepSpaceSaga.Client.UI.Screens;
using Silk.NET.Input;

namespace DeepSpaceSaga.Client.Tests;

public class Alpha5826
{
    [Fact]
    public void ProfilePasteShortcut()
    {
        var keys = new KeyboardEdgeTracker();
        var pressed = new Key[128];
        var released = new Key[128];
        foreach (var control in new[] { Key.ControlLeft, Key.ControlRight })
        {
            bool Down(Key k) => k == control || k == Key.V;
            var (count, _) = keys.PollBoth(Down, pressed, released);
            Assert.Equal(new[] { control, Key.V }, pressed[..count]);
            Assert.True(keys.Modifiers.HasFlag(KeyModifiers.Control));
            Assert.Equal(0, keys.PollBoth(Down, pressed, released).pressedCount);
            keys.PollBoth(_ => false, pressed, released);
        }
    }
}
