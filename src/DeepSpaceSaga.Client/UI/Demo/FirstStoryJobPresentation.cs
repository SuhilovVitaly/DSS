using DeepSpaceSaga.Contracts;

namespace DeepSpaceSaga.Client.UI.Demo;

internal static class FirstStoryJobPresentation
{
    internal static IReadOnlyList<string> Lines(FirstStoryJobSnapshot job, Func<string,string> stationName) =>
    [
        .. (job.ContractId is null && job.BriefingTextKey is { } key ? new[] { Localization.Get(key) } : Array.Empty<string>()),
        string.Format(Localization.Get("Demo.FirstJob.FromTo"), stationName(job.OriginStationId), stationName(job.DestinationStationId)),
        Localization.Get("Demo.FirstJob." + (job.Delivered ? "Delivered" : job.ContractId is null ? "Waiting" : "Boarded")),
        Localization.Get("Demo.FirstJob." + (job.QualifyingTradeReceiptId is null ? "SaleDue" : "Sold"))
    ];
}
