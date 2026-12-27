using Silk.NET.Input;
using DeepSpaceSaga.Client.UI.Screens;

namespace DeepSpaceSaga.Client.UI;

/// <summary>One physical edge state for native/test polling, mapped bindings and focus resync.</summary>
internal sealed class KeyboardEdgeTracker
{
    private static readonly Key[] StandardKeys =
    [
        Key.Escape, Key.I, Key.S, Key.F, Key.J, Key.V, Key.Space, Key.Tab, Key.Enter,
        Key.Comma, Key.Period, Key.KeypadDecimal, Key.Number0, Key.Keypad0, Key.KeypadEnter, Key.F8, Key.F12,
        Key.Number1, Key.Number2, Key.Number3, Key.Number4, Key.Number5, Key.Number6, Key.Number7, Key.Number8, Key.Number9,
        Key.Keypad1, Key.Keypad2, Key.Keypad3, Key.Keypad4, Key.Keypad5, Key.Keypad6, Key.Keypad7, Key.Keypad8, Key.Keypad9,
        Key.Up, Key.Down, Key.Left, Key.Right, Key.F5, Key.F9, Key.F10, Key.C, Key.Backspace,
        Key.Equal, Key.Minus, Key.KeypadAdd, Key.KeypadSubtract, Key.Home, Key.End,
        // Tactical battle: E evade / D decoy in Fire (independent of maneuver bindings), H comms log of the battle tutorial.
        Key.E, Key.D, Key.H,
        // EP-0030 debug console Ctrl+Alt+P (physical key, layout-independent).
        Key.P
    ];
    private readonly Key[] _keys;
    private readonly Dictionary<Key, bool> _previous = new();
    private readonly Dictionary<Key, long> _nextRepeat = new();
    internal int RepeatDelayMilliseconds { get; set; } = 400;
    internal int RepeatPeriodMilliseconds { get; set; } = 80;
    internal KeyModifiers Modifiers { get; private set; }
    private bool _spaceDown;
    private bool _pendingSpace;

    // Native events and polling run on the window thread. A complete tap
    // can arrive between two frames, including while the simulation is paused.
    internal void ObserveSpace(bool down)
    {
        if (down && !_spaceDown) _pendingSpace = true;
        _spaceDown = down;
    }

    private IKeyboard? _keyboard;
    private Func<Key, bool>? _reader;

    internal KeyboardEdgeTracker(TacticalBattleInputSettings? tactical = null,
        ManeuverInputSettings? maneuver = null)
    {
        var battle = tactical ?? TacticalBattleInputSettings.Default;
        var flight = (maneuver ?? ManeuverInputSettings.Default).Validate();
        RepeatDelayMilliseconds = battle.RepeatDelayMs;
        RepeatPeriodMilliseconds = battle.RepeatPeriodMs;
        // Modifiers precede actions so shortcuts see the current key state.
        _keys = new[] { Key.ControlLeft, Key.ControlRight, Key.AltLeft, Key.AltRight, Key.ShiftLeft, Key.ShiftRight }
            .Concat(StandardKeys).Concat(flight.MappedKeys).Append(battle.TacticalBattle).Distinct().ToArray();
    }

    private Func<Key, bool> Reader(IKeyboard keyboard)
    {
        if (!ReferenceEquals(_keyboard, keyboard)) { _keyboard = keyboard; _reader = keyboard.IsKeyPressed; }
        return _reader!;
    }

    private static bool Down(Key key, Func<Key, bool> reader, bool control) => reader(key) && (key != Key.I || control);

    public (int pressedCount, int releasedCount) PollBoth(IKeyboard keyboard, Span<Key> pressed, Span<Key> released, bool captureBareI = false) =>
        PollBoth(Reader(keyboard), pressed, released, captureBareI: captureBareI);

