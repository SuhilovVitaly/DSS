using DeepSpaceSaga.Client.UI.Screens.Tutorial;

namespace DeepSpaceSaga.Client.Tests;

public class Alpha5824
{
    [Fact]
    public void CommsFit()
    {
        foreach (string language in new[] { "Russian", "English" })
        {
            var text = Alpha5811.Read(language);
            foreach (string id in new[] { "resume", "retryDock", "noThrust" })
                Assert.InRange(TutorialCommsPanel.Wrap(text["Aurora.Alpha.helm." + id]).Length, 1, 2);
        }
    }
}
