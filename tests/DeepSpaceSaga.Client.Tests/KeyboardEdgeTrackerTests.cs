using DeepSpaceSaga.Client.UI;
using DeepSpaceSaga.Client.UI.Screens;
using Silk.NET.Input;

namespace DeepSpaceSaga.Client.Tests;

public class KeyboardEdgeTrackerTests
{
    [Fact]
    public void SpaceTapBetweenFramesIsDeliveredOnceAndResyncDropsPendingInput()
    {
        var tracker = new KeyboardEdgeTracker();
        var pressed = new Key[4];
        var released = new Key[4];
        (int, int) PollSpace(bool down) => tracker.PollBoth(k => k == Key.Space && down, pressed, released);

        tracker.ObserveSpace(true);
        tracker.ObserveSpace(false);
        Assert.Equal((1, 1), PollSpace(false));
        Assert.Equal(Key.Space, pressed[0]);
        Assert.Equal(Key.Space, released[0]);
        Assert.Equal((0, 0), PollSpace(false));
        tracker.ObserveSpace(true);
        Assert.Equal((1, 0), PollSpace(true));
        tracker.ObserveSpace(true);
        Assert.Equal((0, 0), PollSpace(true));
        tracker.ObserveSpace(false);
        Assert.Equal((0, 1), PollSpace(false));
        tracker.ObserveSpace(true);
        tracker.ResyncToCurrentState(k => k == Key.Space);
        Assert.Equal((0, 0), PollSpace(true));
        tracker.ObserveSpace(false);
        tracker.ObserveSpace(true);
        tracker.ObserveSpace(false);
        tracker.ResyncToCurrentState(_ => false);
        Assert.Equal((0, 0), PollSpace(false));
    }

    [Fact]
    public void Arrow_keys_are_reported_on_press_edge()
    {
        var tracker = new KeyboardEdgeTracker();
        var pressed = new HashSet<Key> { Key.Up, Key.Right };

        Assert.Equal([Key.Up, Key.Right], Poll(tracker, pressed));
        Assert.Empty(Poll(tracker, pressed));

        pressed.Remove(Key.Up);
        pressed.Remove(Key.Right);
        Assert.Empty(Poll(tracker, pressed));

        pressed.Add(Key.Up);
        Assert.Equal([Key.Up], Poll(tracker, pressed));
    }

    [Fact]
    public void F10_is_reported_on_press_edge()
    {
        var tracker = new KeyboardEdgeTracker();
        var pressed = new HashSet<Key>();

        Assert.Empty(Poll(tracker, pressed));

        pressed.Add(Key.F10);
        Assert.Equal([Key.F10], Poll(tracker, pressed));
        Assert.Empty(Poll(tracker, pressed)); // held — not reported again

        pressed.Remove(Key.F10);
        Assert.Empty(Poll(tracker, pressed));

        pressed.Add(Key.F10);
        Assert.Equal([Key.F10], Poll(tracker, pressed));
    }

    [Fact]
    public void Control_keys_are_reported_on_press_edge()
    {
        var tracker = new KeyboardEdgeTracker();
        var pressed = new HashSet<Key> { Key.ControlLeft };

        Assert.Equal([Key.ControlLeft], Poll(tracker, pressed));
        Assert.Empty(Poll(tracker, pressed)); // held — not reported again

        pressed.Remove(Key.ControlLeft);
        Assert.Empty(Poll(tracker, pressed));

        pressed.Add(Key.ControlRight);
        Assert.Equal([Key.ControlRight], Poll(tracker, pressed));
    }

    [Fact]
    public void Control_release_edges_are_reported_once()
    {
        var tracker = new KeyboardEdgeTracker();
        var pressed = new HashSet<Key> { Key.ControlLeft };
        Poll(tracker, pressed); // consume press edge

        pressed.Remove(Key.ControlLeft);
        var released = PollUpKeys(tracker, pressed);
        Assert.Equal([Key.ControlLeft], released);

        released = PollUpKeys(tracker, pressed);
        Assert.Empty(released); // not reported again
    }

    [Fact]
    public void Ctrl_i_reports_i_and_ctrl_when_control_is_down()
    {
        var tracker = new KeyboardEdgeTracker();
        var pressed = new HashSet<Key> { Key.I };

        Assert.Empty(Poll(tracker, pressed));

        pressed.Add(Key.ControlLeft);
        // Both ControlLeft and I are press edges on the same frame.
        var result = Poll(tracker, pressed);
        Assert.Contains(Key.I, result);
        Assert.Contains(Key.ControlLeft, result);

        Assert.Empty(Poll(tracker, pressed));
    }

