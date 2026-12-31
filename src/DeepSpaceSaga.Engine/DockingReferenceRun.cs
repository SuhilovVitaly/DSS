using System.Collections.Immutable;
using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Motion;

namespace DeepSpaceSaga.Engine;

// Scenario point automation goes through exactly the same replay and transaction as a pilot.
internal static class DockingReferenceRun
{
    internal static DockRequest Finish(DockPermit p)
    {
        var inputs = ImmutableArray.CreateBuilder<DockInput>();
        void Pulse(long t, string key, int count = 1) { for (int i = 0; i < count; i++) inputs.Add(new(t, key)); }
        Pulse(0, "stop"); Pulse(0, "c");
        Pulse(0, p.OffsetSign == 1 ? "d" : "a", 4);
        Pulse(0, p.OffsetSign == 1 ? "w" : "s", 4);
        Pulse(4000, p.OffsetSign == 1 ? "s" : "w", 4);
        Pulse(6000, p.OffsetSign == 1 ? "a" : "d", 4);
        double error = DockMotion.RollError(p.AngleMilliDeg / 1000d);
        long at = 6000 + (long)Math.Round(Math.Abs(error) * 1000);
        if (at > 6000)
        {
            Pulse(6000, error > 0 ? "q" : "e");
            Pulse(at, "c");
        }
        Pulse(at, "capture");
        return new("finish", p.AttemptId, inputs.ToImmutable());
    }
}
