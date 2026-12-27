using DeepSpaceSaga.Client.UI;
using DeepSpaceSaga.Client.UI.Screens;
using Silk.NET.Input;

namespace DeepSpaceSaga.Client.Tests;

public class Alpha5844
{
    [Fact]
    public async Task JournalShortcut()
    {
        await using var f = new ManualManeuverInputTests.Fixture();
        var keys = new KeyboardEdgeTracker();
        var pressed = new Key[128];
        var released = new Key[128];
        ScreenEvent[] Poll(params Key[] physical)
        {
            var (count, up) = keys.PollBoth(physical.Contains, pressed, released);
            f.Screen.SynchronizeModifiers(physical.Contains(Key.ControlLeft), physical.Contains(Key.ControlRight));
            var events = pressed.Take(count).Select(k => ((IScreen)f.Screen).OnKeyDown(k, keys.Modifiers, false)).ToArray();
            foreach (var key in released.Take(up)) f.Screen.OnKeyUp(key);
            return events;
        }
        Assert.DoesNotContain(ScreenEvent.OpenContracts, Poll(Key.J));
        Poll();
        foreach (var control in new[] { Key.ControlLeft, Key.ControlRight })
        {
            Assert.Single(Poll(control, Key.J), e => e == ScreenEvent.OpenContracts);
            Assert.Empty(Poll(control, Key.J));
            Poll();
        }
    }
}
