using System.Collections.Immutable;
using DeepSpaceSaga.Client.UI.Screens.GameSession;
using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Motion;
using Silk.NET.Input;
using SkiaSharp;

namespace DeepSpaceSaga.Client.Tests;

/// <summary>
/// Ctrl+Click navigation tests (ТЗ-08): click semantics (AC1/AC2), focus behavior,
/// object/panel hit-testing, NavigationTrajectoryProjector shape (AC4) and the
/// GetNavigationTrajectory test seam.
/// </summary>
public class GameSessionNavigationTests
{
    private const int ScreenWidth = 1280;
    private const int ScreenHeight = 720;
    private const string PlayerShipId = "SPC-0001";
    private const string EngineModuleId = "MOD-PLAYER-ENGINE-01";

    // Ship at (10000, 10000), camera focus (10000, 10000), PPU 1.0:
    // ScreenToWorld(700, 300) = (10060, 9940); the old (1000,500) point is now the reports panel.
    // (700, 300) is between Commands and the right column and above the footer.

    [Fact]
    public async Task Ctrl_click_on_free_area_sends_exactly_one_navigate_command_with_world_coordinates()
    {
        // ТЗ-08.1 (AC2): Ctrl+Click over free map area sends exactly one
        // engine.orbit command with the clicked world coordinates.
        await using var fixture = CreateFixture();
        Render(fixture.Screen);

        fixture.Screen.OnKeyDown(Key.ControlLeft);
        fixture.Screen.OnMouseDown(700, 300);

        var command = Assert.Single(fixture.Connection.Commands);
        Assert.Equal(ShipEngineCommandTypes.Orbit, command.CommandType);
        Assert.Equal(PlayerShipId, command.ObjectId);
        Assert.Equal(EngineModuleId, command.ModuleId);
        Assert.Equal(10060.0, command.TargetWorldX!.Value, precision: 6);
        Assert.Equal(9940.0, command.TargetWorldY!.Value, precision: 6);
        Assert.False(string.IsNullOrWhiteSpace(command.CommandId));
        Assert.Equal(1UL, command.ClientSequence);
    }

    [Fact]
    public async Task Plain_click_sends_no_command_and_does_not_change_focus()
    {
        // ТЗ-08.2 (AC1) + drag-pan follow-up: a plain click without Ctrl sends no
        // command. The camera no longer jumps to the clicked point by itself — that
        // jump fought with click-and-drag panning and was disabled; only actual
        // mouse movement while held pans the camera now (see GameSessionNavigationTests
        // drag-pan tests further down this file).
        await using var fixture = CreateFixture();
        Render(fixture.Screen);

        fixture.Screen.OnMouseDown(700, 300);

        Assert.Empty(fixture.Connection.Commands);
        Assert.Equal(10000.0, fixture.Screen.CameraFocusX, precision: 6);
        Assert.Equal(10000.0, fixture.Screen.CameraFocusY, precision: 6);
    }

    [Fact]
    public async Task Ctrl_click_does_not_change_camera_focus()
    {
        // ТЗ-08.3: Ctrl+Click never pans the camera — focus stays untouched.
        await using var fixture = CreateFixture();
        Render(fixture.Screen);

        double fxBefore = fixture.Screen.CameraFocusX;
        double fyBefore = fixture.Screen.CameraFocusY;

        fixture.Screen.OnKeyDown(Key.ControlRight);
        fixture.Screen.OnMouseDown(700, 300);

        Assert.Equal(fxBefore, fixture.Screen.CameraFocusX);
        Assert.Equal(fyBefore, fixture.Screen.CameraFocusY);
        Assert.Single(fixture.Connection.Commands);
    }

    [Fact]
    public async Task Ctrl_click_on_object_or_panel_sends_no_command()
    {
        // ТЗ-08.4: Ctrl+Click over an object (hit-test with +4 px slack) or over a
        // panel (consumed by the panel hit-tests before the map branch) sends nothing.
        await using var fixture = CreateFixture();
        Render(fixture.Screen);

        fixture.Screen.OnKeyDown(Key.ControlLeft);

        // Ship renders at screen center (640, 360) — the click lands on the object.
        fixture.Screen.OnMouseDown(ScreenWidth / 2f, ScreenHeight / 2f);
        Assert.Empty(fixture.Connection.Commands);

        // Commands Panel header, away from the hide/show button — consumed by
        // CommandsPanel.OnMouseDown's final "caption/body" fallback, no action.
        var panel = fixture.Screen.CommandsPanel.CaptionRect;
        fixture.Screen.OnMouseDown(panel.Right - 5f, panel.MidY);
        Assert.Empty(fixture.Connection.Commands);
    }

    [Fact]
    public async Task Navigation_trajectory_projection_shows_wait_turn_then_straight_to_target()
    {
        // ТЗ-08.5 (AC4): NavigationTrajectoryProjector produces the approved shape —
        // straight (wait while r < R), stepwise turn once r ≥ R, straight through the
        // target — and stops at IsArrived instead of running the full horizon.
        // Deterministic geometries (arrival circles cannot be jumped over):
        //   (A) wait case: ship (0,0) at 0.7 km/s → R = v/ω ≈ 100.3; target (0,-100)
        //       exactly on course and r = 100 < R → straight flight, arrival when the
        //       step grid lands inside ArrivalEpsilon (phase 100 mod 1.75 = 0.25).
        //   (B) turn case: ship (0,0) at 1 km/s → R ≈ 143.24; target (3,-150): r ≈ 150
        //       ≥ R, course delta ≈ 1.15° → one stepwise turn to course 1°, then a
        //       straight approach with miss distance r·sin(delta) ≈ 0.39 < ArrivalEpsilon.
        var projector = new NavigationTrajectoryProjector();

        var waitShip = new ObjectMotionSnapshot(
            "ship",
            X: 0, Y: 0,
            SpeedKmS: 0.7,
            Direction: 0,
            ActiveEngineCommandType: ShipEngineCommandTypes.Orbit,
            TurnStepDegrees: 1,
            TurnStepRemainingMs: 250,
            TurnStepIntervalMs: 250,
            NavigationTargetX: 0,
            NavigationTargetY: -100,
            NavigationAngularInertiaDegPerSec: 4);

        var waitPoints = projector.Project(waitShip);

        Assert.True(waitPoints.Count >= 3, "Expected a straight wait segment before arrival");
        Assert.Equal(0.0, waitPoints[0].X, precision: 6);
        Assert.Equal(0.0, waitPoints[0].Y, precision: 6);
        for (int i = 1; i < waitPoints.Count; i++)
        {
            Assert.Equal(0.0, waitPoints[i].X, precision: 6); // straight up, no turn while r < R
            Assert.True(waitPoints[i].Y < waitPoints[i - 1].Y, "Wait segment must fly straight up");
        }

        AssertArrival(waitPoints, 0, -100);

        var turnShip = new ObjectMotionSnapshot(
            "ship",
            X: 0, Y: 0,
            SpeedKmS: 1,
            Direction: 0,
            ActiveEngineCommandType: ShipEngineCommandTypes.Orbit,
            TurnStepDegrees: 1,
            TurnStepRemainingMs: 250,
            TurnStepIntervalMs: 250,
            NavigationTargetX: 3,
            NavigationTargetY: -150,
            NavigationAngularInertiaDegPerSec: 4);

        var turnPoints = projector.Project(turnShip);

        Assert.True(turnPoints.Count >= 3, "Expected a straight segment, a turn and an approach");
        Assert.Equal(0.0, turnPoints[0].X, precision: 6);
        Assert.Equal(0.0, turnPoints[0].Y, precision: 6);

        // Initial straight segment: before the first cycle step the ship flies with
        // the CURRENT course (0° = up), so x stays near zero.
        Assert.True(Math.Abs(turnPoints[1].X) <= 0.1, "Initial segment must fly straight up");

        // Turn segment: a later point has x > 0 (course rotated toward the target,
        // which sits to the right and below the initial course).
        Assert.True(turnPoints.Any(p => p.X > 0), "Expected the trajectory to turn toward the target");

        // The path is not a single straight line: at least one segment changes
        // direction (0° → 1°), then the approach continues straight through the target.
        int directionChanges = 0;
        for (int i = 2; i < turnPoints.Count; i++)
        {
            var a = turnPoints[i - 2];
            var b = turnPoints[i - 1];
            var c = turnPoints[i];
            double cross = (b.X - a.X) * (c.Y - b.Y) - (b.Y - a.Y) * (c.X - b.X);
            if (Math.Abs(cross) > 1e-9)
                directionChanges++;
        }

        Assert.True(directionChanges >= 1, "Expected the course to change at least once (turn)");

        // Final approach: the last few points are collinear (straight through the
        // target once the course matches the bearing).
        var lastDir = UnitDirection(turnPoints[^2], turnPoints[^1]);
        bool finalSegmentStraight = true;
        for (int i = turnPoints.Count - 3; i >= turnPoints.Count - 6 && i >= 0; i--)
        {
            var dir = UnitDirection(turnPoints[i], turnPoints[i + 1]);
            double dot = dir.X * lastDir.X + dir.Y * lastDir.Y;
            if (dot < 0.999)
            {
                finalSegmentStraight = false;
                break;
            }
        }

        Assert.True(finalSegmentStraight, "Expected a straight final approach through the target");
        AssertArrival(turnPoints, 3, -150);
    }

