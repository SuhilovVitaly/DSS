using DeepSpaceSaga.Contracts;

namespace DeepSpaceSaga.Motion.Tests;

public sealed class Dock41Tests
{
    [Fact]
    public void MatchRatePreservesOffset()
    {
        foreach (int rate in new[] { -3, -2, -1, 1, 2, 3 })
        {
            var permit = new DockPermit("a", "s", "p", 1, 6, 1, 12000, rate, 0);
            var p = DockMotion.Start(permit);
            var synced = DockMotion.Apply(permit, p, new(0, "c"));
            for (int i = 0; i < Math.Abs(rate); i++) p = DockMotion.Apply(permit, p, new(0, rate > 0 ? "e" : "q"));
            Assert.Equal(synced, p);
            Assert.Equal(-12, DockMotion.RollError(DockMotion.Advance(permit, p, 5000).Angle));
            Assert.Equal(0, DockMotion.Apply(permit, p, new(0, "c")).Spin);
        }
        foreach (double a in new[] { 0d, 120, 240 })
        {
            Assert.Equal(6, DockMotion.RollError(a - 6));
            Assert.Equal(-6, DockMotion.RollError(a + 6));
            Assert.Equal(-60, DockMotion.RollError(a + 60));
        }
        Assert.Equal(1, DockMotion.RollError(359));
    }
}
