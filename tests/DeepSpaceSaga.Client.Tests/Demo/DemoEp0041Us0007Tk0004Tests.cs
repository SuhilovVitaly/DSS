using System.Text.Json;
using static DeepSpaceSaga.Client.Tests.Demo.DemoEp0041Us0007Tk0002Tests;
namespace DeepSpaceSaga.Client.Tests.Demo;

public sealed class DemoEp0041Us0007Tk0004Tests
{
    [Fact]
    public void ManifestIdentifiesEveryShippedSoundByBusHashAndLoopMode()
    {
        using var doc = JsonDocument.Parse(File.ReadAllBytes(ClientPath("Data/Audio/demo-audio.json")));
        Assert.Equal(1, doc.RootElement.GetProperty("schemaVersion").GetInt32());
        var tracks = doc.RootElement.GetProperty("tracks").EnumerateArray().ToArray();
        Assert.Equal(9, tracks.Select(t => t.GetProperty("id").GetString()).Distinct().Count());
        Assert.Equal(2, tracks.Count(t => t.GetProperty("loop").GetBoolean()));
        foreach (var track in tracks)
        {
            string id = track.GetProperty("id").GetString()!;
            bool loop = track.GetProperty("loop").GetBoolean();
            Assert.Equal("Audio/" + id + ".wav", track.GetProperty("path").GetString());
            Assert.Equal(loop ? "Music" : "Effects", track.GetProperty("bus").GetString());
            Assert.InRange(track.GetProperty("gain").GetDouble(), .01, 1);
            Assert.Equal(Convert.ToHexString(CheckWav(id, loop)).ToLowerInvariant(), track.GetProperty("sha256").GetString());
        }
    }
}