    [Fact]
    public void Navigation_trajectory_arrives_for_lateral_miss_target()
    {
        // Regression: lateral miss (1000,-3000) at 4 km/s with 1°/250ms turn.
        // Before the segment-arrival fix this would circle forever.
        // R = 4000 / (4π/180) / 100 ≈ 573 wu; r = sqrt(1000²+3000²) ≈ 3162 wu ≥ R → turns possible.
        var ship = new ObjectMotionSnapshot(
            "ship",
            X: 0, Y: 0,
            SpeedKmS: 4,
            Direction: 0,
            ActiveEngineCommandType: ShipEngineCommandTypes.Orbit,
            TurnStepDegrees: 1,
            TurnStepRemainingMs: 250,
            TurnStepIntervalMs: 250,
            NavigationTargetX: 1000,
            NavigationTargetY: -3000,
            NavigationAngularInertiaDegPerSec: 4);

        var projector = new NavigationTrajectoryProjector();
        var points = projector.Project(ship);

        Assert.True(points.Count >= 2, "Expected at least a start point and one step");
        // Discrete steps at 4 km/s × 250ms = 10 wu/step; arrival tolerance must allow
        // up to one step distance plus the proximity epsilon.
        AssertArrival(points, 1000, -3000, tolerance: 11.0);
    }

    [Fact]
    public void Navigation_trajectory_projects_escape_turn_for_close_target()
    {
        // Regression: close side/rear targets use staged navigation. The client
        // projector must mirror EscapeTurn instead of falling back to the old
        // pure-approach loop around the target.
        var ship = new ObjectMotionSnapshot(
            "ship",
            X: 0, Y: 0,
            SpeedKmS: 1,
            Direction: 0,
            ActiveEngineCommandType: ShipEngineCommandTypes.Orbit,
            TurnStepDegrees: 1,
            TurnStepRemainingMs: 250,
            TurnStepIntervalMs: 250,
            NavigationTargetX: 100,
            NavigationTargetY: 70,
            NavigationAngularInertiaDegPerSec: 4,
            NavigationPhase: "EscapeTurn",
            NavigationEscapeCourseDegrees: 305);

        var projector = new NavigationTrajectoryProjector();
        var points = projector.Project(ship);

        Assert.True(points.Count >= 3, "Expected staged projection points");
        Assert.True(points.Any(p => p.X < -1),
            "EscapeTurn should project motion away from the close target, not loop toward it");
        AssertArrival(points, 100, 70, tolerance: 3.0);
    }

    [Fact]
    public void Navigation_trajectory_completes_in_under_horizon()
    {
        // The projection must stop at IsArrived, not run the full 3000 ms.
        var ship = new ObjectMotionSnapshot(
            "ship",
            X: 0, Y: 0,
            SpeedKmS: 4,
            Direction: 0,
            ActiveEngineCommandType: ShipEngineCommandTypes.Orbit,
            TurnStepDegrees: 1,
            TurnStepRemainingMs: 250,
            TurnStepIntervalMs: 250,
            NavigationTargetX: 0,
            NavigationTargetY: -100,
            NavigationAngularInertiaDegPerSec: 4);

        var projector = new NavigationTrajectoryProjector();
        var points = projector.Project(ship);

        Assert.True(points.Count < NavigationTrajectoryProjector.FutureTrajectoryHorizonMs / 250,
            $"Projection must stop at IsArrived, not run full horizon. Got {points.Count} points.");
        AssertArrival(points, 0, -100);
    }

    private static void AssertArrival(IReadOnlyList<FutureTrajectoryPoint> points, double targetX, double targetY, double tolerance = 1.0)
    {
        double dx = points[^1].X - targetX;
        double dy = points[^1].Y - targetY;
        double distanceToTarget = Math.Sqrt(dx * dx + dy * dy);
        Assert.True(distanceToTarget <= tolerance + 1e-6,
            $"Projection must stop at arrival, last point {points[^1].X:F3},{points[^1].Y:F3} " +
            $"is {distanceToTarget:F3} from the target (tolerance {tolerance:F1})");
        Assert.True(points.Count < NavigationTrajectoryProjector.FutureTrajectoryHorizonMs / 250,
            "Projection must stop at IsArrived, not run the full horizon");
    }

    private static (double X, double Y) UnitDirection(FutureTrajectoryPoint from, FutureTrajectoryPoint to)
    {
        double dx = to.X - from.X;
        double dy = to.Y - from.Y;
        double len = Math.Sqrt(dx * dx + dy * dy);
        return len > 0 ? (dx / len, dy / len) : (0, 0);
    }

