using DeepSpaceSaga.Contracts;

namespace DeepSpaceSaga.Motion.Tests;

public sealed class MeetingBoundsTests
{
    private static FlightFrame Frame() => new(
        new("order", "p", "engine", new(FlightModes.Intercept, InterceptKind: "Match", PilotSpeed: true), "t"),
        new("p", 0, 0, 6, 0), new("t", 0, -2000, 2, 0), .04, .04, 6, 4, 13740, 600000);

    [Theory]
    [InlineData(0, 1, .01, .00609, 0)]
    [InlineData(99, 1, .1, -.00609, 359.99999999)]
    [InlineData(1, 2.3, .04, .00609, 180)]
    [InlineData(78, 5.9, .04, -.00609, 84)]
    public void BrakingLineContainsFullControllerFinish(long offset, double speed, double brake, double error, double course)
    {
        double a = course * Math.PI / 180;
        double gap = (6 - speed) * (6 - speed) / (2 * brake) + error;
        const double x = 49_000_000, y = -49_000_000;
        var f = Frame() with
        {
            Ship = new("p", x, y, 6, course),
            Target = new("t", x + 10 * gap * Math.Sin(a) + 9e-6 * Math.Cos(a),
                y - 10 * gap * Math.Cos(a) + 9e-6 * Math.Sin(a), speed, course),
            BrakeKmS2 = brake, MotionTimeMs = offset, TurnDegS = 1
        };
        var bounds = MeetingBounds.Estimate(f);
        Assert.True(bounds.Latest <= f.DeltaMs);
        var actual = RendezvousPlan.Step(f);
        Assert.Equal(FlightStatus.Completed, actual.State.Status);
        Assert.InRange(actual.UsedMs, bounds.Earliest, bounds.Latest);
        Assert.Equal(actual.UsedMs, RendezvousScore.CompletionMs(f));
        Assert.Null(RendezvousScore.CompletionMs(f with { DeltaMs = actual.UsedMs - 1 }));
    }

    [Fact]
    public void UnknownOrClippedArrivalCannotWinByAnUnprovenDeadline()
    {
        var f = Frame();
        var exact = MeetingBounds.Estimate(f);
        Assert.Equal(100060, exact.Earliest);
        Assert.Equal(exact.Earliest, exact.Latest);
        foreach (var changed in new[]
        {
            f with { DeltaMs = exact.Latest - 1 },
            f with { Target = f.Target! with { X = .01 } },
            f with { Target = f.Target! with { Y = -2001 } },
            f with { Ship = f.Ship with { Direction = .001 } },
            f with { Target = f.Target! with { TurnHoldRateDegPerSec = 1 } },
            f with { State = f.State with { Request = f.State.Request with { DistanceKm = 1 } } }
        })
            Assert.Equal(long.MaxValue, MeetingBounds.Estimate(changed).Latest);
    }

    [Fact]
    public void CaptureDiskAccountsForHeadingAndSpeedDrift()
    {
        var f = Frame() with { Ship = new("p", 0, 0, 2.01, .1), Target = new("t", 0, -.1, 2, 0) };
        var bounds = MeetingBounds.Estimate(f);
        var actual = RendezvousPlan.Step(f);
        Assert.Equal(FlightStatus.Completed, actual.State.Status);
        Assert.InRange(actual.UsedMs, bounds.Earliest, bounds.Latest);
        Assert.True(bounds.Latest < f.DeltaMs);
        Assert.Equal(long.MaxValue, MeetingBounds.Estimate(f with { Ship = f.Ship with { Direction = 90 } }).Latest);
    }

    [Fact]
    public void AdaptiveTangentMatchesFullGridAcrossCircleAndWrapBoundaries()
    {
        var random = new Random(42248);
        var f = Frame();
        double radius = 60 * 180 / (Math.PI * f.TurnDegS);
        for (int i = 0; i < 200; i++)
        {
            double angle = random.NextDouble() * Math.Tau;
            double d = radius + (i % 3 - 1) * 1e-7;
            double dx = i % 5 == 0 ? (i % 3 - 1) * 1e-7 : radius + d * Math.Cos(angle);
            var test = f with
            {
                Target = new("t", dx, d * Math.Sin(angle), i % 4 == 0 ? 6 : 2, random.NextDouble() * 360),
                State = f.State with { TurnLock = i % 2 == 0 ? null : new(i % 4 == 1 ? -1 : 1, null, 5000) }
            };
            var full = test with
            {
                State = test.State with { Request = test.State.Request with { InterceptKind = FlightRequest.CoastIntercept } }
            };
            Assert.Equal(CoastIntercept.FindPath(full, i, 600000), CoastIntercept.FindPath(test, i, 600000));
        }
    }

    [Fact]
    public void PruningPreservesTheBestOfAllCurveFamilies()
    {
        var random = new Random(1337);
        for (int i = 0; i < 80; i++)
        {
            double x = random.Next(-1200, 1200), y = random.Next(-1200, 1200);
            double speed = i % 4 == 0 ? 3.999999 : 2;
            var all = Solve(null);
            ApproachFlyThroughPlan? best = null;
            foreach (string family in new[] { "LSL", "RSR", "LSR", "RSL", "RLR", "LRL" })
            {
                var one = Solve(family);
                if (one.HasIntercept && (best == null || one.Plan.IsPreferredTo(best.Value))) best = one.Plan;
            }
            Assert.Equal(best.HasValue, all.HasIntercept);
            if (best.HasValue) Assert.Equal(best.Value, all.Plan);

            ApproachPursuitMath.ApproachInterceptSolution Solve(string? type) =>
                ApproachPursuitMath.SolveInterceptFlyThroughPlan(0, 0, 305, 4, x, y, 46, speed, 4, type);
        }
    }

    [Theory]
    [InlineData(0)]
    [InlineData(60)]
    [InlineData(120)]
    [InlineData(180)]
    [InlineData(359.999999)]
    public void LimitAndTransitionTicksMatchFullSynchronization(double angle)
    {
        var f = Frame() with { Ship = new("p", 0, 0, 5, angle), Target = new("t", 250, -250, .7, 33) };
        var step = RendezvousPlan.Step(f);
        Assert.Equal(FlightStatus.Completed, step.State.Status);
        Assert.Equal(step.UsedMs, RendezvousScore.CompletionMs(f));
        Assert.Null(RendezvousScore.CompletionMs(f with { DeltaMs = step.UsedMs - 1 }));
    }
}
