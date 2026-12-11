using DeepSpaceSaga.Contracts;

namespace DeepSpaceSaga.Client.UI.Demo;

internal static class CrewHistoryPresentation
{
    internal static string Text(string key, params object[] values) =>
        string.Format(Localization.Get("Demo.CrewHistory." + key), values);

    internal static IReadOnlyList<string> Lines(CrewHistoryEntry entry)
    {
        var member = entry.Member;
        var lines = new List<string> { Text("Skills", member.Accuracy, member.Maneuver, member.Initiative) };
        if (entry.DeathReason == CrewHistoryReasons.DroneDestroyed)
        {
            lines.Add(Text("Lost"));
            if (entry.DeathGameTimeMs is long time) lines.Add(Text("AtTime", StationJobsPresentation.Time(time)));
            lines.Add(Text("Attained", entry.Experience, entry.Rank));
            lines.Add(entry.Specialization is null ? Text("None") :
                string.Format(Localization.Get("Demo.PilotRank.Selected"), Localization.Get("Demo.PilotRank." + entry.Specialization)));
        }
        else lines.Add(member.Role != CrewRole.Pilot ? Text("Other") : Text(entry.AssignedDroneId is null ? "Available" : "Assigned"));
        return lines;
    }
}
