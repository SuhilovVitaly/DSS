using System.Collections.Immutable;
using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Engine.Scenario;
using DeepSpaceSaga.Engine.Content;

namespace DeepSpaceSaga.Engine;

public sealed partial class SimulationEngine
{
    private int? ReachedChapterPoint(ScenarioContext context)
    {
        if (_demoCampaign.ChapterComplete != null) return 11;
        if (ChapterServices)
        {
            if (ProjectWreckScan() is { ModuleId: not null } scan) return scan.Blocker == null ? 10 : 9;
            if (OnLightCarrier) return 8;
            if (Ledger.Trips > 0) return 7;
            if (Ledger.PaidThisTrip || Ledger.Contracts.Any(j => j.Status == "active")) return 6;
        }
        if (context.FirstDocked) return 5;
        if (_demoCampaign.Lieutenant != null && _dialogue.Active == null) return 4;
        if (_demoCampaign.AuroraRescue != null) return 3;
        if (_demoCampaign.Opening?.Phase == DemoOpeningPhase.Interrogation) return 2;
        return _demoCampaign.BattleResults?.Stage == BattleResultsStage.Open ||
            _frozenBattleResults?.Results.Stage == BattleResultsStage.Open ? 1 : null;
    }

    private void ChapterPointAction(PointOperation action, string key)
    {
        int step = 0;
        string Id() => $"{key}/{step++}";
        void Require(bool ok)
        {
            if (!ok) throw new PointException(PointFailure.Incompatible);
        }
        void Execute(DemoCampaignCommand command) => Require(ExecuteDemoCampaign(command).Applied);
        void Drive(string type, string? target = null, bool turning = false)
        {
            var ship = ChapterShip;
            bool nav = type is NavigationComputerCommandTypes.Dock or NavigationComputerCommandTypes.Undock;
            string id = Id();
            ReceiveCommand(new(id, _nextSequence, ship.InitialMotion.ObjectId, nav ? "rescue-bridge" : "rescue-engine",
                type, TargetObjectId: target, TurnDirection: type == ShipEngineCommandTypes.TurnHold ? TurnDirection.Right : null,
                SpeedDirection: type == ShipEngineCommandTypes.SpeedHold ? SpeedDirection.Accelerate : null,
                Active: turning || type == ShipEngineCommandTypes.SpeedHold, Latched: type == ShipEngineCommandTypes.SpeedHold));
            Require(!CaptureSnapshot().CommandResults.Any(r => r.CommandId == id && r.Status == CommandResultStatus.Rejected));
        }
        void Dock()
        {
            if (_dialogue.Active?.DialogueDefinitionId == "arrival")
                foreach (string choice in new[] { "identify", "help", "ready" })
                {
                    var call = _dialogue.Active ?? throw new PointException(PointFailure.Incompatible);
                    ReceiveDialogueCommand(new(Id(), DialogueAction.Choose, call.InstanceId, call.Revision, choice));
                    CaptureSnapshot();
                }
            Drive(ShipEngineCommandTypes.SpeedSynchronization, AuroraRoute.StationId);
            AdvancePointClock(10000);
            if (Math.Abs(RuntimeMotion.At(ChapterShip, _processedSimulationTimeMs).Direction) > 1e-6)
            {
                Drive(ShipEngineCommandTypes.DirectionSynchronization, AuroraRoute.StationId);
                AdvancePointClock(20000);
            }
            Drive(NavigationComputerCommandTypes.Dock, AuroraRoute.StationId);
            var line = _dialogue.Active ?? throw new PointException(PointFailure.Incompatible);
            ReceiveDialogueCommand(new(Id(), DialogueAction.Choose, line.InstanceId, line.Revision, "accept_fee"));
            if (CaptureSnapshot().ActiveDialogue is { Docking: { } permit } approach)
            {
                ReceiveDialogueCommand(new(Id(), DialogueAction.Choose, approach.InstanceId, approach.Revision, "accept_fee") { Docking = DockingReferenceRun.Finish(permit) });
                CaptureSnapshot();
            }
            Require(ChapterShip.IsDocked);
        }
        void Accept(string type)
        {
            var offer = ChapterBoard()!.Offers.SingleOrDefault(o => o.Type == type && o.ObjectiveId == "pier")
                ?? throw new PointException(PointFailure.Incompatible);
            Execute(new AcceptJobOfferCommand(Id(), _demoCampaign.Revision, offer.Id));
        }
        void TurnTo(double dx, double dy, double direction)
        {
            double angle = NormalizeDirection(Math.Atan2(dx, -dy) * 180 / Math.PI - direction);
            long turn = (long)Math.Round(angle * 1000 / RescueModule(RescueEngine).AngularInertiaDegPerSec!.Value);
            if (turn == 0) return;
            Drive(ShipEngineCommandTypes.TurnHold, turning: true);
            AdvancePointClock(turn);
            Drive(ShipEngineCommandTypes.TurnHold);
        }
        void Trip()
        {
            var job = Ledger.Contracts.FirstOrDefault(j => j.Status == "active" && j.Type != "base");
            if (!Ledger.PaidThisTrip)
            {
                var target = job?.Target ?? throw new PointException(PointFailure.Incompatible);
                if (ChapterShip.IsDocked) Drive(NavigationComputerCommandTypes.Undock);
                if (!InRange(ChapterShip, target, _processedSimulationTimeMs))
                {
                    var pose = RuntimeMotion.At(ChapterShip, _processedSimulationTimeMs);
                    if (pose.SpeedKmS > 0)
                    {
                        Drive(ShipEngineCommandTypes.SpeedSynchronization, AuroraRoute.StationId);
                        AdvancePointClock(10000);
                        pose = RuntimeMotion.At(ChapterShip, _processedSimulationTimeMs);
                    }
                    double dx = target.X - pose.X, dy = target.Y - pose.Y;
                    TurnTo(dx, dy, pose.Direction);
                    Drive(ShipEngineCommandTypes.SpeedHold);
                    AdvancePointClock((long)Math.Round(DistanceKm(dx, dy) * 1000));
                }
                foreach (var delivery in Ledger.Contracts.Where(j => j.Status == "active" && j.ObjectiveId == target.Id))
                {
                    if (delivery.Type == "inspection")
                        Execute(new InspectPointCommand(Id(), _demoCampaign.Revision, delivery.ContractId, target.Id));
                    else Execute(new HandoffCommand(Id(), _demoCampaign.Revision, delivery.ContractId, target.Id));
                }
            }
            Dock();
        }
        void Buy(string id, ShopAction op, int count = 1, string? slot = null)
        {
            if (count > 0) Execute(new ShopCommand(Id(), _demoCampaign.Revision, VisitId, id, op, slot, count));
        }
        var args = action.Args;
        switch (action.Op)
        {
            case "closeResults":
                Execute(new AcknowledgeBattleResultsCommand(Id(), _demoCampaign.Revision, _demoCampaign.Opening!.BattleId!, true));
                CaptureSnapshot();
                break;
            case "profile":
                var current = CaptureSnapshot();
                var prompt = current.ActiveDialogue!;
                Execute(new ConfirmLieutenantCommand(Id(), _demoCampaign.Revision, prompt.InstanceId, prompt.Revision,
                    new(LieutenantProfile.DefaultFirstName, LieutenantProfile.DefaultLastName, LieutenantProfile.DefaultAge,
                        current.DemoCampaign!.LieutenantOptions!.Portraits[0], FleetSpecialty.Navigator)));
                break;
            case "dock":
                if (!_scenarioContext!.ArrivalReached) AdvancePointClock(864000);
                Dock();
                break;
            case "accept":
                Accept("cargo");
                break;
            case "return":
                Trip();
                break;
            case "exchange":
                for (int n = 0; n < 3 && PlayerCredits < 1700; n++)
                {
                    AdvancePointClock(288000);
                    Buy("fuel", ShopAction.Refill, 12);
                    Buy("food", ShopAction.Refill, 12 - ProjectShop()!.FoodDays);
                    Accept("cargo");
                    Accept("passenger");
                    Trip();
                }
                Buy(args.OfferId!, ShopAction.Exchange);
                break;
            case "fit":
                Buy(args.OfferId!, ShopAction.Install, slot: args.ModuleId);
                break;
            case "fly":
                Buy("fuel", ShopAction.Refill, (int)decimal.Ceiling(56 - ProjectShop()!.FuelKg));
                Drive(NavigationComputerCommandTypes.Undock);
                var beacon = _demoCampaign.Knowledge!.Beacon;
                var departure = RuntimeMotion.At(ChapterShip, _processedSimulationTimeMs);
                TurnTo(beacon.X - departure.X, beacon.Y - departure.Y, departure.Direction);
                Drive(ShipEngineCommandTypes.SpeedHold);
                AdvancePointClock(536000);
                break;
            case "scan":
                Execute(new ScanWrecksCommand(Id(), _demoCampaign.Revision, args.TargetId!, ProjectWreckScan()!.ModuleId!));
                break;
            default: throw new PointException(PointFailure.Incompatible);
        }
    }
}
