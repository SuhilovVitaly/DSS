using System.Text.Json;
using DeepSpaceSaga.Client.UI;
using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Engine;
using DeepSpaceSaga.Engine.LocalClient;
using DeepSpaceSaga.Engine.Scenario;

namespace DeepSpaceSaga.Client.Tests;

internal sealed class AlphaRestartPath : IAsyncDisposable
{
    private readonly DirectoryInfo _root = Directory.CreateTempSubdirectory();
    internal SimulationEngine Game { get; private set; }
    internal LocalGameSessionConnection Local { get; private set; }
    internal string FilePath => Path.Combine(_root.FullName, SaveSlotNaming.ToFileName(ChapterFaultCases.Slot));

    internal AlphaRestartPath(SimulationEngine game)
    {
        Game = game;
        Local = new(game, _root.FullName);
    }

    internal static AlphaRestartPath Start()
    {
        var game = SimulationEngine.CreateFromScenarioFile(Alpha6012.Settings,
            Path.Combine(TestPaths.ClientOutput, "Scenarios/AuroraV2/scenario.json"));
        Alpha6012.Choose(game, "enter", "scan", "hail", "report", "launch");
        return new(game);
    }

    internal static async Task<AlphaRestartPath> Paid()
    {
        await using var visit = new Alpha6012.Visit();
        await ChapterFaultCases.Exchange(visit);
        // The fixture ended before exchange. Continue in a fresh save directory.
        return new(SimulationEngine.CreateFromSaveFile(Alpha6012.Settings, visit.Slot));
    }

    private static string Facts(AuthoritativeSnapshot snapshot)
    {
        var c = snapshot.DemoCampaign!;
        var ship = snapshot.Objects.Single(o => o.ObjectId == snapshot.PlayerShipObjectId);
        var jobs = c.Transport?.StationJobs;
        var shop = c.Shop;
        return JsonSerializer.Serialize(new
        {
            snapshot.Scenario,
            snapshot.GameTimeMs,
            snapshot.MotionTimeMs,
            snapshot.PlayerCredits,
            snapshot.RescueShuttle,
            c.Survey,
            snapshot.PlayerCrewCount,
            snapshot.PlayerShipObjectId,
            ship.X,
            ship.Y,
            ship.IsDocked,
            ship.DockedStationObjectId,
            snapshot.ActiveDialogue?.CurrentNodeId,
            Modules = snapshot.InstalledModules.OrderBy(m => m.ModuleId).Select(m => new
            {
                m.ModuleId,
                m.ModuleTypeId,
                Cargo = m.Cargo.IsDefault ? [] : m.Cargo.ToArray()
            }).ToArray(),
            c.Lieutenant,
            c.Aurora,
            c.WreckScan,
            c.Revision,
            c.CommitSequence,
            Battle = c.BattleResults?.Stage,
            jobs?.Debt,
            jobs?.EarnedTokens,
            jobs?.Obligations,
            jobs?.CompletedOrders,
            jobs?.CompletedTrips,
            shop?.Slots,
            shop?.FreeCabins,
            shop?.FreeHoldKg,
            shop?.FuelKg,
            shop?.FoodDays,
            shop?.LightCarrier
        });
    }

    internal async Task CheckManualSave(DemoCampaignCommand? replay = null)
    {
        await Local.SaveAsync(ChapterFaultCases.Slot);
        await CheckCheckpoint(replay);
    }