    [Fact]
    public void Ctrl_i_still_works_after_adding_ctrl_edge_reporting()
    {
        // Regression: Ctrl+I must still produce 'I' so the info panel opens.
        var tracker = new KeyboardEdgeTracker();
        var pressed = new HashSet<Key> { Key.ControlLeft, Key.I };

        var result = Poll(tracker, pressed);
        Assert.Contains(Key.ControlLeft, result);
        Assert.Contains(Key.I, result);
    }

    [Fact]
    public void Control_right_release_edge_is_reported()
    {
        var tracker = new KeyboardEdgeTracker();
        var pressed = new HashSet<Key> { Key.ControlRight };
        Poll(tracker, pressed);

        pressed.Remove(Key.ControlRight);
        Assert.Equal([Key.ControlRight], PollUpKeys(tracker, pressed));
    }

    [Fact]
    public void PollBoth_reports_press_and_release_in_same_frame()
    {
        // Real SkiaWindow calls Poll (which mutates previous) before PollUpKeys
        // (which needs old previous). PollBoth captures both from one snapshot.
        var tracker = new KeyboardEdgeTracker();
        var pressed = new HashSet<Key> { Key.ControlLeft };
        PollBoth(tracker, pressed, out var p, out var r);
        Assert.Equal([Key.ControlLeft], p);
        Assert.Empty(r);

        // Ctrl still held — no edges.
        PollBoth(tracker, pressed, out p, out r);
        Assert.Empty(p);
        Assert.Empty(r);

        // Ctrl released — must see release edge even on the very next PollBoth.
        pressed.Remove(Key.ControlLeft);
        PollBoth(tracker, pressed, out p, out r);
        Assert.Empty(p);
        Assert.Equal([Key.ControlLeft], r); // P1 fix: release NOT lost
    }

    [Fact]
    public void Ctrl_i_reports_both_edges_via_poll_both()
    {
        var tracker = new KeyboardEdgeTracker();
        var pressed = new HashSet<Key> { Key.ControlLeft, Key.I };

        PollBoth(tracker, pressed, out var p, out var r);
        Assert.Contains(Key.ControlLeft, p);
        Assert.Contains(Key.I, p);
        Assert.Empty(r);
    }

    [Fact]
    public void Ctrl_f_reports_modifier_before_f_when_both_keys_are_pressed()
    {
        var tracker = new KeyboardEdgeTracker();
        var pressed = new HashSet<Key> { Key.ControlLeft, Key.F };
        Assert.Equal(new[] { Key.ControlLeft, Key.F }, Poll(tracker, pressed));
        Assert.Empty(Poll(tracker, pressed));
    }

    [Fact]
    public void Ctrl_f_reports_both_edges_via_poll_both()
    {
        var tracker = new KeyboardEdgeTracker();
        var pressed = new HashSet<Key> { Key.ControlLeft, Key.F };

        PollBoth(tracker, pressed, out var p, out var r);
        Assert.Contains(Key.ControlLeft, p);
        Assert.Contains(Key.F, p);
        Assert.Empty(r);
    }

    [Fact]
    public void Bare_f_reports_once_for_battle_fit_and_releases_normally()
    {
        var tracker = new KeyboardEdgeTracker();
        var pressed = new HashSet<Key> { Key.F };
        Assert.Equal(new[] { Key.F }, Poll(tracker, pressed));
        PollBoth(tracker, pressed, out var p, out var r);
        Assert.Empty(p); Assert.Empty(r);
        pressed.Clear();
        PollBoth(tracker, pressed, out p, out r);
        Assert.Empty(p); Assert.Equal(new[] { Key.F }, r);
    }

    [Fact]
    public void Ctrl_s_reports_s_and_ctrl_when_control_is_down()
    {
        var tracker = new KeyboardEdgeTracker();
        var pressed = new HashSet<Key>();

        Assert.Empty(Poll(tracker, pressed));

        pressed.UnionWith(new[] { Key.ControlLeft, Key.S });
        // Both ControlLeft and S are press edges on the same frame.
        var result = Poll(tracker, pressed);
        Assert.Contains(Key.S, result);
        Assert.Contains(Key.ControlLeft, result);

        Assert.Empty(Poll(tracker, pressed));
    }

    [Fact]
    public void Ctrl_s_reports_both_edges_via_poll_both()
    {
        var tracker = new KeyboardEdgeTracker();
        var pressed = new HashSet<Key> { Key.ControlLeft, Key.S };

        PollBoth(tracker, pressed, out var p, out var r);
        Assert.Contains(Key.ControlLeft, p);
        Assert.Contains(Key.S, p);
        Assert.Empty(r);
    }

    [Fact]
    public void S_without_ctrl_is_reported_once_for_braking()
    {
        // The screen distinguishes bare S braking from Ctrl+S opening Ship.
        var tracker = new KeyboardEdgeTracker();
        var pressed = new HashSet<Key> { Key.S };

        Assert.Equal(new[] { Key.S }, Poll(tracker, pressed));

        PollBoth(tracker, pressed, out var p, out var r);
        Assert.Empty(p);
        Assert.Empty(r);
    }

