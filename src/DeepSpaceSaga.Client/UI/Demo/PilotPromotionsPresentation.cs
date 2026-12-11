using DeepSpaceSaga.Contracts;

namespace DeepSpaceSaga.Client.UI.Demo;

internal static class PilotPromotionsPresentation
{
    private static string Text(string key) => Localization.Get("Demo.PilotRank." + key);
    internal static IEnumerable<string> Lines(PilotPromotionSnapshot rank)
    {
        yield return string.Format(Text("Rank"), rank.Rank);
        yield return string.Format(Text("Skills"), rank.BeforeSkills.Accuracy, rank.AfterSkills.Accuracy,
            rank.BeforeSkills.Maneuver, rank.AfterSkills.Maneuver);
        yield return Text("NextBattle");
        yield return rank.Selected is { } selected ? string.Format(Text("Selected"), Text(selected)) :
            Text(rank.UnavailableReason == PilotPromotionReasons.NeedsAssignment ? "NeedsAssignment" : rank.Choices.IsEmpty ? "Locked" : "Choice");
    }

    internal static string Preview(PilotSpecializationOption option) =>
        string.Format(Text("Preview"), Text(option.Id), option.After.Accuracy, option.After.Maneuver);

    internal static string Feedback(Task<DemoCampaignResponse> task)
    {
        if (!task.IsCompleted) return Text("Pending");
        if (!task.IsCompletedSuccessfully) return Text("Unavailable");
        var receipt = task.Result;
        if (receipt.Applied) return Text("Confirmed");
        return Text(receipt.Reason switch
        {
            PilotPromotionReasons.NotEarned => "Locked",
            PilotPromotionReasons.NeedsAssignment => "NeedsAssignment",
            PilotPromotionReasons.UnknownPilot => "Unknown",
            PilotPromotionReasons.AlreadyChosen => "Already",
            PilotPromotionReasons.InvalidChoice => "Invalid",
            DemoCampaignReasons.StaleRevision or DemoCampaignReasons.IdentityConflict => "Stale",
            DemoCampaignReasons.BattleActive => "Busy",
            _ => "Unavailable"
        });
    }
}
