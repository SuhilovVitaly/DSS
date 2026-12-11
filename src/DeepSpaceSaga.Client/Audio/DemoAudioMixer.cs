using System.Buffers.Binary;
using System.Text.Json;

namespace DeepSpaceSaga.Client.Audio;

internal sealed class DemoAudioMixer : IDisposable
{
    internal sealed record Levels(double Master = .7, double Music = .6, double Effects = .8, bool Mute = false);
    private sealed record Sound(short[] Samples, double Gain, bool Music);
    private sealed class Voice(Sound clip)
    {
        internal readonly Sound Clip = clip;
        internal int Position;
        internal double Fade = clip.Music ? 0 : 1;
        internal bool Stopping;
    }
    private const int MaxVoices = 12, MaxQueue = 24;
    private readonly object _gate = new();
    private readonly Queue<string> _effects = new();
    private readonly CancellationTokenSource _stop = new();
    private readonly Task _worker;
    private Levels _levels = new();
    private string? _music;
    private bool _disposed;
    private int _disposeCalled;
    internal DemoAudioMixer(string root, Action<string> diagnostic, bool silent = false)
    {
        _worker = Task.Run(() => Run(root, diagnostic, silent));
    }
    internal int Queued { get { lock (_gate) return _effects.Count; } }
    internal void Play(string id) { lock (_gate) { if (!_disposed && _effects.Count < MaxQueue) _effects.Enqueue(id); } }
    internal void Music(string? id) { lock (_gate) _music = id; }
    internal void Configure(Levels levels) { lock (_gate) _levels = levels; }
    internal static double Gain(Levels levels, bool music) => levels.Mute ? 0 : Normalize(levels.Master) * Normalize(music ? levels.Music : levels.Effects);
    private static double Normalize(double value) => double.IsFinite(value) ? Math.Clamp(value, 0, 1) : 0;

    private static Dictionary<string, Sound> Load(string root, Action<string> diagnostic)
    {
        var sounds = new Dictionary<string, Sound>(StringComparer.Ordinal);
        using var doc = JsonDocument.Parse(File.ReadAllBytes(Path.Combine(root, "Data", "Audio", "demo-audio.json")));
        if (doc.RootElement.GetProperty("schemaVersion").GetInt32() != 1) throw new InvalidDataException("Unsupported audio manifest.");
        foreach (var track in doc.RootElement.GetProperty("tracks").EnumerateArray())
        {
            string id = track.GetProperty("id").GetString()!;
            if (string.IsNullOrWhiteSpace(id) || id.Any(c => !char.IsAsciiLetterOrDigit(c) && c != '-') ||
                track.GetProperty("path").GetString() != "Audio/" + id + ".wav") throw new InvalidDataException("Invalid audio file identity.");
            string path = Path.Combine(root, "Audio", id + ".wav");
            try
            {
                var size = new FileInfo(path).Length;
                if (size is < 48 or > (192000 * 60 + 44)) throw new InvalidDataException("Unexpected audio length.");
                var data = File.ReadAllBytes(path);
                if (!data.AsSpan(0, 4).SequenceEqual("RIFF"u8) || !data.AsSpan(8, 8).SequenceEqual("WAVEfmt "u8) ||
                    BinaryPrimitives.ReadInt16LittleEndian(data.AsSpan(20)) != 1 || BinaryPrimitives.ReadInt16LittleEndian(data.AsSpan(22)) != 2 ||
                    BinaryPrimitives.ReadInt32LittleEndian(data.AsSpan(24)) != 48000 || BinaryPrimitives.ReadInt16LittleEndian(data.AsSpan(34)) != 16 ||
                    !data.AsSpan(36, 4).SequenceEqual("data"u8) || BinaryPrimitives.ReadInt32LittleEndian(data.AsSpan(40)) != data.Length - 44 ||
                    (data.Length - 44) % 4 != 0) throw new InvalidDataException("Expected stereo PCM16 at 48 kHz.");
                var samples = new short[(data.Length - 44) / 2];
                for (int i = 0; i < samples.Length; i++)
                    samples[i] = BinaryPrimitives.ReadInt16LittleEndian(data.AsSpan(44 + i * 2));
                sounds.Add(id, new(samples, Normalize(track.GetProperty("gain").GetDouble()), track.GetProperty("loop").GetBoolean()));
            }
            catch (Exception e) when (e is IOException or UnauthorizedAccessException or InvalidDataException) { diagnostic(id + ": " + e.Message); }
        }
        foreach (var id in new[] { "ui-confirm", "dock-complete", "encounter-warning", "battle-fire", "battle-hit", "drone-destroyed", "reward-paid", "music-map", "music-battle" })
            if (!sounds.ContainsKey(id)) diagnostic("Audio track unavailable: " + id);
        return sounds;
    }

