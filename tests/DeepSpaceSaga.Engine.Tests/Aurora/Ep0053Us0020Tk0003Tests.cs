using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Engine.Content;
using Xunit.Abstractions;

namespace DeepSpaceSaga.Engine.Tests;

public sealed class Ep0053Us0020Tk0003Tests(ITestOutputHelper output)
{
    [Fact]
    public void ProofAcceptance()
    {
        foreach (bool mixed in new[] { false, true })
        {
            using var game = Create();
            ChapterFlow.Freeport(game);
            RunRoute(game, mixed);
        }
    }

    internal static SimulationEngine Create() => EngineContentLoader.CreateEngineFromScenarioFile(AuroraFlow.Settings,
                AuroraFlow.Root + "Scenarios/AuroraV2/scenario.json", 53);

    internal void RunRoute(SimulationEngine game, bool mixed, bool toBase = false)
    {
        Assert.Equal(0, game.PlayerCredits);
        long receipts = 0, spent = 0;
        int completed = 0;
        AuroraShop Store() => ChapterFlow.Store(game);
        StationJobsSnapshot Board() => ChapterFlow.Board(game);
        void Trace(string label)
        {
            var world = game.CaptureSnapshot();
            var pos = world.Objects.Single(o => o.ObjectId == world.PlayerShipObjectId);
            output.WriteLine(FormattableString.Invariant($"{mixed} {world.GameTimeMs} {label} ({pos.X:F1},{pos.Y:F1}) heading={pos.Direction:F1} tokens={world.PlayerCredits} fuel={Store().FuelKg:F3} food={Store().FoodDays}"));
            Assert.Equal(receipts - spent, world.PlayerCredits);
        }
        void Buy(string item, int units, ShopAction action = ShopAction.Refill)
        {
            if (units <= 0) return;
            var offer = Store().Offers.Single(o => o.Id == item);
            var command = ChapterFlow.Order(game, item, action, action == ShopAction.Install ? "platform-1" : null, units);
            var result = game.ExecuteDemoCampaign(command);
            Assert.True(result.Applied, result.Reason);
            spent += offer.Due * units;
            Trace($"{item} x{units} -{offer.Due * units}");
        }
        void Turn(int duration = 15000)
        {
            foreach (bool on in new[] { true, false })
            {
                game.ReceiveCommand(new(Guid.NewGuid().ToString("N"), 1, Store().ShipId, "rescue-engine",
                    ShipEngineCommandTypes.TurnHold, TurnDirection: TurnDirection.Right, Active: on));
                game.CaptureSnapshot();
                if (on) ChapterFlow.Advance(game, duration);
            }
            var world = game.CaptureSnapshot();
            if (duration == 15000) Assert.Equal(180, world.Objects.Single(o => o.ObjectId == world.PlayerShipObjectId).Direction, 2);
        }
        void Pay(JobObligation job)
        {
            var result = job.Type == "inspection" ? ChapterFlow.Inspect(game, job) : ChapterFlow.Deliver(game, job);
            Assert.True(result.Applied, result.Reason);
            completed++;
            receipts += job.Payout;
            Trace($"{job.ContractId} +{job.Payout}");
            if (completed < 6) Assert.True(game.PlayerCredits < 1550);
        }
        Trace("seed 53, docked");
        for (int trip = 1; trip <= 3; trip++)
        {
            if (trip > 1 && !Board().Offers.Any(o => o.Type == "cargo" && o.ObjectiveId == "pier"))
                ChapterFlow.Advance(game, 288000 - Board().ObservedAtGameTimeMs % 86400000 / 300);
            Trace("departure " + trip);
            bool pair = !mixed || trip < 3;
            bool survey = mixed && trip != 2;
            var passenger = pair ? ChapterFlow.Accept(game, "passenger") : null;
            var cargo = pair ? ChapterFlow.Accept(game, "cargo") : null;
            var point = survey ? ChapterFlow.Accept(game, "inspection", "survey") : null;
            ChapterFlow.Pier(game);
            if (pair) { Pay(passenger!); Pay(cargo!); }
            if (survey) { ChapterFlow.Advance(game, 10000); Pay(point!); }
            ChapterFlow.Send(game, "rescue-engine", ShipEngineCommandTypes.SpeedSynchronization, "SPC-0002");
            ChapterFlow.Advance(game, 10000);
            Trace("turn");
            Turn();
            ChapterFlow.Send(game, "rescue-engine", ShipEngineCommandTypes.SpeedHold);
            ChapterFlow.Advance(game, survey ? 110000 : 100000);
            ChapterFlow.Send(game, "rescue-engine", ShipEngineCommandTypes.SpeedSynchronization, "SPC-0002");
            ChapterFlow.Advance(game, 10000);
            ChapterFlow.Send(game, "rescue-engine", ShipEngineCommandTypes.DirectionSynchronization, "SPC-0002");
            ChapterFlow.Advance(game, 20000);
            Trace("return");
            ChapterFlow.Send(game, "rescue-bridge", NavigationComputerCommandTypes.Dock, "SPC-0002");
            ChapterFlow.Choose(game, "accept_fee");
            Assert.Equal(trip, Board().CompletedTrips);
            Trace("visit " + Store().VisitId);
            if (mixed && trip == 1)
            {
                var invitation = Store().Invitation!;
                Assert.True(game.ExecuteDemoCampaign(ChapterFlow.Order(game, invitation.Id, ShopAction.Defer)).Applied);
            }
            if (mixed && trip == 2) Assert.Null(Store().Invitation);
            if (mixed && trip == 3) Assert.Equal("collector", Store().Invitation!.DialogueId);
            if (trip == 3) break;
            Buy("fuel", (int)decimal.Ceiling(38 - Store().FuelKg));
            Buy("food", 9 - Store().FoodDays);
        }
        Assert.Equal(6, completed);
        Assert.Equal(completed, Board().CompletedOrders);
        Assert.Equal(12, Board().Loyalty);
        Assert.Equal(receipts, Board().EarnedTokens);
        Assert.Equal(0, Board().Debt);
        int kg = (int)decimal.Ceiling(56 - Store().FuelKg);
        Assert.True(game.PlayerCredits >= 1550 + kg * 2);
        Buy("hull", 1, ShopAction.Exchange);
        if (toBase)
        {
            Buy("mukha", 1, ShopAction.BuyDrone);
            Buy("fuel", (int)decimal.Ceiling(130 - Store().FuelKg));
            ChapterFlow.Accept(game, "base", "AR-BASE");
            ChapterFlow.Send(game, "rescue-bridge", NavigationComputerCommandTypes.Undock);
            Turn(9433);
            ChapterFlow.Send(game, "rescue-engine", ShipEngineCommandTypes.SpeedHold);
            ChapterFlow.Advance(game, 65000);
            Trace("base");
            return;
        }
        Buy("wreck", 1, ShopAction.Install);
        Buy("fuel", kg);
        ChapterFlow.Send(game, "rescue-bridge", NavigationComputerCommandTypes.Undock);
        var signals = game.CaptureSnapshot().DemoCampaign!.Survey!;
        var bearing = Math.Atan2(signals.LocalBeacon.X - signals.StationSignal.X,
            signals.StationSignal.Y - signals.LocalBeacon.Y) * 180 / Math.PI;
        Turn((int)Math.Round(bearing * 1000 / 12));
        ChapterFlow.Send(game, "rescue-engine", ShipEngineCommandTypes.SpeedHold);
        ChapterFlow.Advance(game, 536000);
        Trace("beacon");
        var campaign = game.CaptureSnapshot().DemoCampaign!;
        var scan = campaign.WreckScan!;
        Assert.Null(scan.Blocker);
        Assert.True(game.ExecuteDemoCampaign(new ScanWrecksCommand("finish", campaign.Revision, scan.BeaconId, scan.ModuleId!)).Applied);
        Assert.True(game.CaptureSnapshot().DemoCampaign!.WreckScan!.ChapterComplete);
        Assert.True(Store().FoodDays > 0 && Store().FuelKg > 0);
        Trace("complete");
    }
}
