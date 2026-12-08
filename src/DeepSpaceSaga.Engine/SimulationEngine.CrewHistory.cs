using System.Collections.Immutable;
using DeepSpaceSaga.Contracts;

namespace DeepSpaceSaga.Engine;

public sealed partial class SimulationEngine
{
    private CrewHistorySnapshot BuildCrewHistory(SpaceObjectRuntime ship, ImmutableArray<PilotExperienceSnapshot> experience)
    {
        var xp = experience.ToDictionary(p => p.CrewId, p => p.TotalXp, StringComparer.Ordinal);
        var assignments = GetOwnedWing(ship.InitialMotion.ObjectId).Where(d => !d.Destroyed && !string.IsNullOrEmpty(d.CrewId))
            .ToLookup(d => d.CrewId, d => d.DroneId, StringComparer.Ordinal);
        CrewHistoryEntry Entry(CrewMemberSnapshot person, PilotMemorialEntry? loss)
        {
            var rank = _demoCampaign.PilotRanks?.GetValueOrDefault(person.Id);
            return new(person, xp.GetValueOrDefault(person.Id), rank?.Rank ?? 0, rank?.Specialization,
                loss is null ? assignments[person.Id].FirstOrDefault() : null, loss?.BattleId, loss?.GameTimeMs,
                loss is null ? null : CrewHistoryReasons.DroneDestroyed);
        }
        return new(BuildCrewProjection(ship).Select(c => Entry(c, null)).ToImmutableArray(),
            _demoCampaign.PilotMemorial.Select(m => Entry(m.Pilot, m)).ToImmutableArray());
    }
}
