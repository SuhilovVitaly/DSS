namespace DeepSpaceSaga.Client.Tests;

public class Alpha5953
{
    private const string Prefix = "Aurora.Alpha.reserve.";
    private static readonly string[] Names = ["outbound", "round", "available", "short", "estimate", "unknown"];

    [Fact]
    public void BothLanguagesMatch()
    {
        var ru = Alpha5811.Read("Russian");
        var en = Alpha5811.Read("English");
        Assert.True(Alpha5811.Valid(Prefix, Names, ru, en));
        Assert.Contains("{kg}", ru[Prefix + "outbound"]);
        Assert.Contains("{kg}", ru[Prefix + "round"]);
        Assert.Contains("{kg}", ru[Prefix + "available"]);
        Assert.Contains("{kg}", ru[Prefix + "short"]);
    }

    [Fact]
    public void MissingVariantIsDetected()
    {
        var en = Alpha5811.Read("English");
        en.Remove(Prefix + Names[^1]);
        Assert.False(Alpha5811.Valid(Prefix, Names, Alpha5811.Read("Russian"), en));
    }
}
