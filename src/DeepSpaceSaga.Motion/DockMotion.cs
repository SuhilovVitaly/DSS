using DeepSpaceSaga.Contracts;

namespace DeepSpaceSaga.Motion;

public readonly record struct DockPose(long AtMs, double Range, double X, double Y, int Vx10, int Vy10, int V10, double Angle, int Spin);

public static partial class DockMotion
{
    public static DockPose Start(DockPermit permit) => new(0, 26, -2.4 * permit.OffsetSign, 1.6 * permit.OffsetSign, 0, 0, 18, permit.AngleMilliDeg / 1000d, 0);

    public static DockPose Advance(DockPermit permit, DockPose pose, long toMs)
    {
        if (toMs < pose.AtMs) throw new ArgumentOutOfRangeException(nameof(toMs));
        // Between pulses positions are exact multiples of 0.1 mm.
        double dt = (toMs - pose.AtMs) / 10000d;
        return pose with
        {
            AtMs = toMs,
            Range = Math.Round(pose.Range - pose.V10 * dt, 4),
            X = Math.Round(pose.X + pose.Vx10 * dt, 4),
            Y = Math.Round(pose.Y + pose.Vy10 * dt, 4)
        };
    }

    public static DockPose Apply(DockPermit permit, DockPose pose, DockInput input)
    {
        var p = Advance(permit, pose, input.AtMs);
        if (input.Key != "set" && input.SpeedTenths != null) throw new ArgumentException(nameof(input));
        return input.Key switch
        {
            "a" => p with { Vx10 = Math.Max(-25, p.Vx10 - 1) },
            "d" => p with { Vx10 = Math.Min(25, p.Vx10 + 1) },
            "w" => p with { Vy10 = Math.Max(-25, p.Vy10 - 1) },
            "s" => p with { Vy10 = Math.Min(25, p.Vy10 + 1) },
            "b" => p with { V10 = Math.Max(-10, p.V10 - 1) },
            "f" => p with { V10 = Math.Min(30, p.V10 + 1) },
            "capture" => p with { V10 = 5 },
            "stop" => p with { V10 = 0 },
            "set" when input.SpeedTenths is >= -10 and <= 30 => p with { V10 = input.SpeedTenths.Value },
            _ => throw new ArgumentException(nameof(input))
        };
    }
}
