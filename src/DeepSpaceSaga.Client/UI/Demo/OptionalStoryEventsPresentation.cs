using DeepSpaceSaga.Contracts;
namespace DeepSpaceSaga.Client.UI.Demo;
internal static class OptionalStoryEventsPresentation
{
    internal static string Message(OptionalEventSnapshot message, Func<string, string> stationName)
    {
        var lines = new List<string>
        {
            Localization.Get(message.MessageKey),
            string.Format(Localization.Get("Demo.Radio.Terms"), stationName(message.OriginStationId), message.RewardTokens)
        };
        if (message.DestinationStationId is { } destination) lines.Add(string.Format(Localization.Get("Demo.Radio.Destination"), stationName(destination)));
        if (message.UnavailableReason is not null) lines.Add(Localization.Get("Demo.Radio.Gone"));
        foreach (var choice in message.Choices) lines.Add(Localization.Get(choice.LabelKey) + " · " + Localization.Get(choice.ConsequenceKey));
        return string.Join("\n\n", lines);
    }
}