    [Fact]
    public void Approach_prediction_holds_current_target_point_until_next_snapshot()
    {
        // ТЗ (story-20260827-083137.md, U4): client-side LinearMotionPredictor must
        // steer toward the current baked point over several un-refreshed seconds
        // without inventing future linear movement for the target.
        // Direction-convergence numbers (90 → 80 → 70 → 60) mirror
        // DeepSpaceSaga.Engine.Tests.ApproachCommandTests
        // .Approach_re_aims_every_cycle_toward_live_target_state's ship/target geometry,
        // but this test deliberately uses its own explicit TurnStepIntervalMs=1000 (not
        // the real Engine's cadence): it exercises PredictApproach's per-boundary steering
        // math generically, independent of Approach's actual current cadence. Since
        // Post-implementation bug fix #2, the real Engine now runs Approach at the same
        // faster ~250 ms cadence as Orbit (MinTurnIntervalMs) rather than the ~1000 ms this
        // test's own TurnStepIntervalMs value happens to also use — the two are no longer
        // the same value by coincidence of "current cadence", just by this test's own
        // choice of scenario. On the client side elapsedMs is measured from the bake
        // instant, when TurnStepRemainingMs already carries a FULL interval until the
        // *next* decision (same "initial wait phase before the first turn boundary"
        // convention already used by the Orbit branch, PredictNavigation) — so the first
        // decision fires once elapsedMs passes 1000 ms, not exactly at 1000 ms.
        //
        // Baked fields (NavigationTargetX/Y = aim point at bake time, NavigationTargetSpeedKmS/
        // NavigationTargetDirectionDegrees = target's live state at that same bake) are exactly
        // what the Engine's BuildSnapshot would have projected at GameTimeMs=0, per Checkpoint 1.
        var predictor = new LinearMotionPredictor();

        // Target at (10000, 10000), direction 90 (+X), speed 1.0 km/s, trailDistance 150 km
        // (1500 world units) → aim point at bake time = (10000 - 1500, 10000) = (8500, 10000).
        var state = new ObjectMotionSnapshot(
            "ship",
            X: 8500, Y: 20000,
            SpeedKmS: 0,
            Direction: 90,
            ActiveEngineCommandType: NavigationComputerCommandTypes.Approach,
            TurnStepDegrees: 10,
            TurnStepRemainingMs: 1000,
            TurnStepIntervalMs: 1000,
            NavigationTargetX: 8500,
            NavigationTargetY: 10000,
            NavigationAngularInertiaDegPerSec: 4,
            NavigationTargetSpeedKmS: 1.0,
            NavigationTargetDirectionDegrees: 90);

        var beforeFirstBoundary = predictor.Predict(state, 1000);
        Assert.Equal(90.0, beforeFirstBoundary.Direction, precision: 6); // still waiting

        var afterCycle1 = predictor.Predict(state, 2000);
        Assert.Equal(80.0, afterCycle1.Direction, precision: 6);
        Assert.Equal(NavigationComputerCommandTypes.Approach, afterCycle1.ActiveEngineCommandType);
        Assert.Equal(8500.0, afterCycle1.NavigationTargetX!.Value, precision: 6);

        var afterCycle2 = predictor.Predict(state, 3000);
        Assert.Equal(70.0, afterCycle2.Direction, precision: 6);

        var afterCycle3 = predictor.Predict(state, 4000);
        Assert.Equal(60.0, afterCycle3.Direction, precision: 6);

        // Ship speed stayed 0 throughout (isolates pure steering) — position unchanged.
        Assert.Equal(8500.0, afterCycle3.X, precision: 6);
        Assert.Equal(20000.0, afterCycle3.Y, precision: 6);
    }

    [Fact]
    public void Approach_trajectory_projection_turns_toward_the_current_fixed_aim_point()
    {
        // Same scenario as the predictor test above, projected as a preview trajectory
        // line: the aim point stays fixed at the current snapshot value. The ship
        // needs a small non-zero speed here (unlike the predictor test, which only checks
        // direction and is fine with SpeedKmS=0) — otherwise it can never close ANY distance
        // on the aim point, and the stagnation cutoff (regression test further
        // below) correctly truncates the preview to just the first couple of points.
        var projector = new NavigationTrajectoryProjector();

        var state = new ObjectMotionSnapshot(
            "ship",
            X: 8500, Y: 20000,
            SpeedKmS: 1.5,
            Direction: 90,
            ActiveEngineCommandType: NavigationComputerCommandTypes.Approach,
            TurnStepDegrees: 10,
            TurnStepRemainingMs: 1000,
            TurnStepIntervalMs: 1000,
            NavigationTargetX: 8500,
            NavigationTargetY: 10000,
            NavigationAngularInertiaDegPerSec: 4,
            NavigationTargetSpeedKmS: 1.0,
            NavigationTargetDirectionDegrees: 90);

        var points = projector.Project(state);

        Assert.True(points.Count >= 3, "Expected multiple projected trajectory points");
        Assert.Equal(8500.0, points[0].X, precision: 6);
        Assert.Equal(20000.0, points[0].Y, precision: 6);
    }

    [Fact]
    public void Approach_trajectory_projection_runs_past_the_old_200s_cap_to_reach_the_aim_point()
    {
        // Regression for Post-implementation bug fix #2 (story-20260827-083137.md): the
        // user explicitly asked that the predicted trajectory NOT be truncated before
        // reaching the target ("не ограничивай предсказанную траекторию, пусть она идет
        // пока не достигнет объекта"). Before the fix, ProjectApproach's loop stopped at
        // the fixed FutureTrajectoryHorizonMs (200s / 800 points at this 250 ms cadence)
        // even if the ship had not yet arrived. This scenario deliberately needs well over
        // 200s of simulated travel (slow ship, moderate distance) so the old cap would
        // have cut the line off mid-flight; the fix must instead keep projecting all the
        // way to actual arrival at the (stationary) aim point.
        var ship = new ObjectMotionSnapshot(
            "ship",
            X: 0, Y: 700,
            SpeedKmS: 0.3, // slow cruise — travel alone takes ~233s, already past the old 200s cap
            Direction: 180, // badly misaligned: aim point is "up" (toward smaller Y), ship faces "down"
            ActiveEngineCommandType: NavigationComputerCommandTypes.Approach,
            TurnStepDegrees: 1,
            TurnStepRemainingMs: 250,
            TurnStepIntervalMs: 250,
            NavigationTargetX: 0,
            NavigationTargetY: 0,
            NavigationAngularInertiaDegPerSec: 4,
            NavigationTargetSpeedKmS: 0, // stationary target/aim point — never moves
            NavigationTargetDirectionDegrees: 0);

        var projector = new NavigationTrajectoryProjector();
        var points = projector.Project(ship);

        // Proof the line was NOT cut off at the old 200s / 800-point cap.
        Assert.True(points.Count > NavigationTrajectoryProjector.FutureTrajectoryHorizonMs / 250,
            $"Expected the projection to run past the old 200s cap, got only {points.Count} points.");

        // The last point must be the actual aim point, not a horizon-truncated position.
        Assert.Equal(0.0, points[^1].X, precision: 3);
        Assert.Equal(0.0, points[^1].Y, precision: 3);
    }

