using System.Numerics;

namespace DeepSpaceSaga.Engine.Tests;

public sealed class Dock22Tests
{
    [Fact]
    public void PermitReservesOnlyFreeBerth()
    {
        var docks = new HashSet<int>();
        var rates = new HashSet<int>();
        for (ulong seed = 1; seed <= 128; seed++)
        {
            var p = SimulationEngine.Assignment(seed, "dialogue-7", 1, "ship", 43);
            Assert.Equal(p, SimulationEngine.Assignment(seed, "dialogue-7", 1, "ship", 43));
            Assert.Equal(43, p.Fee);
            Assert.InRange(p.Dock, 1, 6);
            Assert.Equal(0, p.BusyMask & (1 << (p.Dock - 1)));
            Assert.Equal(2, BitOperations.PopCount((uint)p.BusyMask));
            Assert.InRange(p.AngleMilliDeg, 0, 359999);
            Assert.Equal(1, Math.Abs(p.OffsetSign));
            docks.Add(p.Dock); rates.Add(p.StationDegPerSec);
        }
        Assert.Equal(6, docks.Count);
        Assert.Equal(new[] { -3, -2, -1, 1, 2, 3 }, rates.Order());
    }
}
