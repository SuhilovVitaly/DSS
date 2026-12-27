using System.Collections.Immutable;

namespace DeepSpaceSaga.Contracts;

public enum ShopAction { Defer, Exchange, Install, Remove, Replace, BuyDrone, Refill, Hire }
public enum AuroraSlotKind { Equipment, Drone }

public sealed record ShopCommand(string CommandId, long ExpectedRevision, string VisitId, string OfferId,
    ShopAction Action, string? SlotId = null, int Quantity = 1) : DemoCampaignCommand(CommandId, ExpectedRevision);

public sealed record AuroraSlot(string Id, AuroraSlotKind Kind, string? ItemId = null, string? PilotId = null, bool Operational = true);
public sealed record ShopOffer(string Id, string NameKey, string Category, long Price, long TradeIn, long Due,
    int Stock, int Stored, bool Compatible, string? Blocker, long ReinstallPrice = 0);
public sealed record BuyerInvitation(string Id, string DialogueId, string SpeakerId);
public sealed record AuroraShop(string VisitId, long Revision, string ShipId, bool LightCarrier,
    ImmutableArray<ShopOffer> Offers, ImmutableArray<AuroraSlot> Slots, decimal FuelKg, int TankKg,
    int FoodDays, int FoodCapacity, long FreeHoldKg, int FreeCabins, BuyerInvitation? Invitation = null, long DailyWage = 0)
{
    [System.Text.Json.Serialization.JsonIgnore(Condition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull)]
    public ChapterKit? Goal { get; init; }
    [System.Text.Json.Serialization.JsonIgnore(Condition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull)]
    public ChapterBeaconRange? BeaconRange { get; init; }
}

/// <summary>Equipment only. Fuel and food depend on the intended flight.</summary>
public sealed record ChapterKit(long HullDue, long ScannerDue, long Missing, bool Installed, string? Blocker);
