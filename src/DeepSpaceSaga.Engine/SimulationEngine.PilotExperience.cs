using System.Collections.Immutable;
using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Engine.Scenario;
using DeepSpaceSaga.Engine.TacticalBattle;

namespace DeepSpaceSaga.Engine;

public sealed partial class SimulationEngine
{
    private DemoCampaignData AwardPilotExperience(DemoCampaignData campaign, TacticalBattleSession session,
        SortieExitKind exit, ImmutableArray<OwnedDroneData> wing, SpaceObjectRuntime ship)
    {
        if (campaign.CatalogFingerprint is null || _demoDefinitions.Progression is not { } rules ||
            exit == SortieExitKind.Aborted || session.Battle.Result is not { } result) return campaign;
        bool won = result.Kind.ToString() == session.PlayerSide;
        int delta = checked(rules.Awards.Participation + (won ? rules.Awards.VictoryBonus : 0));
        var deployed = session.Battle.Drones.Where(d => d.Side == session.PlayerSide && d.Status != TacticalDroneStatus.Destroyed)
            .Select(d => d.Id).ToHashSet(StringComparer.Ordinal);
        var already = campaign.PilotAwards.Where(a => a.BattleId == session.Id).Select(a => a.CrewId).ToHashSet(StringComparer.Ordinal);
        var receipts = campaign.PilotAwards.ToBuilder();
        foreach (var crewId in wing.Where(d => deployed.Contains(d.DroneId)).Select(d => d.CrewId).Order(StringComparer.Ordinal))
        {
            if (_demoDefinitions.ChapterOne && crewId == LieutenantId) continue;
            if (!ship.Crew.Any(c => c.Id == crewId) || !already.Add(crewId)) continue;
            receipts.Add(new(crewId, session.Id, delta, won ? PilotAwardReasons.Victory : PilotAwardReasons.Participation));
        }
        return campaign with { PilotAwards = receipts.ToImmutable() };
    }

    private DemoProgressionSnapshot? BuildPilotProgression()
    {
        if (_demoCampaign.CatalogFingerprint is null || _demoDefinitions.Progression is not { } rules ||
            _objects.FirstOrDefault(o => o.InitialMotion.ObjectId == PlayerShipObjectId) is not { } ship) return null;
        var awards = _demoCampaign.PilotAwards.ToLookup(a => a.CrewId, StringComparer.Ordinal);
        var pilots = ship.Crew.Where(c => string.Equals(c.Role, "Pilot", StringComparison.OrdinalIgnoreCase)).Select(c => c.Id)
            .Concat(_demoCampaign.PilotMemorial.Select(m => m.Pilot.Id)).Order(StringComparer.Ordinal);
        var entries = pilots.Select(id =>
        {
            var history = awards[id];
            int total = (int)Math.Min(int.MaxValue, history.Sum(a => (long)a.Delta));
            var last = history.LastOrDefault();
            int? next = rules.Thresholds.Where(t => t > total).Select(t => (int?)t).FirstOrDefault();
            return new PilotExperienceSnapshot(id, total, last?.BattleId, last?.Delta ?? 0, next, last?.Reason);
        }).ToImmutableArray();
        return new DemoProgressionSnapshot
        {
            Experience = entries,
            History = BuildCrewHistory(ship, entries),
            Promotions = BuildPilotPromotions(ship, entries),
            ParticipationXp = rules.Awards.Participation,
            VictoryBonusXp = rules.Awards.VictoryBonus
        };
    }

    private void ValidatePilotAwards(DemoCampaignData campaign, GameStateData state)
    {
        if (campaign.PilotAwards.IsDefault) throw new ScenarioException("Missing pilot award ledger.");
        var ship = state.SpaceObjects.FirstOrDefault(o => o.ObjectId == state.PlayerShipObjectId);
        var known = (ship?.Crew ?? []).Where(c => string.Equals(c.Role, "Pilot", StringComparison.OrdinalIgnoreCase))
            .Select(c => c.CrewId).Concat(campaign.PilotMemorial.Select(m => m.Pilot.Id)).ToHashSet(StringComparer.Ordinal);
        var identities = new HashSet<(string, string)>();
        var deaths = campaign.PilotMemorial.ToDictionary(m => m.Pilot.Id, m => m.BattleId, StringComparer.Ordinal);
        var battles = campaign.EncounterResults.ToDictionary(r => r.Binding.BattleId, StringComparer.Ordinal);
        var rules = _demoDefinitions.Progression?.Awards;
        bool MissingInAmbush(PilotAwardData award) => _demoDefinitions.ChapterOne &&
            campaign.AuroraRescue?.BattleId == award.BattleId && campaign.MissingCrew?.Contains(award.CrewId) == true;
        foreach (var award in campaign.PilotAwards)
        {
            if (award is null || string.IsNullOrWhiteSpace(award.CrewId) ||
                (!known.Contains(award.CrewId) && !MissingInAmbush(award)) ||
                string.IsNullOrWhiteSpace(award.BattleId) || !identities.Add((award.CrewId, award.BattleId)) || award.Delta < 0 ||
                award.Reason is not (PilotAwardReasons.Participation or PilotAwardReasons.Victory) ||
                rules is null || award.Delta != (long)rules.Participation + (award.Reason == PilotAwardReasons.Victory ? rules.VictoryBonus : 0) ||
                deaths.GetValueOrDefault(award.CrewId) == award.BattleId)
                throw new ScenarioException("Invalid pilot award ledger.");
            if (battles.TryGetValue(award.BattleId, out var battle) &&
                (battle.PlayerWon != (award.Reason == PilotAwardReasons.Victory) || !battle.Units.Any(u =>
                    u.Side == battle.PlayerSide && u.Kind == TacticalUnitKind.Drone && u.State != TacticalUnitState.Destroyed &&
                    u.Build?.PilotId == award.CrewId)))
                throw new ScenarioException("Invalid pilot award ledger.");
        }
    }
}
