using DeepSpaceSaga.Client.Audio;
using DeepSpaceSaga.Client.UI.Screens.Settings;
using Silk.NET.Input;
namespace DeepSpaceSaga.Client.Tests.Demo;

public sealed class DemoEp0041Us0005Tk0003Tests
{
    [Fact]
    public void AudioSettingsMergeAndSurviveRestartWithIndependentBuses()
    {
        var file = Path.Combine(Path.GetTempPath(), Guid.NewGuid() + ".json");
        try
        {
            File.WriteAllText(file, """{"other":72,"gameSettings":{"language":"Russian","audio":{"future":true,"master":"bad"}}}""");
            Assert.Equal(.7, AudioSettings.Read(file).Master);
            var values = new DemoAudioMixer.Levels(.6, .3, .8, true);
            Assert.True(AudioSettings.Write(file, values));
            Assert.Equal(values, AudioSettings.Read(file));
            Assert.Contains("future", File.ReadAllText(file));
            Assert.Contains("Russian", File.ReadAllText(file));
            var screen = new SettingsScreen(["one"], 0, _ => { }, 1, _ => { }, "English", _ => { },
                [("classic", "Classic")], "classic", _ => true, audio: values, saveAudio: updated => AudioSettings.Write(file, updated));
            screen.OnKeyDown(Key.A); screen.OnKeyDown(Key.Down); screen.OnKeyDown(Key.Right);
            Assert.Equal(values with { Music = .4 }, AudioSettings.Read(file));
            screen.OnKeyDown(Key.Down); screen.OnKeyDown(Key.Down); screen.OnKeyDown(Key.Enter);
            Assert.False(AudioSettings.Read(file).Mute);
        }
        finally { File.Delete(file); }
    }
}
