using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Motion;

namespace DeepSpaceSaga.Engine.Tests;

public sealed class Dock63Tests
{
    [Fact]
    public void ReferenceRunCoversEveryStationRate()
    {
        foreach (int sign in new[] { -1, 1 })
            foreach (int speed in new[] { -3, -2, -1, 1, 2, 3 })
                foreach (int angle in new[] { 0, 1, 59999, 60000, 60001, 119999, 120000, 359999 })
                {
                    var p = new DockPermit("a", "s", "p", 4, 18, sign, angle, speed, 0);
                    var r = DockMotion.Replay(p, DockingReferenceRun.Finish(p).Inputs);
                    Assert.Equal("lock", r.Status);
                    Assert.Equal(0, r.Pose.X);
                    Assert.Equal(0, r.Pose.Y);
                    Assert.Equal(speed, r.Pose.Spin);
                }
    }
}
