namespace DeepSpaceSaga.Client.Tests;

public class Alpha5838
{
    [Fact]
    public void PilotSpeedHint()
    {
        const string key = "Aurora.Alpha.journal.confirm";
        string ru = Alpha5811.Read("Russian")[key];
        string en = Alpha5811.Read("English")[key];
        Assert.Contains("«Начать»", ru);
        Assert.Contains("скорость", ru);
        Assert.Contains("Start", en);
        Assert.Contains("speed", en);
    }
}