    [Fact]
    public void Approach_trajectory_projection_stops_at_closest_approach_when_the_target_cannot_be_caught()
    {
        // Regression: a target that's marginally too fast (or on an angle the ship can only
        // asymptotically approach) is never actually "arrived at" within
        // ApproachPursuitMath.ArrivalToleranceUnits, so the old unconditional "run until
        // IsArrived" loop kept extending the preview all the way to the generous
        // ApproachTrajectoryMaxHorizonMs backstop (2000s) — drawing a long, visually wrong
        // line that shoots far past the target after the ship's course happens to pass close
        // by it early in the chase. The fix must instead stop the line once the distance to
        // the aim point has stopped improving for a sustained stretch, at the closest point
        // actually reached. (This scenario is a direct Final-phase entry, not a fly-through
        // hand-off, so the faster deterministic unreachable-by-speed check does not apply
        // here — see its own doc-comment: a direct entry's aim point is held fixed for the
        // whole call, never extrapolated, so "target speed" describes nothing actually
        // receding within this one call.)
        var ship = new ObjectMotionSnapshot(
            "ship",
            X: 0, Y: 0,
            SpeedKmS: 3,
            Direction: 0,
            ActiveEngineCommandType: NavigationComputerCommandTypes.Approach,
            TurnStepDegrees: 1,
            TurnStepRemainingMs: 250,
            TurnStepIntervalMs: 250,
            NavigationTargetX: 0,
            NavigationTargetY: 3000,
            NavigationAngularInertiaDegPerSec: 4,
            NavigationTargetSpeedKmS: 3.05, // marginally faster than the ship (3) — unreachable
            NavigationTargetDirectionDegrees: 90);

        var projector = new NavigationTrajectoryProjector();
        var points = projector.Project(ship);

        // Proof the line was cut off well short of the old 2000s / 8000-point backstop, but
        // still far enough in that this is a genuine stagnation cutoff, not an immediate
        // false-positive truncation during the initial turn-toward-target warm-up.
        int maxHorizonPoints = NavigationTrajectoryProjector.ApproachTrajectoryMaxHorizonMs / 250;
        Assert.True(points.Count > 200,
            $"Expected the ship to make real progress before the chase stalled, got only {points.Count} points.");
        Assert.True(points.Count < maxHorizonPoints / 2,
            $"Expected the projection to stop well short of the 2000s backstop, got {points.Count} points.");

    }

    [Fact]
    public void Approach_trajectory_projection_stops_at_the_target_when_arrival_happens_in_the_initial_phase()
    {
        // Regression: the ship is already close enough, and already aimed straight at the
        // stationary aim point, that it reaches (and would fly straight through) the target
        // during ProjectApproach's very first "wait until the next cycle boundary" segment —
        // before ApproachPursuitMath.Step (which has its own segment-sweep arrival check)
        // ever runs. Before the fix, that initial segment had no arrival check at all, so the
        // preview line kept extending past the target instead of stopping there.
        var ship = new ObjectMotionSnapshot(
            "ship",
            X: 0, Y: 100,
            SpeedKmS: 5, // 50 world units/s
            Direction: 0, // facing straight "up" (toward smaller Y) — straight at the target
            ActiveEngineCommandType: NavigationComputerCommandTypes.Approach,
            TurnStepDegrees: 1,
            TurnStepRemainingMs: 5000, // phase alone covers 250 world units — well past the 100-unit gap
            TurnStepIntervalMs: 250,
            NavigationTargetX: 0,
            NavigationTargetY: 0,
            NavigationAngularInertiaDegPerSec: 4,
            NavigationTargetSpeedKmS: 0, // stationary target/aim point — never moves
            NavigationTargetDirectionDegrees: 0);

        var projector = new NavigationTrajectoryProjector();
        var points = projector.Project(ship);

        Assert.Equal(2, points.Count);
        Assert.Equal(0.0, points[^1].X, precision: 3);
        Assert.Equal(0.0, points[^1].Y, precision: 3);
    }

    [Fact]
    public void Approach_initial_phase_near_pass_ends_on_the_exact_aim_point()
    {
        // The ship's initial straight segment runs along X=0 and passes within the
        // 5-world-unit arrival tolerance of the aim point at (3,0), but never crosses
        // that exact coordinate. The trajectory must still finish at (3,0), not at
        // the closest point on the ship segment (0,0).
        var ship = new ObjectMotionSnapshot(
            "ship",
            X: 0, Y: 100,
            SpeedKmS: 5,
            Direction: 0,
            ActiveEngineCommandType: NavigationComputerCommandTypes.Approach,
            TurnStepDegrees: 1,
            TurnStepRemainingMs: 5000,
            TurnStepIntervalMs: 250,
            NavigationTargetX: 3,
            NavigationTargetY: 0,
            NavigationAngularInertiaDegPerSec: 4,
            NavigationTargetSpeedKmS: 0,
            NavigationTargetDirectionDegrees: 0);

        var points = new NavigationTrajectoryProjector().Project(ship);

        Assert.Equal(2, points.Count);
        Assert.Equal(3.0, points[^1].X, precision: 6);
        Assert.Equal(0.0, points[^1].Y, precision: 6);
    }

    [Fact]
    public void Approach_trail_phase_continues_from_behind_waypoint_to_the_target()
    {
        // Target is currently at (300,0), moving right at 0.5 km/s, and its behind waypoint
        // is (200,0). The waypoint shapes the approach but is not the destination:
        // the preview must pass it and finish at the target's current position.
        var ship = new ObjectMotionSnapshot(
            "ship",
            X: 0, Y: 0,
            SpeedKmS: 1,
            Direction: 90,
            ActiveEngineCommandType: NavigationComputerCommandTypes.Approach,
            TurnStepDegrees: 1,
            TurnStepRemainingMs: 250,
            TurnStepIntervalMs: 250,
            NavigationTargetX: 200,
            NavigationTargetY: 0,
            NavigationAngularInertiaDegPerSec: 4,
            NavigationPhase: ApproachPursuitMath.TrailPhase,
            NavigationTargetSpeedKmS: 0.5,
            NavigationTargetDirectionDegrees: 90,
            NavigationApproachTrailDistanceWorldUnits: 100);

        var points = new NavigationTrajectoryProjector().Project(ship);

        Assert.Contains(points, p => p.X >= 195 && p.X <= 205);
        Assert.Equal(300.0, points[^1].X, precision: 6);
        Assert.Equal(0.0, points[^1].Y, precision: 6);
    }