    // Preserve quiet samples and compress a hot bus smoothly below full scale.
    internal static short Limit(double sample)
    {
        const double knee = 24000, room = 8700;
        double magnitude = Math.Abs(sample);
        return magnitude <= knee ? (short)sample :
            (short)Math.CopySign(knee + room * Math.Tanh((magnitude - knee) / room), sample);
    }

    private void Run(string root, Action<string> diagnostic, bool silent)
    {
        try
        {
            if (silent) return;
            var sounds = Load(root, diagnostic);
            using var device = new WindowsWaveOutput();
            var voices = new List<Voice>(MaxVoices + 2);
            var samples = new short[WindowsWaveOutput.SamplesPerBuffer];
            string? currentMusic = null;
            while (!_stop.IsCancellationRequested)
            {
                Levels levels;
                lock (_gate)
                {
                    levels = _levels;
                    if (currentMusic != _music)
                    {
                        foreach (var voice in voices.Where(v => v.Clip.Music)) voice.Stopping = true;
                        if (_music is not null && sounds.TryGetValue(_music, out var music) && music.Music)
                        {
                            while (voices.Count(v => v.Clip.Music) >= 2) voices.RemoveAt(voices.FindIndex(v => v.Clip.Music));
                            voices.Add(new(music));
                        }
                        currentMusic = _music;
                    }
                    while (_effects.TryDequeue(out var id))
                        if (voices.Count < MaxVoices && sounds.TryGetValue(id, out var clip) && !clip.Music) voices.Add(new(clip));
                }
                double musicGain = Gain(levels, true), effectsGain = Gain(levels, false);
                for (int i = 0; i < samples.Length; i += 2)
                {
                    double left = 0, right = 0;
                    for (int v = voices.Count - 1; v >= 0; v--)
                    {
                        var voice = voices[v];
                        if (voice.Clip.Music) voice.Fade = Math.Clamp(voice.Fade + (voice.Stopping ? -1 : 1) / 4800d, 0, 1);
                        double gain = (voice.Clip.Music ? musicGain : effectsGain) * voice.Clip.Gain * voice.Fade;
                        left += voice.Clip.Samples[voice.Position++] * gain;
                        right += voice.Clip.Samples[voice.Position++] * gain;
                        if (voice.Position == voice.Clip.Samples.Length && voice.Clip.Music) voice.Position = 0;
                        if (voice.Position == voice.Clip.Samples.Length || voice.Stopping && voice.Fade <= 0) voices.RemoveAt(v);
                    }
                    samples[i] = Limit(left);
                    samples[i + 1] = Limit(right);
                }
                device.Write(samples, _stop.Token);
            }
        }
        catch (OperationCanceledException) when (_stop.IsCancellationRequested) { }
        catch (Exception e) { diagnostic("Audio disabled: " + e.Message); }
        finally { lock (_gate) { _effects.Clear(); _disposed = true; } }
    }

    public void Dispose()
    {
        if (Interlocked.Exchange(ref _disposeCalled, 1) != 0) return;
        _stop.Cancel();
        _worker.GetAwaiter().GetResult();
        _stop.Dispose();
    }
}
