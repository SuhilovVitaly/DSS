using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Motion;
using DeepSpaceSaga.Client.UI.Screens.GameSession;
using static DeepSpaceSaga.Client.UI.Screens.GameSession.GameSessionScreen;
using SkiaSharp;

namespace DeepSpaceSaga.Client.Tests;

public sealed class Ep0055ReviewTests
{
    private static readonly ObjectMotionSnapshot Ship = new("p", 0, 0, 1, 0);
    private static readonly EngineMotionLimitsSnapshot Motor = new(4, .25, 4);
    private static FlightFrame Frame(FlightRequest request, ObjectMotionSnapshot? target = null)
    {
        var state = new FlightState("a", "p", "m", request, target?.ObjectId);
        if (request.Mode == FlightModes.Route) state = RoutePlan.Select(state, 0);
        return new(state, Ship, target, .25, .25, 4, 4, 0, 0);
    }

    [Fact]
    public void BehindPassMatchesEngineEntry()
    {
        var frame = Frame(new(FlightModes.Route, Points: [new(0, 5)], FinalMode: FlightFinal.Pass));
        var line = NavigationTrajectoryProjector.ProjectRoute(frame);
        Assert.Equal(121083, line.Leg!.Value.Ms);
        Assert.Equal(121.083, line.Leg.Value.Km, 6);
        var end = line.Points[^1];
        Assert.Equal(1, double.Hypot(end.X, end.Y - 5), 6);
    }

    [Fact]
    public void VoyageCenterUsesReservationOnce()
    {
        var basis = new FlightFuelBasis(749, 200, 1, "voyage-command-1", "SPC-0005", 20);
        var ship = Ship with { SpeedKmS = 0, X = 11001, Y = 11001 };
        var station = new ObjectMotionSnapshot("SPC-0005", 11000, 10800, 0, 0);
        var world = new AuthoritativeSnapshot(1, 0, SimulationSpeed.Speed1, [ship, station], "p", FlightFuel: basis);
        var request = FreezePoint(new(11000, 10800));
        var frame = Frame(request) with { Ship = ship };
        var q = EstimateRoute(world, frame).Quote;
        Assert.Equal(20.10024875468, q.DistanceKm!.Value, 6);
        Assert.Equal(749m, q.FreeAfterKg);
        Assert.Equal(0m, q.ReservedAfterKg);
        Assert.Equal(1m, q.CostKg);
        Assert.Equal(q, EstimateRoute(world, frame).Quote);
        var dock = QuoteLeg(world, new(FlightModes.AutoDock), station.ObjectId, new(15, 15000));
        Assert.Equal(749m, dock.FreeAfterKg);
        var detour = QuoteLeg(world, FreezePoint(new(500, 0)), null, new(10, 10000));
        Assert.Equal(748.95m, detour.FreeAfterKg);
        Assert.Equal(1m, detour.ReservedAfterKg);
        var mixed = QuoteLeg(world, request with { Points = [new(11100, 11001), .. request.Points] },
            null, new(30.10024875468, 20000));
        Assert.Equal(748.95m, decimal.Round(mixed.FreeAfterKg!.Value, 2));
        Assert.Equal(0m, mixed.ReservedAfterKg);
        Assert.Equal(1m, world.FlightFuel!.ReservedKg);
    }

    [Fact]
    public void RenderUsesConfirmedMotorOnly()
    {
        var state = Frame(new(FlightModes.SetSpeed, SpeedMps: 1000)).State;
        var ship = Ship with { SpeedKmS = 0 };
        var world = new AuthoritativeSnapshot(1, 0, SimulationSpeed.Speed1, [ship], "p",
            InstalledModules: [new("m", "engine", "drive", 0, [], EngineMotion: Motor)], Flight: state);
        Assert.Equal(-1.25, PredictFlight(world, ship, 1000)!.Y, 8);
        Assert.Equal(.25, PredictFlight(world, ship, 1000)!.SpeedKmS, 8);
        Assert.Null(PredictFlight(world with { Flight = state with { Status = FlightStatus.Paused } }, ship, 1000));
        Assert.Null(PredictFlight(world, ship with { ObjectId = "other" }, 1000));
        var align = Frame(new(FlightModes.AlignTo, HeadingDeg: 90)).State;
        Assert.Equal(4, PredictFlight(world with { Flight = align }, ship, 1000)!.Direction, 6);
    }

    [Fact]
    public void EscapeProposalShowsRiskBeforeDispatch()
    {
        var request = new FlightRequest(FlightModes.Escape);
        Assert.True(NeedsProposal(request));
        var frame = Frame(request, new("danger", 0, 150, 1, 0));
        var preview = NavigationTrajectoryProjector.ProjectContact(frame);
        Assert.Equal("EscapeRisk", preview.Final.Phase);
        Assert.Equal(EscapePlan.Choose(frame).Heading, preview.Final.LeaderHeading);
        Assert.True(preview.Points.Count > 1);
        Assert.Null(frame.State.LeaderHeading);
    }

    [Theory]
    [InlineData(FlightModes.AutoDock)]
    [InlineData(FlightModes.Intercept)]
    public void ProposalSupportsIndependentArrivalToggles(string mode)
    {
        var request = new FlightRequest(mode);
        Assert.True(NeedsProposal(request) && HasProposalHelp(request));
        var bounds = ProposalHelpBounds(SKRect.Create(10, 6, 410, 198));
        Assert.True(bounds.Bottom < 204 - 38);
        var both = ToggleHelp(ToggleHelp(request, true), false);
        Assert.True(both.PauseInZone && both.SlowOnArrival);
        Assert.Equal(request with { PauseInZone = true }, ToggleHelp(both, true));
    }

    [Fact]
    public void DraftWarnsOnlyForUnavoidableOvershoot()
    {
        Assert.Equal("GoAroundWarning", DraftHint(FreezePoint(new(0, -10)), Ship, Motor));
        Assert.Equal("RouteHint", DraftHint(FreezePoint(new(0, -100)), Ship, Motor));
        Assert.Equal("RouteHint", DraftHint(new(FlightModes.Route, Points: [new(0, -10)], FinalMode: FlightFinal.Pass), Ship, Motor));
    }
}
