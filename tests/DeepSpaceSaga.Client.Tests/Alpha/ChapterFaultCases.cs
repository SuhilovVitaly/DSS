using DeepSpaceSaga.Client.UI;
using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Engine;
using DeepSpaceSaga.Engine.LocalClient;
using DeepSpaceSaga.Engine.Scenario;

namespace DeepSpaceSaga.Client.Tests;

internal static class ChapterFaultCases
{
    internal const string Slot = SaveSlotNaming.ContinuationSlotId;

    internal static async Task<AuthoritativeSnapshot> Restart(string file)
    {
        await using var next = LocalGameSessionConnection.CreateFromSaveFile(Alpha6012.Settings, file);
        using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(12));
        await using var stream = next.ReadSnapshotsAsync(timeout.Token).GetAsyncEnumerator();
        Assert.True(await stream.MoveNextAsync());
        return stream.Current;
    }

    internal static DemoCampaignResponse Apply(SimulationEngine game, DemoCampaignCommand command)
    {
        var response = game.ExecuteDemoCampaign(command);
        Assert.True(response.Applied, response.Reason);
        return response;
    }

    internal static JobObligation Accept(SimulationEngine game, string type, string target = "pier")
    {
        var c = game.CaptureSnapshot().DemoCampaign!;
        var offer = c.Transport!.StationJobs!.Offers.Single(o => o.Type == type && o.ObjectiveId == target);
        Apply(game, new AcceptJobOfferCommand(Guid.NewGuid().ToString("N"), c.Revision, offer.Id));
        return game.CaptureSnapshot().DemoCampaign!.Transport!.StationJobs!.Obligations.Single(j => j.OfferId == offer.Id);
    }

    internal static void Pier(SimulationEngine game)
    {
        Alpha6012.Send(game, NavigationComputerCommandTypes.Undock, null);
        Alpha6012.Send(game, ShipEngineCommandTypes.SpeedHold, null);
        Alpha6012.Advance(game, 100000);
    }

    internal static void Home(SimulationEngine game)
    {
        Alpha6012.Send(game, ShipEngineCommandTypes.SpeedSynchronization);
        Alpha6012.Advance(game, 10000);
        Alpha6012.Send(game, NavigationComputerCommandTypes.Dock);
        Alpha6012.Choose(game, "accept_fee");
    }

    internal static ShopCommand Buy(SimulationEngine game, string item, ShopAction action, string? slot = null)
    {
        var shop = game.CaptureSnapshot().DemoCampaign!.Shop!;
        return new(Guid.NewGuid().ToString("N"), shop.Revision, shop.VisitId, item, action, slot, 1);
    }

    internal static async Task<ShopCommand> Exchange(Alpha6012.Visit v)
    {
        await v.Enter();
        var game = v.Game;
        var passenger = Accept(game, "passenger");
        var cargo = Accept(game, "cargo");
        Pier(game);
        foreach (var job in new[] { passenger, cargo })
            Apply(game, new HandoffCommand(job.ContractId, game.CaptureSnapshot().DemoCampaign!.Revision,
                job.ContractId, job.ObjectiveId!));
        Home(game);
        // Isolate the writer from the number of paid trips (covered separately by Alpha5941).
        var file = game.CaptureSaveState();
        game.LoadScenario(file with { GameState = file.GameState with { PlayerTokens = 5000 } }, true);
        await v.Local.SaveAsync(Slot);
        return Buy(game, "hull", ShopAction.Exchange);
    }

    internal static void At(SimulationEngine game, double x, double y)
    {
        Alpha6012.Send(game, NavigationComputerCommandTypes.Undock, null);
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

    internal static ScanWrecksCommand Scan(SimulationEngine game)
    {
        At(game, 160000, 490240);
        var c = game.CaptureSnapshot().DemoCampaign!;
        return new("scan", c.Revision, c.WreckScan!.BeaconId, c.WreckScan.ModuleId!);
    }

    internal static void Fail(string stage)
    {
        if (stage == "before_replace") throw new IOException("disk full");
    }
}