    [Fact]
    public void Backspace_is_reported_on_press_edge()
    {
        var tracker = new KeyboardEdgeTracker();
        var pressed = new HashSet<Key>();

        Assert.Empty(Poll(tracker, pressed));

        pressed.Add(Key.Backspace);
        Assert.Equal([Key.Backspace], Poll(tracker, pressed));
        Assert.Empty(Poll(tracker, pressed)); // held — not reported again

        pressed.Remove(Key.Backspace);
        Assert.Empty(Poll(tracker, pressed));

        pressed.Add(Key.Backspace);
        Assert.Equal([Key.Backspace], Poll(tracker, pressed));
    }

    [Fact]
    public void Backspace_press_edge_is_reported_via_poll_both_without_disturbing_other_keys()
    {
        // Real SkiaWindow uses PollBoth, not the legacy Poll — confirm Backspace
        // surfaces there too, alongside an unrelated key in the same frame.
        var tracker = new KeyboardEdgeTracker();
        var pressed = new HashSet<Key> { Key.Backspace, Key.Up };

        PollBoth(tracker, pressed, out var p, out var r);
        Assert.Contains(Key.Backspace, p);
        Assert.Contains(Key.Up, p);
        Assert.Empty(r);

        // Held — no repeat edges.
        PollBoth(tracker, pressed, out p, out r);
        Assert.Empty(p);
        Assert.Empty(r);

        pressed.Remove(Key.Backspace);
        PollBoth(tracker, pressed, out p, out r);
        Assert.Empty(p);
        Assert.Equal([Key.Backspace], r);
    }

    [Fact]
    public void Resync_on_focus_regain_suppresses_phantom_escape_edge()
    {
        // Regression: an OS overlay (e.g. Print Screen -> Windows Snipping Tool)
        // stealing and returning focus can leave Escape reporting as "down" without
        // a real edge ever having been polled. Resyncing on focus-regain must adopt
        // that state as the baseline instead of surfacing it as a fresh press —
        // otherwise it pops the game menu open on its own.
        var tracker = new KeyboardEdgeTracker();
        var pressed = new HashSet<Key> { Key.Escape };

        tracker.ResyncToCurrentState(pressed.Contains);
        Assert.Empty(Poll(tracker, pressed)); // no phantom press edge

        pressed.Remove(Key.Escape);
        Assert.Empty(Poll(tracker, pressed)); // release of a never-reported press is also silent

        // A genuine Escape press afterwards must still open the menu.
        pressed.Add(Key.Escape);
        Assert.Equal([Key.Escape], Poll(tracker, pressed));
    }

    [Fact]
    public void Resync_on_focus_regain_suppresses_phantom_backspace_edge()
    {
        // Same guarantee as Escape's resync regression, extended to the newly tracked
        // Backspace edge: a key already held when focus returns must not surface as
        // a fresh press.
        var tracker = new KeyboardEdgeTracker();
        var pressed = new HashSet<Key> { Key.Backspace };

        tracker.ResyncToCurrentState(pressed.Contains);
        Assert.Empty(Poll(tracker, pressed)); // no phantom press edge

        pressed.Remove(Key.Backspace);
        Assert.Empty(Poll(tracker, pressed)); // release of a never-reported press is also silent

        pressed.Add(Key.Backspace);
        Assert.Equal([Key.Backspace], Poll(tracker, pressed));
    }

    [Theory]
    [InlineData(Key.Equal)]
    [InlineData(Key.Minus)]
    [InlineData(Key.KeypadAdd)]
    [InlineData(Key.KeypadSubtract)]
    [InlineData(Key.Home)]
    [InlineData(Key.End)]
    public void Map_keys_emit_one_edge_and_resync_suppresses_held_key(Key key)
    {
        var tracker = new KeyboardEdgeTracker();
        var keys = new HashSet<Key> { key };
        PollBoth(tracker, keys, out var first, out _);
        Assert.Equal(new[] { key }, first);
        PollBoth(tracker, keys, out var held, out _);
        Assert.Empty(held);
        tracker.ResyncToCurrentState(keys.Contains);
        PollBoth(tracker, keys, out var resumed, out _);
        Assert.Empty(resumed);
        keys.Clear(); PollBoth(tracker, keys, out _, out _);
        keys.Add(key); PollBoth(tracker, keys, out var next, out _);
        Assert.Equal(new[] { key }, next);
    }