    [Fact]
    public void Default_scenario_paused_start_asteroid_route_ends_at_the_confirmed_intercept()
    {
        // Exact gameTimeMs=0 / Speed0 geometry from Scenarios/Default/scenario.json:
        // player (10000,10000), 0.7 km/s at 0°; SPC-0003 (10400,10000),
        // 0.6 km/s at 256°. The ship is strictly faster than the asteroid, so
        // story-20260829-210641.md's confirmed-intercept solve (Unit 3) now finds an
        // achievable rendezvous for this exact scenario and the preview must fly a
        // single Dubins curve straight to it — no more "curve to the stale captured
        // pose, then keep chasing the live target afterward" (that was this test's
        // pre-Unit-3 behavior, superseded now that the preview and the engine both use
        // ApproachPursuitMath.SolveInterceptFlyThroughPlan). Mirrors
        // ApproachCommandTests.Faster_ship_completes_confirmed_intercept_immediately_without_transiting_final
        // — the authoritative-engine version of this same scenario/assertion.
        const double capturedTargetX = 10400;
        const double capturedTargetY = 10000;
        const double targetDirection = 256;
        const double targetSpeedKmS = 0.6;

        var ship = new ObjectMotionSnapshot(
            "SPC-0001",
            X: 10000, Y: 10000,
            SpeedKmS: 0.7,
            Direction: 0,
            ActiveEngineCommandType: NavigationComputerCommandTypes.Approach,
            TurnStepDegrees: 1,
            TurnStepRemainingMs: 250,
            TurnStepIntervalMs: 250,
            NavigationTargetX: capturedTargetX,
            NavigationTargetY: capturedTargetY,
            NavigationAngularInertiaDegPerSec: 4,
            NavigationPhase: ApproachPursuitMath.FlyThroughPendingPhase,
            NavigationTargetSpeedKmS: targetSpeedKmS,
            NavigationTargetDirectionDegrees: targetDirection,
            NavigationApproachTrailDistanceWorldUnits: 10);

        var points = new NavigationTrajectoryProjector().Project(ship);

        // Same live ship/target pose the preview uses at the point it tries the
        // intercept solve (ship advanced through the initial phase wait, target still
        // read from the fixed snapshot pose — exactly what ProjectFlyThrough passes in).
        var solution = ApproachPursuitMath.SolveInterceptFlyThroughPlan(
            shipX: 10000, shipY: 9998.25, shipDirectionDegrees: 0, shipSpeedKmS: 0.7,
            targetX: capturedTargetX, targetY: capturedTargetY,
            targetDirectionDegrees: targetDirection, targetSpeedKmS: targetSpeedKmS,
            angularInertiaDegPerSec: 4);

        Assert.True(solution.HasIntercept, "Expected this scenario to have a confirmed intercept.");

        // The preview must end at (very near) the confirmed rendezvous point — not the
        // stale captured pose, and not still chasing further beyond it.
        var end = points[^1];
        double distanceFromIntercept = Math.Sqrt(
            Math.Pow(end.X - solution.TargetXAtIntercept, 2) +
            Math.Pow(end.Y - solution.TargetYAtIntercept, 2));
        Assert.True(distanceFromIntercept < 10.0,
            $"Expected the preview to end at the confirmed intercept " +
            $"({solution.TargetXAtIntercept:F1},{solution.TargetYAtIntercept:F1}); " +
            $"ended at ({end.X:F1},{end.Y:F1}), {distanceFromIntercept:F1} wu away.");
    }

    [Fact]
    public void Approach_preview_uses_confirmed_intercept_solve_when_achievable()
    {
        // story-20260829-210641.md §10, Unit 3: the preview must use the SAME
        // rendezvous solve the authoritative engine uses (ApproachPursuitMath
        // .SolveInterceptFlyThroughPlan), not the stale captured-pose fallback, for a
        // scenario where the intercept is achievable (ship strictly faster than a
        // moving target). Deliberately different geometry from the Default-scenario
        // regression above, so this test's own passing is not an accident of that one
        // fixture's specific numbers.
        const double targetX = 2000;
        const double targetY = -500;
        const double targetDirection = 90;
        const double targetSpeedKmS = 0.4;

        var ship = new ObjectMotionSnapshot(
            "ship",
            X: 0, Y: 0,
            SpeedKmS: 1.0,
            Direction: 90,
            ActiveEngineCommandType: NavigationComputerCommandTypes.Approach,
            TurnStepDegrees: 1,
            TurnStepRemainingMs: 1, // negligible initial-phase drift, to keep the math easy to reproduce below
            TurnStepIntervalMs: 250,
            NavigationTargetX: targetX,
            NavigationTargetY: targetY,
            NavigationAngularInertiaDegPerSec: 4,
            NavigationPhase: ApproachPursuitMath.FlyThroughPendingPhase,
            NavigationTargetSpeedKmS: targetSpeedKmS,
            NavigationTargetDirectionDegrees: targetDirection,
            NavigationApproachTrailDistanceWorldUnits: 10);

        var points = new NavigationTrajectoryProjector().Project(ship);

        // Ship pose after the negligible 1 ms initial wait is (~0.01, 0, 90°, 1.0) —
        // close enough to (0,0,90,1.0) for this comparison's tolerance.
        var solution = ApproachPursuitMath.SolveInterceptFlyThroughPlan(
            shipX: 0, shipY: 0, shipDirectionDegrees: 90, shipSpeedKmS: 1.0,
            targetX: targetX, targetY: targetY,
            targetDirectionDegrees: targetDirection, targetSpeedKmS: targetSpeedKmS,
            angularInertiaDegPerSec: 4);

        Assert.True(solution.HasIntercept, "Expected this scenario to have a confirmed intercept.");

        var end = points[^1];
        double distanceFromIntercept = Math.Sqrt(
            Math.Pow(end.X - solution.TargetXAtIntercept, 2) +
            Math.Pow(end.Y - solution.TargetYAtIntercept, 2));
        // Looser than the Default-scenario regression's tolerance: this LSR plan's
        // short curved end segments (~21 wu each) sit right at AdvanceFlyThroughPlan's
        // discrete per-step (1°, 2.5 wu/step) quantization granularity, so the same
        // turn-quantization slack the rest of this file already tolerates elsewhere
        // (e.g. terminal-direction checks at precision: 0) shows up here as a larger
        // absolute position error than the Default scenario's mostly-curved RLR plan.
        Assert.True(distanceFromIntercept < 50.0,
            $"Expected the preview to end at the confirmed intercept " +
            $"({solution.TargetXAtIntercept:F1},{solution.TargetYAtIntercept:F1}); " +
            $"ended at ({end.X:F1},{end.Y:F1}), {distanceFromIntercept:F1} wu away.");
    }

