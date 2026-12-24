using DeepSpaceSaga.Client.UI.Screens.Tutorial;

namespace DeepSpaceSaga.Client.Tests;

public class Alpha5812
{
    [Fact]
    public void MovementAndFire()
    {
        Assert.Equal("Aurora.Alpha.ambush.move", TutorialSession.AmbushKey("Move", true, false, false));
        Assert.Equal("Aurora.Alpha.ambush.fire", TutorialSession.AmbushKey("Fire", true, false, false));
        Assert.Null(TutorialSession.AmbushKey("Fire", true, true, false));
        Assert.Null(TutorialSession.AmbushKey("Move", true, false, true));
    }

    [Fact]
    public void AutomaticSalvoSilent()
    {
        Assert.Equal("Aurora.Alpha.ambush.automatic", TutorialSession.AmbushKey("Salvo", true, false, false));
        Assert.Null(TutorialSession.AmbushKey("Results", true, false, false));
        Assert.Null(TutorialSession.AmbushKey("Outcome", true, false, false));
    }

    [Fact]
    public void HintsStayOff()
    {
        foreach (var phase in new[] { "Move", "Fire", "Salvo", "Move" })
            Assert.Null(TutorialSession.AmbushKey(phase, false, false, false));
    }
}
