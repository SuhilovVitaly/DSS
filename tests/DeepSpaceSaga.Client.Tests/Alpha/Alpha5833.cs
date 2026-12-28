using System.Text.Json;
using DeepSpaceSaga.Client.UI.Screens.GameSession;
using DeepSpaceSaga.Contracts;
using Silk.NET.Input;

namespace DeepSpaceSaga.Client.Tests;

public class Alpha5833
{
    private static AuthoritativeSnapshot Open(ManualManeuverInputTests.Fixture f)
    {
        var old = f.Session.Buffer.Latest!.Snapshot;
        var job = Alpha5832.Job("cargo");
        var snapshot = old with
        {
            SnapshotSequence = old.SnapshotSequence + 1,
            CurrentSpeed = SimulationSpeed.Speed4,
            DemoCampaign = new(1, 1, Transport: new() { StationJobs = new([], [job, Alpha5832.Job("other")], 95) })
        };
        f.Session.Buffer.Update(snapshot);
        f.Session.JournalCourse = new(snapshot.WorldRevision, snapshot.PlayerShipObjectId!, job.Target!, job.ContractId);
        f.Render();
        Assert.NotNull(f.Screen.CurrentFlightCard.Draft);
        return snapshot;
    }

    [Fact]
    public async Task JournalSendsContractAndOldRequestsStayUnbound()
    {
        var legacy = JsonSerializer.Deserialize<FlightRequest>("""{"Mode":"Route","Points":[{"X":756,"Y":130}]}""")!;
        Assert.True(legacy.HasValidRoute());
        Assert.True(legacy.ContractIds.IsDefault);
        var oldFlight = new FlightState("route", "ship", "engine", legacy);
        var restored = JsonSerializer.SerializeToElement(oldFlight).Deserialize<FlightState>()!;
        Assert.True(restored.Request.ContractIds.IsDefault);
        Assert.Equal(legacy.Points[0], Assert.Single(restored.Request.Points));
        Assert.False(JsonSerializer.SerializeToElement(legacy).TryGetProperty("ContractIds", out _));

        await using var f = new ManualManeuverInputTests.Fixture();
        Open(f);
        f.Screen.StartDraft(f.Screen.CurrentFlightCard.Draft!);
        var sent = JsonSerializer.SerializeToElement(Assert.Single(f.Commands).Flight);
        Assert.Equal("cargo", Assert.Single(sent.GetProperty("ContractIds").EnumerateArray()).GetString());
        Assert.Equal("cargo", Assert.Single(sent.Deserialize<FlightRequest>()!.ContractIds));
    }

    [Fact]
    public async Task PreviewOnly()
    {
        await using var f = new ManualManeuverInputTests.Fixture();
        var world = Open(f);
        var draft = f.Screen.CurrentFlightCard.Draft!;
        Assert.Equal(FlightFinal.Stop, draft.FinalMode);
        var target = Alpha5832.Job("cargo").Target!;
        var near = GameSessionScreen.FinishRoute(draft, FlightFinal.Near, draft.Points[0], objective: target);
        Assert.Equal(5d, near!.DistanceKm);
        Assert.Equal(FlightFinal.Pass, GameSessionScreen.FinishRoute(draft, FlightFinal.Pass, draft.Points[0])!.FinalMode);
        f.Screen.OnKeyDown(Key.Escape);
        f.Screen.StartDraft(draft);
        Assert.Null(f.Screen.CurrentFlightCard.Draft);
        Assert.Empty(f.Commands);
        Assert.Same(world, f.Session.Buffer.Latest!.Snapshot);
        SurveySignal signal = new("beacon", 44, 33, SurveySource.FleetBeacon);
        GameSessionHandle.Course course = new(world.WorldRevision, world.PlayerShipObjectId!, new(signal.Id, "beacon", "", 44, 33, 10));
        Assert.False(GameSessionScreen.CurrentCourse(course, world));
        var visible = world with
        {
            DemoCampaign = new(2, 2)
            {
                WreckScan = new(signal.Id, "module", "distance", RadiusKm: 10),
                Survey = new([], signal, new("station", 44, 33, SurveySource.StationEmission))
            }
        };
        Assert.True(GameSessionScreen.CurrentCourse(course, visible));
        Assert.False(GameSessionScreen.CurrentCourse(course with { Goal = course.Goal with { X = 45 } }, visible));
    }

    [Fact]
    public async Task DropExpiredTarget()
    {
        await using var f = new ManualManeuverInputTests.Fixture();
        var world = Open(f);
        var expired = Alpha5832.Job("cargo") with { Status = "failed", ReturnRequired = true };
        f.Session.Buffer.Update(world with
        {
            SnapshotSequence = world.SnapshotSequence + 1,
            DemoCampaign = new(2, 2, Transport: new() { StationJobs = new([], [expired, Alpha5832.Job("other")], 101) })
        });
        f.Screen.StartDraft(f.Screen.CurrentFlightCard.Draft!);
        Assert.Null(f.Screen.CurrentFlightCard.Draft);
        Assert.True(f.Screen.ConsumeJournalReturn());
        Assert.False(f.Screen.ConsumeJournalReturn());
        Assert.Empty(f.Commands);
    }

    [Fact]
    public async Task ExchangeClearsPreview()
    {
        await using var f = new ManualManeuverInputTests.Fixture();
        var world = Open(f);
        f.Session.Buffer.Update(world with { SnapshotSequence = world.SnapshotSequence + 1, PlayerShipObjectId = "carrier" });
        f.Render();
        Assert.Null(f.Screen.CurrentFlightCard.Draft);
        Assert.True(f.Screen.ConsumeJournalReturn());
        Assert.Empty(f.Commands);
    }
}
