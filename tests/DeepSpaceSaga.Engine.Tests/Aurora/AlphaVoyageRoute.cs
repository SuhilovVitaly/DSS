using DeepSpaceSaga.Contracts;
using Xunit.Abstractions;

namespace DeepSpaceSaga.Engine.Tests;

internal sealed class AlphaVoyageRoute : IDisposable
{
    private readonly SimulationEngine _game = Ep0053Us0020Tk0003Tests.Create();
    private readonly AlphaVoyageLedger _log;
    private StationJobsSnapshot Board => ChapterFlow.Board(_game);
    private AuroraShop Shop => ChapterFlow.Store(_game);
    private DemoCampaignSnapshot Campaign => _game.CaptureSnapshot().DemoCampaign!;
    public void Dispose() => _game.Dispose();

    internal AlphaVoyageRoute(ITestOutputHelper output)
    {
        _log = new(_game, output);
        ChapterFlow.Ready(_game);
        var start = _game.StartTacticalBattle(DemoEp0043Us0002Tk0003Tests.Request(_game, "ambush"));
        Assert.True(start.Accepted);
        var battle = start.State!;
        for (int turn = 0; turn < 500 && battle.Phase != TacticalBattlePhase.Over; turn++)
        {
            string id = Guid.NewGuid().ToString("N");
            var step = battle.Phase == TacticalBattlePhase.Move
                ? _game.MoveTacticalBattle(new(id, battle.BattleId, battle.Revision))
                : _game.FireTacticalBattle(new(id, battle.BattleId, battle.Revision,
                    [.. battle.Targets.Select(t => new TacticalFireTarget(t.DroneId, t.DefaultTargetId))]));
            Assert.True(step.Accepted, step.Code.ToString());
            battle = step.State!;
        }
        Assert.Equal(TacticalBattlePhase.Over, battle.Phase);
        var outcome = DemoEp0043Us0003Tk0003Tests.Open(_game);
        Assert.Single(outcome.Company!.Prisoners!.Prisoners);
        Apply(new AcknowledgeBattleResultsCommand("done", outcome.Revision, outcome.BattleResults!.BattleId, true));
        foreach (var id in new[] { "wait", "orders", "cell", "wake" }) ChapterFlow.Choose(_game, id);
        var form = _game.CaptureSnapshot().ActiveDialogue!;
        Apply(new ConfirmLieutenantCommand("profile", Campaign.Revision, form.InstanceId, form.Revision,
            new("Eva", "Li", 29, Campaign.LieutenantOptions!.Portraits[0], FleetSpecialty.Navigator)));
        ChapterFlow.Choose(_game, "course");
        ChapterFlow.Choose(_game, "fly");
        ChapterFlow.Arrive(_game);
        foreach (var id in new[] { "passage", "origin", "home", "orders" }) ChapterFlow.Choose(_game, id);
        Assert.Equal(0, _game.PlayerCredits);
        _log.Trace("seed=53 first port");
    }

    private void Apply(DemoCampaignCommand command)
    {
        var response = _game.ExecuteDemoCampaign(command);
        Assert.True(response.Applied, $"{command} rejected: {response.Reason}");
    }

    private string Pilot(FlightRequest request)
    {
        string id = Guid.NewGuid().ToString("N");
        _game.ReceiveCommand(new(id, 1, Shop.ShipId, "rescue-engine", ShipEngineCommandTypes.FlightOrder, Flight: request));
        var snapshot = _game.CaptureSnapshot();
        Assert.DoesNotContain(snapshot.CommandResults, c => c.CommandId == id && c.Status == CommandResultStatus.Rejected);
        return id;
    }

    private void StopAt(double x, double y, string label, bool pause = false)
    {
        string route = Pilot(new(FlightModes.Route, Points: [new(x, y)], FinalMode: FlightFinal.Stop, PilotSpeed: true));
        Assert.Equal(route, _game.CaptureSnapshot().Flight!.Id);
        double speed = _game.CaptureSnapshot().InstalledModules.Single(m => m.ModuleId == "rescue-engine").EngineMotion!.MaxSpeedKmS;
        Pilot(new(FlightModes.SetSpeed, SpeedMps: speed * 1000));
        if (pause)
        {
            ChapterFlow.Advance(_game, 20000);
            Pilot(new(FlightModes.Pause, ExpectedId: route));
            Assert.Equal(FlightStatus.Paused, _game.CaptureSnapshot().Flight!.Status);
            AuroraFlow.Reload(_game);
            Pilot(new(FlightModes.Resume, ExpectedId: route));
            _log.Trace("resumed");
        }
        var pose = _game.CaptureSnapshot().Objects.Single(o => o.ObjectId == _game.PlayerShipObjectId);
        long duration = (long)Math.Ceiling(double.Hypot(pose.X - x, pose.Y - y) * 100 / speed) + 60000;
        ChapterFlow.Advance(_game, duration);
        _log.Trace(label);
        var end = _game.CaptureSnapshot();
        Assert.Equal(FlightStatus.Completed, end.Flight!.Status);
        var ship = end.Objects.Single(o => o.ObjectId == end.PlayerShipObjectId);
        Assert.InRange(double.Hypot(ship.X - x, ship.Y - y), 0, 5);
    }

