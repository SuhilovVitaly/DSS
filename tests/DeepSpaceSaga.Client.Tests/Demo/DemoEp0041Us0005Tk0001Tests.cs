using DeepSpaceSaga.Client.Audio;
namespace DeepSpaceSaga.Client.Tests.Demo;

public sealed class DemoEp0041Us0005Tk0001Tests
{
    [Fact]
    public void DriverRetainsHeaderUntilSuccessfulRetry()
    {
        int attempts = 0, pauses = 0;
        Assert.True(WindowsWaveOutput.RetryRelease(() => ++attempts >= 2, () => pauses++, 3));
        Assert.Equal((2, 1), (attempts, pauses));
        Assert.False(WindowsWaveOutput.RetryRelease(() => false, () => {}, 2));
        Assert.InRange((int)DemoAudioMixer.Limit(47940.48), 24001, 32700);
        Assert.Equal(-12000, DemoAudioMixer.Limit(-12000));
    }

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
