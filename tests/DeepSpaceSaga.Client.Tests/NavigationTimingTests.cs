using System.Diagnostics;
using DeepSpaceSaga.Client.UI.Screens.GameSession;
using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Motion;

namespace DeepSpaceSaga.Client.Tests;

public sealed class NavigationTimingTests
{
    [Theory]
    [InlineData(FlightModes.Route)]
    [InlineData(FlightModes.Intercept)]
    [InlineData(FlightModes.AlignTo)]
    [InlineData(FlightModes.Follow)]
    [InlineData(FlightModes.KeepDistance)]
    [InlineData(FlightModes.OrbitObject)]
    [InlineData(FlightModes.MatchVelocity)]
    [InlineData(FlightModes.AutoDock)]
    public async Task PendingPauseHoldsLastRenderedTimeUntilTheStoppedSnapshot(string mode)
    {
        await using var fixture = new ManualManeuverInputTests.Fixture();
        var world = fixture.Screen.FrameEvidenceSnapshot!;
        var flight = new FlightState("track", world.PlayerShipObjectId!, "motor",
            mode == FlightModes.Route ? new(mode, Points: [new(null, null, "rock")], FinalMode: FlightFinal.Pass, PilotSpeed: true)
                : new(mode, PilotSpeed: true), "rock");
        world = world with { Flight = flight, CurrentSpeed = SimulationSpeed.Speed1 };
        var pending = new SnapshotPrediction(new(world, 0), 3109, SimulationSpeed.Speed0, 0);
        long displayed = world.MotionTimeMs + 2800;
        Assert.Equal(2800, GameSessionScreen.HoldPendingFlightPause(pending, world, displayed)!.EffectivePredictionDeltaMs);
        var confirmed = pending with
        {
            BufferedSnapshot = new(world with { CurrentSpeed = SimulationSpeed.Speed0,
                SimulationTimeMs = world.SimulationTimeMs + 3100 }, 0), EffectivePredictionDeltaMs = 0
        };
        Assert.Same(confirmed, GameSessionScreen.HoldPendingFlightPause(confirmed, world, displayed));
        var resume = pending with { CurrentSpeed = SimulationSpeed.Speed1 };
        Assert.Same(resume, GameSessionScreen.HoldPendingFlightPause(resume, world, displayed));
        Assert.Same(pending, GameSessionScreen.HoldPendingFlightPause(pending,
            world with { Flight = flight with { Id = "other" } }, displayed));
    }

    [Theory]
    [InlineData(false, 53392, 78437)]
    [InlineData(true, 52461, 77268)]
    public async Task PortReadyCapsPredictionAtPhysicalStop(bool route, long current, long displayed)
    {
        await using var fixture = new ManualManeuverInputTests.Fixture();
        var world = fixture.Screen.FrameEvidenceSnapshot!;
        var flight = new FlightState("dock", fixture.Player.ObjectId, "motor",
            route ? new(FlightModes.Route, Points: [new(null, null, "port")], FinalMode: FlightFinal.Dock)
                : new(FlightModes.AutoDock), "port", Phase: "PortReady");
        var prediction = new SnapshotPrediction(new(world, 0), displayed - current, SimulationSpeed.Speed4, 0);
        var ready = new FlightStep(fixture.Player, flight, 0, 63500 - current);
        Assert.Equal(63500, current + GameSessionScreen.LimitPortPrediction(prediction, ready).EffectivePredictionDeltaMs);
        Assert.Same(prediction, GameSessionScreen.LimitPortPrediction(prediction, ready with
            { State = flight with { Phase = "Matching" } }));
    }

