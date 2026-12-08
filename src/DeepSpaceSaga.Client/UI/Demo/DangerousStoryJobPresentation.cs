using DeepSpaceSaga.Contracts;

namespace DeepSpaceSaga.Client.UI.Demo;

internal static class DangerousStoryJobPresentation
{
    internal static IReadOnlyList<string> Lines(DangerousStoryJobSnapshot job, ThreatRoutesSnapshot? routes, Func<string, string> stationName)
    {
        var lines = new List<string>();
        if (job.ContractId is null) lines.Add(Localization.Get(job.BriefingTextKey));
        lines.Add(string.Format(Localization.Get("Demo.DangerousJob.Terms"), stationName(job.DestinationStationId),
            job.Payout, StationJobsPresentation.Time(job.DeadlineGameTimeMs)));
        lines.Add(Localization.Get(job.Status == StationJobStatuses.Completed ? "Demo.DangerousJob.Done" :
            job.ContractId is null ? "Demo.DangerousJob.Waiting" : "Demo.DangerousJob.Loaded"));
        foreach (var option in routes?.Options ?? [])
        {
            if (option.RouteId != job.DirectRouteId && option.RouteId != job.DetourRouteId) continue;
            string risk = Localization.Get("Demo.Route." + (option.KnownRiskBand switch { "exposed" => "Exposed", "lower" => "Lower", _ => "Unknown" }));
            string label = Localization.Get(option.IsDetour ? "Demo.Route.Detour" : "Demo.Route.Direct");
            lines.Add(string.Format(Localization.Get("Demo.DangerousJob.Route"), label,
                StationJobsPresentation.Time(option.EtaGameTimeMs), option.FuelRequiredKg?.ToString() ?? "?", risk));
            if (option.UnavailableReason is { } reason) lines.Add(ThreatRoutesPresentation.Reason(reason));
        }
        return lines;
    }
}
