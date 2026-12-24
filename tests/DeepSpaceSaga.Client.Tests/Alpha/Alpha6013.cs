namespace DeepSpaceSaga.Client.Tests;

public class Alpha6013
{
    private const string Prefix = "Aurora.Alpha.return.";
    private static readonly string[] Names = ["open", "confirm", "cancel", "failed", "unavailable", "warning"];

    [Fact]
    public void BothLanguagesMatch()
    {
        var ru = Alpha5811.Read("Russian");
        var en = Alpha5811.Read("English");
        Assert.True(Alpha5811.Valid(Prefix, Names, ru, en));
    }

    [Fact]
    public void MissingVariantIsDetected()
    {
        var en = Alpha5811.Read("English");
        en.Remove(Prefix + Names[^1]);
        Assert.False(Alpha5811.Valid(Prefix, Names, Alpha5811.Read("Russian"), en));
    }
}
