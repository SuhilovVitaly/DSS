using System.Globalization;
using DeepSpaceSaga.Contracts;

namespace DeepSpaceSaga.Client.UI.Demo;

internal static class VoyageProfitPresentation
{
    internal static string Text(string key, params object[] args) =>
        string.Format(CultureInfo.CurrentCulture, Localization.Get("Finance.VoyageProfit." + key), args);

    internal static string Rejection(string? reason) => reason switch
    {
        VoyageProfitReasons.RouteUnavailable => "RouteUnavailable",
        VoyageProfitReasons.NotDocked => "NotDocked",
        DemoCampaignReasons.StaleRevision => "Stale",
        _ => "Unavailable"
    };

    internal static string BlockedDeparture(string? reason) =>
        reason is null ? Text("RouteBlocked") : ThreatRoutesPresentation.Reason(reason);
}
