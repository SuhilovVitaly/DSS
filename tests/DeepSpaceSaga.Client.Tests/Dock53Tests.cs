using DeepSpaceSaga.Motion;
using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Client.UI.Screens.Dialogue;
using Silk.NET.Input;

namespace DeepSpaceSaga.Client.Tests;

public sealed class Dock53Tests
{
    [Fact]
    public void HelpToggleNeverStopsFlight()
    {
        var permit = new DockPermit("a", "s", "p", 4, 18, 1, 10000, 2, 0);
        var a = new DockingView(permit); var b = new DockingView(permit);
        foreach (var v in new[] { a, b })
        {
            v.KeyDown(Key.Space); v.Record(new(0, "d"));
            if (v == a) v.KeyDown(Key.H);
            v.Update(4000);
        }
        Assert.False(a.Help); Assert.True(b.Help);
        Assert.Equal(a.Pose, b.Pose); Assert.Equal(a.Inputs, b.Inputs);
        foreach (var (w, h) in new[] { (1366, 768), (1920, 1080), (3440, 1440) })
        {
            var corner = DockingView.Point(w, h, w, h);
            Assert.True(corner.X >= 639 && corner.Y >= 359);
            foreach (var button in DockControls.Buttons)
            {
                Assert.InRange(button.X - button.Width / 2, 200, corner.X);
                Assert.InRange(button.Y + 18, 0, corner.Y);
                Assert.DoesNotContain(DockControls.Buttons, other => other != button && Math.Abs(button.X - other.X) < (button.Width + other.Width) / 2 && Math.Abs(button.Y - other.Y) < 36);
            }
        }
    }
}
