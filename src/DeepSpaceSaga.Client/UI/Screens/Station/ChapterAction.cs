using DeepSpaceSaga.Contracts;

namespace DeepSpaceSaga.Client.UI.Screens.Station;

internal sealed record ChapterAction(JobObligation? Job, string Key, int Ready)
{
    internal static ChapterAction Resolve(StationJobsSnapshot board, string? selected)
    {
        var jobs = board.Obligations;
        bool docked = board.DockedStationId != null;
        static int Priority(JobObligation job) =>
            AuroraShopScreen.CanDeliver(job) || AuroraShopScreen.CanInspect(job) || AuroraShopScreen.CanLaunch(job)
                ? 0 : job.ReturnRequired ? 1 : 2;

        var job = jobs.Where(j => j.Status == "active" || j.ReturnRequired)
            .OrderByDescending(j => j.ContractId == selected)
            .ThenBy(Priority)
            .ThenBy(j => j.DeadlineGameTimeMs)
            .ThenBy(j => j.ContractId, StringComparer.Ordinal)
            .FirstOrDefault();
        string key = job switch
        {
            null when !docked && board.CompletedOrders > 0 => "return",
            null when !docked => "Job.port",
            null when board.CompletedOrders > 0 => "restock",
            null => "choose",
            { ReturnRequired: true } => "unpaid",
            { Reason: not null and not "distance" } => "Job." + job.Reason,
            _ when docked => "undock",
            _ when AuroraShopScreen.CanDeliver(job) => "handoff",
            _ when AuroraShopScreen.CanInspect(job) => "inspect",
            _ when AuroraShopScreen.CanLaunch(job) => "Job.launch",
            _ => "confirm"
        };
        return new(job, key, jobs.Count(AuroraShopScreen.CanDeliver));
    }

    internal static long Remaining(JobObligation job, StationJobsSnapshot board) =>
        Math.Max(0, job.DeadlineGameTimeMs - board.ObservedAtGameTimeMs);

    internal static string Text(string key) => Localization.Get("Aurora.Alpha.journal." + key);

    internal string Instruction()
    {
        string action = Key.StartsWith("Job.", StringComparison.Ordinal)
            ? Localization.Get("Aurora." + Key) : Text(Key);
        if (Job?.Target == null) return action;
        string target = $"{Localization.Get("Aurora.Job." + Job.Type)} · {Localization.Get(Job.Target.NameKey)}";
        if (Key == "handoff")
            return action.Replace("{count}", Ready.ToString()).Replace("{target}", target);
        return $"{action} · {target}";
    }

    internal string Totals(StationJobsSnapshot board) => Text("counts")
        .Replace("{orders}", board.CompletedOrders.ToString())
        .Replace("{trips}", board.CompletedTrips.ToString())
        .Replace("{count}", Ready.ToString());
}
