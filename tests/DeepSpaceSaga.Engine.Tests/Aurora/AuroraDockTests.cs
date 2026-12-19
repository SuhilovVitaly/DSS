using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Engine.Scenario;

namespace DeepSpaceSaga.Engine.Tests;

public sealed class AuroraDockTests
{
    private const string Port = "SPC-0002";

    [Theory]
    [InlineData(true, "asset:officer", "Rafael Ibarra")]
    [InlineData(true, "Images/Persons/M10/Whole/Etienne_Morel/OXBLOODAEGIS/portrait/indifference.png", "Rafael Ibarra")]
    [InlineData(false, "Images/Persons/W10/Whole/Marina_Ayala/OXBLOODAEGIS/portrait/indifference.png", "Marina Ayala")]
    [InlineData(false, "Images/Persons/W10/Whole/Marina_Ayala/IVORYFLIGHT/portrait/indifference.png", "Marina Ayala")]
    public void PreviousFreeportPortraitRestoresWithoutRelaxingFrameChecks(bool security, string old, string name)
    {
        using var game = ChapterFlow.Start();
        if (security) ChapterFlow.Dock(game);
        else ChapterFlow.Fly(game);
        var save = security ? game.CaptureSaveState() : game.CaptureSaveStateForTests(259200000, SimulationSpeed.Speed0, 864000);
        var world = save.GameState;
        var dialogue = world.DialogueState!;
        var current = dialogue.ActiveDialogue!;
        Assert.Equal(name, current.SpeakerDisplayName);
        Assert.Equal(security ? "asset:officer" : "Images/Persons/W11/Whole/Marina_Ayala/OXBLOODAEGIS/portrait/indifference.png",
            current.SpeakerPortraitImage);
        var legacy = current with { SpeakerPortraitImage = old, Frame = current.Frame! with { Portrait = old } };
        var objects = world.SpaceObjects.Select(o => o.ObjectId == Port && !security
            ? o with { StationCrew = [.. o.StationCrew!.Select(c => c.CrewId == "CHR-0003" ? c with { PortraitImage = old } : c)] }
            : o).ToList();
        void Load(DialogueState state) => game.LoadScenario(save with
        {
            GameState = world with { SpaceObjects = objects, DialogueState = dialogue with { ActiveDialogue = state } }
        }, true);
        Assert.Throws<ScenarioException>(() => Load(legacy with { SpeakerDisplayName = "changed" }));
        Load(legacy);
        var restored = game.CaptureSnapshot().ActiveDialogue!;
        Assert.Equal(current.SpeakerPortraitImage, restored.Frame!.Portrait);
        Assert.Equal(current.SpeakerPortraitImage, restored.SpeakerPortraitImage);
        Assert.Equal(current.CurrentNodeId, restored.CurrentNodeId);
        Assert.Equal(security ? "evidence" : "protocol", ChapterFlow.Choose(game, security ? "passage" : "identify").ActiveDialogue?.CurrentNodeId);
    }

    [Fact]
    public void FastFlightStopsAtFirstContactAndEachManualStep()
    {
        using var game = ChapterFlow.Start();
        ChapterFlow.Fly(game);
        var flight = game.CaptureSnapshot();
        Assert.Equal(200d, flight.Objects.Single(o => o.ObjectId == Port).DockingRangeKm);
        Assert.Null(flight.Objects.Single(o => o.ObjectId == game.PlayerShipObjectId).DockingRangeKm);
        var contact = game.CaptureSnapshotForTests(300000000, SimulationSpeed.Speed4, 1000000);
        Assert.Equal(864000, contact.MotionTimeMs);
        Assert.Equal(259200000, contact.GameTimeMs);
        Assert.Equal(SimulationSpeed.Speed0, contact.CurrentSpeed);
        Assert.Equal("arrival", contact.ActiveDialogue?.DialogueDefinitionId);
        Assert.Equal("Ева Ли", contact.ActiveDialogue!.Parameters["lieutenant"]);
        Assert.Equal("Marina Ayala", contact.ActiveDialogue.SpeakerDisplayName);
        Assert.Contains("W11/Whole/Marina_Ayala/", contact.ActiveDialogue.SpeakerPortraitImage);
        ChapterFlow.Choose(game, "identify");
        ChapterFlow.Choose(game, "help");
        game.LoadScenario(game.CaptureSaveState(), true);
        Assert.Equal("steps", ChapterFlow.Choose(game, "repeat").ActiveDialogue?.CurrentNodeId);
        var ready = ChapterFlow.Choose(game, "ready");
        Assert.Null(ready.ActiveDialogue);
        Assert.Equal(SimulationSpeed.Speed0, ready.CurrentSpeed);
        Request(game);
        Assert.False(game.RescueOrigin!.FirstDocked);
        Assert.False(game.RescueOrigin.AutoDock);
        foreach (string type in new[] { ShipEngineCommandTypes.SpeedSynchronization, ShipEngineCommandTypes.DirectionSynchronization })
        {
            var before = game.CaptureSnapshot();
            ChapterFlow.Send(game, "rescue-engine", type, Port);
            Assert.Equal(type, game.CaptureSnapshot().Objects.Single(o => o.ObjectId == game.PlayerShipObjectId).ActiveEngineCommandType);
            var stop = game.CaptureSnapshotForTests(before.GameTimeMs + 30000000, SimulationSpeed.Speed4, before.MotionTimeMs + 100000);
            Assert.Equal(SimulationSpeed.Speed0, stop.CurrentSpeed);
            Assert.Equal(1, stop.MotionTimeMs - before.MotionTimeMs);
            Assert.Null(stop.ActiveDialogue);
        }
        Request(game);
        Assert.Equal("freeport", game.CaptureSnapshot().ActiveDialogue?.DialogueDefinitionId);
        Assert.Equal("security", ChapterFlow.Choose(game, "accept_fee").ActiveDialogue?.DialogueDefinitionId);
    }

