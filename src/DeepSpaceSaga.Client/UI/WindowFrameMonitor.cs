using System.Diagnostics;
using System.Runtime.InteropServices;

namespace DeepSpaceSaga.Client.UI;

internal enum WindowFrameStage
{
    Events, Update, Surface, Draw, Flush, Keyboard, SwapBuffers, AfterSwap, Pointer, Focus, Resize
}

/// <summary>Reports gaps between completed swaps without accessing the window from the timer thread.</summary>
internal sealed class WindowFrameMonitor
{
    internal const long ThresholdMs = 2000;
    private readonly Action<string> _write;
    private readonly Func<long> _clock;
    private volatile WindowFrameStage _stage;
    private volatile Type? _screen;
    private volatile bool _focused;
    private long _lastSwap = -1;
    private long _lastLongGap;
    private long _reported = -1;
    private int _sampling;

    internal WindowFrameMonitor(Action<string> write, Func<long>? clock = null)
    {
        _write = write;
        _clock = clock ?? (() => Environment.TickCount64);
    }

    internal Timer Start() => new(_ => Sample(), null, 500, 500);

    internal void Mark(WindowFrameStage stage) => _stage = stage;

    internal void Presented(Type screen, bool focused)
    {
        _screen = screen;
        _focused = focused;
        _stage = WindowFrameStage.AfterSwap;
        long now = _clock();
        long last = Volatile.Read(ref _lastSwap);
        if (last >= 0 && now - last >= ThresholdMs)
            Volatile.Write(ref _lastLongGap, now - last);
        Volatile.Write(ref _lastSwap, now);
    }

    internal void Pause()
    {
        Volatile.Write(ref _lastSwap, -1);
        Volatile.Write(ref _lastLongGap, 0);
    }

    internal void Sample()
    {
        // Timer callbacks can overlap if the log volume is slow. Never block presentation.
        if (Interlocked.Exchange(ref _sampling, 1) != 0) return;
        try
        {
            long last = Volatile.Read(ref _lastSwap);
            if (last < 0)
            {
                _reported = -1;
                return;
            }
            if (_reported >= 0 && last != _reported)
            {
                long gap = Volatile.Read(ref _lastLongGap);
                _reported = -1;
                if (gap >= ThresholdMs) _write($"DIAG FrameResumed gapMs={gap} screen={_screen?.Name}");
            }
            long elapsed = _clock() - last;
            if (elapsed < ThresholdMs || _reported == last || last != Volatile.Read(ref _lastSwap)) return;
            _reported = last;
            _write($"DIAG FrameStall pid={Environment.ProcessId} stage={_stage} elapsedMs={elapsed} " +
                $"lastScreen={_screen?.Name} lastFocused={_focused}{ResourceCounts()}");
        }
        catch (Exception)
        {
            // A diagnostic failure on a ThreadPool callback must not bring down the app.
        }
        finally { Volatile.Write(ref _sampling, 0); }
    }

    private static string ResourceCounts()
    {
        if (!OperatingSystem.IsWindows()) return "";
        using var process = Process.GetCurrentProcess();
        return $" user={GetGuiResources(process.Handle, 1)} gdi={GetGuiResources(process.Handle, 0)}";
    }

    [DllImport("user32.dll", ExactSpelling = true)]
    private static extern uint GetGuiResources(IntPtr process, uint flags);
}