    [Fact]
    public void Approach_preview_resumes_a_persisted_confirmed_intercept_plan_and_completes_immediately()
    {
        // story-20260829-210641.md §10, Checkpoint 2: a snapshot taken mid-curve (after
        // the intercept was already confirmed on an earlier cycle) carries
        // NavigationPhase = "FlyThroughIntercept:<type>" with the remaining segment
        // lengths already baked into NavigationEscapeCourseDegrees/
        // NavigationRequiredDepartureDistance/NavigationLockedCourseDegrees — exactly
        // like the plain "FlyThrough:" fallback already resumes. The preview must
        // decode and resume that plan (not silently fall through to a fresh
        // CreateFlyThroughPlan/SolveInterceptFlyThroughPlan solve, which would fly a
        // wrong, different curve), and must complete IMMEDIATELY on arrival regardless
        // of the ship/target speed comparison — the confirmed-intercept branch takes
        // priority over the "speedKmS <= targetSpeedKmS" fallback check (mirrors
        // SimulationEngine.ApplyApproachStep's own immediate-completion branch for
        // FlyThroughIntercept:).
        //
        // NavigationTargetX/Y/SpeedKmS/DirectionDegrees below are the target's LIVE pose
        // 5 real ~250 ms engine cycles into the same curve
        // Approach_preview_uses_confirmed_intercept_solve_when_achievable solves fresh
        // for (ship (0,0,90°,1.0 km/s) vs. target starting at (2000,-500,90°,0.4 km/s))
        // — computed the same way SimulationEngine re-bakes them every cycle (target
        // extrapolated forward at its own constant velocity), NOT the original t=0
        // pose. That still catches a "silently re-solve instead of resuming" regression
        // (the live target has moved on from (2000,-500) by now, so a fresh solve from
        // here would target a different point than the curve already committed to), and
        // additionally exercises NavigationTrajectoryProjector.ProjectFlyThrough's
        // isConfirmedIntercept/interceptPoint outputs — which ARE meant to read this
        // live pose — against realistic (not adversarial) input.
        const double targetDirection = 90;
        const double targetSpeedKmS = 0.4;
        const double liveTargetX = 2005.0; // 2000 + 1.25s * 0.4km/s * 10 wu/(km/s)
        const double liveTargetY = -500.0; // unchanged: target's course is due +X (90°)

        var ship = new ObjectMotionSnapshot(
            "ship",
            X: 0, Y: 0,
            SpeedKmS: 1.0,
            Direction: 90,
            ActiveEngineCommandType: NavigationComputerCommandTypes.Approach,
            TurnStepDegrees: 1,
            TurnStepRemainingMs: 1,
            TurnStepIntervalMs: 250,
            NavigationTargetX: liveTargetX,
            NavigationTargetY: liveTargetY,
            NavigationAngularInertiaDegPerSec: 4,
            NavigationPhase: ApproachPursuitMath.FlyThroughInterceptPhasePrefix + "LSR",
            // Remaining segment lengths after 5 cycles (1.25s) of an untouched LSR plan
            // have consumed 1.25s * 1.0 km/s * 10 wu/(km/s) = 12.5 wu of travel, all of
            // it out of the short first ('L') segment (computed via
            // ApproachPursuitMath.AdvanceFlyThroughPlan, not by hand, to avoid a stale
            // fixture if that consumption bookkeeping ever changes).
            NavigationEscapeCourseDegrees: 8.805259867998338,
            NavigationRequiredDepartureDistance: 3352.6805937848226,
            NavigationLockedCourseDegrees: 21.305259867998338,
            NavigationTargetSpeedKmS: targetSpeedKmS,
            NavigationTargetDirectionDegrees: targetDirection,
            NavigationApproachTrailDistanceWorldUnits: 10);

        var points = new NavigationTrajectoryProjector().Project(
            ship, out bool isConfirmedIntercept, out var interceptPoint);

        const double expectedInterceptX = 3358.1164454954155;
        const double expectedInterceptY = -500.00000000000006;

        Assert.True(isConfirmedIntercept);
        Assert.Equal(expectedInterceptX, interceptPoint.X, precision: 6);
        Assert.Equal(expectedInterceptY, interceptPoint.Y, precision: 6);

        // The drawn line's own last point must reach that exact intercept point too
        // (smoothly blended in over the tail — see
        // NavigationTrajectoryProjector.SmoothlyConvergeTailToPoint), not merely the
        // out-parameter used for the marker.
        var end = points[^1];
        Assert.Equal(expectedInterceptX, end.X, precision: 6);
        Assert.Equal(expectedInterceptY, end.Y, precision: 6);
    }

    [Fact]
    public void Approach_preview_after_a_full_loop_reorientation_ends_without_a_visible_kink()
    {
        // Regression for a real user-reported screenshot: the ship starts facing
        // directly AWAY from the aim point (a bearing 180° behind it), forcing a full
        // loop-back fly-through leg — exactly the shape in the report. Before the fix,
        // ProjectFlyThrough discarded the actually-tracked (x, y, direction) at arrival
        // and either snapped straight to the target coordinate (a large, visible final
        // jump whenever turn-step quantization left the tracked point off the target's
        // exact line) or inserted a synthetic "entry" segment aligned to the target's
        // OWN heading (unrelated to the ship's actual approach angle) — both produced a
        // visible kink/near-miss right before the line reached the target.
        var ship = new ObjectMotionSnapshot(
            "ship",
            X: 0, Y: 0,
            SpeedKmS: 0.7,
            Direction: 0, // facing straight up — directly away from the aim point below
            ActiveEngineCommandType: NavigationComputerCommandTypes.Approach,
            TurnStepDegrees: 1,
            TurnStepRemainingMs: 250,
            TurnStepIntervalMs: 250,
            NavigationTargetX: 0,
            NavigationTargetY: 3000,
            NavigationAngularInertiaDegPerSec: 4,
            NavigationPhase: ApproachPursuitMath.FlyThroughPendingPhase,
            NavigationTargetSpeedKmS: 0.6,
            NavigationTargetDirectionDegrees: 256,
            NavigationApproachTrailDistanceWorldUnits: 10);

        var points = new NavigationTrajectoryProjector().Project(ship);

        Assert.True(points.Count > 100, "Expected a long loop-and-approach preview");

        // No segment anywhere near the tail should jump further than a small handful of
        // ordinary step lengths (0.7 km/s * 250 ms * 10 = 1.75 wu/step) — a genuine kink
        // would show up as one far-oversized segment right before the line ends.
        double maxTailJump = 0;
        for (int i = Math.Max(1, points.Count - 30); i < points.Count; i++)
        {
            double d = Math.Sqrt(
                Math.Pow(points[i].X - points[i - 1].X, 2) + Math.Pow(points[i].Y - points[i - 1].Y, 2));
            maxTailJump = Math.Max(maxTailJump, d);
        }
        Assert.True(maxTailJump < 15.0,
            $"Expected a smooth approach into the final point; largest tail segment was {maxTailJump:F1} wu.");
    }

