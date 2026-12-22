using System.Collections.Immutable;
using DeepSpaceSaga.Contracts;

namespace DeepSpaceSaga.Engine;

public sealed partial class SimulationEngine
{
    private const long MealIntervalMs = 12 * GameCalendar.HourMs;
    private long _processedWorldTimeMs;
    private long _processedSimulationTimeMs;
    private long _appliedMotionTimeMs;

    private void AdvanceWorldCore(long gameTimeMs, long simulationTimeMs)
    {
        if (ApplyStationSecurityStop()) return;
        if (PreparePirateWorldStep()) return;
        PrepareStationSecurityClock(gameTimeMs, simulationTimeMs);
        long fromCalendar = _processedWorldTimeMs;
        long fromSimulation = _processedSimulationTimeMs;
        // Both timestamps come from the same clock. Map each calendar boundary onto
        // the motion interval so economic events cannot accelerate ship cycles.
        long MotionAt(long calendarTime) => gameTimeMs == fromCalendar ? simulationTimeMs :
            fromSimulation + (long)((decimal)(calendarTime - fromCalendar) *
                (simulationTimeMs - fromSimulation) / (gameTimeMs - fromCalendar));
        long SurveyCalendarAt(long physicalTime) => simulationTimeMs == fromSimulation ? gameTimeMs :
            fromCalendar + (long)((decimal)(physicalTime - fromSimulation) *
                (gameTimeMs - fromCalendar) / (simulationTimeMs - fromSimulation));
        // Process (previous, target] in order; repeated snapshots at the same time
        // cannot repeat a meal, including midnight. Staged market continuation restores this same
        // cursor only after all world validation succeeds; a saved boundary is already processed.
        while (_processedWorldTimeMs < gameTimeMs)
        {
            // Starting production changes the market at the interval's start. Commit it separately
            // from its completion, regardless of whether a snapshot falls between these two moments.
            CaptureMarketStateBeforeBoundary();
            // A blocked remainder must be handed over before a module may take on a new cycle,
            // so a freed slot is reused on the same pass rather than a later one.
            FlushPendingOutputs();
            StartAvailableProduction(_processedWorldTimeMs);
            CommitChangedMarketRevisions();
            CaptureMarketStateBeforeBoundary();
            long nextMeal = _processedWorldTimeMs - _processedWorldTimeMs % MealIntervalMs;
            nextMeal = nextMeal > long.MaxValue - MealIntervalMs ? long.MaxValue : nextMeal + MealIntervalMs;
            long next = gameTimeMs;
            IncludeBoundary(nextMeal);
            IncludeBoundary(NextPortFeeTime());
            IncludeBoundary(NextContractDeadline());
            IncludeBoundary(NextProductionTime());
            IncludeBoundary(NextMarketHourTime());
            IncludeBoundary(NextMarketEventTime());
            IncludeBoundary(NextResourceSurveyTime());

            // Only boundaries in (processed, target] may move the cursor. A stale
            // schedule must not rewind motion or replay an already processed time.
            void IncludeBoundary(long boundary)
            {
                if (boundary > _processedWorldTimeMs && boundary < next) next = boundary;
            }

            // Keep equal-time effects ordered: start above, motion, completion, market hour,
            // pending unload, meal, fee, deadline, then commit the calendar cursor.
            // A market or meal boundary is not a new motion observation. Pending
            // one-shot inputs belong to the end of the requested world update.
            AdvanceMotionTo(MotionAt(next), SurveyCalendarAt, next == gameTimeMs);
            if (ApplyStationSecurityStop()) return;
            if ((_auroraStop ?? _piratePauseClock ?? _arrivalStop) is { } interrupted) next = interrupted.GameTimeMs;
            CompleteResourceSurveys(next);
            CompleteProduction(next);
            if (next != long.MaxValue && next % GameCalendar.HourMs == 0) ApplyMarketEventAndHour(next);
            else ExpireMarketEvents(next);
            FlushPendingOutputs();
            if (_demoDefinitions.ChapterOne && _demoCampaign.AuroraRescue != null)
                ConsumeChapterRations(next);
            else if (next == nextMeal && next % MealIntervalMs == 0) ConsumeScheduledRations(next);
            if (ChapterServices) ExpireChapterOrders(next);
            RenewPortFees(next);
            ApplyContractDeadlines(next);
            CommitChangedMarketRevisions(next);
            _processedWorldTimeMs = next;
            if (FinishDockStep() || FinishPirateWorldStep() || FinishArrivalStep()) return;
        }
        AdvanceMotionTo(simulationTimeMs, SurveyCalendarAt);
        if (ApplyStationSecurityStop()) return;
        if (FinishDockStep() || FinishPirateWorldStep() || FinishArrivalStep()) return;
        SynchronizeOrbitalBindings(_objects, simulationTimeMs);
        _processedSimulationTimeMs = simulationTimeMs;
        UpdateVoyageForMotion(simulationTimeMs);
    }

