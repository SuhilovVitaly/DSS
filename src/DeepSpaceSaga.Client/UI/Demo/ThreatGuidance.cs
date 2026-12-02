using System.Collections.Immutable;
using System.Text.Json;
using DeepSpaceSaga.Contracts;

namespace DeepSpaceSaga.Client.UI.Demo;

internal static class ThreatGuidance
{
    private static readonly Lazy<CampaignHintCatalog> Catalog = new(() => CampaignHintCatalog.Read("ThreatGuidance"));
    private static readonly Lazy<HashSet<string>> ServicePorts = new(() =>
    {
        using var json = JsonDocument.Parse(File.ReadAllBytes(Path.Combine(AppContext.BaseDirectory, "Data", "Demo", "services.json")));
        return json.RootElement.GetProperty("stationIds").EnumerateArray().Select(s => s.GetString()!).ToHashSet(StringComparer.Ordinal);
    });

    internal static string? Warning() => Catalog.Value.Steps.Length == 0 ? null : Catalog.Value.Text("capture");

    internal static string? NearestServicePort(AuthoritativeSnapshot? world)
    {
        if (world is null || world.Objects.IsDefaultOrEmpty || world.Objects.FirstOrDefault(o => o.ObjectId == world.PlayerShipObjectId) is not { } ship) return null;
        var nearest = world.Objects.Where(o => ServicePorts.Value.Contains(o.ObjectId))
            .OrderBy(o => Math.Pow(o.X - ship.X, 2) + Math.Pow(o.Y - ship.Y, 2)).ThenBy(o => o.ObjectId, StringComparer.Ordinal).FirstOrDefault();
        return nearest?.DisplayName ?? nearest?.ObjectId;
    }

    internal static IEnumerable<string> Journal(DemoCampaignSnapshot? campaign, AuthoritativeSnapshot? world, bool enabled)
    {
        if (!enabled || campaign?.Start is null || campaign.Story?.Finale is not null || Catalog.Value.Steps.Length == 0) yield break;
        var groups = campaign.Encounters?.Groups;
        var escaped = groups?.Where(g => !g.IsDebugVisible && g.Pursuit?.ObservedStatus == PursuitStatuses.Escaped)
            .OrderByDescending(g => g.Pursuit!.ObservedMotionTimeMs).FirstOrDefault()?.Pursuit;
        if (escaped?.EndReason is "start_safe" or "contact_lost")
            yield return Catalog.Value.Text(escaped.EndReason);
        if (campaign.VoyageReadiness is not { } ready) yield break;
        if (ready.ReadyDrones == 0) yield return Catalog.Value.Text("emptyWing");
        var selectedRoute = campaign.ThreatRoutes?.Options.FirstOrDefault(o => o.RouteId == campaign.ThreatRoutes.SelectedRouteId);
        var activeOrders = campaign.Transport?.StationJobs?.Obligations.Where(o => o.Status == StationJobStatuses.Active).ToArray() ?? [];
        string? storyContract = campaign.Story?.DangerousJob?.ContractId ?? campaign.Story?.FirstJob?.ContractId;
        var obligation = activeOrders.FirstOrDefault(o => o.ContractId == storyContract)
            ?? (activeOrders.Length == 1 ? activeOrders[0] : null);
        var station = selectedRoute?.DestinationStationId ?? obligation?.DestinationStationId ?? ready.SelectedStationId;
        var estimate = ready.Routes.FirstOrDefault(route => route.StationId == station);
        var reason = selectedRoute is null ? estimate?.BlockReason : selectedRoute.UnavailableReason;
        if (ready.FuelAboardKg == 0) yield return Catalog.Value.Text("fuel");
        else if (station is not null && reason is (CommandReasonCodes.InsufficientVoyageFuel or CommandReasonCodes.VoyageInsufficientFuel))
            yield return string.Format(Localization.Get("Demo.Hints.Threat.fuelAt"), estimate?.StationName ??
                world?.Objects.FirstOrDefault(o => o.ObjectId == station)?.DisplayName ?? station);
        if (ready.FreeCabins == 0) yield return Catalog.Value.Text("cabins");
        if (world is { PlayerCredits: 0 } || campaign.Company?.Recruitment?.Reason == CompanyServiceReasons.InsufficientFunds ||
            campaign.Company?.Replacement?.Offers.Any(o => o.Reason == CompanyServiceReasons.InsufficientFunds) == true)
            yield return Catalog.Value.Text("funds");
    }

    internal static ImmutableArray<string> AfterBattle(DemoCampaignSnapshot campaign, AuthoritativeSnapshot? world, TacticalBattleSnapshot battle)
    {
        if (campaign.Start is null || battle.Outcome is null || Catalog.Value.Steps.Length == 0) return [];
        var lines = ImmutableArray.CreateBuilder<string>();
        var lost = battle.Units.Where(u => u.Side == battle.PlayerSide && u.Kind == TacticalUnitKind.Drone && u.Hull == 0).Select(u => u.SourceDroneId ?? u.Id);
        foreach (string id in lost) lines.Add(Catalog.Value.Text("lostDrone", id));
        foreach (var row in campaign.Company?.PilotLoss?.Memorial.Where(m => m.BattleId == battle.BattleId) ?? [])
            lines.Add(Catalog.Value.Text("lostPilot", row.Pilot.DisplayName));
        if (campaign.Company?.Supply is { } supply)
            lines.Add(Catalog.Value.Text("ammo", supply.Drones.Sum(d => (long)d.AmmoCurrent), supply.Stock));
        if (campaign.Story?.Finale is null && campaign.BattleResults?.PlayerCarrierDestroyed != true && NearestServicePort(world) is { } port)
            lines.Add(Catalog.Value.Text("port", port));
        return lines.ToImmutable();
    }
}
