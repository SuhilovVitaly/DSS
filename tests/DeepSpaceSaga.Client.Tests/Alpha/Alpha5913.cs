namespace DeepSpaceSaga.Client.Tests;

public class Alpha5913
{
    private const string Prefix = "Aurora.Alpha.trip.";
    private static readonly string[] Names = ["gross","withheld","replenishment","net","mixed","estimate","fuel","food","alone"];

    [Fact]
    public void BothLanguagesMatch()
    {
        var ru = Alpha5811.Read("Russian");
        var en = Alpha5811.Read("English");
        Assert.True(Alpha5811.Valid(Prefix, Names, ru, en));
        Assert.Contains("{tokens}", ru[Prefix + "gross"]);
        Assert.Contains("{tokens}", ru[Prefix + "withheld"]);
        Assert.Contains("{tokens}", ru[Prefix + "replenishment"]);
        Assert.Contains("{kg}", ru[Prefix + "replenishment"]);
        Assert.Contains("{days}", ru[Prefix + "replenishment"]);
        Assert.Contains("{tokens}", ru[Prefix + "net"]);
    }

    [Fact]
    public void MissingVariantIsDetected()
    {
        var en = Alpha5811.Read("English");
        en.Remove(Prefix + Names[^1]);
        Assert.False(Alpha5811.Valid(Prefix, Names, Alpha5811.Read("Russian"), en));
    }
}
