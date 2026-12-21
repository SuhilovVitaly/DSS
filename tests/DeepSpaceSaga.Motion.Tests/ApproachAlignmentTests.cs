using DeepSpaceSaga.Contracts;

namespace DeepSpaceSaga.Motion.Tests;

public sealed class ApproachAlignmentTests
{
    private static FlightFrame Frame(ObjectMotionSnapshot ship, ObjectMotionSnapshot target, double? preset)
    {
        var request = new FlightRequest(FlightModes.Route, Points: [new(null, null, target.ObjectId)],
            FinalMode: FlightFinal.Pass, PilotSpeed: true);
        var state = RoutePlan.Select(new("pass", ship.ObjectId, "motor", request, PilotTargetMps: preset), 0);
        return new(state, ship, target, .04, .04, 6, 4, 123570, 0);
    }

    [Theory]
    [InlineData(1, "LSR")]
    [InlineData(-1, "RSL")]
    public void Snapshot79JoinsBehindAsteroidAndKeepsTheSamePlan(int side, string family)
    {
        double Heading(double angle) => side == 1 ? angle : 360 - angle;
        var ship = new ObjectMotionSnapshot("SPC-0001", side * 2504333.1658576326, 37449063.27962387,
            4.968400000000001, Heading(261.0520411070315));
        var rock = new ObjectMotionSnapshot("AST-0020", side * 2502145.246822715, 37449669.75461549,
            3.8791363887973342, Heading(264.4792576183158));
        var frame = Frame(ship, rock, 6000);
        var fastest = ApproachPlanner.Solve(ship, rock, 4, new(ship.SpeedKmS, 6, .04), true)!;
        Assert.InRange(fastest.DurationMs, 112260, 112261);
        Assert.True(PilotNavigation.MatchesSavedApproach(frame, fastest));
        var pass = PilotNavigation.PlanApproachTo(frame with { State = frame.State with { PassRoute = fastest } })!;
        Assert.Equal(family, pass.Type);
        Assert.InRange(pass.DurationMs, fastest.DurationMs, fastest.DurationMs * 1.01);
        Assert.InRange(pass.AlignmentMs!.Value, 39833, 39834);
        var crossing = ApproachLineCaptureMath.PredictPose(pass, pass.Profile!.FirstEndMs);
        Assert.Equal(Heading(253.9337824), crossing.Direction, 5);
        Assert.True(PilotNavigation.MatchesSavedApproach(frame, pass));
        Assert.False(PilotNavigation.MatchesSavedApproach(frame, pass with { AlignmentMs = pass.AlignmentMs + 1 }));

        foreach (double ms in new[] { pass.AlignmentMs.Value, 60000, 110000, pass.DurationMs })
        {
            var at = LinearMotionPredictor.PredictStraightPose(rock.X, rock.Y, rock.Direction, rock.SpeedKmS, ms);
            var pose = ApproachLineCaptureMath.PredictPose(pass, ms);
            double dx = at.X - pose.X, dy = at.Y - pose.Y;
            var (sin, cos) = Math.SinCos(rock.Direction * Math.PI / 180);
            Assert.Equal(0, dx * cos + dy * sin, 5);
            Assert.Equal(rock.Direction, pose.Direction, 7);
            Assert.Equal((6 - rock.SpeedKmS) * (pass.DurationMs - ms) / 100, dx * sin - dy * cos, 5);
        }

        foreach (long t in new long[] { 373, 25000, 30000, 39834, 79000, 113382 })
        {
            var step = PilotNavigation.Step(frame with { DeltaMs = t });
            var next = frame with { Ship = step.Ship, State = step.State, Target = MeetingPlan.TargetAt(frame, t),
                MotionTimeMs = frame.MotionTimeMs + t };
            Assert.Equal(pass with { ElapsedMs = t }, step.State.PassRoute);
            Assert.Same(step.State.PassRoute, PilotNavigation.PlanApproachTo(next));
        }
    }

    [Theory]
    [InlineData(null)]
    [InlineData(2000d)]
    [InlineData(6000d)]
    public void OvertakesOnStraightWithAndWithoutThrust(double? preset)
    {
        var frame = Frame(new("ship", 0, 0, 3, 0), new("rock", 300, -2400, 1, 0), preset);
        var pass = PilotNavigation.PlanApproachTo(frame)!;
        Assert.True(pass.AlignmentMs < pass.DurationMs);
        Assert.True(PilotNavigation.MatchesSavedApproach(frame, pass));
        var pose = ApproachLineCaptureMath.PredictPose(pass, pass.DurationMs);
        Assert.Equal(300, pose.X, 5);
        Assert.Equal(-2400 - pass.DurationMs / 100, pose.Y, 5);
        Assert.Equal(0, ArrivalPlan.Delta(0, pose.Direction), 6);
    }

    [Fact]
    public void FacingAwayCanTurnEitherWayAtTheHeadingSeam()
    {
        var ship = new ObjectMotionSnapshot("player", 0, 0, 3, 180);
        var right = PilotNavigation.PlanApproachTo(Frame(ship, new("rock", 1200, -5000, 1, 0), null))!;
        var left = PilotNavigation.PlanApproachTo(Frame(ship, new("rock", -1200, -5000, 1, 0), null))!;
        Assert.True(right.AlignmentMs < right.DurationMs);
        Assert.Equal(right.AlignmentMs!.Value, left.AlignmentMs!.Value, 4);
        Assert.Equal(right.DurationMs, left.DurationMs, 4);
        Assert.NotEqual(right.Type[0], left.Type[0]);
    }

    [Fact]
    public void StationaryTargetsAndCoordinatesRetainTheOriginalGeometry()
    {
        var frame = Frame(new("ship", 0, 0, 3, 0), new("rock", 300, -2400, 0, 0), null);
        var fixedObject = PilotNavigation.PlanApproachTo(frame)!;
        Assert.Null(fixedObject.AlignmentMs);
        var request = frame.State.Request with { Points = [new(300, -2400, null)], HeadingDeg = 0 };
        var point = PilotNavigation.PlanApproachTo(frame with { State = frame.State with { Request = request } });
        Assert.Equal(fixedObject with { Track = null }, point);
    }
}
