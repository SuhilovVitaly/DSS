namespace DeepSpaceSaga.Client.Tests;

public class Alpha5923
{
    private const string Prefix = "Aurora.Alpha.cancel.";
    private static readonly string[] Names = ["terminate", "keep", "debit", "debt", "return", "release", "changed", "unavailable"];

    [Fact]
    public void BothLanguagesMatch()
    {
        var ru = Alpha5811.Read("Russian");
        var en = Alpha5811.Read("English");
        Assert.True(Alpha5811.Valid(Prefix, Names, ru, en));
        Assert.Contains("{debit}", ru[Prefix + "debit"]);
        Assert.Contains("{debt}", ru[Prefix + "debt"]);
    }

    [Fact]
    public void MissingVariantIsDetected()
    {
        var en = Alpha5811.Read("English");
        en.Remove(Prefix + Names[^1]);
        Assert.False(Alpha5811.Valid(Prefix, Names, Alpha5811.Read("Russian"), en));
    }
}