    private void Return()
    {
        var station = Campaign.Survey!.StationSignal;
        StopAt(station.X, station.Y, "port approach");
        _game.ReceiveCommand(new(Guid.NewGuid().ToString("N"), 1, Shop.ShipId, "rescue-bridge",
            NavigationComputerCommandTypes.Dock, TargetObjectId: "SPC-0002"));
        if (_game.CaptureSnapshot().ActiveDialogue == null) ChapterFlow.Advance(_game, 60000);
        Assert.Equal("freeport", _game.CaptureSnapshot().ActiveDialogue?.DialogueDefinitionId);
        Assert.Null(ChapterFlow.Choose(_game, "accept_fee").ActiveDialogue);
        Assert.NotEmpty(Shop.VisitId);
        _log.Trace("docked");
    }

    private void Buy(string id, ShopAction action, int quantity = 1)
    {
        if (quantity <= 0) return;
        var offer = Shop.Offers.Single(i => i.Id == id);
        string? slot = action is ShopAction.Install or ShopAction.Replace ? "platform-1" : null;
        Apply(ChapterFlow.Order(_game, id, action, slot, quantity));
        _log.Debit($"{id} x{quantity}", offer.Due * quantity);
    }

    private void Refill(int fuel, int meals)
    {
        Buy("fuel", ShopAction.Refill, (int)decimal.Ceiling(fuel - Shop.FuelKg));
        Buy("food", ShopAction.Refill, meals - Shop.FoodDays);
    }

    private void WaitForBoard()
    {
        if (Board.Offers.Any(o => o.Type == "cargo" && o.ObjectiveId == "pier")) return;
        var wait = (86400000 - Board.ObservedAtGameTimeMs % 86400000 + 299) / 300;
        ChapterFlow.Advance(_game, wait);
        _log.Trace($"wait motionMs={wait}");
    }

    private void HandOver(JobObligation job)
    {
        long debt = Board.Debt;
        var result = job.Type == "inspection" ? ChapterFlow.Inspect(_game, job) : ChapterFlow.Deliver(_game, job);
        Assert.True(result.Applied, $"{job.ContractId}: {result.Reason}");
        _log.Paid(job, debt);
    }

    private void Trip(int orders, bool pause = false)
    {
        WaitForBoard();
        int trips = Board.CompletedTrips;
        if (trips > 0) Refill(26, 7);
        var passenger = orders >= 2 ? ChapterFlow.Accept(_game, "passenger") : null;
        var cargo = orders >= 2 ? ChapterFlow.Accept(_game, "cargo") : null;
        var survey = orders != 2 ? ChapterFlow.Accept(_game, "inspection", "survey") : null;
        _log.Trace("loaded");
        ChapterFlow.Send(_game, "rescue-bridge", NavigationComputerCommandTypes.Undock);
        if (passenger?.Target is { } pier)
        {
            StopAt(pier.X, pier.Y, "pier", pause);
            HandOver(passenger);
            AuroraFlow.Reload(_game);
            HandOver(cargo!);
        }
        if (survey?.Target is { } target)
        {
            StopAt(target.X, target.Y, "survey");
            HandOver(survey);
        }
        Return();
        Assert.Equal(trips + 1, Board.CompletedTrips);
    }

    private bool CanEquip(int kg, int food)
    {
        var before = _game.CaptureSaveState();
        using var trial = Ep0053Us0020Tk0003Tests.Create();
        trial.LoadScenario(before, true);
        bool Try(string item, ShopAction action, int quantity = 1)
        {
            if (quantity <= 0) return true;
            var response = trial.ExecuteDemoCampaign(ChapterFlow.Order(trial, item, action,
                action == ShopAction.Install ? "platform-1" : null, quantity));
            if (!response.Applied) _log.Trace($"trial blocked {item} {response.Reason}");
            return response.Applied;
        }
        bool ok = (Shop.LightCarrier || Try("hull", ShopAction.Exchange)) &&
            Try("wreck", ShopAction.Install) && Try("fuel", ShopAction.Refill, (int)decimal.Ceiling(kg - Shop.FuelKg)) &&
            Try("food", ShopAction.Refill, food - Shop.FoodDays);
        if (ok)
        {
            Assert.True(ChapterFlow.Store(trial).Goal!.Installed);
            _log.Trace($"trial ready kg={kg} food={food} remaining={trial.PlayerCredits}");
        }
        Assert.Equal(before.GameState.PlayerTokens, _game.PlayerCredits);
        return ok;
    }