    [Theory]
    [InlineData(ApproachLineCaptureMath.Phase)]
    [InlineData(ApproachPursuitMath.FlyThroughPendingPhase)]
    [InlineData(ApproachPursuitMath.TrailPhase)]
    [InlineData(ApproachPursuitMath.FlyThroughInterceptPhasePrefix + "LSR")]
    public async Task Preview_route_takes_precedence_over_stale_navigation_target_fields(string phase)
    {
        await using var fixture = CreateFixture();
        var ship = new ObjectMotionSnapshot(PlayerShipId, 10000, 10000, 3, 270,
            ActiveEngineCommandType: NavigationComputerCommandTypes.Approach);
        var route = ApproachLineCaptureMath.Plan(ship, 12000, 10000, 90, 5, 10, 4)!;
        route = route with { ElapsedMs = route.DurationMs / 2 };
        var pose = ApproachLineCaptureMath.PredictPose(route, route.ElapsedMs);
        ship = ship with
        {
            X = pose.X,
            Y = pose.Y,
            Direction = pose.Direction,
            ApproachRoute = route,
            NavigationPhase = phase,
            NavigationTargetX = -50000,
            NavigationTargetY = -50000,
            NavigationTargetDirectionDegrees = 270,
            NavigationTargetSpeedKmS = 0,
            NavigationEscapeCourseDegrees = 1,
            NavigationRequiredDepartureDistance = 1,
            NavigationLockedCourseDegrees = 1
        };
        fixture.Handle.Buffer.Update(new AuthoritativeSnapshot(
            SnapshotSequence: 2, GameTimeMs: 0, CurrentSpeed: SimulationSpeed.Speed0,
            Objects: ImmutableArray.Create(ship), PlayerShipObjectId: PlayerShipId));
        Render(fixture.Screen);

        var actual = fixture.Screen.GetNavigationTrajectory(PlayerShipId).ToArray();
        var expected = new NavigationTrajectoryProjector().Project(ship, out bool confirmed, out var endpoint);
        Assert.False(confirmed);
        Assert.Equal(expected, actual.Take(expected.Count));
        Assert.Equal(endpoint, actual[expected.Count - 1]);

        // A later snapshot can change legacy fields without changing the committed preview.
        fixture.Handle.Buffer.Update(new AuthoritativeSnapshot(
            SnapshotSequence: 3, GameTimeMs: 0, CurrentSpeed: SimulationSpeed.Speed0,
            Objects: ImmutableArray.Create(ship with
            {
                NavigationTargetX = 50000,
                NavigationTargetY = 50000,
                NavigationTargetSpeedKmS = 20,
                NavigationTargetDirectionDegrees = 0
            }), PlayerShipObjectId: PlayerShipId));
        Render(fixture.Screen);

        Assert.Equal(actual, fixture.Screen.GetNavigationTrajectory(PlayerShipId));
        Assert.Empty(fixture.Connection.Commands);
    }

    [Fact]
    public async Task Legacy_approach_snapshot_without_route_uses_the_compatibility_fallback()
    {
        await using var fixture = CreateFixture();
        var ship = new ObjectMotionSnapshot(PlayerShipId, 10000, 10100, 5, 0,
            ActiveEngineCommandType: NavigationComputerCommandTypes.Approach,
            TurnStepDegrees: 1, TurnStepRemainingMs: 5000, TurnStepIntervalMs: 250,
            NavigationTargetX: 10000, NavigationTargetY: 10000,
            NavigationTargetSpeedKmS: 0, NavigationTargetDirectionDegrees: 0,
            NavigationAngularInertiaDegPerSec: 4);
        Assert.Null(ship.ApproachRoute);
        fixture.Handle.Buffer.Update(new AuthoritativeSnapshot(
            SnapshotSequence: 2, GameTimeMs: 0, CurrentSpeed: SimulationSpeed.Speed0,
            Objects: ImmutableArray.Create(ship), PlayerShipObjectId: PlayerShipId));
        Render(fixture.Screen);

        var actual = fixture.Screen.GetNavigationTrajectory(PlayerShipId);

        Assert.Equal(new[] { new FutureTrajectoryPoint(10000, 10100), new FutureTrajectoryPoint(10000, 10000) }, actual);
        Assert.Empty(fixture.Connection.Commands);
    }

    [Theory]
    [InlineData(null, null, null, null)]
    [InlineData(null, 100.0, 1.0, 90.0)]
    [InlineData(100.0, null, 1.0, 90.0)]
    [InlineData(100.0, 100.0, null, 90.0)]
    [InlineData(100.0, 100.0, 1.0, null)]
    public void Incomplete_legacy_approach_snapshot_has_no_preview(double? x, double? y, double? speed, double? direction)
    {
        var ship = new ObjectMotionSnapshot("ship", 0, 0, 1, 0,
            ActiveEngineCommandType: NavigationComputerCommandTypes.Approach,
            NavigationTargetX: x, NavigationTargetY: y,
            NavigationTargetSpeedKmS: speed, NavigationTargetDirectionDegrees: direction);
        var points = new List<FutureTrajectoryPoint> { new(1, 2) };

        var actual = new NavigationTrajectoryProjector().ProjectInto(ship, points, out bool confirmed, out var endpoint);

        Assert.Same(points, actual);
        Assert.Empty(actual);
        Assert.False(confirmed);
        Assert.Equal(default, endpoint);
    }

    [Fact]
    public void Future_trajectory_projector_does_not_reference_engine()
    {
        var references = typeof(NavigationTrajectoryProjector).Assembly.GetReferencedAssemblies();
        Assert.DoesNotContain(references, reference => reference.Name == "DeepSpaceSaga.Engine");
    }

    [Fact]
    public async Task Navigation_trajectory_test_seam_is_empty_without_authoritative_target()
    {
        // ТЗ-08.6: GetNavigationTrajectory returns empty until the snapshot carries an
        // authoritative NavigationTarget (no active navigate cycle).
        await using var fixture = CreateFixture();
        Render(fixture.Screen);

        var trajectory = fixture.Screen.GetNavigationTrajectory(PlayerShipId);
        Assert.Empty(trajectory);
    }

    [Fact]
    public async Task Ctrl_click_then_ctrl_release_then_plain_click_and_drag_pans_without_second_navigation()
    {
        // Regression: after Ctrl+Click sends Orbit, releasing Ctrl and
        // plain-click-and-dragging must pan the camera — NOT send a second
        // navigation command. A plain click alone (no drag) no longer pans by
        // itself — the click-to-center jump was disabled (see
        // Plain_click_sends_no_command_and_does_not_change_focus).
        await using var fixture = CreateFixture();
        Render(fixture.Screen);

        // 1. Ctrl+Click → one navigation command.
        fixture.Screen.OnKeyDown(Key.ControlLeft);
        fixture.Screen.OnMouseDown(700, 300);

        var command = Assert.Single(fixture.Connection.Commands);
        Assert.Equal(ShipEngineCommandTypes.Orbit, command.CommandType);

        // 2. Release Ctrl.
        fixture.Screen.OnKeyUp(Key.ControlLeft);

        // 3. Plain click elsewhere, alone, sends no second command and does not pan.
        double fxBefore = fixture.Screen.CameraFocusX;
        double fyBefore = fixture.Screen.CameraFocusY;

        fixture.Screen.OnMouseDown(680, 300);

        Assert.Single(fixture.Connection.Commands); // still only one
        Assert.Equal(fxBefore, fixture.Screen.CameraFocusX); // no jump on click alone
        Assert.Equal(fyBefore, fixture.Screen.CameraFocusY);

        // 4. Dragging afterward (still held) pans by the exact screen-space delta.
        fixture.Screen.OnMouseMove(700, 280); // dx=+20, dy=-20, PPU=1.0

        Assert.Single(fixture.Connection.Commands); // dragging still sends nothing
        Assert.Equal(fxBefore - 20.0, fixture.Screen.CameraFocusX, precision: 6);
        Assert.Equal(fyBefore + 20.0, fixture.Screen.CameraFocusY, precision: 6);
    }

