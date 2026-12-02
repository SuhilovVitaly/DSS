using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

internal static class DemoAudioAssets
{
    internal const int SampleRate = 48000;
    internal const int Seed = 4107;
    internal const string Recipe = "dss-demo-synth-v1";
    internal sealed record Clip(string Id, double Seconds, double Frequency, int Shape, bool Music = false);
    internal static readonly Clip[] Clips =
    [
        new("ui-confirm", .18, 690, 0), new("dock-complete", .65, 261.63, 1),
        new("encounter-warning", .86, 370, 2), new("battle-fire", .24, 175, 3),
        new("battle-hit", .22, 81, 4), new("drone-destroyed", 1.15, 61, 5), new("reward-paid", .66, 523.25, 6),
        new("music-map", 32, 130.8128, 7, true), new("music-battle", 32, 110, 8, true)
    ];
    private static readonly int[] MapNotes = [0, 7, 10, 5, 3, 10, 7, 2, 0, 5, 9, 7, 3, 2, 7, 5];
    private static readonly int[] BattleNotes = [0, 3, 0, 7, 5, 3, 8, 7, 0, 3, 10, 7, 5, 2, 3, 0];
    private static double Tone(double hz, double t) => Math.Sin(Math.Tau * hz * t);

    internal static void Synthesize(Stream output, Clip clip)
    {
        int frames = checked((int)Math.Round(clip.Seconds * SampleRate));
        using var writer = new BinaryWriter(output, Encoding.ASCII, true);
        writer.Write("RIFF"u8); writer.Write(36 + 4 * frames); writer.Write("WAVEfmt "u8);
        writer.Write(16); writer.Write((short)1); writer.Write((short)2); writer.Write(SampleRate);
        writer.Write(SampleRate * 4); writer.Write((short)4); writer.Write((short)16); writer.Write("data"u8); writer.Write(4 * frames);
        uint noise = (uint)(Seed + clip.Shape);
        double previousNoise = 0;
        for (int i = 0; i < frames; i++)
        {
            double t = (double)i / SampleRate;
            noise = unchecked(noise * 1664525u + 1013904223u);
            double white = (double)noise / uint.MaxValue * 2 - 1;
            previousNoise = .88 * previousNoise + .12 * white;
            double signal;
            if (clip.Music)
            {
                bool battle = clip.Shape == 8;
                double beat = battle ? .25 : .5;
                int n = (int)(t / beat);
                double noteTime = t - n * beat;
                int pitch = (battle ? BattleNotes : MapNotes)[n % 16];
                double hz = clip.Frequency * Math.Pow(2, pitch / 12.0);
                double pluck = (1 - Math.Exp(-noteTime * 55)) * Math.Exp(-noteTime * (battle ? 12 : 5));
                double root = clip.Frequency * ((n / 16) % 2 == 0 ? 1 : .75);
                double accent = battle ? .12 * previousNoise * Math.Exp(-noteTime * 22) : 0;
                signal = .30 * pluck * (Tone(hz * 2, noteTime) + .17 * Tone(hz * 3, noteTime)) +
                    .13 * Tone(root / 2, t) * (.65 + .35 * Tone(.25, t)) + accent;
            }
            else
            {
                double f = clip.Frequency;
                signal = clip.Shape switch
                {
                    0 => .5 * Tone(f, t) + .18 * Tone(f * 1.5, t),
                    1 => .45 * Tone(t < .23 ? f : f * 1.5, t) + .14 * Tone(f * 2, t),
                    2 => .53 * Tone(f, t) * (.5 - .5 * Math.Cos(Math.Tau * 4 * t)),
                    3 => .52 * Tone(f + 320 * Math.Exp(-t * 22), t) + .35 * previousNoise,
                    4 => .72 * previousNoise + .32 * Tone(f, t),
                    5 => .7 * previousNoise + .28 * Tone(f * (1 - .3 * t), t),
                    _ => .48 * Tone(f * (t < .22 ? 1 : t < .44 ? 1.25 : 1.5), t) + .11 * Tone(2 * f, t)
                };
                signal *= Math.Exp(-t / clip.Seconds * (clip.Shape is 1 or 2 or 6 ? .6 : 3));
            }
            double fade = Math.Clamp(Math.Min(t, (frames - 1 - i) / (double)SampleRate) / (clip.Music ? .032 : .008), 0, 1);
            double pan = clip.Music ? .1 * Tone(.0625, t) : .035 * Tone(3, t);
            short Pcm(double value) => (short)Math.Round(Math.Clamp(value * fade, -.9, .9) * short.MaxValue);
            writer.Write(Pcm(signal * (1 - pan)));
            writer.Write(Pcm(signal * (1 + pan)));
        }
    }

    internal static async Task Generate(string output)
    {
        if (!Path.IsPathFullyQualified(output)) throw new ArgumentException("Absolute output directory required.");
        Directory.CreateDirectory(output);
        var files = new List<object>();
        foreach (var clip in Clips)
        {
            string path = Path.Combine(output, clip.Id + ".wav");
            using (var stream = File.Create(path)) Synthesize(stream, clip);
            using var input = File.OpenRead(path);
            files.Add(new { clip.Id, clip.Seconds, sha256 = Convert.ToHexString(await SHA256.HashDataAsync(input)).ToLowerInvariant() });
        }
        await File.WriteAllTextAsync(Path.Combine(output, "recipe.json"), JsonSerializer.Serialize(new { recipe = Recipe, seed = Seed,
            sampleRate = SampleRate, files }, new JsonSerializerOptions { WriteIndented = true }));
    }
}
