using System.Buffers.Binary;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;

namespace DeepSpaceSaga.Client.Tests.Demo;

public sealed class DemoEp0041Us0007Tk0002Tests
{
    internal static string ClientPath(string name, [CallerFilePath] string source = "") =>
        Path.GetFullPath(Path.Combine(Path.GetDirectoryName(source)!, "../../../src/DeepSpaceSaga.Client", name));
    internal static byte[] CheckWav(string id, bool loop = false)
    {
        var bytes = File.ReadAllBytes(ClientPath("Audio/" + id + ".wav"));
        Assert.True(bytes.AsSpan(0, 4).SequenceEqual("RIFF"u8));
        Assert.True(bytes.AsSpan(8, 8).SequenceEqual("WAVEfmt "u8));
        Assert.Equal(1, BinaryPrimitives.ReadInt16LittleEndian(bytes.AsSpan(20)));
        Assert.Equal(2, BinaryPrimitives.ReadInt16LittleEndian(bytes.AsSpan(22)));
        Assert.Equal(48000, BinaryPrimitives.ReadInt32LittleEndian(bytes.AsSpan(24)));
        Assert.Equal(16, BinaryPrimitives.ReadInt16LittleEndian(bytes.AsSpan(34)));
        Assert.True(bytes.AsSpan(36, 4).SequenceEqual("data"u8));
        Assert.Equal(bytes.Length - 44, BinaryPrimitives.ReadInt32LittleEndian(bytes.AsSpan(40)));
        Assert.InRange((bytes.Length - 44) / 192000d, loop ? 30 : .1, loop ? 60 : 2);
        Assert.Equal(0, BinaryPrimitives.ReadInt32LittleEndian(bytes.AsSpan(44)));
        Assert.Equal(0, BinaryPrimitives.ReadInt32LittleEndian(bytes.AsSpan(bytes.Length - 4)));
        int peak = 0;
        for (int i = 44; i < bytes.Length; i += 2)
            peak = Math.Max(peak, Math.Abs((int)BinaryPrimitives.ReadInt16LittleEndian(bytes.AsSpan(i))));
        Assert.InRange(peak, 1000, 29491);
        return SHA256.HashData(bytes);
    }

    [Fact]
    public void InterfaceWavs_ArePcm48kStereo_AndWarning_IsDistinctAsset()
    {
        var hashes = new[] { "ui-confirm", "dock-complete", "encounter-warning" }
            .Select(id => Convert.ToHexString(CheckWav(id))).ToArray();
        Assert.Equal(hashes.Length, hashes.Distinct().Count());
    }
}
