using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Engine.Content;
using DeepSpaceSaga.Engine.TacticalBattle;

namespace DeepSpaceSaga.Engine.Tests;

internal static class ChapterFlow
{
    internal static SimulationEngine Start() => EngineContentLoader.CreateEngineFromScenarioFile(AuroraFlow.Settings,
        AuroraFlow.Root + "Scenarios/AuroraV2/scenario.json");

    internal static void Ready(SimulationEngine engine)
    {
        foreach (var choice in new[] { "enter", "scan", "hail", "report", "launch" })
        {
            var active = engine.CaptureSnapshot().ActiveDialogue!;
            Assert.Contains(active.Choices, c => c.ChoiceId == choice && c.Enabled);
            DialogueTests.Choose(engine, choice);
        }
        Assert.Equal(DemoOpeningPhase.ReadyForAmbush, engine.CaptureSnapshot().DemoCampaign!.Opening!.Phase);
    }

    internal static PrisonerSnapshot Interrogate(SimulationEngine engine, int disabled = 3)
    {
        var result = Win(engine, disabled);
        var prisoner = Assert.Single(result.Company!.Prisoners!.Prisoners);
        var close = new AcknowledgeBattleResultsCommand("close", result.Revision, result.BattleResults!.BattleId, true);
        var receipt = engine.ExecuteDemoCampaign(close);
        Assert.True(receipt.Applied, receipt.Reason);
        Assert.Equal(receipt, engine.ExecuteDemoCampaign(close));
        Assert.Equal(prisoner.Id, engine.CaptureSnapshot().ActiveDialogue!.ParticipantId);
        return prisoner;
    }

    internal static ConfirmLieutenantCommand Form(SimulationEngine game, int age = 29)
    {
        Confine(game);
        var snapshot = Choose(game, "wake");
        var dialogue = snapshot.ActiveDialogue!;
        var campaign = snapshot.DemoCampaign!;
        return new("profile", campaign.Revision, dialogue.InstanceId, dialogue.Revision,
            new("Ева", "Ли", age, campaign.LieutenantOptions!.Portraits[0], FleetSpecialty.Navigator));
    }

    internal static void Fly(SimulationEngine game)
    {
        var command = Form(game);
        var receipt = game.ExecuteDemoCampaign(command);
        Assert.True(receipt.Applied, receipt.Reason);
        Choose(game, "course");
        Choose(game, "fly");
    }

    internal static AuthoritativeSnapshot Choose(SimulationEngine game, string choice)
    {
        var active = game.CaptureSnapshot().ActiveDialogue!;
        game.ReceiveDialogueCommand(new(Guid.NewGuid().ToString("N"), DialogueAction.Choose, active.InstanceId, active.Revision, choice));
        var snapshot = game.CaptureSnapshot();
        if (choice == "accept_fee" && snapshot.ActiveDialogue is { Docking: { } p } sight)
        {
            game.ReceiveDialogueCommand(new(Guid.NewGuid().ToString("N"), DialogueAction.Choose, sight.InstanceId, sight.Revision, choice) { Docking = DockingReferenceRun.Finish(p) });
            snapshot = game.CaptureSnapshot();
        }
        return snapshot;
    }

    internal static void Dock(SimulationEngine game)
    {
        Fly(game);
        Arrive(game);
    }

