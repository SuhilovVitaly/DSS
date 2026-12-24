namespace DeepSpaceSaga.Client.Tests;

public class Alpha6032
{
    [Fact]
    public void BeforeScenarioBothLocales()
    {
        foreach (var language in new[] { "Russian", "English" })
        {
            using var scope = Localization.UseLocaleForTests(language);
            foreach (var key in new[] { "Alpha.recovery.empty", "Alpha.recovery.invalid", "Alpha.recovery.previous" })
            {
                Assert.NotEqual(key, Localization.Get(key));
                Assert.Equal(Localization.LoadLocaleFile(language)![key], Localization.Get(key));
            }
        }
    }

    [Fact]
    public void PreviousSlotParameters()
    {
        const string prefix = "Alpha.recovery.";
        var ru = Localization.LoadLocaleFile("Russian")!;
        var en = Localization.LoadLocaleFile("English")!;
        Assert.True(Alpha5811.Valid(prefix, ["empty", "invalid", "previous"], ru, en));
        foreach (var text in new[] { ru[prefix + "previous"], en[prefix + "previous"] })
        {
            Assert.Contains("{date}", text);
            Assert.Contains("{slot}", text);
            Assert.Equal(2, text.Count(c => c == '{'));
        }
    }
}
