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
    [InlineData(-240, 22, 1.3312711571090823, 18.299561751588502, 111258, 118871)]
    [InlineData(13, -149, 1.0615609745534513, 338.9677702284597, 106598, 115681)]
    public void AlmostParallelCoursesCanJoinAfterAFullTurn(double x, double y, double speed,
        double course, long join, long end)
    {
        var frame = Frame(new("p", 0, 0, 3.917, 0), new("rock", x, y, speed, course), 5900);
        var drive = new ApproachKinematics(3.917, 5.9, .04);
        var fastest = ApproachPlanner.Solve(frame.Ship, frame.Target!, 4, drive, true)!;
        var previous = fastest with { AlignmentMs = fastest.DurationMs };
        Assert.True(PilotNavigation.MatchesSavedApproach(frame, previous));
        var pass = PilotNavigation.PlanApproachTo(frame)!;
        Assert.InRange(pass.AlignmentMs!.Value, join, join + 1);
        Assert.Equal(end, (long)Math.Ceiling(pass.DurationMs - 1e-7));
        Assert.True(pass.DurationMs <= fastest.DurationMs * 1.01);
        Assert.True(end <= Math.Floor(Math.Ceiling(fastest.DurationMs) * 1.01));
        Assert.True(PilotNavigation.MatchesSavedApproach(frame, pass));
        Assert.False(PilotNavigation.MatchesSavedApproach(frame, pass with { AlignmentMs = join - 1 }));
        var aligned = ApproachLineCaptureMath.PredictPose(pass, join + 1);
        Assert.Equal(course, aligned.Direction, 6);
        var goal = MeetingPlan.TargetAt(frame, join + 1);
        Assert.InRange(ArrivalPlan.Range(goal, aligned.X, aligned.Y), 30, 45);
        Assert.Equal(course, ArrivalPlan.Bearing(goal.X - aligned.X, goal.Y - aligned.Y), 6);
        var final = PilotNavigation.Step(frame with { DeltaMs = end });
        Assert.Equal(FlightStatus.Completed, final.State.Status);
        Assert.InRange(ArrivalPlan.Range(final.Ship, pass.TargetX, pass.TargetY), 0, .006);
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