    internal static void Arrive(SimulationEngine game, bool pending = false)
    {
        var arrival = game.CaptureSaveStateForTests(259200000, SimulationSpeed.Speed0, 864000);
        game.LoadScenario(arrival, true);
        Assert.Equal("arrival", game.CaptureSnapshot().ActiveDialogue?.DialogueDefinitionId);
        Assert.Equal("protocol", Choose(game, "identify").ActiveDialogue?.CurrentNodeId);
        Assert.Equal("guide", Choose(game, "help").ActiveDialogue?.CurrentNodeId);
        Assert.Null(Choose(game, "ready").ActiveDialogue);
        game.ReceiveCommand(new("sync", 1, game.CaptureSnapshot().PlayerShipObjectId!, "rescue-engine",
            ShipEngineCommandTypes.SpeedSynchronization, TargetObjectId: "SPC-0002"));
        var sync = game.CaptureSnapshot();
        Assert.DoesNotContain(sync.CommandResults, r => r.Status == CommandResultStatus.Rejected);
        var stopped = game.CaptureSaveStateForTests(262200000, SimulationSpeed.Speed0, 874000);
        game.LoadScenario(stopped, true);
        var pose = game.CaptureSnapshot().Objects.Single(o => o.ObjectId == game.PlayerShipObjectId);
        if (Math.Abs(pose.Direction) > 1e-6)
        {
            Send(game, "rescue-engine", ShipEngineCommandTypes.DirectionSynchronization, "SPC-0002");
            Advance(game, 20000);
        }
        foreach (var choice in new[] { "refuse_fee", "accept_fee" })
        {
            game.ReceiveCommand(new("dock-" + choice, 1, game.CaptureSnapshot().PlayerShipObjectId!, "rescue-bridge",
                NavigationComputerCommandTypes.Dock, TargetObjectId: "SPC-0002"));
            var request = game.CaptureSnapshot();
            Assert.True(request.ActiveDialogue?.DialogueDefinitionId == "freeport", string.Join(", ", request.CommandResults));
            if (pending && choice == "accept_fee") return;
            var after = Choose(game, choice);
            if (choice == "refuse_fee")
            {
                Assert.Null(after.ActiveDialogue);
                Assert.False(game.RescueOrigin!.FirstDocked);
            }
        }
        Assert.True(game.RescueOrigin!.FirstDocked);
        Assert.Equal("security", game.CaptureSnapshot().ActiveDialogue!.DialogueDefinitionId);
    }

    internal static void Freeport(SimulationEngine game, string section = "orders")
    {
        Dock(game);
        foreach (var id in new[] { "passage", "origin", "home", section }) Choose(game, id);
        Assert.Null(game.CaptureSnapshot().ActiveDialogue);
    }

    internal static void Confine(SimulationEngine engine, string question = "orders")
    {
        Interrogate(engine);
        DialogueTests.Choose(engine, "wait");
        DialogueTests.Choose(engine, question);
        DialogueTests.Choose(engine, "cell");
    }

    internal static DemoCampaignSnapshot Win(SimulationEngine engine, int disabled = int.MaxValue)
    {
        Ready(engine);
        var request = DemoEp0043Us0002Tk0003Tests.Request(engine, "chapter-start");
        var started = engine.StartTacticalBattle(request);
        Assert.True(started.Accepted);
        Assert.Equal(started.State!.BattleId, engine.StartTacticalBattle(request).State!.BattleId);
        var session = engine.TacticalBattleSessionForTests!;
        var enemies = session.Battle.Drones.Where(d => d.Side != session.PlayerSide).ToArray();
        foreach (var drone in enemies.Skip(1))
            drone.Status = disabled-- > 0 ? TacticalDroneStatus.Disabled : TacticalDroneStatus.Destroyed;
        Assert.True(engine.DebugDestroyTacticalUnit(new("last", session.Id, session.Revision, enemies[0].Id)).Accepted);
        return DemoEp0043Us0003Tk0003Tests.Open(engine);
    }

    internal static StationJobsSnapshot Board(SimulationEngine game) => game.CaptureSnapshot().DemoCampaign!.Transport!.StationJobs!;
    internal static JobObligation Accept(SimulationEngine game, string type, string objective = "pier")
    {
        var offer = Board(game).Offers.Single(o => o.Type == type && o.ObjectiveId == objective);
        var request = new AcceptJobOfferCommand(Guid.NewGuid().ToString("N"), game.CaptureSnapshot().DemoCampaign!.Revision, offer.Id);
        var response = game.ExecuteDemoCampaign(request);
        Assert.True(response.Applied, response.Reason);
        Assert.Equal(response, game.ExecuteDemoCampaign(request));
        return Board(game).Obligations.Single(o => o.OfferId == offer.Id);
    }

    internal static void Send(SimulationEngine game, string module, string type, string? target = null)
    {
        var id = Guid.NewGuid().ToString("N");
        game.ReceiveCommand(new(id, 1, game.CaptureSnapshot().PlayerShipObjectId!, module, type,
            TargetObjectId: target, SpeedDirection: type == ShipEngineCommandTypes.SpeedHold ? SpeedDirection.Accelerate : null,
            Active: type == ShipEngineCommandTypes.SpeedHold, Latched: type == ShipEngineCommandTypes.SpeedHold));
        var snapshot = game.CaptureSnapshot();
        Assert.DoesNotContain(snapshot.CommandResults, r => r.CommandId == id && r.Status == CommandResultStatus.Rejected);
        if (type == NavigationComputerCommandTypes.Dock)
            Assert.Equal("freeport", snapshot.ActiveDialogue?.DialogueDefinitionId);
    }