    [Fact]
    public async Task FastInterceptKeepsEtaAcrossPausedDistancePublication()
    {
        var start = new FlightFrame(new("fast", "p", "motor", new(FlightModes.Intercept,
            InterceptKind: FlightRequest.CoastIntercept, PilotSpeed: true), "rock", PilotTargetMps: 5900),
            new("p", 0, 0, 3.917, 0), new("rock", -240, 22, 1.331271157, 18.29956175), .04, .04, 6, 4, 0, 0);
        var cache = new ManeuverForecastCache();
        using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(10));
        var planned = cache.Get(start);
        while (planned.Leg == null)
        {
            await Task.Delay(5, timeout.Token);
            planned = cache.Get(start);
        }
        var confirmed = start with { State = start.State with { TravelledKm = 1 } };
        Assert.Same(planned, cache.Get(confirmed));
        Assert.NotSame(planned, cache.Get(confirmed with { Ship = start.Ship with { Direction = 180 } }));
        cache.Clear();
    }

    [Theory]
    [InlineData("Match")]
    [InlineData(FlightRequest.CoastIntercept)]
    public async Task SharedPredictionMatchesFullReplayAndResetsOnNewSnapshot(string kind)
    {
        await using var fixture = new ManualManeuverInputTests.Fixture();
        var world = fixture.Screen.FrameEvidenceSnapshot!;
        var ship = fixture.Player with { X = 0, Y = 0, SpeedKmS = 1.2, Direction = 305 };
        var target = world.Objects.Single(o => o.ObjectId != ship.ObjectId) with
        {
            X = 50, Y = 900, SpeedKmS = .8, Direction = 121
        };
        var motor = world.InstalledModules.First(m => m.EngineMotion != null);
        var order = new FlightState("track", ship.ObjectId, motor.ModuleId,
            new(FlightModes.Intercept, InterceptKind: kind, PilotSpeed: true), target.ObjectId, PilotTargetMps: 5000);
        world = world with { Objects = [ship, target], Flight = order, SimulationTimeMs = 13740 };
        var prediction = new GameSessionScreen.FlightPrediction();
        int count = 0;
        foreach (long t in new long[] { 11, 59, 117, 256, 1009, 3491, 11029, 24512, 701 })
        {
            var step = prediction.At(world, ship, t)!;
            Assert.Same(step, prediction.At(world, ship, t));
            Assert.Equal(++count, prediction.Calculations);
            var full = GameSessionScreen.PredictFlight(world, ship, t)!;
            Assert.InRange(ArrivalPlan.Range(step.Ship, full.X, full.Y), 0, .00001);
            Assert.InRange(Math.Abs(ArrivalPlan.Delta(full.Direction, step.Ship.Direction)), 0, .00001);
            Assert.Equal(full.SpeedKmS, step.Ship.SpeedKmS, 8);
        }
        var updated = world with { Flight = order with { PilotTargetMps = 0 } };
        var replacement = prediction.At(updated, ship, 701)!;
        Assert.Equal(++count, prediction.Calculations);
        Assert.True(replacement.Ship.SpeedKmS < ship.SpeedKmS);
    }

    [Fact]
    public async Task MatchingAfterThrottleDoesNotReplayTheEarlierBurn()
    {
        await using var fixture = new ManualManeuverInputTests.Fixture();
        var world = fixture.Screen.FrameEvidenceSnapshot!;
        var motor = world.InstalledModules.First(m => m.EngineMotion != null);
        // Exactly 20 seconds of acceleration to 1.8 km/s, then matching.
        // A high initial speed can now select a coasting turn instead.
        var ship = fixture.Player with { X = 0, Y = 0, SpeedKmS = 1, Direction = 0 };
        var target = new ObjectMotionSnapshot("other", 0, -391.25, .5, 0);
        var order = new FlightState("track", ship.ObjectId, motor.ModuleId,
            new(FlightModes.Intercept, InterceptKind: "Match", PilotSpeed: true), target.ObjectId, PilotTargetMps: 2000);
        var limits = motor.EngineMotion! with { AccelerationKmS2 = .04, MaxSpeedKmS = 6, TurnRateDegPerSec = 4 };
        world = world with
        {
            Objects = [ship, target], Flight = order, SimulationTimeMs = 13355,
            InstalledModules = [motor with { EngineMotion = limits }]
        };
        var prediction = new GameSessionScreen.FlightPrediction();
        foreach (long t in new long[] { 65, 18125, 19951, 20105, 20787, 22755, 25333 })
        {
            var step = prediction.At(world, ship, t)!;
            if (t < 20000) Assert.Equal(1800, step.State.PilotTargetMps!.Value, 6);
            else Assert.Equal("Matching", step.State.Phase);
            Assert.Equal(t, prediction.IntegratedMs);
            var full = GameSessionScreen.PredictFlight(world, ship, t)!;
            Assert.InRange(ArrivalPlan.Range(step.Ship, full.X, full.Y), 0, .00001);
            Assert.Equal(full.SpeedKmS, step.Ship.SpeedKmS, 8);
            Assert.Equal(t, step.UsedMs);
        }
    }

    [Theory]
    [InlineData(1.0, 6000.0)]
    [InlineData(5.0, null)]
    public async Task ApproachBetweenSnapshotsAdvancesOnlyByNewMotionTime(double speed, double? preset)
    {
        await using var fixture = new ManualManeuverInputTests.Fixture();
        var world = fixture.Screen.FrameEvidenceSnapshot!;
        var motor = world.InstalledModules.First(m => m.EngineMotion != null);
        var ship = fixture.Player with { X = 0, Y = 0, SpeedKmS = 1, Direction = 7 };
        var target = new ObjectMotionSnapshot("other", 200, -1900, speed, 0);
        var request = new FlightRequest(FlightModes.Route, Points: [new(null, null, target.ObjectId)],
            FinalMode: FlightFinal.Pass, PilotSpeed: true);
        var order = RoutePlan.Select(new("pass", ship.ObjectId, motor.ModuleId, request, PilotTargetMps: preset), 0);
        var limits = motor.EngineMotion! with { AccelerationKmS2 = .04, MaxSpeedKmS = 6, TurnRateDegPerSec = 4 };
        world = world with { Objects = [ship, target], Flight = order, SimulationTimeMs = 13355,
            InstalledModules = [motor with { EngineMotion = limits }] };
        var prediction = new GameSessionScreen.FlightPrediction();
        foreach (long t in new long[] { 17, 128, 941, 1029, 2340, 19178, 37005 })
        {
            var step = prediction.At(world, ship, t)!;
            var full = GameSessionScreen.PredictFlight(world, ship, t)!;
            Assert.InRange(ArrivalPlan.Range(step.Ship, full.X, full.Y), 0, 1e-7);
            Assert.Equal(full.Direction, step.Ship.Direction, 7);
            Assert.Equal(full.SpeedKmS, step.Ship.SpeedKmS, 8);
            Assert.Equal(t, prediction.IntegratedMs);
            Assert.Equal(t, step.UsedMs);
        }
    }

    [Fact]
    public async Task PauseConfirmationDuringPresentDoesNotRelabelTheDrawnFrame()
    {
        await using var fixture = new ManualManeuverInputTests.Fixture();
        var buffer = fixture.Session.Buffer;
        var initial = buffer.Latest!.Snapshot;
        var moving = initial with { CurrentSpeed = SimulationSpeed.Speed4, SnapshotSequence = initial.SnapshotSequence + 1 };
        buffer.Update(moving);
        fixture.Render();
        var paused = moving with { CurrentSpeed = SimulationSpeed.Speed0, SnapshotSequence = moving.SnapshotSequence + 1,
            SimulationTimeMs = moving.MotionTimeMs + 10 };
        buffer.Update(paused);
        Assert.Same(paused, buffer.Latest!.Snapshot);
        Assert.Same(moving, fixture.Screen.RenderedFrameSnapshot);
        fixture.Render();
        Assert.Same(paused, fixture.Screen.RenderedFrameSnapshot);
    }

    [Fact]
    public async Task UnsentPassStartsAtCurrentShipInsteadOfFlyingRetroactively()
    {
        long now = 0;
        var buffer = new SnapshotBuffer(() => now);
        await using var fixture = new ManualManeuverInputTests.Fixture(buffer);
        var world = buffer.Latest!.Snapshot;
        var ship = fixture.Player;
        buffer.Update(world with { CurrentSpeed = SimulationSpeed.Speed4, SnapshotSequence = world.SnapshotSequence + 1 });
        fixture.Render();
        now += Stopwatch.Frequency / 5;
        var request = new FlightRequest(FlightModes.Route, Points: [new(ship.X + 900, ship.Y + 350)],
            PilotSpeed: true, HeadingDeg: 90, FinalMode: FlightFinal.Pass);
        fixture.Screen.CurrentFlightCard.Draft = request;
        fixture.Render();
        var at = new LinearMotionPredictor().Predict(ship, 5000);
        var motor = world.InstalledModules.First(m => m.EngineMotion != null);
        var order = RoutePlan.Select(new("preview", ship.ObjectId, motor.ModuleId, request), 0);
        var limits = motor.EngineMotion!;
        var route = PilotNavigation.PlanApproachTo(new(order, at, null, limits.AccelerationKmS2, limits.AccelerationKmS2,
            limits.MaxSpeedKmS, limits.TurnRateDegPerSec, 5000, 0))!;
        Assert.Equal((long)Math.Ceiling(route.DurationMs), fixture.Screen.NavigationEtaMs);
        Assert.Empty(fixture.Commands);
    }
}
