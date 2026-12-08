namespace DeepSpaceSaga.Client.Tests.Demo;

public sealed class DemoEp0041Us0005Tk0004Tests
{
    [Theory]
    [InlineData("Russian")]
    [InlineData("English")]
    public void AllAudioControlsAndSaveFailureHavePlayerFacingLabels(string language)
    {
        using var locale = Localization.UseLocaleForTests(language);
        foreach (var suffix in new[] { "Title", "Master", "Music", "Effects", "Mute", "Back", "SaveFailed" })
        {
            string text = Localization.Get("Settings.Audio." + suffix);
            Assert.False(string.IsNullOrWhiteSpace(text));
            Assert.DoesNotContain("Settings.Audio.", text);
            Assert.DoesNotContain("{", text);
        }
    }
}
