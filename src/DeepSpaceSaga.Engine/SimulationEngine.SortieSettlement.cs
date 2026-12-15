using System.Collections.Immutable;
using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Engine.Scenario;
using DeepSpaceSaga.Engine.TacticalBattle;

namespace DeepSpaceSaga.Engine;

public sealed partial class SimulationEngine
{
    /// <summary>
    /// Atomically apply a finished/aborted owned sortie's consequences to the world (US-0006).
    /// Runs once per battle; the caller must invoke it before clearing the session. Survivors
    /// return to their slots with actual hull/armor/ammo/jam, destroyed drones become tombstones
    /// (their remaining ammo is lost with the magazine, never cargo), and a zero carrier hull
    /// marks the world ship destroyed.
    /// </summary>
    internal SortieSettlementSnapshot CommitSortieOutcome(TacticalBattleSession session, SortieExitKind exitKind, BattleLootData? loot = null)
    {
        lock (_worldStateLock)
        {
            string shipId = _tacticalBattleSourceShipId!;
            if (_carrierSettlement.TryGetValue(shipId, out var committed) && committed.BattleId == session.Id)
                return ProjectSettlement(shipId, committed);
            var carrier = session.Battle.Carriers.First(c => c.Side == session.PlayerSide);
            bool shipDestroyed = carrier.Hull <= 0;

            // Also settle an aborted sortie whose carrier was lost outside the fire queue.
            if (session.Battle.Result is null) session.Battle.ResolveCarrierLosses();
            var wing = GetOwnedWing(shipId);
            var byId = wing.ToDictionary(d => d.DroneId, StringComparer.Ordinal);
            var updated = ImmutableArray.CreateBuilder<OwnedDroneData>(wing.Length);
            var lostIds = ImmutableArray.CreateBuilder<string>();
            int consumedTorpedoes = 0;

            foreach (var drone in session.Battle.Drones.Where(d => d.Side == session.PlayerSide))
            {
                if (!byId.TryGetValue(drone.Id, out var owned)) continue;
                consumedTorpedoes += owned.AmmoCurrent - drone.AmmoCurrent;
                if (drone.Status == TacticalDroneStatus.Destroyed)
                {
                    updated.Add(owned with { Destroyed = true, CrewId = "" });
                    lostIds.Add(drone.Id);
                }
                else
                {
                    updated.Add(owned with
                    {
                        CurrentHull = drone.Hull,
                        Armor = drone.Armor,
                        AmmoCurrent = drone.AmmoCurrent,
                        Jammed = drone.Jammed,
                        DecoyCharges = drone.DecoyCharges,
                        // A disabled survivor is not repaired by closing the screen (A-05); engine
                        // damage is captured per engine so the next sortie restores it (US-0006).
                        Disabled = drone.Status == TacticalDroneStatus.Disabled,
                        EngineFactors = drone.Engines.Select(e => e.Factor).ToArray(),
                    });
                }
            }
            // Keep any wing drones that were not deployed (defensive; normally none).
            foreach (var owned in wing.Where(d => !session.Battle.Drones.Any(x => x.Id == d.DroneId)))
                updated.Add(owned);

            var pilotLosses = PreparePilotLosses(shipId, session.Id, wing, lostIds.ToArray());
            var campaign = PrepareEncounterSettlement(pilotLosses.Campaign, session, loot?.Map);
            campaign = AwardPilotExperience(campaign, session, exitKind, wing, pilotLosses.Ship);
            var promoted = GrantFirstRanks(campaign, pilotLosses.Ship, id =>
                session.Battle.Drones.FirstOrDefault(d => d.Side == session.PlayerSide && d.PilotId == id) is { } flown
                ? (flown.Accuracy, flown.Maneuver, flown.Initiative) : null);
            campaign = promoted.Campaign;
            if (loot is not null) campaign = campaign with { LootSession = loot };
            var ending = PrepareStoryEnding(campaign, session.Id, shipDestroyed, updated);
            campaign = ending.Campaign;
            long? baseBalance = null;
            if (ChapterServices)
                (campaign, baseBalance) = ResolveBaseOrder(campaign, session, shipDestroyed);
            ValidateDemoCampaignSections(campaign);
            long campaignRevision = checked(_demoCampaign.Revision + 1);
            long commitSequence = checked(_demoCampaign.CommitSequence + 1);
            if (ending.Quest is { } quest)
            {
                _dialogue.Progress = _dialogue.Progress with { Quests = _dialogue.Progress.Quests.SetItem(quest.QuestId, quest) };
                PlayerCredits = ending.Balance;
            }
            if (baseBalance.HasValue) PlayerCredits = baseBalance.Value;
            var survivors = updated.ToImmutable();
            _ownedWing[shipId] = ChapterServices && !shipDestroyed
                ? AssignChapterWing(promoted.Ship, survivors) : survivors;
            int shipIndex = _objects.FindIndex(o => o.InitialMotion.ObjectId == shipId);
            _objects[shipIndex] = promoted.Ship;

            int hullMax = GetCarrierHullMax(shipId);
            int revision = GetCarrierRevision(shipId) + 1;
            _carrierHull[shipId] = new CarrierHullRuntime(shipDestroyed ? 0 : carrier.Hull, revision);

            if (shipDestroyed)
            {
                for (int i = 0; i < _objects.Count; i++)
                    if (_objects[i].InitialMotion.ObjectId == shipId)
                        _objects[i] = _objects[i] with { IsDestroyed = true };
            }

            var lostIdsArray = lostIds.ToImmutable();
            _carrierSettlement[shipId] = new SortieSettlementData(
                BattleId: session.Id,
                CarrierRevision: revision,
                ShipDestroyed: shipDestroyed,
                LostDroneIds: lostIdsArray.IsEmpty ? null : lostIdsArray.ToArray(),
                ConsumedTorpedoes: consumedTorpedoes,
                ExitKind: exitKind.ToString());

            _demoCampaign = campaign with
            {
                Revision = campaignRevision,
                CommitSequence = commitSequence
            };

            return new SortieSettlementSnapshot(
                BattleId: session.Id,
                ShipId: shipId,
                CarrierRevision: revision,
                ShipDestroyed: shipDestroyed,
                LostDroneIds: lostIdsArray,
                ConsumedTorpedoes: consumedTorpedoes,
                ExitKind: exitKind);
        }
    }

    internal static SortieExitKind MapSortieExitKind(TacticalOutcomeKind kind, ImmutableArray<TacticalOutcomeReason> reasons) => kind switch
    {
        TacticalOutcomeKind.Timeout => SortieExitKind.Timeout,
        TacticalOutcomeKind.Draw when reasons.Any(r => r is TacticalNoCombatCapability) => SortieExitKind.Stalemate,
        _ => SortieExitKind.Completed,
    };
}