    internal static void Advance(SimulationEngine game, long ms)
    {
        var before = game.CaptureSnapshot();
        var saved = game.CaptureSaveStateForTests(before.GameTimeMs + ms * 300, SimulationSpeed.Speed0, before.MotionTimeMs + ms);
        game.LoadScenario(saved, true);
    }

    internal static void Pier(SimulationEngine game)
    {
        Send(game, "rescue-bridge", NavigationComputerCommandTypes.Undock);
        Send(game, "rescue-engine", ShipEngineCommandTypes.SpeedHold);
        Advance(game, 100000);
    }

    internal static DemoCampaignResponse Deliver(SimulationEngine game, JobObligation job, string? objective = null) =>
        game.ExecuteDemoCampaign(new HandoffCommand(Guid.NewGuid().ToString("N"), game.CaptureSnapshot().DemoCampaign!.Revision,
            job.ContractId, objective ?? job.ObjectiveId!));

    internal static DemoCampaignResponse Inspect(SimulationEngine game, JobObligation job, string? id = null) =>
        game.ExecuteDemoCampaign(new InspectPointCommand(Guid.NewGuid().ToString("N"),
            game.CaptureSnapshot().DemoCampaign!.Revision, job.ContractId, id ?? job.ObjectiveId!));

    internal static AuroraShop Store(SimulationEngine game) => game.CaptureSnapshot().DemoCampaign!.Shop!;
    internal static ShopCommand Order(SimulationEngine game, string item, ShopAction action, string? slot = null, int quantity = 1)
    {
        var shop = Store(game);
        return new(Guid.NewGuid().ToString("N"), shop.Revision, shop.VisitId, item, action, slot, quantity);
    }

    internal static void Return(SimulationEngine game)
    {
        Send(game, "rescue-engine", ShipEngineCommandTypes.SpeedSynchronization, "SPC-0002");
        Advance(game, 10000);
        Send(game, "rescue-bridge", NavigationComputerCommandTypes.Dock, "SPC-0002");
        Choose(game, "accept_fee");
        Assert.NotEmpty(Store(game).VisitId);
    }

    internal static void Trip(SimulationEngine game)
    {
        var people = Accept(game, "passenger");
        var freight = Accept(game, "cargo");
        Pier(game);
        Assert.True(Deliver(game, people).Applied);
        Assert.True(Deliver(game, freight).Applied);
        Return(game);
    }

    internal static void Funds(SimulationEngine game, long amount)
    {
        var save = game.CaptureSaveState();
        game.LoadScenario(save with { GameState = save.GameState with { PlayerTokens = amount } }, true);
    }

    internal static void BuyHull(SimulationEngine game, long amount = 5000)
    {
        Freeport(game);
        Trip(game);
        Funds(game, amount);
        var receipt = game.ExecuteDemoCampaign(Order(game, "hull", ShopAction.Exchange));
        Assert.True(receipt.Applied, receipt.Reason);
    }

    internal static void Fit(SimulationEngine game, string id, string slot = "platform-1", ShopAction action = ShopAction.Install)
    {
        var command = Order(game, id, action, slot);
        var receipt = game.ExecuteDemoCampaign(command);
        Assert.True(receipt.Applied, receipt.Reason);
        Assert.True(game.ExecuteDemoCampaign(command).Applied);
    }

    internal static void Drone(SimulationEngine game, string type = "mukha")
    {
        var command = Order(game, type, ShopAction.BuyDrone);
        var response = game.ExecuteDemoCampaign(command);
        Assert.True(response.Applied, response.Reason);
        Assert.True(game.ExecuteDemoCampaign(command).Applied);
    }

    internal static void At(SimulationEngine game, double x, double y)
    {
        Send(game, "rescue-bridge", NavigationComputerCommandTypes.Undock);
        var save = game.CaptureSaveState();
        var world = save.GameState;
        game.LoadScenario(save with
        {
            GameState = world with
            {
                SpaceObjects = world.SpaceObjects.Select(o => o.ObjectId == world.PlayerShipObjectId
                    ? o with { PositionX = x, PositionY = y } : o).ToArray()
            }
        }, true);
    }

    internal static StartTacticalBattleRequest BaseRequest(SimulationEngine game) =>
        DemoEp0043Us0002Tk0003Tests.Request(game, Guid.NewGuid().ToString("N")) with { Seed = 53, ScenarioId = "aurora-belt" };
}
