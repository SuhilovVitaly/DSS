using DeepSpaceSaga.Contracts;

namespace DeepSpaceSaga.Motion.Tests;

public sealed class EscapeBurnTests
{
    [Theory]
    [InlineData(0, 3000)]
    [InlineData(6, 0)]
    public void MidBurnObservationDoesNotChangeChoiceOrTimeout(double speed, int preset)
    {
        var f = new FlightFrame(new("id", "p", "motor", new(FlightModes.Escape, PilotSpeed: true), "t", PilotTargetMps: preset),
            new("p", 0, 0, speed, 0), new("t", 1000, -2500, .45, 135), .04, .04, 6, 4, 13355, 0);
        var whole = PilotNavigation.Step(f with { DeltaMs = 59999 });
        long time = 0;
        while (time < 59999)
        {
            long dt = Math.Min(17, 59999 - time);
            var step = PilotNavigation.Step(f with { DeltaMs = dt });
            time += dt;
            f = f with
            {
                State = step.State, Ship = step.Ship, Target = MeetingPlan.TargetAt(f, dt),
                MotionTimeMs = f.MotionTimeMs + dt
            };
        }
        Assert.Equal(1, f.State.EscapeRemainingMs);
        Assert.InRange(ArrivalPlan.Range(f.Ship, whole.Ship.X, whole.Ship.Y), 0, .000001);
        Assert.Equal(whole.Ship.Direction, f.Ship.Direction, 7);
        var end = PilotNavigation.Step(f with { DeltaMs = 1 });
        Assert.Equal(FlightModes.SetSpeed, end.State.Request.Mode);
    }
}
