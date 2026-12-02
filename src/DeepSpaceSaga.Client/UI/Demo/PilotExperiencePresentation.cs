using DeepSpaceSaga.Contracts;

namespace DeepSpaceSaga.Client.UI.Demo;

internal static class PilotExperiencePresentation
{
    internal static string Text(string key, params object[] args) => string.Format(Localization.Get("Demo.PilotXp." + key), args);

    internal static string[] Lines(string name, PilotExperienceSnapshot pilot, DemoProgressionSnapshot progression) =>
    [
        name, Text("Total", pilot.TotalXp),
        pilot.LastAwardBattleId is null ? Text("Never") : Text(pilot.AwardReason == PilotAwardReasons.Victory ? "Win" : "Participation", pilot.EarnedDelta),
        pilot.NextThreshold is int threshold ? Text("Next", threshold) : Text("Max"),
        Text("Rules", progression.ParticipationXp, progression.VictoryBonusXp)
    ];
}
