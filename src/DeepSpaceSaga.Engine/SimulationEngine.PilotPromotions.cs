using System.Collections.Immutable;
using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Engine.Content;
using DeepSpaceSaga.Engine.Scenario;
using DeepSpaceSaga.Engine.TacticalBattle;

namespace DeepSpaceSaga.Engine;

public sealed partial class SimulationEngine
{
    private static PilotSkillSnapshot Skills(CrewMemberRuntime member) => new(member.AccuracySkill, member.ManeuverabilitySkill);
    private static CrewMemberRuntime WithSkills(CrewMemberRuntime member, PilotSkillSnapshot skills) =>
        member with { AccuracySkill = skills.Accuracy, ManeuverabilitySkill = skills.Maneuver };

    private static PilotSkillSnapshot SkillBonus(PilotSkillSnapshot skills, string skill, int bonus) =>
        skill == "accuracy" ? skills with { Accuracy = Math.Min(100, skills.Accuracy + bonus) } :
            skills with { Maneuver = Math.Min(100, skills.Maneuver + bonus) };

    private (DemoCampaignData Campaign, SpaceObjectRuntime Ship) GrantFirstRanks(DemoCampaignData state, SpaceObjectRuntime ship,
        Func<string, (int Accuracy, int Maneuver, int Initiative)?> legacySkills)
    {
        if (state.CatalogFingerprint is null || _demoDefinitions.Progression is not { } rules) return (state, ship);
        var ranks = state.PilotRanks ?? ImmutableDictionary<string, PilotRankData>.Empty;
        var awards = state.PilotAwards.ToLookup(a => a.CrewId);
        var crew = ship.Crew;
        for (int i = 0; i < crew.Length; i++)
        {
            var member = crew[i];
            if (ranks.GetValueOrDefault(member.Id) is { AwaitingLegacyBase: false } || awards[member.Id].Sum(a => (long)a.Delta) < rules.Thresholds[0]) continue;
            if (member.AccuracySkill == 0 && member.ManeuverabilitySkill == 0)
            {
                if (legacySkills(member.Id) is not { } legacy)
                {
                    ranks = ranks.SetItem(member.Id, new(1, Skills(member), Skills(member), AwaitingLegacyBase: true));
                    continue;
                }
                member = member with { AccuracySkill = legacy.Accuracy, ManeuverabilitySkill = legacy.Maneuver, Initiative = legacy.Initiative };
            }
            var before = Skills(member);
            var after = SkillBonus(before, "accuracy", rules.FirstRankAccuracyBonus);
            ranks = ranks.SetItem(member.Id, new(1, before, after));
            crew = crew.SetItem(i, WithSkills(member, after));
        }
        return (state with { PilotRankVersion = 1, PilotRanks = ranks }, ship with { Crew = crew });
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
                rank?.AwaitingLegacyBase == true ? PilotPromotionReasons.NeedsAssignment :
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
        if (rank?.AwaitingLegacyBase == true) { reason = PilotPromotionReasons.NeedsAssignment; return; }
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

    private (int Accuracy, int Maneuver, int Initiative)? LegacyPilotSkills(DemoCampaignData state, string id, IReadOnlyCollection<OwnedDroneData> wing)
    {
        var last = state.EncounterResults.SelectMany(r => r.Units.Where(u => u.Side == r.PlayerSide && u.Build?.PilotId == id)).LastOrDefault();
        if (last?.Initiative is int initiative) return (last.Accuracy, last.Maneuver, initiative);
        if (_registry.TacticalBattle.Catalog is not { } catalog) return null;
        var scenario = catalog.Scenarios[catalog.Scenarios.Entries[0].Id];
        var side = scenario.Sides.First(s => s.Id == (scenario.Goal?.PlayerSide ?? "A"));
        int slot = Array.FindIndex(OwnedBattleAssembly.OrderedWing(wing), d => d.CrewId == id);
        if (slot < 0 || slot >= side.Drones.Length) return null;
        var pilot = catalog.Pilots[side.Drones[slot].Pilot];
        return (pilot.Accuracy.Minimum, pilot.Maneuver.Minimum, pilot.Initiative.Minimum);
    }

    private DemoCampaignData RestorePilotRanks(DemoCampaignData state, List<SpaceObjectRuntime> objects, GameStateData world)
    {
        if (state.CatalogFingerprint is null || _demoDefinitions.Progression is not { } rules)
        {
            if (state.PilotRanks is { Count: > 0 }) throw new ScenarioException("Pilot rank content is unavailable.");
            return state;
        }
        if (state.PilotRankVersion is not (null or 1) || state.PilotRankVersion == 1 && state.PilotRanks is null)
            throw new ScenarioException("Missing or unsupported pilot rank journal.");
        int index = objects.FindIndex(o => o.InitialMotion.ObjectId == world.PlayerShipObjectId);
        if (index < 0) return state;
        var ship = objects[index];
        if (state.PilotRanks is null)
        {
            var savedWing = world.SpaceObjects.First(o => o.ObjectId == world.PlayerShipObjectId).CarrierState?.OwnedDrones ?? [];
            var upgraded = GrantFirstRanks(state, ship, id => LegacyPilotSkills(state, id, savedWing));
            objects[index] = upgraded.Ship;
            var ranks = upgraded.Campaign.PilotRanks!;
            var memorial = state.PilotMemorial.ToBuilder();
            for (int i = 0; i < memorial.Count; i++)
            {
                var loss = memorial[i];
                if (state.PilotAwards.Where(a => a.CrewId == loss.Pilot.Id).Sum(a => (long)a.Delta) < rules.Thresholds[0]) continue;
                var person = loss.Pilot;
                if (person.Accuracy == 0 && person.Maneuver == 0)
                {
                    if (LegacyPilotSkills(state, person.Id, savedWing) is not { } legacy)
                    {
                        ranks = ranks.Add(person.Id, new(1, new(0, 0), new(0, 0), AwaitingLegacyBase: true));
                        continue;
                    }
                    person = person with { Accuracy = legacy.Accuracy, Maneuver = legacy.Maneuver, Initiative = legacy.Initiative };
                }
                var before = new PilotSkillSnapshot(person.Accuracy, person.Maneuver);
                var after = SkillBonus(before, "accuracy", rules.FirstRankAccuracyBonus);
                ranks = ranks.Add(person.Id, new(1, before, after));
                memorial[i] = loss with { Pilot = person with { Accuracy = after.Accuracy, Maneuver = after.Maneuver } };
            }
            return upgraded.Campaign with { PilotRanks = ranks, PilotMemorial = memorial.ToImmutable() };
        }
        var awards = state.PilotAwards.ToLookup(a => a.CrewId);
        foreach (var (id, rank) in state.PilotRanks)
        {
            var live = ship.Crew.FirstOrDefault(c => c.Id == id);
            var dead = state.PilotMemorial.FirstOrDefault(m => m.Pilot.Id == id)?.Pilot;
            var current = live is not null ? Skills(live) : dead is not null ? new PilotSkillSnapshot(dead.Accuracy, dead.Maneuver) : null;
            // Missing pilots have no active skill projection. Their archived bonus and XP still have to agree.
            if (current == null && _demoDefinitions.ChapterOne && state.MissingCrew?.Contains(id) == true &&
                awards[id].Any(a => a.BattleId == state.AuroraRescue?.BattleId))
                current = rank?.After;
            if (rank?.Before is not { Accuracy: >= 0 and <= 100, Maneuver: >= 0 and <= 100 } || rank.After != current ||
                rank.Rank is < 1 or > 2 || awards[id].Sum(a => (long)a.Delta) < rules.Thresholds[rank.Rank - 1])
                throw new ScenarioException("Pilot rank disagrees with crew or awards.");
            if (rank.AwaitingLegacyBase)
            {
                if (rank.Rank != 1 || rank.Specialization is not null || rank.Before != new PilotSkillSnapshot(0, 0) || rank.After != rank.Before)
                    throw new ScenarioException("Invalid deferred legacy pilot skills.");
                continue;
            }
            var choice = rules.Specializations.FirstOrDefault(c => c.Id == rank.Specialization);
            if (rank.Rank == 1 && (rank.Specialization is not null || rank.After != SkillBonus(rank.Before, "accuracy", rules.FirstRankAccuracyBonus)) ||
                rank.Rank == 2 && (choice is null || rank.After != SkillBonus(rank.Before, choice.Skill, choice.Bonus)))
                throw new ScenarioException("Invalid pilot promotion effect.");
        }
        if (awards.Any(a => a.Sum(row => (long)row.Delta) >= rules.Thresholds[0] && !state.PilotRanks.ContainsKey(a.Key)))
            throw new ScenarioException("Earned pilot rank missing.");
        return state with { PilotRankVersion = 1 };
    }
}