    internal async Task CheckCheckpoint(DemoCampaignCommand? replay = null)
    {
        string[] Crew()
        {
            var world = Game.CaptureSaveState().GameState;
            return world.SpaceObjects.Single(o => o.ObjectId == world.PlayerShipObjectId).Crew?
                .Select(member => member.CrewId).Order().ToArray() ?? [];
        }

        var crew = Crew();
        var before = Facts(Game.CaptureSnapshot());
        await Local.DisposeAsync();
        var bytes = File.ReadAllBytes(FilePath);
        for (int i = 0; i < 2; i++)
        {
            var first = await ChapterFaultCases.Restart(FilePath);
            Assert.Equal(SimulationSpeed.Speed0, first.CurrentSpeed);
            Assert.Equal(before, Facts(first));
        }
        Assert.Equal(bytes, File.ReadAllBytes(FilePath));
        Game = SimulationEngine.CreateFromSaveFile(Alpha6012.Settings, FilePath);
        Local = new(Game, _root.FullName);
        Assert.Equal("normal", Game.PointOwner!.BranchKind);
        Assert.Equal(crew, Crew());
        if (replay != null)
        {
            var receipt = await Local.ExecuteDemoCampaignAsync(replay);
            Assert.True(receipt.Applied, receipt.Reason);
            Assert.Equal(before, Facts(Game.CaptureSnapshot()));
        }
    }

    internal async Task ActWithCheckpoint(DemoCampaignCommand command)
    {
        var receipt = await Local.ExecuteDemoCampaignAsync(command);
        Assert.True(receipt.Applied, receipt.Reason);
        await CheckCheckpoint(command);
    }

    internal async Task Equip()
    {
        await CheckManualSave();
        await ActWithCheckpoint(ChapterFaultCases.Buy(Game, "hull", ShopAction.Exchange));
        await ActWithCheckpoint(ChapterFaultCases.Buy(Game, "wreck", ShopAction.Install, "platform-1"));
        await ActWithCheckpoint(ChapterFaultCases.Buy(Game, "mukha", ShopAction.BuyDrone));
        await ActWithCheckpoint(ChapterFaultCases.Buy(Game, "shmel", ShopAction.BuyDrone));
        await ActWithCheckpoint(ChapterFaultCases.Buy(Game, "pilot", ShopAction.Hire));
    }

    internal async Task<StartTacticalBattleRequest> StartBattle(bool ambush)
    {
        var s = Game.CaptureSnapshot();
        var carrier = s.CarrierOperations!;
        var request = ambush ? SkiaWindow.OpeningBattleRequest(s.DemoCampaign!.Opening, carrier)! :
            new StartTacticalBattleRequest("base", 53, "aurora-belt")
            { SourceShipId = carrier.ShipId, ExpectedCarrierRevision = carrier.Revision, RequireBattleResults = true };
        var response = await Local.StartTacticalBattleAsync(request);
        Assert.True(response.Accepted);
        var file = File.ReadAllBytes(FilePath);
        await Assert.ThrowsAnyAsync<InvalidOperationException>(() => Local.SaveAsync(ChapterFaultCases.Slot).AsTask());
        Assert.Equal(file, File.ReadAllBytes(FilePath));
        await using var prior = LocalGameSessionConnection.CreateFromSaveFile(Alpha6012.Settings, FilePath);
        Assert.Null(await prior.GetTacticalBattleStateAsync());
        var restart = await prior.StartTacticalBattleAsync(request);
        Assert.True(restart.Accepted);
        Assert.Equal(response.State!.Phase, restart.State!.Phase);
        return request;
    }

    internal async Task FinishAmbush(bool victory)
    {
        var battle = Game.TacticalBattleSessionForTests!;
        var side = battle.Battle.Drones.Where(d => (d.Side != battle.PlayerSide) == victory).ToArray();
        foreach (var d in side.Skip(1)) d.Status = victory ?
            Engine.TacticalBattle.TacticalDroneStatus.Disabled : Engine.TacticalBattle.TacticalDroneStatus.Destroyed;
        Assert.True((await Local.DebugDestroyTacticalUnitAsync(new("end", battle.Id, battle.Revision, side[0].Id))).Accepted);
        if (!victory)
        {
            Assert.True(Game.CaptureSnapshot().DemoCampaign!.Aurora!.Terminal);
            await Local.DisposeAsync();
            Assert.Null(SaveSlotRepository.GetLatestValidSlot(_root.FullName, Alpha6012.Settings));
            Assert.Throws<InvalidDataException>(() => LocalGameSessionConnection.CreateFromSaveFile(Alpha6012.Settings, FilePath));
        }
    }

    public async ValueTask DisposeAsync()
    {
        await Local.DisposeAsync();
        _root.Delete(true);
    }
}