    internal (int pressedCount, int releasedCount) PollBoth(Func<Key, bool> isKeyPressed, Span<Key> pressed, Span<Key> released, long? nowMs = null, bool captureBareI = false)
    {
        int p = 0, r = 0;
        bool control = isKeyPressed(Key.ControlLeft) || isKeyPressed(Key.ControlRight);
        Modifiers = ReadModifiers(isKeyPressed);
        long now = nowMs ?? Environment.TickCount64;
        foreach (var key in _keys)
        {
            bool down = Down(key, isKeyPressed, control || captureBareI);
            bool previous = _previous.GetValueOrDefault(key);
            bool tapped = key == Key.Space && _pendingSpace;
            if (key == Key.Space)
            {
                _pendingSpace = false;
                _spaceDown = down;
            }
            if (tapped || down && !previous)
            {
                pressed[p++] = key;
                if (IsArrow(key)) _nextRepeat[key] = now + RepeatDelayMilliseconds;
            }
            if (!down && (previous || tapped)) released[r++] = key;
            if (!down) _nextRepeat.Remove(key);
            _previous[key] = down;
        }
        return (p, r);
    }

    private static bool IsArrow(Key key) => key is Key.Up or Key.Down or Key.Left or Key.Right;
    internal static KeyModifiers ReadModifiers(Func<Key, bool> reader) =>
        (reader(Key.ShiftLeft) || reader(Key.ShiftRight) ? KeyModifiers.Shift : KeyModifiers.None)
        | (reader(Key.ControlLeft) || reader(Key.ControlRight) ? KeyModifiers.Control : KeyModifiers.None)
        | (reader(Key.AltLeft) || reader(Key.AltRight) ? KeyModifiers.Alt : KeyModifiers.None);
    internal int PollRepeats(long nowMs, Span<Key> repeated)
    {
        int count = 0;
        foreach (var key in _keys)
            if (_nextRepeat.TryGetValue(key, out long next) && nowMs >= next)
            {
                repeated[count++] = key;
                _nextRepeat[key] = nowMs + RepeatPeriodMilliseconds;
            }
        return count;
    }
    internal void ResetRepeats() => _nextRepeat.Clear();

    public int Poll(IKeyboard keyboard, Span<Key> pressed) => Poll(Reader(keyboard), pressed);
    internal int Poll(Func<Key, bool> isKeyPressed, Span<Key> pressed)
    {
        int count = 0;
        bool control = isKeyPressed(Key.ControlLeft) || isKeyPressed(Key.ControlRight);
        foreach (var key in _keys)
        {
            bool down = Down(key, isKeyPressed, control);
            if (down && !_previous.GetValueOrDefault(key)) pressed[count++] = key;
            _previous[key] = down;
        }
        return count;
    }

    public int PollUpKeys(IKeyboard keyboard, Span<Key> released) => PollUpKeys(Reader(keyboard), released);
    internal int PollUpKeys(Func<Key, bool> isKeyPressed, Span<Key> released)
    {
        int count = 0;
        foreach (var key in new[] { Key.ControlLeft, Key.ControlRight })
        {
            bool down = isKeyPressed(key);
            if (!down && _previous.GetValueOrDefault(key)) released[count++] = key;
            _previous[key] = down;
        }
        return count;
    }

    public void ResyncToCurrentState(IKeyboard? keyboard, bool captureBareI = false)
    {
        ResetRepeats();
        _pendingSpace = _spaceDown = false;
        if (keyboard is not null) ResyncToCurrentState(Reader(keyboard), captureBareI);
    }
    internal void ResyncToCurrentState(Func<Key, bool> isKeyPressed, bool captureBareI = false)
    {
        ResetRepeats();
        Modifiers = ReadModifiers(isKeyPressed);
        bool control = isKeyPressed(Key.ControlLeft) || isKeyPressed(Key.ControlRight);
        foreach (var key in _keys) _previous[key] = Down(key, isKeyPressed, control || captureBareI);
        _pendingSpace = false;
        _spaceDown = _previous[Key.Space];
    }
}
