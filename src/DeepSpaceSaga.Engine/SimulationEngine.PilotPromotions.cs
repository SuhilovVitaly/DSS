using System.Collections.Immutable;
using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Engine.Content;
using DeepSpaceSaga.Engine.Scenario;

namespace DeepSpaceSaga.Engine;

public sealed partial class SimulationEngine
{
    private static PilotSkillSnapshot Skills(CrewMemberRuntime member) => new(member.AccuracySkill, member.ManeuverabilitySkill);
    private static CrewMemberRuntime WithSkills(CrewMemberRuntime member, PilotSkillSnapshot skills) =>
        member with { AccuracySkill = skills.Accuracy, ManeuverabilitySkill = skills.Maneuver };

    private static PilotSkillSnapshot SkillBonus(PilotSkillSnapshot skills, string skill, int bonus) =>
        skill == "accuracy" ? skills with { Accuracy = Math.Min(100, skills.Accuracy + bonus) } :
            skills with { Maneuver = Math.Min(100, skills.Maneuver + bonus) };

    private (DemoCampaignData Campaign, SpaceObjectRuntime Ship) GrantFirstRanks(DemoCampaignData state, SpaceObjectRuntime ship)
    {
        if (state.CatalogFingerprint is null || _demoDefinitions.Progression is not { } rules) return (state, ship);
        var ranks = state.PilotRanks ?? ImmutableDictionary<string, PilotRankData>.Empty;
        var awards = state.PilotAwards.ToLookup(a => a.CrewId);
        var crew = ship.Crew;
        for (int i = 0; i < crew.Length; i++)
        {
            var member = crew[i];
            if (ranks.ContainsKey(member.Id) || awards[member.Id].Sum(a => (long)a.Delta) < rules.Thresholds[0]) continue;
            var before = Skills(member);
            var after = SkillBonus(before, "accuracy", rules.FirstRankAccuracyBonus);
            ranks = ranks.Add(member.Id, new(1, before, after));
            crew = crew.SetItem(i, WithSkills(member, after));
        }
        return (state with { PilotRanks = ranks }, ship with { Crew = crew });
    }

    private ImmutableArray<PilotPromotionSnapshot> BuildPilotPromotions(SpaceObjectRuntime ship, ImmutableArray<PilotExperienceSnapshot> experience)
    {
        var rules = _demoDefinitions.Progression!;
        var result = ImmutableArray.CreateBuilder<PilotPromotionSnapshot>();
        foreach (var pilot in experience)
        {
            if (ship.Crew.FirstOrDefault(c => c.Id == pilot.CrewId) is not { } member) continue;
            var rank = _demoCampaign.PilotRanks?.GetValueOrDefault(pilot.CrewId);
            var current = Skills(member);
            string? reason = rank?.Specialization is not null ? PilotPromotionReasons.AlreadyChosen :
                pilot.TotalXp < rules.Thresholds[1] ? PilotPromotionReasons.NotEarned : null;
            var choices = reason is null ? rules.Specializations.Select(s =>
                new PilotSpecializationOption(s.Id, SkillBonus(current, s.Skill, s.Bonus))).ToImmutableArray() : [];
            result.Add(new(pilot.CrewId, rank?.Rank ?? 0, rank?.Before ?? current, current, choices, rank?.Specialization, reason));
        }
        return result.ToImmutable();
    }

