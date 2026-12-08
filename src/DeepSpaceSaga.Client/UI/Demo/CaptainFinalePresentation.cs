using DeepSpaceSaga.Contracts;
namespace DeepSpaceSaga.Client.UI.Demo;
internal static class CaptainFinalePresentation
{
    internal static string OutcomeKey(string outcome) => "Demo.Captain." + (outcome switch
    {
        CaptainFinaleOutcomes.Victory => "Victory",
        CaptainFinaleOutcomes.CarrierLost => "CarrierLost",
        _ => "Defeat"
    });
    internal static IEnumerable<string> Rows(DemoFinaleSnapshot result)
    {
        yield return string.Format(Localization.Get("Demo.Captain.Elapsed"), StationJobsPresentation.Duration(result.ElapsedGameTimeMs));
        yield return string.Format(Localization.Get("Demo.Captain.Income"), result.EarnedTokens);
        yield return string.Format(Localization.Get("Demo.Captain.Losses"), result.LostCrewIds.Length, result.LostDroneIds.Length);
        yield return string.Format(Localization.Get("Demo.Captain.Jobs"), result.CompletedJobs);
        if (result.FinalRewardReceipt is not null) yield return string.Format(Localization.Get("Demo.Captain.Reward"), result.FinalRewardTokens);
    }
}