    [Fact]
    public void ReturnApproachSurvivesSaveAndAsksOnce()
    {
        using var game = ChapterFlow.Start();
        ChapterFlow.Freeport(game);
        ChapterFlow.Pier(game);
        Request(game);
        Assert.True(game.RescueOrigin!.AutoDock);
        var save = game.CaptureSaveState();
        Assert.True(save.GameState.ScenarioContext!.AutoDock);
        game.LoadScenario(save, true);
        Assert.True(game.RescueOrigin!.AutoDock, "restored");
        ChapterFlow.Advance(game, 50000);
        var permit = game.CaptureSnapshot();
        AssertPermit(game, permit);
        Assert.False(game.RescueOrigin!.AutoDock);
        Assert.Null(ChapterFlow.Choose(game, "refuse_fee").ActiveDialogue);
        ChapterFlow.Advance(game, 5000);
        Assert.Null(game.CaptureSnapshot().ActiveDialogue);
        Assert.False(game.CaptureSnapshot().Objects.Single(o => o.ObjectId == game.PlayerShipObjectId).IsDocked);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void AutomaticApproachFromOutsideUsesFuelAndCanBeCancelled(bool fromRest)
    {
        using var game = ChapterFlow.Start();
        ChapterFlow.Freeport(game);
        ChapterFlow.Pier(game);
        ChapterFlow.Advance(game, 120000);
        var start = game.CaptureSnapshot();
        var ship = start.Objects.Single(o => o.ObjectId == game.PlayerShipObjectId);
        var station = start.Objects.Single(o => o.ObjectId == Port);
        Assert.True(double.Hypot(ship.X - station.X, ship.Y - station.Y) > 2000);
        Request(game);
        Assert.True(game.RescueOrigin!.AutoDock);
        ChapterFlow.Send(game, "rescue-engine", ShipEngineCommandTypes.SpeedHold);
        Assert.False(game.RescueOrigin.AutoDock);
        if (fromRest)
        {
            ChapterFlow.Send(game, "rescue-engine", ShipEngineCommandTypes.SpeedSynchronization, Port);
            ChapterFlow.Advance(game, 1000);
        }
        Request(game);
        if (fromRest) ChapterFlow.Advance(game, 50);
        ChapterFlow.Advance(game, 200000);
        var end = game.CaptureSnapshot();
        AssertPermit(game, end);
        Assert.True(end.RescueShuttle!.FuelKg < start.RescueShuttle!.FuelKg);
        Assert.Null(ChapterFlow.Choose(game, "accept_fee").ActiveDialogue);
        Assert.True(game.CaptureSnapshot().Objects.Single(o => o.ObjectId == game.PlayerShipObjectId).IsDocked);
    }

    private static void AssertPermit(SimulationEngine game, AuthoritativeSnapshot snapshot)
    {
        var player = snapshot.Objects.Single(o => o.ObjectId == game.PlayerShipObjectId);
        var station = snapshot.Objects.Single(o => o.ObjectId == Port);
        Assert.True(snapshot.ActiveDialogue?.DialogueDefinitionId == "freeport",
            $"motion={snapshot.MotionTimeMs}, auto={game.RescueOrigin!.AutoDock}, cycle={player.ActiveEngineCommandType}, " +
            $"km={double.Hypot(player.X - station.X, player.Y - station.Y) / 10}, speed={player.SpeedKmS}, course={player.Direction}, fuel={snapshot.RescueShuttle?.FuelKg}");
    }

    private static void Request(SimulationEngine game)
    {
        game.ReceiveCommand(new(Guid.NewGuid().ToString("N"), 1, game.PlayerShipObjectId!, "rescue-bridge",
            NavigationComputerCommandTypes.Dock, TargetObjectId: Port));
        game.CaptureSnapshot();
    }
}