    private void Scan(bool returnHome)
    {
        ChapterFlow.Send(_game, "rescue-bridge", NavigationComputerCommandTypes.Undock);
        var beacon = Campaign.Survey!.LocalBeacon;
        decimal start = Shop.FuelKg;
        StopAt(beacon.X, beacon.Y, "beacon");
        AuroraFlow.Reload(_game);
        var scan = Campaign.WreckScan!;
        Assert.Null(scan.Blocker);
        var command = new ScanWrecksCommand("scan", Campaign.Revision, scan.BeaconId, scan.ModuleId!);
        Apply(command);
        AuroraFlow.Reload(_game);
        Apply(command);
        Assert.True(Campaign.WreckScan!.ChapterComplete);
        Assert.True(Shop.FuelKg > 0 && Shop.FoodDays > 0);
        decimal turn = Shop.FuelKg;
        _log.Trace($"scanned outwardKg={start - turn:F4}");
        if (!returnHome) return;
        Return();
        _log.Trace($"returnKg={turn - Shop.FuelKg:F4} totalKg={start - Shop.FuelKg:F4}");
        Assert.True(Campaign.WreckScan!.ChapterComplete);
        Assert.True(Shop.FuelKg > 0 && Shop.FoodDays > 0);
    }

    internal void CancelAndRecover(bool inFlight)
    {
        var passenger = ChapterFlow.Accept(_game, "passenger");
        var cargo = ChapterFlow.Accept(_game, "cargo");
        void Depart() => ChapterFlow.Send(_game, "rescue-bridge", NavigationComputerCommandTypes.Undock);
        if (inFlight) Depart();
        var quote = Board.Cancellations.Single(q => q.ContractId == cargo.ContractId);
        Assert.Equal(new ChapterCancellation(cargo.ContractId, 0, 25, inFlight), quote);
        var cancel = new CancelTransportCommand("cancel", Campaign.Revision, cargo.ContractId) { ExpectedCancellation = quote };
        Apply(cancel);
        _log.Debit("cancel", quote.Debit);
        AuroraFlow.Reload(_game);
        Apply(cancel);
        Assert.Equal(25, Board.Debt);
        Assert.Equal(inFlight ? 0 : 1000, Board.FreeHoldKg);
        if (!inFlight) Depart();
        StopAt(passenger.Target!.X, passenger.Target.Y, "pier");
        HandOver(passenger);
        Assert.Equal(0, Board.Debt);
        Assert.Equal(passenger.Payout - 25, _game.PlayerCredits);
        AuroraFlow.Reload(_game);
        Return();
        Assert.Equal(1000, Board.FreeHoldKg);
        Assert.Empty(_game.CaptureSaveState().GameState.DemoCampaign!.Ledger!.Seals);
        Assert.False(Board.Obligations.Single(o => o.ContractId == cargo.ContractId).ReturnRequired);
        Trip(2);
        Assert.Equal(3, Board.CompletedOrders);
        Assert.True(_game.PlayerCredits > passenger.Payout);
    }

    internal void ReplaceOptics()
    {
        for (int i = 0; i < 3; i++) Trip(2);
        Buy("hull", ShopAction.Exchange);
        Buy("optical", ShopAction.Install);
        AuroraFlow.Reload(_game);
        Assert.False(Shop.Goal!.Installed);
        Assert.Equal("scanner", Campaign.WreckScan!.Blocker);
        do
        {
            Assert.True(Board.CompletedOrders < 12, "Scanner still out of reach after twelve contracts");
            Trip(2);
        } while (_game.PlayerCredits < Shop.Goal!.ScannerDue +
            Math.Max(0, decimal.Ceiling(56 - Shop.FuelKg)) * 2 + Math.Max(0, 4 - Shop.FoodDays) * 5);
        Assert.InRange(Board.CompletedOrders, 8, 12);
        Buy("wreck", ShopAction.Replace);
        Assert.Equal(1, Shop.Offers.Single(o => o.Id == "optical").Stored);
        Refill(56, 4);
        Scan(false);
    }

    internal void Run(int[] path, bool defer = false, bool returnHome = false)
    {
        Assert.False(CanEquip(56, 4));
        int first = 0;
        foreach (int size in path)
        {
            Trip(size, defer && Board.CompletedTrips == 0);
            if (defer && Board.CompletedTrips == 1)
                Apply(ChapterFlow.Order(_game, Shop.Invitation!.Id, ShopAction.Defer));
            if (defer && Board.CompletedTrips == 2) Assert.Null(Shop.Invitation);
            if (defer && Board.CompletedTrips == 3) Assert.Equal("collector", Shop.Invitation!.DialogueId);
            if (CanEquip(56, 4) && first == 0) first = Board.CompletedOrders;
        }
        Assert.Equal(6, Board.CompletedOrders);
        Assert.Equal(path.Length, Board.CompletedTrips);
        while (first == 0 && Board.CompletedOrders < 8)
        {
            Trip(2);
            if (CanEquip(56, 4)) first = Board.CompletedOrders;
        }
        Assert.InRange(first, 5, 8);
        if (returnHome && !CanEquip(110, 6)) Trip(2);
        int fuel = returnHome ? 110 : 56, food = returnHome ? 6 : 4;
        Assert.True(CanEquip(fuel, food));
        Buy("hull", ShopAction.Exchange);
        Buy("wreck", ShopAction.Install);
        Refill(fuel, food);
        Scan(returnHome);
    }
}