    // Market state of every station at the start of the current boundary (stable ID, stock rows and
    // trading budget); reused across boundaries so the calendar loop allocates nothing extra.
    private readonly List<(string ObjectId, ImmutableArray<StationInventoryItemRuntime> Stock, long? Budget, ImmutableArray<StationEventRuntime> Events)> _marketStateBeforeBoundary = new();

    private void CaptureMarketStateBeforeBoundary()
    {
        _marketStateBeforeBoundary.Clear();
        for (int i = 0; i < _objects.Count; i++)
        {
            var obj = _objects[i];
            if (obj.ObjectType == SpaceObjectType.Station)
                _marketStateBeforeBoundary.Add((obj.InitialMotion.ObjectId, obj.Inventory, obj.MarketBudgetCredits, ActiveMarketEvents(obj, _processedWorldTimeMs)));
        }
    }

    /// <summary>
    /// Everything one boundary did to a station's market (production, consumption, pending unload and
    /// budget regeneration, over any number of rows) is one transaction: at most one revision per station.
    /// Station Credits alone (port fees, dialogue payouts) are not market state. A station already at the
    /// maximum revision keeps it, but its quotes are still invalidated.
    /// </summary>
    private void CommitChangedMarketRevisions(long? atGameTimeMs = null)
    {
        foreach (var (objectId, stockBefore, budgetBefore, eventsBefore) in _marketStateBeforeBoundary)
        {
            int i = _objects.FindIndex(o => o.InitialMotion.ObjectId == objectId);
            if (i < 0) continue;
            var station = _objects[i];
            if (station.ObjectType != SpaceObjectType.Station) continue;
            if (budgetBefore == station.MarketBudgetCredits && SameStock(stockBefore, station.Inventory) &&
                eventsBefore.SequenceEqual(ActiveMarketEvents(station, atGameTimeMs ?? _processedWorldTimeMs))) continue;

            if (station.MarketRevision == long.MaxValue)
            {
                OnMarketRevisionCommitted(station.InitialMotion.ObjectId);
                continue;
            }

            long nextRevision = PrepareMarketRevision(i);
            CommitMarketRevision(station.InitialMotion.ObjectId, nextRevision);
        }
    }

    private static bool SameStock(ImmutableArray<StationInventoryItemRuntime> before, ImmutableArray<StationInventoryItemRuntime> after)
    {
        if (before == after || (before.IsDefaultOrEmpty && after.IsDefaultOrEmpty)) return true;
        if (before.IsDefault || after.IsDefault || before.Length != after.Length) return false;
        for (int i = 0; i < before.Length; i++)
        {
            if (before[i].ItemTypeIndex != after[i].ItemTypeIndex || before[i].StockQuantity != after[i].StockQuantity)
                return false;
        }

        return true;
    }

    private void ConsumeScheduledRations(long time)
    {
        _economyTime = _economyTime with { MissingRations = 0 };
        for (int i = 0; i < _objects.Count; i++)
        {
            var ship = _objects[i];
            if (ship.IsDestroyed || ship.ObjectType != SpaceObjectType.PlayerShip) continue;
            long needed = (ship.Crew.IsDefault ? 0 : ship.Crew.Length)
                + (ship.Passengers.IsDefault ? 0 : ship.Passengers.Length) + GetPrisonerCount(ship.InitialMotion.ObjectId);
            if (needed == 0) continue;
            if (ship.EmergencyRations is int stored)
            {
                int used = (int)Math.Min(needed, stored);
                ship = ship with { EmergencyRations = stored - used };
                needed -= used;
            }
            var modules = ship.Modules.ToBuilder();
            var finance = _voyageLedgers;
            if (_registry.ItemTypes.Contains("item.food-rations"))
            {
                int ration = _registry.ItemTypes.GetIndex("item.food-rations");
                for (int m = 0; m < modules.Count && needed > 0; m++)
                {
                    var module = modules[m];
                    var cargo = module.Cargo.ToBuilder();
                    for (int c = cargo.Count - 1; c >= 0 && needed > 0; c--)
                    {
                        if (cargo[c].ItemTypeIndex != ration) continue;
                        long consumed = Math.Min(cargo[c].Quantity, needed);
                        needed -= consumed;
                        if (consumed == 0) continue;
                        var removed = RemoveCargoCost(cargo[c], consumed);
                        finance = PrepareVoyageCargoRemoval(finance, ration, consumed, removed.RealizedCostCredits);
                        if (removed.Remaining is null) cargo.RemoveAt(c);
                        else cargo[c] = removed.Remaining;
                    }
                    var remainingCargo = cargo.ToImmutable();
                    modules[m] = module with
                    {
                        Cargo = remainingCargo,
                        AvailableCapacityKg = ComputeAvailableCapacityKg(
                            _registry.ModuleTypes.GetDefinition(module.ModuleTypeIndex), remainingCargo)
                    };
                }
            }
            _objects[i] = ship with { Modules = modules.ToImmutable() };
            _voyageLedgers = finance;
            _economyTime = _economyTime with { MissingRations = _economyTime.MissingRations + needed };
            if (needed > 0)
                RecordShipEvent(ship.InitialMotion.ObjectId, "", ShipEventTypes.RationsShortage,
                    "insufficient_rations", time);
        }
    }
}