    private void PrepareSpecialization(ChooseSpecializationCommand command, ref DemoCampaignData candidate,
        ref string? reason, ref Action? commit)
    {
        if (candidate.CatalogFingerprint is null || _demoDefinitions.Progression is not { } rules)
        { reason = DemoCampaignReasons.Unavailable; return; }
        int shipIndex = _objects.FindIndex(o => o.InitialMotion.ObjectId == PlayerShipObjectId);
        if (shipIndex < 0) { reason = PilotPromotionReasons.UnknownPilot; return; }
        var ship = _objects[shipIndex];
        var member = ship.Crew.FirstOrDefault(c => c.Id == command.CrewId && string.Equals(c.Role, "Pilot", StringComparison.OrdinalIgnoreCase));
        if (member is null) { reason = PilotPromotionReasons.UnknownPilot; return; }
        var rank = candidate.PilotRanks?.GetValueOrDefault(member.Id);
        if (rank?.Specialization is not null) { reason = PilotPromotionReasons.AlreadyChosen; return; }
        if (rank is null || candidate.PilotAwards.Where(a => a.CrewId == member.Id).Sum(a => (long)a.Delta) < rules.Thresholds[1])
        { reason = PilotPromotionReasons.NotEarned; return; }
        var choice = rules.Specializations.FirstOrDefault(c => c.Id == command.SpecializationId);
        if (choice is null) { reason = PilotPromotionReasons.InvalidChoice; return; }
        var before = Skills(member);
        var after = SkillBonus(before, choice.Skill, choice.Bonus);
        var updated = ship with { Crew = ship.Crew.Replace(member, WithSkills(member, after)) };
        candidate = candidate with { PilotRanks = candidate.PilotRanks!.SetItem(member.Id, new(2, before, after, choice.Id)) };
        string shipId = ship.InitialMotion.ObjectId;
        int revision = checked(GetCarrierRevision(shipId) + 1);
        int hull = GetCarrierHullCurrent(shipId, GetCarrierHullMax(shipId));
        commit = () =>
        {
            _objects[shipIndex] = updated;
            _carrierHull[shipId] = new(hull, revision);
        };
    }

    private DemoCampaignData RestorePilotRanks(DemoCampaignData state, List<SpaceObjectRuntime> objects, string? shipId)
    {
        if (state.CatalogFingerprint is null || _demoDefinitions.Progression is not { } rules)
        {
            if (state.PilotRanks is { Count: > 0 }) throw new ScenarioException("Pilot rank content is unavailable.");
            return state;
        }
        int index = objects.FindIndex(o => o.InitialMotion.ObjectId == shipId);
        if (index < 0) return state;
        var ship = objects[index];
        if (state.PilotRanks is null)
        {
            var upgraded = GrantFirstRanks(state, ship);
            objects[index] = upgraded.Ship;
            return upgraded.Campaign;
        }
        var awards = state.PilotAwards.ToLookup(a => a.CrewId);
        foreach (var (id, rank) in state.PilotRanks)
        {
            var live = ship.Crew.FirstOrDefault(c => c.Id == id);
            var dead = state.PilotMemorial.FirstOrDefault(m => m.Pilot.Id == id)?.Pilot;
            var current = live is not null ? Skills(live) : dead is not null ? new PilotSkillSnapshot(dead.Accuracy, dead.Maneuver) : null;
            if (rank?.Before is not { Accuracy: >= 0 and <= 100, Maneuver: >= 0 and <= 100 } || rank.After != current ||
                rank.Rank is < 1 or > 2 || awards[id].Sum(a => (long)a.Delta) < rules.Thresholds[rank.Rank - 1])
                throw new ScenarioException("Pilot rank disagrees with crew or awards.");
            var choice = rules.Specializations.FirstOrDefault(c => c.Id == rank.Specialization);
            if (rank.Rank == 1 && (rank.Specialization is not null || rank.After != SkillBonus(rank.Before, "accuracy", rules.FirstRankAccuracyBonus)) ||
                rank.Rank == 2 && (choice is null || rank.After != SkillBonus(rank.Before, choice.Skill, choice.Bonus)))
                throw new ScenarioException("Invalid pilot promotion effect.");
        }
        if (ship.Crew.Any(c => awards[c.Id].Sum(a => (long)a.Delta) >= rules.Thresholds[0] && !state.PilotRanks.ContainsKey(c.Id)))
            throw new ScenarioException("Earned pilot rank missing.");
        return state;
    }
}
