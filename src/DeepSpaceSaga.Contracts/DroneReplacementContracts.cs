using System.Collections.Immutable;

namespace DeepSpaceSaga.Contracts;

public sealed record PurchaseDroneCommand(string CommandId, long ExpectedRevision, string OfferId, string HangarModuleId, int SlotIndex)
    : DemoCampaignCommand(CommandId, ExpectedRevision);
public sealed record EquipDroneCommand(string CommandId, long ExpectedRevision, string DroneId, string OfferId)
    : DemoCampaignCommand(CommandId, ExpectedRevision);
public sealed record ReplacementSlot(string HangarModuleId, int SlotIndex);
public sealed record ReplacementOffer(string Id, string CatalogId, bool Equipment, long Total, int Stock,
    ImmutableArray<string> Items, ImmutableArray<ReplacementSlot> CompatibleSlots, string? Reason = null)
{
    [System.Text.Json.Serialization.JsonConverter(typeof(ImmutableArrayDefaultJsonConverter<DroneUpgradeComparison>))]
    public ImmutableArray<DroneUpgradeComparison> Comparisons { get; init; } = [];
}
public sealed record DroneUpgradeStats(double MassKg, double Range, int DamageMin, int DamageMax, int Armor, int ShieldDefense);
public sealed record DroneUpgradeComparison(string DroneId, string Kind, DroneUpgradeStats Before, DroneUpgradeStats? After, string? Reason);
public sealed record ReplacementSnapshot(ImmutableArray<ReplacementOffer> Offers, string? LastDroneId = null, string? Reason = null);