    [Fact]
    public void H_is_reported_on_press_edge()
    {
        // EP-0028 G-02: H toggles the battle-tutorial comms log.
        var tracker = new KeyboardEdgeTracker();
        var keys = new HashSet<Key>();
        Assert.Empty(Poll(tracker, keys));
        keys.Add(Key.H);
        PollBoth(tracker, keys, out var pressed, out _);
        Assert.Equal([Key.H], pressed);
        PollBoth(tracker, keys, out pressed, out _);
        Assert.Empty(pressed); // held — not reported again
        keys.Clear();
        PollBoth(tracker, keys, out _, out var released);
        Assert.Equal([Key.H], released);
    }

    [Theory]
    [InlineData(Key.E)]
    [InlineData(Key.D)]
    public void Battle_evade_and_decoy_keys_are_polled_regardless_of_maneuver_bindings(Key key)
    {
        // EP-0028 G-01: the Fire phase handles E (evade) and D (decoy); D used to arrive only through the turnRight binding.
        var maneuver = new ManeuverInputSettings { TurnRight = [Key.Right], TurnLeft = [Key.Left], Accelerate = [Key.Up], Brake = [Key.Down] };
        Assert.DoesNotContain(key, maneuver.MappedKeys);
        var tracker = new KeyboardEdgeTracker(maneuver: maneuver);
        var keys = new HashSet<Key> { key };
        PollBoth(tracker, keys, out var pressed, out _);
        Assert.Equal([key], pressed);
        PollBoth(tracker, keys, out pressed, out _);
        Assert.Empty(pressed);
        tracker.ResyncToCurrentState(keys.Contains);
        PollBoth(tracker, keys, out pressed, out _);
        Assert.Empty(pressed); // a key held across focus regain is not a fresh press
    }

    [Theory]
    [InlineData(Key.ControlLeft, Key.AltLeft)]
    [InlineData(Key.ControlLeft, Key.AltRight)]
    [InlineData(Key.ControlRight, Key.AltLeft)]
    [InlineData(Key.ControlRight, Key.AltRight)]
    public void Ctrl_Alt_P_reports_single_P_edge_with_modifiers(Key control, Key alt)
    {
        // EP-0030 US-0001: Ctrl+Alt+P toggles the debug console; the physical P key is layout-independent.
        var tracker = new KeyboardEdgeTracker();
        var keys = new HashSet<Key> { control, alt };
        PollBoth(tracker, keys, out _, out _);
        keys.Add(Key.P);
        PollBoth(tracker, keys, out var pressed, out _);
        Assert.Equal([Key.P], pressed);
        Assert.True(tracker.Modifiers.HasFlag(KeyModifiers.Control));
        Assert.True(tracker.Modifiers.HasFlag(KeyModifiers.Alt));
        PollBoth(tracker, keys, out pressed, out _);
        Assert.Empty(pressed);
    }

    [Fact]
    public void Held_P_reports_no_second_edge()
    {
        var tracker = new KeyboardEdgeTracker();
        var keys = new HashSet<Key> { Key.ControlLeft, Key.AltLeft, Key.P };
        PollBoth(tracker, keys, out var pressed, out _);
        Assert.Contains(Key.P, pressed);
        for (int i = 0; i < 5; i++)
        {
            PollBoth(tracker, keys, out pressed, out _);
            Assert.Empty(pressed); // held — not reported again
        }
        Assert.Equal(0, tracker.PollRepeats(long.MaxValue, new Key[21]));
        keys.Remove(Key.P);
        PollBoth(tracker, keys, out _, out var released);
        Assert.Equal([Key.P], released);
    }

    [Fact]
    public void Bare_P_reports_edge_without_modifiers()
    {
        var tracker = new KeyboardEdgeTracker();
        var keys = new HashSet<Key> { Key.P };
        PollBoth(tracker, keys, out var pressed, out _);
        Assert.Equal([Key.P], pressed);
        Assert.Equal(KeyModifiers.None, tracker.Modifiers);
    }

    private static Key[] Poll(KeyboardEdgeTracker tracker, HashSet<Key> pressed)
    {
        Span<Key> buffer = stackalloc Key[21];
        int count = tracker.Poll(pressed.Contains, buffer);
        return buffer[..count].ToArray();
    }

    private static Key[] PollUpKeys(KeyboardEdgeTracker tracker, HashSet<Key> pressed)
    {
        Span<Key> buffer = stackalloc Key[21];
        int count = tracker.PollUpKeys(pressed.Contains, buffer);
        return buffer[..count].ToArray();
    }

    private static void PollBoth(KeyboardEdgeTracker tracker,
        HashSet<Key> pressed, out Key[] p, out Key[] r)
    {
        Span<Key> pBuf = stackalloc Key[21];
        Span<Key> rBuf = stackalloc Key[21];
        var (pc, rc) = tracker.PollBoth(pressed.Contains, pBuf, rBuf);
        p = pBuf[..pc].ToArray();
        r = rBuf[..rc].ToArray();
    }
}
