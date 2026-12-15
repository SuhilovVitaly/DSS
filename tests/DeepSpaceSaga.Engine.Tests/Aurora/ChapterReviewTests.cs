using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Engine.Content;
using DeepSpaceSaga.Engine.LocalClient;
using DeepSpaceSaga.Engine.Scenario;
using System.Security.Cryptography;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace DeepSpaceSaga.Engine.Tests;

public sealed class Ep0053ChapterReviewTests
{
    private static void Reject(SimulationEngine game, DemoCampaignData changed)
    {
        var save = game.CaptureSaveState();
        var corrupted = save with { GameState = save.GameState with { DemoCampaign = changed } };
        Assert.Throws<ScenarioException>(() => game.LoadScenario(
            ScenarioLoader.LoadFromJson(ScenarioLoader.Serialize(corrupted), true, true), true));
        Assert.Equal(save.GameState.PlayerTokens, game.PlayerCredits);
        Assert.Equal(save.GameState.PlayerShipObjectId, game.PlayerShipObjectId);
    }

    [Fact]
    public void PaidInspectionCannotReopen()
    {
        using var game = ChapterFlow.Start();
        ChapterFlow.Freeport(game);
        var job = ChapterFlow.Accept(game, "inspection", "survey");
        ChapterFlow.At(game, job.Target!.X, job.Target.Y);
        Assert.True(ChapterFlow.Inspect(game, job).Applied);
        AuroraFlow.Reload(game);
        var data = game.CaptureSaveState().GameState.DemoCampaign!;
        var ledger = data.Ledger!;
        Reject(game, data with { Ledger = ledger with { Contracts = [job] } });
        Assert.False(ChapterFlow.Inspect(game, job).Applied);
        Assert.Equal(job.Payout, game.PlayerCredits);
    }

    [Fact]
    public void PassengerAndDeliveryContactMustAgreeWithLedger()
    {
        using var game = ChapterFlow.Start();
        ChapterFlow.Freeport(game);
        var passenger = ChapterFlow.Accept(game, "passenger");
        var data = game.CaptureSaveState().GameState.DemoCampaign!;
        Reject(game, data with { Ledger = null });
        foreach (long time in new[] { 1L, passenger.AcceptedAtGameTimeMs })
        {
            var fake = passenger with { FirstContactMs = time, ContactAtMs = time };
            var changed = data with { Ledger = data.Ledger! with { Contracts = [fake] } };
            var world = game.CaptureSaveState().GameState;
            Reject(game, changed with { ChapterCheckpoint = ChapterCheckpoint.Create(world.ScenarioContext!, changed, world.PlayerShipObjectId!) });
        }
        ChapterFlow.Pier(game);
        AuroraFlow.Reload(game);
        Assert.True(ChapterFlow.Deliver(game, passenger).Applied);
    }

    [Fact]
    public void PaymentRetainsDebtDeductionAfterReload()
    {
        using var game = ChapterFlow.Start();
        ChapterFlow.Freeport(game);
        var cargo = ChapterFlow.Accept(game, "cargo");
        Assert.True(game.ExecuteDemoCampaign(new CancelTransportCommand("cancel", game.CaptureSnapshot().DemoCampaign!.Revision, cargo.ContractId)).Applied);
        var passenger = ChapterFlow.Accept(game, "passenger");
        ChapterFlow.Pier(game);
        Assert.True(ChapterFlow.Deliver(game, passenger).Applied);
        AuroraFlow.Reload(game);
        var board = ChapterFlow.Board(game);
        Assert.Equal(0, board.Debt);
        Assert.Equal(passenger.Payout - 25, game.PlayerCredits);
        Assert.Equal(new OrderPayment(passenger.ContractId, 25, game.PlayerCredits),
            board.Obligations.Single(j => j.Type == "passenger").Payment);
    }

