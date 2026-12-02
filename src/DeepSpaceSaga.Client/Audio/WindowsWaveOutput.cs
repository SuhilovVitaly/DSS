using System.Runtime.InteropServices;

namespace DeepSpaceSaga.Client.Audio;

// All waveOut calls are owned by the mixer thread. Two prepared buffers overlap the device and producer.
internal sealed class WindowsWaveOutput : IDisposable
{
    private const int FramesPerBuffer = 960;
    internal const int SamplesPerBuffer = FramesPerBuffer * 2;
    [StructLayout(LayoutKind.Sequential, Pack = 2)]
    private struct WaveFormat
    {
        public ushort Tag, Channels;
        public uint Rate, BytesPerSecond;
        public ushort Alignment, Bits, Extra;
    }
    [StructLayout(LayoutKind.Sequential)]
    private struct Header
    {
        public IntPtr Data;
        public uint Length, Recorded;
        public UIntPtr User;
        public uint Flags, Loops;
        public IntPtr Next;
        public UIntPtr Reserved;
    }
    [DllImport("winmm.dll", ExactSpelling = true)]
    private static extern uint waveOutOpen(out IntPtr device, uint id, ref WaveFormat format, IntPtr callback, IntPtr instance, uint flags);
    [DllImport("winmm.dll")] private static extern uint waveOutPrepareHeader(IntPtr device, IntPtr header, uint size);
    [DllImport("winmm.dll")] private static extern uint waveOutWrite(IntPtr device, IntPtr header, uint size);
    [DllImport("winmm.dll")] private static extern uint waveOutUnprepareHeader(IntPtr device, IntPtr header, uint size);
    [DllImport("winmm.dll")] private static extern uint waveOutReset(IntPtr device);
    [DllImport("winmm.dll")] private static extern uint waveOutClose(IntPtr device);
    private readonly IntPtr[] _headers = new IntPtr[2], _data = new IntPtr[2];
    private readonly bool[] _prepared = new bool[2], _queued = new bool[2];
    private static readonly uint HeaderSize = (uint)Marshal.SizeOf<Header>();
    private readonly EventWaitHandle _completion = new(false, EventResetMode.AutoReset);
    private IntPtr _device;
    private int _next;

    internal WindowsWaveOutput()
    {
        if (!OperatingSystem.IsWindows()) { _completion.Dispose(); throw new PlatformNotSupportedException("Windows audio device unavailable."); }
        var format = new WaveFormat { Tag = 1, Channels = 2, Rate = 48000, BytesPerSecond = 192000, Alignment = 4, Bits = 16 };
        try
        {
            Check(waveOutOpen(out _device, uint.MaxValue, ref format, _completion.SafeWaitHandle.DangerousGetHandle(), IntPtr.Zero, 0x50000));
            for (int i = 0; i < 2; i++)
            {
                _data[i] = Marshal.AllocHGlobal(SamplesPerBuffer * 2);
                _headers[i] = Marshal.AllocHGlobal((int)HeaderSize);
                Marshal.StructureToPtr(new Header { Data = _data[i], Length = SamplesPerBuffer * 2 }, _headers[i], false);
                Check(waveOutPrepareHeader(_device, _headers[i], HeaderSize));
                _prepared[i] = true;
            }
        }
        catch { Dispose(); throw; }
    }

    private static void Check(uint code)
    {
        if (code != 0) throw new IOException("Wave output error " + code);
    }

    internal void Write(short[] samples, CancellationToken stop)
    {
        int i = _next;
        while (_queued[i] && (Marshal.PtrToStructure<Header>(_headers[i]).Flags & 1) == 0)
        {
            stop.ThrowIfCancellationRequested();
            _completion.WaitOne(25);
        }
        stop.ThrowIfCancellationRequested();
        Marshal.Copy(samples, 0, _data[i], SamplesPerBuffer);
        Check(waveOutWrite(_device, _headers[i], HeaderSize));
        _queued[i] = true;
        _next = 1 - i;
    }

    public void Dispose()
    {
        if (_device != IntPtr.Zero) waveOutReset(_device);
        for (int i = 0; i < 2; i++)
        {
            if (_prepared[i]) waveOutUnprepareHeader(_device, _headers[i], HeaderSize);
            if (_headers[i] != IntPtr.Zero) Marshal.FreeHGlobal(_headers[i]);
            if (_data[i] != IntPtr.Zero) Marshal.FreeHGlobal(_data[i]);
            _prepared[i] = false;
            _headers[i] = _data[i] = IntPtr.Zero;
        }
        if (_device != IntPtr.Zero) waveOutClose(_device);
        _device = IntPtr.Zero;
        _completion.Dispose();
    }
}
