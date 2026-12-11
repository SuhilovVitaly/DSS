using System.Collections.Immutable;
using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Engine.Scenario;
using DeepSpaceSaga.Engine.Trading;

namespace DeepSpaceSaga.Engine;

public sealed partial class SimulationEngine
{
    private static ImmutableArray<CompanyServicePosting> ServicePostings(DemoCampaignData state) =>
        state.Company?.StationRepair is { Postings.IsDefault: false } repair ? repair.Postings : [];

    private VoyageProfitMarkData? CaptureVoyageProfitMark()
    {
        if (_demoCampaign.CatalogFingerprint is null) return null;
        var ship = _objects.FirstOrDefault(o => o.InitialMotion.ObjectId == PlayerShipObjectId);
        var upkeep = _demoCampaign.Company?.Upkeep;
        long debt = checked((ship?.PortFeeDebt ?? 0) + (upkeep?.Outstanding ?? 0) + _demoCampaign.TransportFailures.Sum(f => f.DebtCredits));
        long due = BuildBountyPaymentProjection().Entries.Where(b => b.State == BountyPaymentStates.Claimable).Sum(b => b.DueTokens);
        return new(PlayerCredits, ServicePostings(_demoCampaign).Length, _demoCampaign.BountyPayments.Length,
            upkeep?.Accrued ?? 0, debt, due);
    }

    private static void ValidateProfitWindow(VoyageProfitWindowData? window, GameStateData state, VoyageFinanceSnapshot finance)
    {
        if (finance.Profit is not null) throw InvalidVoyageContinuation("unexpected derived profit in source ledger");
        if (window is null) return;
        var campaign = state.DemoCampaign;
        if (campaign?.CatalogFingerprint is null || window.Opening is null ||
            (window.Closing is not null) != (finance.State is VoyageFinanceStates.Finalized or VoyageFinanceStates.Interrupted))
            throw InvalidVoyageContinuation("invalid profit window");
        bool Valid(VoyageProfitMarkData mark) => mark.Cash >= 0 && mark.Debt >= 0 && mark.Receivables >= 0 &&
            mark.ServiceCount >= 0 && mark.ServiceCount <= ServicePostings(campaign).Length &&
            mark.BountyCount >= 0 && mark.BountyCount <= campaign.BountyPayments.Length &&
            mark.WagesAccrued >= 0 && mark.WagesAccrued <= (campaign.Company?.Upkeep?.Accrued ?? 0);
        if (!Valid(window.Opening) || window.Closing is { } end &&
            (!Valid(end) || end.ServiceCount < window.Opening.ServiceCount || end.BountyCount < window.Opening.BountyCount ||
            end.WagesAccrued < window.Opening.WagesAccrued))
            throw InvalidVoyageContinuation("invalid profit receipt boundaries");
    }

    private ImmutableArray<VoyageLedgerEntry> PrepareVoyageLootGrant(string commandId, string itemId, long quantity)
    {
        if (_voyageLedgers.IsEmpty || _voyageLedgers[^1] is not { ProfitWindow: not null,
            Finance.State: VoyageFinanceStates.InTransit } entry) return _voyageLedgers;
        string id = "loot:" + commandId;
        if (entry.PostingIds.Contains(id)) return _voyageLedgers;
        var carried = entry.Finance.UnsoldCargo;
        var previous = carried.FirstOrDefault(c => c.ItemTypeId == itemId);
        var updated = previous is null ? carried.Add(new(itemId, quantity, 0)) :
            carried.Replace(previous, previous with { Quantity = checked(previous.Quantity + quantity) });
        var f = entry.Finance with { UnsoldCargo = updated.OrderBy(c => c.ItemTypeId, StringComparer.Ordinal).ToImmutableArray() };
        return _voyageLedgers.SetItem(_voyageLedgers.Length - 1, AppendVoyagePosting(entry, f, entry.PostingIds.Add(id)));
    }