    [Fact]
    public void EarlierSave22WithoutItemizedPaymentsUpgradesOnNextSave()
    {
        using var game = ChapterFlow.Start();
        ChapterFlow.Freeport(game);
        var job = ChapterFlow.Accept(game, "inspection", "survey");
        ChapterFlow.At(game, job.Target!.X, job.Target.Y);
        Assert.True(ChapterFlow.Inspect(game, job).Applied);
        var save = game.CaptureSaveState();
        var world = save.GameState;
        var data = world.DemoCampaign!;
        string oldHash = Convert.ToHexString(SHA256.HashData(JsonSerializer.SerializeToUtf8Bytes(world.ScenarioContext!.AppliedEventIds)));
        var ledger = data.Ledger!;
        var prior = data with
        {
            ChapterCheckpoint = data.ChapterCheckpoint! with { EventHash = oldHash },
            Ledger = ledger with { Contracts = [ledger.Contracts.Single() with { Payment = null }] }
        };
        var legacy = save with { GameState = world with { DemoCampaign = prior } };
        game.LoadScenario(ScenarioLoader.LoadFromJson(ScenarioLoader.Serialize(legacy), true, true), true);
        var upgraded = game.CaptureSaveState().GameState.DemoCampaign!;
        Assert.NotEqual(oldHash, upgraded.ChapterCheckpoint!.EventHash);
        Reject(game, upgraded with { Ledger = ledger with { Contracts = [job] } });
        Assert.Equal(job.Payout, game.PlayerCredits);
    }

    [Fact]
    public void ScanCannotDisappearFromSave()
    {
        using var game = ChapterFlow.Start();
        ChapterFlow.BuyHull(game);
        ChapterFlow.Fit(game, "wreck");
        ChapterFlow.At(game, 160000, 490240);
        var state = game.CaptureSnapshot().DemoCampaign!;
        Assert.True(game.ExecuteDemoCampaign(new ScanWrecksCommand("first", state.Revision,
            state.WreckScan!.BeaconId, state.WreckScan.ModuleId!)).Applied);
        AuroraFlow.Reload(game);
        Reject(game, game.CaptureSaveState().GameState.DemoCampaign! with { ChapterComplete = null });
        Assert.True(game.CaptureSnapshot().DemoCampaign!.WreckScan!.ChapterComplete);
    }

