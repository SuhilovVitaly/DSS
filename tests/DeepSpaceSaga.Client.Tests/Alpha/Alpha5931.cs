namespace DeepSpaceSaga.Client.Tests;

public class Alpha5931
{
    private const string Prefix = "Aurora.Alpha.kit.";
    private static readonly string[] Names = ["hull", "trade", "scanner", "optical", "owned", "slot", "missing", "reserves", "optional", "installed", "enough", "removed", "extra"];

    [Fact]
    public void BothLanguagesMatch()
    {
        var ru = Alpha5811.Read("Russian");
        var en = Alpha5811.Read("English");
        Assert.True(Alpha5811.Valid(Prefix, Names, ru, en));
        Assert.Contains("{price}", ru[Prefix + "hull"]);
        Assert.Contains("{trade}", ru[Prefix + "trade"]);
        Assert.Contains("{due}", ru[Prefix + "trade"]);
        Assert.Contains("{due}", ru[Prefix + "scanner"]);
        Assert.Contains("{tokens}", ru[Prefix + "missing"]);
        Assert.Contains("{item}", ru[Prefix + "removed"]);
    }

    [Fact]
    public void MissingVariantIsDetected()
    {
        var en = Alpha5811.Read("English");
        en.Remove(Prefix + Names[^1]);
        Assert.False(Alpha5811.Valid(Prefix, Names, Alpha5811.Read("Russian"), en));
    }
}
