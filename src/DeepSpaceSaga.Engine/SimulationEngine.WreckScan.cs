using System.Collections.Immutable;
using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Engine.Scenario;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace DeepSpaceSaga.Engine;

public sealed partial class SimulationEngine
{
    private WreckScan? ProjectWreckScan()
    {
        if (!ChapterServices || _demoCampaign.Knowledge?.Beacon is not { } beacon) return null;
        double radius = _demoDefinitions.Store!.Offers.Single(i => i.Id == "wreck").RadiusKm!.Value;
        if (_demoCampaign.ChapterComplete is { } done)
            return new(beacon.Id, done.ModuleId, "complete", _auroraSystem!.Wrecks.Id, true, radius);
        var ship = ChapterShip;
        var scanner = Ledger.Slots.FirstOrDefault(s => s.ItemId == "wreck" && PlatformReady(ship, s));
        var pose = RuntimeMotion.At(ship, _processedSimulationTimeMs);
        string? reason = scanner == null ? "scanner" :
            ship.IsDestroyed || _dialogue.Active != null || CombatOrLootOpen ? "busy" :
            ship.IsDocked || DistanceKm(pose.X - beacon.X, pose.Y - beacon.Y) > radius + 1e-9 ? "distance" : null;
        return new(beacon.Id, scanner?.Id, reason, RadiusKm: radius);
    }

    private void PrepareWreckScan(ScanWrecksCommand scan, ref DemoCampaignData candidate, ref string? reason)
    {
        var state = ProjectWreckScan();
        if (state is not { Blocker: null, ModuleId: not null } || state.BeaconId != scan.BeaconId || state.ModuleId != scan.ModuleId)
        {
            reason = state?.Blocker ?? "scanner";
            return;
        }
        candidate = candidate with { ChapterComplete = scan };
        reason = null;
    }

    private void ValidateWreckScan(DemoCampaignData campaign, GameStateData world)
    {
        if (campaign.ChapterComplete is not { } scan) return;
        string expected = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(
            scan.GetType().FullName + "\n" + JsonSerializer.Serialize(scan))));
        if (!_demoDefinitions.ChapterOne || world.ScenarioContext?.FreeportSection == null ||
            campaign.Knowledge?.Beacon.Id != scan.BeaconId || campaign.Ledger?.Purchased.GetValueOrDefault("wreck") is not > 0 ||
            !_demoDefinitions.Store!.Hull.EquipmentSlots.Contains(scan.ModuleId) || scan.ExpectedRevision >= campaign.Revision ||
            string.IsNullOrEmpty(scan.CommandId) || campaign.CommittedCommandHashes.GetValueOrDefault(scan.CommandId) != expected)
            throw new ScenarioException("Unconfirmed wreck discovery.");
    }
}