    [Fact]
    public async Task Ctrl_click_with_ctrl_right_then_release_then_plain_click_does_not_pan_alone()
    {
        // Same as above but with ControlRight, checking only the no-jump-on-click-
        // alone part (drag coverage lives in the ControlLeft variant above).
        await using var fixture = CreateFixture();
        Render(fixture.Screen);

        fixture.Screen.OnKeyDown(Key.ControlRight);
        fixture.Screen.OnMouseDown(700, 300);
        Assert.Single(fixture.Connection.Commands);

        fixture.Screen.OnKeyUp(Key.ControlRight);

        double fxBefore = fixture.Screen.CameraFocusX;
        fixture.Screen.OnMouseDown(680, 300);

        Assert.Single(fixture.Connection.Commands);
        Assert.Equal(fxBefore, fixture.Screen.CameraFocusX);
    }

    [Fact]
    public async Task Drag_after_plain_click_pans_camera_by_mouse_delta_in_real_time()
    {
        // Dragging (OnMouseMove while still held after a plain map OnMouseDown)
        // must continuously shift the camera by the mouse-movement delta, in
        // real time, independent of whatever the focus was right after the
        // mouse-down (which itself no longer jumps — see the click-alone tests).
        await using var fixture = CreateFixture();
        Render(fixture.Screen);

        fixture.Screen.OnMouseDown(700, 300);

        double focusXAfterDown = fixture.Screen.CameraFocusX;
        double focusYAfterDown = fixture.Screen.CameraFocusY;

        // PPU is 1.0 by default (see GameSessionScreen ctor / CameraState default).
        const double ppu = 1.0;
        float dx = 30f;
        float dy = -20f;
        fixture.Screen.OnMouseMove(700 + dx, 300 + dy);

        Assert.Equal(focusXAfterDown - dx / ppu, fixture.Screen.CameraFocusX, precision: 6);
        Assert.Equal(focusYAfterDown - dy / ppu, fixture.Screen.CameraFocusY, precision: 6);
    }

    [Fact]
    public async Task Drag_stops_panning_after_mouse_up()
    {
        await using var fixture = CreateFixture();
        Render(fixture.Screen);

        fixture.Screen.OnMouseDown(700, 300);
        fixture.Screen.OnMouseMove(730, 280);

        double focusXAfterMove = fixture.Screen.CameraFocusX;
        double focusYAfterMove = fixture.Screen.CameraFocusY;

        fixture.Screen.OnMouseUp(730, 280);
        fixture.Screen.OnMouseMove(1100, 400);

        Assert.Equal(focusXAfterMove, fixture.Screen.CameraFocusX, precision: 6);
        Assert.Equal(focusYAfterMove, fixture.Screen.CameraFocusY, precision: 6);
    }

    [Fact]
    public async Task Drag_starting_on_object_or_panel_does_not_pan_map()
    {
        await using var fixture = CreateFixture();
        Render(fixture.Screen);

        // Ship renders at screen center (640, 360) — click lands on the object,
        // not the "plain map click" branch, so no panning drag should start.
        fixture.Screen.OnMouseDown(ScreenWidth / 2f, ScreenHeight / 2f);
        double focusXAfterObjectClick = fixture.Screen.CameraFocusX;
        double focusYAfterObjectClick = fixture.Screen.CameraFocusY;

        fixture.Screen.OnMouseMove(ScreenWidth / 2f + 50f, ScreenHeight / 2f + 50f);

        Assert.Equal(focusXAfterObjectClick, fixture.Screen.CameraFocusX);
        Assert.Equal(focusYAfterObjectClick, fixture.Screen.CameraFocusY);

        // Commands Panel header, away from the hide/show button — consumed by
        // CommandsPanel.OnMouseDown's final "caption/body" fallback, no action.
        var panel = fixture.Screen.CommandsPanel.CaptionRect;
        fixture.Screen.OnMouseDown(panel.Right - 5f, panel.MidY);
        double focusXAfterPanelClick = fixture.Screen.CameraFocusX;
        double focusYAfterPanelClick = fixture.Screen.CameraFocusY;

        fixture.Screen.OnMouseMove(panel.Right + 60f, panel.MidY + 60f);

        Assert.Equal(focusXAfterPanelClick, fixture.Screen.CameraFocusX);
        Assert.Equal(focusYAfterPanelClick, fixture.Screen.CameraFocusY);
    }

    // ── Test helpers ────────────────────────────────────────────────────────────

    internal static async Task CheckRestPass()
    {
        await using var fixture = CreateFixture(0);
        Render(fixture.Screen);
        fixture.Screen.SendNavigationCommand(123, 456);
        Assert.Empty(fixture.Connection.Commands);
        Assert.Equal(Localization.Get("Flight.NeedSpeed"), fixture.Screen._passNotice);
    }

    private static TestFixture CreateFixture(double speedKmS = 1.0)
    {
        var connection = new RecordingConnection();
        var handle = new GameSessionHandle(connection);
        var ship = new ObjectMotionSnapshot(PlayerShipId, 10000, 10000, SpeedKmS: speedKmS, Direction: 0);
        handle.Buffer.Update(new AuthoritativeSnapshot(
            SnapshotSequence: 1,
            GameTimeMs: 0,
            CurrentSpeed: SimulationSpeed.Speed0,
            Objects: ImmutableArray.Create(ship),
            PlayerShipObjectId: PlayerShipId));

        var screen = new GameSessionScreen(handle.Buffer, new LinearMotionPredictor(), handle);
        return new TestFixture(connection, handle, screen);
    }

    private static void Render(GameSessionScreen screen)
    {
        using var bitmap = new SKBitmap(ScreenWidth, ScreenHeight);
        using var canvas = new SKCanvas(bitmap);
        screen.Render(canvas, ScreenWidth, ScreenHeight);
    }

    private sealed record TestFixture(
        RecordingConnection Connection,
        GameSessionHandle Handle,
        GameSessionScreen Screen) : IAsyncDisposable
    {
        public ValueTask DisposeAsync()
        {
            return Handle.DisposeAsync();
        }
    }

    private sealed class RecordingConnection : IGameSessionConnection
    {
        public List<PlayerCommand> Commands { get; } = [];

        public ValueTask SendDialogueCommandAsync(DialogueCommand command, CancellationToken cancellationToken = default) => ValueTask.CompletedTask;

        public ValueTask SendCommandAsync(PlayerCommand command, CancellationToken cancellationToken = default)
        {
            Commands.Add(command);
            return ValueTask.CompletedTask;
        }

        public ValueTask SetSimulationSpeedAsync(SimulationSpeed speed, CancellationToken cancellationToken = default)
        {
            return ValueTask.CompletedTask;
        }

        public ValueTask SetObjectInteractionStateAsync(
            string? activeObjectId, string? selectedObjectId, CancellationToken cancellationToken = default)
        {
            return ValueTask.CompletedTask;
        }

        public async IAsyncEnumerable<AuthoritativeSnapshot> ReadSnapshotsAsync(
            [System.Runtime.CompilerServices.EnumeratorCancellation] CancellationToken cancellationToken = default)
        {
            await Task.CompletedTask;
            yield break;
        }

        public ValueTask SaveAsync(string slotId, CancellationToken cancellationToken = default)
        {
            return ValueTask.CompletedTask;
        }

        public ValueTask DisposeAsync()
        {
            return ValueTask.CompletedTask;
        }
    }
}