    [Fact]
    public async Task FailedCheckpointBlocksSecondPurchaseUntilOriginalRetry()
    {
        using var game = ChapterFlow.Start();
        ChapterFlow.BuyHull(game);
        var folder = Directory.CreateTempSubdirectory();
        try
        {
            await using var local = new LocalGameSessionConnection(game, folder.FullName);
            var order = ChapterFlow.Order(game, "fuel", ShopAction.Refill);
            var original = ChapterFlow.Store(game);
            var before = game.PlayerCredits;
            local.SaveStageForTests = stage => { if (stage == "before_replace") throw new IOException(); };
            await Assert.ThrowsAsync<IOException>(() => local.ExecuteDemoCampaignAsync(order).AsTask());
            var another = ChapterFlow.Order(game, "fuel", ShopAction.Refill);
            Assert.False((await local.ExecuteDemoCampaignAsync(another)).Applied);
            Assert.Equal(DemoCampaignReasons.IdentityConflict, (await local.ExecuteDemoCampaignAsync(order with { Quantity = 2 })).Reason);
            local.SaveStageForTests = null;
            Assert.True((await local.ExecuteDemoCampaignAsync(order)).Applied);
            Assert.Equal(original.FuelKg + 1, ChapterFlow.Store(game).FuelKg);
            Assert.Equal(before - 2, game.PlayerCredits);
            Assert.Single(folder.GetFiles("*.json"));
        }
        finally { folder.Delete(true); }
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task ProfileAndScanPersistExactlyOnceAfterFailure(bool profile)
    {
        using var game = ChapterFlow.Start();
        DemoCampaignCommand command;
        if (profile) command = ChapterFlow.Form(game);
        else
        {
            ChapterFlow.BuyHull(game);
            ChapterFlow.Fit(game, "wreck");
            ChapterFlow.At(game, 160000, 490240);
            var state = game.CaptureSnapshot().DemoCampaign!;
            command = new ScanWrecksCommand("scan", state.Revision, state.WreckScan!.BeaconId, state.WreckScan.ModuleId!);
        }
        var dir = Directory.CreateTempSubdirectory();
        try
        {
            await using var local = new LocalGameSessionConnection(game, dir.FullName);
            local.SaveStageForTests = stage => { if (stage == "before_replace") throw new IOException(); };
            await Assert.ThrowsAsync<IOException>(() => local.ExecuteDemoCampaignAsync(command).AsTask());
            Assert.Empty(dir.GetFiles());
            var revision = game.CaptureSnapshot().DemoCampaign!.Revision;
            local.SaveStageForTests = null;
            Assert.True((await local.ExecuteDemoCampaignAsync(command)).Applied);
            using var saved = SimulationEngine.CreateFromSaveFile(AuroraFlow.Settings, Assert.Single(dir.GetFiles("*.json")).FullName);
            var restored = saved.CaptureSnapshot().DemoCampaign!;
            Assert.Equal(revision, restored.Revision);
            if (profile) Assert.NotNull(restored.Lieutenant);
            else Assert.True(restored.WreckScan!.ChapterComplete);
        }
        finally { dir.Delete(true); }
    }

    [Theory]
    [InlineData("cargo", "pier")]
    [InlineData("inspection", "survey")]
    [InlineData("passenger", "relay")]
    [InlineData("cargo", "drift")]
    public void RelativePointUsesActualOrder(string kind, string target)
    {
        using var game = ChapterFlow.Start();
        ChapterFlow.Freeport(game);
        PointCandidate Next() => game.PreparePoint(new(Guid.NewGuid(), Guid.Empty, game.ListScenarioPoints().Revision));
        using (var accepted = Next())
        using (var six = accepted.World)
            Assert.Equal(6, six.ListScenarioPoints().LastReached);
        var job = ChapterFlow.Accept(game, kind, target);
        using var returned = Next();
        using var port = returned.World;
        Assert.Equal(7, port.ListScenarioPoints().LastReached);
        Assert.Equal("completed", ChapterFlow.Board(port).Obligations.Single(j => j.ContractId == job.ContractId).Status);
        Assert.Equal("active", ChapterFlow.Board(game).Obligations.Single().Status);
    }

    [Fact]
    public void SurvivingLieutenantTakesReserveDrone()
    {
        using var game = ChapterFlow.Start();
        ChapterFlow.BuyHull(game);
        ChapterFlow.Drone(game);
        ChapterFlow.Drone(game, "shmel");
        var job = ChapterFlow.Accept(game, "base", "AR-BASE");
        ChapterFlow.At(game, job.Target!.X, job.Target.Y);
        var state = game.StartTacticalBattle(ChapterFlow.BaseRequest(game)).State!;
        var drone = state.Units.Single(u => u.Kind == TacticalUnitKind.Drone && u.Side == state.PlayerSide);
        Assert.True(game.DebugDestroyTacticalUnit(new("loss", state.BattleId, state.Revision, drone.Id)).Accepted);
        AuroraFlow.Reload(game);
        var spare = ChapterFlow.Store(game).Slots.Single(s => s.ItemId == "shmel");
        Assert.Equal(SimulationEngine.LieutenantId, spare.PilotId);
        Assert.True(spare.Operational);
    }

    [Theory]
    [InlineData("jobs", "requirement")]
    [InlineData("shop", "category")]
    [InlineData("shop", "layout")]
    [InlineData("shop", "fuel")]
    [InlineData("shop", "food")]
    public void RejectAmbiguousCatalog(string catalog, string fault)
    {
        var scope = ScenarioContent.Load(AuroraFlow.Root + "Scenarios/AuroraV2/scenario.json", "aurora")!;
        var temp = Directory.CreateTempSubdirectory();
        try
        {
            var folder = temp.CreateSubdirectory("Quests");
            var path = "Quests/" + catalog + ".json";
            var data = JsonNode.Parse(File.ReadAllText(Path.Combine(scope.Root, path)))!;
            var offers = data["offers"]!.AsArray();
            JsonNode Offer(string id) => offers.Single(i => i!["id"]!.ToString() == id)!;
            if (fault == "requirement") offers[0]!["requirements"] = "wing";
            else if (fault == "layout") Offer("shmel")["layoutId"] = Offer("mukha")["layoutId"]!.DeepClone();
            else Offer("kit")["category"] = fault;
            File.WriteAllText(Path.Combine(folder.FullName, catalog + ".json"), data.ToJsonString());
            var holder = scope with { Root = temp.FullName };
            if (catalog == "jobs")
            {
                var error = Assert.Throws<ScenarioException>(() => AuroraJobsCatalog.Read(holder));
                Assert.Contains(offers[0]!["id"]!.ToString(), error.Message);
            }
            else
            {
                var ships = temp.CreateSubdirectory("Ships");
                File.Copy(Path.Combine(scope.Root, scope.Manifest.LightCarrier!), Path.Combine(ships.FullName, "light-carrier.json"));
                var error = Assert.Throws<ScenarioException>(() => AuroraShopCatalog.Read(holder));
                Assert.Contains(fault == "layout" ? "shmel" : "kit", error.Message);
            }
        }
        finally { temp.Delete(true); }
    }
}
