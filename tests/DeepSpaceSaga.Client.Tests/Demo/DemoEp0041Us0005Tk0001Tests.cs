using DeepSpaceSaga.Client.Audio;
namespace DeepSpaceSaga.Client.Tests.Demo;

public sealed class DemoEp0041Us0005Tk0001Tests
{
    [Fact]
    public void MixGainUsesMasterAndBusAndMute()
    {
        var levels = new DemoAudioMixer.Levels(.5, .4, .8);
        Assert.Equal(.2, DemoAudioMixer.Gain(levels, true), 8);
        Assert.Equal(.4, DemoAudioMixer.Gain(levels, false), 8);
        Assert.Equal(0, DemoAudioMixer.Gain(levels with { Mute = true }, false));
        Assert.Equal(0, DemoAudioMixer.Gain(levels with { Master = double.NaN }, true));
    }

    [Fact]
    public void MissingInstallationIsNonfatalAndWorkerStops()
    {
        var diagnostics = new List<string>();
        using var mixer = new DemoAudioMixer(Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString()), diagnostics.Add);
        mixer.Music("music-map");
        for (int i = 0; i < 50; i++) mixer.Play("ui-confirm");
        Assert.InRange(mixer.Queued, 0, 24);
        mixer.Dispose();
        Assert.Contains(diagnostics, d => d.Contains("Audio disabled", StringComparison.Ordinal));
    }
}
