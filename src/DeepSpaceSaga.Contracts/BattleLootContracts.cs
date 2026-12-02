using System.Collections.Immutable;
using System.Text.Json.Serialization;

namespace DeepSpaceSaga.Contracts;

public interface ILootCampaignCommand { string BattleId { get; } }
public sealed record OpenBattleResultsCommand(string CommandId, long ExpectedRevision, string BattleId)
    : DemoCampaignCommand(CommandId, ExpectedRevision)
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
    public bool AdoptLegacyCheckpoint { get; init; }
}
public sealed record AcknowledgeBattleResultsCommand(string CommandId, long ExpectedRevision, string BattleId,
    bool ConfirmDiscard = false) : DemoCampaignCommand(CommandId, ExpectedRevision);

public sealed record JettisonCargoCommand(string CommandId, long ExpectedRevision, string BattleId, string ItemTypeId, long Quantity)
    : DemoCampaignCommand(CommandId, ExpectedRevision), ILootCampaignCommand;
public sealed record CollectLootConsumablesCommand(string CommandId, long ExpectedRevision, string BattleId,
    string ObjectId, string ItemTypeId, long Quantity) : DemoCampaignCommand(CommandId, ExpectedRevision), ILootCampaignCommand;
public sealed record AttemptScrapCommand(string CommandId, long ExpectedRevision, string BattleId, string ObjectId)
    : DemoCampaignCommand(CommandId, ExpectedRevision), ILootCampaignCommand;
public sealed record AttemptModuleSalvageCommand(string CommandId, long ExpectedRevision, string BattleId,
    string ObjectId, string InstanceId) : DemoCampaignCommand(CommandId, ExpectedRevision), ILootCampaignCommand;
public sealed record FinishBattleLootCommand(string CommandId, long ExpectedRevision, string BattleId, bool ConfirmDiscard = false)
    : DemoCampaignCommand(CommandId, ExpectedRevision), ILootCampaignCommand;

public enum LootRowKind { Consumable, Scrap, Module }
public enum LootBatchKind { Components, Scrap }
public sealed record LootRowKey(string ObjectId, LootRowKind Kind, string EntryId);

/// <summary>A null Row requests all eligible material rows in the optional batch. Pilot arrest is a separate command.</summary>
public sealed record StartLootOperationsCommand(string CommandId, long ExpectedRevision, string BattleId, LootRowKey? Row = null)
    : DemoCampaignCommand(CommandId, ExpectedRevision), ILootCampaignCommand
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public long? RequestedQuantity { get; init; }
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public LootBatchKind? Batch { get; init; }
}
public sealed record AdvanceLootOperationsCommand(string CommandId, long ExpectedRevision, string BattleId)
    : DemoCampaignCommand(CommandId, ExpectedRevision), ILootCampaignCommand;
public sealed record ClaimExtractedLootCommand(string CommandId, long ExpectedRevision, string BattleId, LootRowKey Row)
    : DemoCampaignCommand(CommandId, ExpectedRevision), ILootCampaignCommand;
public sealed record LootOperationSnapshot(string OperationId, LootRowKey Row, int DurationMs, int RemainingMs);

public sealed record LootSessionSnapshot(string BattleId, string Phase, ImmutableArray<LootObjectSnapshot> Objects, bool HasUnclaimed)
{
    public ImmutableArray<LootCargoSnapshot> Cargo { get; init; } = [];
    public long FreeCargoKg { get; init; }
    public int? FreePrisonerCabins { get; init; }
    public bool RequiresPrisonerBeforeExit { get; init; }
    public ImmutableArray<LootOperationSnapshot> Operations { get; init; } = [];
}
public sealed record LootCargoSnapshot(string ItemTypeId, long Quantity, long UnitMassKg, long QuantityStep);
public sealed record LootObjectSnapshot(string ObjectId, string Kind, ImmutableArray<LootConsumableSnapshot> Consumables,
    ScrapLootSnapshot? Scrap, ImmutableArray<ModuleLootSnapshot> Modules, LootPilotSnapshot? Pilot,
    double X = 0, double Y = 0, double Direction = 0);
public sealed record LootConsumableSnapshot(string ItemTypeId, long Remaining, bool CanCollect, string? Reason, long UnitMassKg = 0)
{
    public long? OriginalQuantity { get; init; }
}
public sealed record ScrapLootSnapshot(string ItemTypeId, long Quantity, int ChanceBasisPoints, string State, bool CanAttempt, string? Reason, long RequiredMassKg = 0)
{
    public long? EstimatedValueTokens { get; init; }
    public bool CanClaimExtracted { get; init; }
}
public sealed record ModuleLootSnapshot(string InstanceId, string Category, string CatalogId, string ItemTypeId,
    string DisplayName, string ConditionLabel, long EstimatedValueTokens, int ChanceBasisPoints, string State, bool CanAttempt, string? Reason, long RequiredMassKg = 0)
{
    public bool CanClaimExtracted { get; init; }
}
public sealed record LootPilotSnapshot(string SourcePilotId, string DisplayName, string? PortraitAssetId, bool Alive,
    string? CaptureReason, bool Captured = false, CrewGender Gender = CrewGender.Female);

public static class LootPhases
{
    public const string Open = "Open";
    public const string Closed = "Closed";
}
public static class LootAttemptStates
{
    public const string NotAttempted = "NotAttempted";
    public const string Failed = "Failed";
    public const string Collected = "Collected";
    public const string ExtractedWaiting = "ExtractedWaiting";
    public const string Discarded = "Discarded";
}
public static class LootSourceKinds
{
    public const string EscapePod = "EscapePod";
}

public static class BattleLootReasons
{
    public const string PrisonerRequired = "loot_prisoner_required";
    public const string NotCargoItem = "loot_not_cargo_item";
    public const string NotEnoughQuantity = "loot_not_enough_quantity";
    public const string WrongBattle = "loot_wrong_battle";
    public const string NotVictory = "loot_not_victory";
    public const string LootClosed = "loot_closed";
    public const string InvalidTarget = "loot_invalid_target";
    public const string AlreadyAttempted = "loot_already_attempted";
    public const string CargoFull = "loot_cargo_full";
    public const string ConfirmDiscardRequired = "loot_confirm_discard_required";
    public const string InvalidQuantity = "loot_invalid_quantity";
    public const string OperationsRunning = "loot_operations_running";
    public const string OperationNotDue = "loot_operation_not_due";
}
