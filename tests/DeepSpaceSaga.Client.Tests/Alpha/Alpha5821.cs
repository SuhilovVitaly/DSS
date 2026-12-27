namespace DeepSpaceSaga.Client.Tests;

public class Alpha5821
{
    private const string Prefix = "Aurora.Alpha.helm.";
    private static readonly string[] Names = ["role", "age", "resume", "retryDock", "noThrust", "first", "last"];

    [Fact]
    public void BothLanguagesMatch()
    {
        var ru = Alpha5811.Read("Russian");
        var en = Alpha5811.Read("English");
        Assert.True(Alpha5811.Valid(Prefix, Names, ru, en));
        Assert.Contains("{min}", ru[Prefix + "age"]);
        Assert.Contains("{max}", ru[Prefix + "age"]);
    }

    [Fact]
    public void MissingVariantIsDetected()
    {
        var en = Alpha5811.Read("English");
        en.Remove(Prefix + Names[^1]);
        Assert.False(Alpha5811.Valid(Prefix, Names, Alpha5811.Read("Russian"), en));
    }
}
