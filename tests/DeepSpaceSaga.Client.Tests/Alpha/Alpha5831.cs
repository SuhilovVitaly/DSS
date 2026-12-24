namespace DeepSpaceSaga.Client.Tests;

public class Alpha5831
{
    private const string Prefix = "Aurora.Alpha.journal.";
    private static readonly string[] Names = ["choose", "undock", "confirm", "handoff", "inspect", "return", "restock", "unpaid", "inTime", "counts", "preview", "cancel", "clear", "range", "beacon", "carrier"];

    [Fact]
    public void BothLanguagesMatch()
    {
        var ru = Alpha5811.Read("Russian");
        var en = Alpha5811.Read("English");
        Assert.True(Alpha5811.Valid(Prefix, Names, ru, en));
        Assert.Contains("{count}", ru[Prefix + "handoff"]);
        Assert.Contains("{target}", ru[Prefix + "handoff"]);
        Assert.Contains("{orders}", ru[Prefix + "counts"]);
        Assert.Contains("{trips}", ru[Prefix + "counts"]);
        Assert.Contains("{count}", ru[Prefix + "counts"]);
    }

    [Fact]
    public void MissingVariantIsDetected()
    {
        var en = Alpha5811.Read("English");
        en.Remove(Prefix + Names[^1]);
        Assert.False(Alpha5811.Valid(Prefix, Names, Alpha5811.Read("Russian"), en));
    }
}
