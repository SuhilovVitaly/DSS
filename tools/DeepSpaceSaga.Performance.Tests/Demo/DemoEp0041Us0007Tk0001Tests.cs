using System.Buffers.Binary;
using System.Security.Cryptography;

public sealed class DemoEp0041Us0007Tk0001Tests
{
    private static byte[] Sound(DemoAudioAssets.Clip clip)
    {
        using var stream = new MemoryStream();
        DemoAudioAssets.Synthesize(stream, clip);
        return stream.ToArray();
    }

    [Fact]
    public void WavHeader_IsValidPcm()
    {
        var bytes = Sound(DemoAudioAssets.Clips[0]);
        Assert.True(bytes.AsSpan(0, 4).SequenceEqual("RIFF"u8));
        Assert.True(bytes.AsSpan(8, 8).SequenceEqual("WAVEfmt "u8));
        Assert.Equal(1, BinaryPrimitives.ReadInt16LittleEndian(bytes.AsSpan(20)));
        Assert.Equal(2, BinaryPrimitives.ReadInt16LittleEndian(bytes.AsSpan(22)));
        Assert.Equal(48000, BinaryPrimitives.ReadInt32LittleEndian(bytes.AsSpan(24)));
        Assert.Equal(16, BinaryPrimitives.ReadInt16LittleEndian(bytes.AsSpan(34)));
        Assert.Equal(bytes.Length - 44, BinaryPrimitives.ReadInt32LittleEndian(bytes.AsSpan(40)));
    }

    [Fact]
    public void PeakAndDuration_AreBounded()
    {
        foreach (var clip in DemoAudioAssets.Clips)
        {
            Assert.InRange(clip.Seconds, clip.Music ? 30 : .1, clip.Music ? 60 : 2);
            var bytes = Sound(clip);
            Assert.Equal(44 + 4 * (int)Math.Round(clip.Seconds * 48000), bytes.Length);
            int peak = 0;
            for (int i = 44; i < bytes.Length; i += 2)
                peak = Math.Max(peak, Math.Abs((int)BinaryPrimitives.ReadInt16LittleEndian(bytes.AsSpan(i))));
            Assert.InRange(peak, 1000, 29491);
            Assert.Equal(0, BinaryPrimitives.ReadInt32LittleEndian(bytes.AsSpan(44)));
            Assert.Equal(0, BinaryPrimitives.ReadInt32LittleEndian(bytes.AsSpan(bytes.Length - 4)));
        }
    }

    [Fact]
    public void SameSeed_ProducesSameHashes()
    {
        var clip = DemoAudioAssets.Clips[4];
        Assert.Equal(SHA256.HashData(Sound(clip)), SHA256.HashData(Sound(clip)));
    }
}