    // Paid ammunition is an operating expense at purchase. Its physical cost basis stays on the stack.
    // On resale only the share of cost that was never expensed enters realized cargo cost.
    private ImmutableArray<VoyageLedgerEntry> PrepareVoyageAmmoTrade(string commandId, string commandType,
        int itemIndex, TradeExecutionReceipt receipt, long expensedOnSale)
    {
        bool sale = commandType == TradeCommandTypes.Sell;
        var entries = sale ? PrepareVoyageCargoRemoval(_voyageLedgers, itemIndex, receipt.ExecutedQuantity, receipt.RealizedCargoCostCredits) : _voyageLedgers;
        var entry = entries[^1];
        string id = (sale ? "sale:" : "ammo:") + commandId;
        if (entry.PostingIds.Contains(id)) return _voyageLedgers;
        var f = entry.Finance;
        if (sale)
        {
            long? cost = receipt.RealizedCargoCostCredits - expensedOnSale;
            f = f with
            {
                GrossSalesCredits = checked(f.GrossSalesCredits + receipt.TotalCredits),
                CostOfGoodsSoldCredits = checked(f.CostOfGoodsSoldCredits + cost),
                HasUnknownCostOfGoodsSold = f.HasUnknownCostOfGoodsSold || cost is null
            };
        }
        else f = f with { EventCostsCredits = checked(f.EventCostsCredits + receipt.TotalCredits) };
        f = f with { NetProfitCredits = VoyageNet(f) };
        return entries.SetItem(entries.Length - 1, AppendVoyagePosting(entry, f, entry.PostingIds.Add(id)));
    }

    private VoyageFinanceSnapshot ProjectVoyageProfit(VoyageLedgerEntry entry)
    {
        var finance = entry.Finance;
        if (entry.ProfitWindow is not { } window || (window.Closing ?? CaptureVoyageProfitMark()) is not { } end) return finance;
        var start = window.Opening;
        var details = ImmutableArray.CreateBuilder<VoyageProfitPosting>();
        long operating = end.WagesAccrued - start.WagesAccrued;
        long rewards = 0;
        if (operating > 0) details.Add(new("wages:" + finance.VoyageId, "wages", operating));
        var service = ServicePostings(_demoCampaign);
        for (int i = start.ServiceCount; i < end.ServiceCount; i++)
        {
            var posting = service[i];
            details.Add(new("service:" + posting.Id, posting.Kind, posting.Amount));
            // Buying a reusable drone or replacing equipment changes cash and assets, not operating profit.
            if (posting.Kind is "repair" or "decoy" or "hire") operating = checked(operating + posting.Amount);
        }
        for (int i = start.BountyCount; i < end.BountyCount; i++)
        {
            var bounty = _demoCampaign.BountyPayments[i];
            rewards = checked(rewards + bounty.RewardTokens);
            details.Add(new(bounty.PostingId, "bounty", bounty.RewardTokens));
        }
        // Base postings are already included in VoyageNet. Show their references without charging them twice.
        foreach (var posting in entry.Postings.IsDefault ? [] : entry.Postings)
        {
            if (posting.GrossSalesCredits > 0) details.Add(new(posting.PostingId, "sale", posting.GrossSalesCredits));
            if (posting.RouteFuelCostCredits > 0) details.Add(new(posting.PostingId, "fuel", posting.RouteFuelCostCredits));
            if (posting.PortFeesAssessedCredits > 0) details.Add(new(posting.PostingId, "port", posting.PortFeesAssessedCredits));
            if (posting.EventCostsCredits > 0) details.Add(new(posting.PostingId, posting.PostingId.StartsWith("ammo:", StringComparison.Ordinal) ? "ammo" : "event", posting.EventCostsCredits));
            if (posting.PassengerPayoutCredits > 0) details.Add(new(posting.PostingId, "contract", posting.PassengerPayoutCredits));
            if (posting.PassengerPenaltyCredits > 0) details.Add(new(posting.PostingId, "penalty", posting.PassengerPenaltyCredits));
        }
        long accrued = checked(operating + finance.RouteFuelCostCredits + finance.PortFeesAssessedCredits +
            finance.PassengerPenaltyCredits + finance.EventCostsCredits);
        return finance with
        {
            NetProfitCredits = checked(finance.NetProfitCredits - operating + rewards),
            Profit = new(finance.VoyageId, details.OrderBy(p => p.Id, StringComparer.Ordinal).ToImmutableArray(),
                end.Cash - start.Cash, accrued, end.Debt, end.Receivables, finance.HasUnknownCostOfGoodsSold, false)
        };
    }

