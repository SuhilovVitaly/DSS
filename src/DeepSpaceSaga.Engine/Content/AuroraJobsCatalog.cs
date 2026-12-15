using System.Collections.Immutable;
using System.Text.Json;
using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Engine.Scenario;

namespace DeepSpaceSaga.Engine.Content;

internal sealed record AuroraTerms(string Id, string Type, string ObjectiveId, string Requirements, int MassKg,
    long DeadlineMs, int Payout, int Loyalty, int Penalty);

internal sealed record AuroraBaseProfile(string Id, string TargetId, string BeltId, string ScenarioId, int Defenders, long Seed);

internal sealed record AuroraJobsCatalog(ImmutableArray<AuroraTarget> Targets, ImmutableArray<AuroraTerms> Offers, long PeriodMs)
{
    internal AuroraBaseProfile? Base { get; private set; }

    internal static AuroraJobsCatalog? Read(ScenarioContent scope)
    {
        if (scope.Manifest.Jobs is not { } file) return null;
        var data = JsonSerializer.Deserialize<AuroraJobsCatalog>(File.ReadAllText(
            ScenarioContent.Resolve(scope.Root, file, "jobs")), ScenarioContent.Options);
        if (data == null || data.PeriodMs < GameCalendar.DayMs || data.Targets.IsDefaultOrEmpty || data.Offers.IsDefaultOrEmpty ||
            data.Targets.Any(t => t == null || string.IsNullOrWhiteSpace(t.Id) || t.Kind is not ("outpost" or "meeting" or "point" or "base") ||
                !double.IsFinite(t.X) || !double.IsFinite(t.Y) || t.RadiusKm is <= 0 or > 50 ||
                string.IsNullOrWhiteSpace(t.NameKey) || !scope.English.ContainsKey(t.NameKey) || !scope.Russian.ContainsKey(t.NameKey)) ||
            data.Targets.DistinctBy(t => t.Id).Count() != data.Targets.Length)
            throw new ScenarioException("Invalid Aurora targets or publication period.");
        var ids = new HashSet<string>(StringComparer.Ordinal);
        foreach (var o in data.Offers)
        {
            if (o == null || string.IsNullOrWhiteSpace(o.Id) || !ids.Add(o.Id) || o.Payout <= 0 || o.Loyalty < 0 ||
                o.DeadlineMs <= 0 || o.Penalty < 0 ||
                !data.Targets.Any(t => t.Id == o.ObjectiveId && (o.Type switch
                {
                    "cargo" => t.Kind is "meeting" or "outpost" && o.MassKg > 0 && o.Requirements == "hold",
                    "passenger" => t.Kind is "meeting" or "outpost" && o.MassKg == 0 && o.Requirements == "cabin",
                    "inspection" => t.Kind == "point" && o.MassKg == 0 && o.Requirements == "optics",
                    "base" => t.Kind == "base" && o.MassKg == 0 && o.Requirements == "wing",
                    _ => false
                })))
                throw new ScenarioException($"Invalid Aurora order '{o?.Id}' in {file}.");
        }
        if (scope.Manifest.BaseEncounter is { } profilePath)
        {
            try
            {
                data.Base = JsonSerializer.Deserialize<AuroraBaseProfile>(File.ReadAllText(
                    ScenarioContent.Resolve(scope.Root, profilePath, "base encounter")), ScenarioContent.Options);
            }
            catch (JsonException error)
            {
                throw new ScenarioException("Invalid Aurora base profile.", error);
            }
            if (data.Base is not { Id: "aurora-belt", TargetId: "AR-BASE", BeltId: "AR-BELT", ScenarioId: "initial", Defenders: 1, Seed: 53 } ||
                data.Targets.Count(t => t.Kind == "base") != 1 ||
                data.Offers.Count(o => o.Type == "base" && o.ObjectiveId == data.Base.TargetId && o.Requirements == "wing") != 1)
                throw new ScenarioException("Unknown Aurora base encounter.");
        }
        else if (data.Offers.Any(o => o.Type == "base")) throw new ScenarioException("Missing Aurora base profile.");
        return data;
    }
}
