using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Client.UI.Screens.GameSession;
using static DeepSpaceSaga.Client.UI.Screens.GameSession.GameSessionScreen;
using DeepSpaceSaga.Client.UI.Screens.Station;

namespace DeepSpaceSaga.Client.Tests;

public sealed class Ep0055Us0018Tk0003Tests
{
    private static AuroraTarget Goal => new("pier", "point", "", 756, 130, 5);
    private static void Open(ManualManeuverInputTests.Fixture f, AuroraTarget target)
    {
        var world = f.Session.Buffer.Latest!.Snapshot;
        var job = new JobObligation("job", "offer", "cargo", "port", "", 1, 0, 30, 0, 100, "active", "normal")
        { Target = target, ObjectiveId = target.Id };
        f.Session.Buffer.Update(world with
        {
            SnapshotSequence = world.SnapshotSequence + 1,
            DemoCampaign = new(1, 1, Transport: new() { StationJobs = new([], [job], 0) })
        });
        f.Session.JournalCourse = new(world.WorldRevision, world.PlayerShipObjectId!, target, job.ContractId);
        f.Render();
    }
    [Fact]
    public async Task PierSevenCoordinates()
    {
        await using var f = new ManualManeuverInputTests.Fixture();
        Open(f, Goal);
        var draft = f.Screen.CurrentFlightCard.Draft!;
        Assert.Equal(FlightFinal.Stop, draft.FinalMode);
        Assert.Equal(new FlightPoint(Goal.X, Goal.Y), Assert.Single(draft.Points));
        Assert.Null(f.Session.JournalCourse);
        f.Screen.CurrentFlightCard.Draft = null; f.Render(); Assert.Null(f.Screen.CurrentFlightCard.Draft);
    }

    [Fact]
    public async Task JournalDoesNotDeliver()
    {
        await using var f = new ManualManeuverInputTests.Fixture();
        Open(f, Goal); Open(f, Goal with { Id = "survey", X = 800 });
        Assert.Equal(800, f.Screen.CurrentFlightCard.Draft!.Points[0].X);
        Assert.Empty(f.Commands);
    }

    [Fact]
    public async Task NewShipModuleSelected()
    {
        var first = new InstalledModuleSnapshot("a", "module.engine.first", "A", 2, [ShipEngineCommandTypes.FlightOrder]);
        var world = new AuthoritativeSnapshot(1, 0, SimulationSpeed.Speed0, [], "ship", InstalledModules: [first]);
        Assert.Equal("a", CurrentMotor(world));
        Assert.Equal("b", CurrentMotor(world with { PlayerShipObjectId = "other", InstalledModules = [first with { ModuleId = "b" }] }));
        await using var f = new ManualManeuverInputTests.Fixture();
        f.Session.JournalCourse = new(f.Session.Buffer.Latest!.Snapshot.WorldRevision, "former", Goal);
        f.Render(); Assert.Null(f.Screen.CurrentFlightCard.Draft); Assert.Empty(f.Commands);
    }

    [Fact]
    public void CampaignLimitsView()
    {
        foreach (var km in new[] { 5d, 10d })
        {
            var goal = Goal with { RadiusKm = km };
            var request = AuroraShopScreen.JournalPoint(goal.X, goal.Y);
            var near = FinishRoute(request, FlightFinal.Near, request.Points[0], objective: goal)!;
            Assert.Equal(km, near.DistanceKm); Assert.Equal("Objective", near.RadiusSource);
            Assert.Equal(goal.Id, near.ObjectiveId); Assert.Equal(FlightFinal.Stop, request.FinalMode);
        }
    }
}