    private VoyageReadinessSnapshot? BuildVoyageReadiness()
    {
        if (_demoCampaign.CatalogFingerprint is null || CurrentVoyageMap() is not { } map ||
            _objects.FirstOrDefault(o => o.InitialMotion.ObjectId == PlayerShipObjectId) is not
                { IsDocked: true, IsDestroyed: false, DockedStationObjectId: { } origin } ship) return null;
        var routes = ImmutableArray.CreateBuilder<VoyageEstimateOption>();
        foreach (var sampled in TradingRouteEvaluator.Evaluate(map, BuildActiveRouteModifiers(_objects, _processedWorldTimeMs), _clusterMap is not null))
        {
            var edge = sampled.BaseEdge;
            if (edge.FromStationObjectId != origin && edge.ToStationObjectId != origin) continue;
            string id = edge.FromStationObjectId == origin ? edge.ToStationObjectId : edge.FromStationObjectId;
            var station = _objects.FirstOrDefault(o => o.InitialMotion.ObjectId == id);
            if (station is null || station.IsDestroyed) continue;
            var route = ApplySelectedThreatRoute(sampled, id);
            string? reason = ResolveVoyageDepartureBlock(ship, id, route);
            var fuelReason = PrepareVoyageFuel(ship, route.BaseEdge.DistanceKm, route.EffectiveFuelMultiplierPermille,
                out _, out var reserved, out decimal distance, out long efficiency);
            long? required = fuelReason is null ? reserved.Sum(p => p.ReservedFuelKg) :
                fuelReason == CommandReasonCodes.InsufficientVoyageFuel ? CalculateVoyageFuel(distance, route.EffectiveFuelMultiplierPermille, efficiency) : null;
            routes.Add(new(id, station.Name ?? id, route.EffectiveTravelEstimateGameTimeMs, required,
                fuelReason is null ? reserved.Sum(p => p.ReservedFuelCostBasisCredits) : null, station.PortFeeCreditsPerDay,
                reason is null, reason));
        }
        var sorted = routes.OrderBy(r => r.StationId, StringComparer.Ordinal).ToImmutableArray();
        string? selected = sorted.FirstOrDefault(r => r.StationId == _demoCampaign.EstimateDestinationId)?.StationId ??
            sorted.FirstOrDefault(r => r.CanDepart)?.StationId ?? sorted.FirstOrDefault()?.StationId;
        var wing = GetOwnedWing(ship.InitialMotion.ObjectId);
        long? deadline = _demoCampaign.StationJobs?.Obligations.Where(o => o.Status == StationJobStatuses.Active)
            .Select(o => (long?)o.DeadlineGameTimeMs).Min();
        long aboard = ship.Modules.Sum(m => m.FuelAmountKg);
        var port = _objects.First(o => o.InitialMotion.ObjectId == origin);
        bool stranded = aboard == 0 && !sorted.IsEmpty && sorted.All(r => r.FuelRequiredKg > 0) &&
            port.ProducingModules.IsDefaultOrEmpty && TryGetMarket(port, out _, out var market) &&
            !market.HourlyOutputs.Any(output => output.ItemTypeId == "item.fuel") &&
            !port.Inventory.Any(stack => _registry.ItemTypes.GetDefinition(stack.ItemTypeIndex).TypeId == "item.fuel" && stack.StockQuantity > 0);
        return new(selected, GetAvailablePrisonerCabins(ship, _demoCampaign), aboard,
            wing.Count(d => CanDeployDrone(ship, d)), wing.Count(d => d.ReplacesDroneId is null), deadline, sorted) { StrandedAtDryPort = stranded };
    }
}
