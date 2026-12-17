namespace DeepSpaceSaga.Contracts;

/// <summary>Identity and optimistic concurrency shared by explicitly supported campaign actions.</summary>
public abstract record DemoCampaignCommand(string CommandId, long ExpectedRevision);

public sealed record DemoCampaignResponse(string CommandId, bool Applied, string? Reason, long Revision,
    StationRepairSnapshot? StationRepair = null, SupplySnapshot? Supply = null, ReplacementSnapshot? Replacement = null,
    RecruitmentSnapshot? Recruitment = null, CrewUpkeepSnapshot? Upkeep = null, DemoRewardsSnapshot? Rewards = null);

/// <summary>Absent sections indicate unavailable features, never implicit resources or entitlements.</summary>
public sealed record AuroraOpeningSnapshot(string Phase, string? StationId = null, string? CaptiveId = null,
    double? OutpostX = null, double? OutpostY = null, string? FrameId = null, bool Terminal = false, string? FreeportSection = null,
    bool ArrivalReached = false, bool AutoDock = false);

public sealed record DemoCampaignSnapshot(
    long Revision,
    long CommitSequence,
    DemoCompanySnapshot? Company = null,
    DemoTransportSnapshot? Transport = null,
    DemoEncountersSnapshot? Encounters = null,
    DemoRewardsSnapshot? Rewards = null,
    DemoProgressionSnapshot? Progression = null,
    DemoStorySnapshot? Story = null,
    DemoStartSnapshot? Start = null,
    CarrierSensorSnapshot? Sensor = null,
    SensorOperatorSnapshot? SensorOperator = null,
    FogOfWarSnapshot? FogOfWar = null,
    SensorContactReportBatch? PendingSensorReport = null,
    WorldEncounterSnapshot? WorldEncounter = null,
    ThreatRoutesSnapshot? ThreatRoutes = null, DemoDebugSettings? DebugSettings = null)
{
    public LieutenantCatalog? LieutenantOptions { get; init; }
    public WreckScan? WreckScan { get; init; }
    public AuroraShop? Shop { get; init; }
    public AuroraSurvey? Survey { get; init; }
    public LieutenantProfile? Lieutenant { get; init; }
    public AuroraOpeningSnapshot? Aurora { get; init; }
    public DemoOpeningSnapshot? Opening { get; init; }
    public VoyageReadinessSnapshot? VoyageReadiness { get; init; }
    public BattleResultsSnapshot? BattleResults { get; init; }
}

public sealed record DemoOpeningSnapshot(DemoOpeningPhase Phase, string? BattleId = null);

public enum DemoOpeningPhase
{
    Intro, ReadyForAmbush, Ambush, Loot, Interrogation, FuelBriefingPending, Guidance
}

public sealed record DemoCompanySnapshot(CampaignRoundtripSnapshot? Roundtrip = null, PilotLossSnapshot? PilotLoss = null,
    CampaignOutcomeSnapshot? Outcome = null, StationRepairSnapshot? StationRepair = null, SupplySnapshot? Supply = null,
    ReplacementSnapshot? Replacement = null, RecruitmentSnapshot? Recruitment = null, CrewUpkeepSnapshot? Upkeep = null,
    PrisonerCustodySnapshot? Prisoners = null);
public sealed partial record DemoTransportSnapshot;
public sealed partial record DemoEncountersSnapshot;
public sealed partial record DemoRewardsSnapshot
{
    public TargetBountySnapshot? Bounties { get; init; }
    public BountyPaymentSnapshot? BountyPayment { get; init; }
    public LootSessionSnapshot? Loot { get; init; }
}
public sealed partial record DemoProgressionSnapshot;
public sealed partial record DemoStorySnapshot
{
    public OpeningInvestigationSnapshot? OpeningInvestigation { get; init; }
}

public sealed record OpeningInvestigationSnapshot(double OutpostX, double OutpostY, DemoOpeningPhase Stage,
    string RecommendedStationId, string RecommendedStationName, string ObjectiveKey, string NextStepKey);

public static class DemoCampaignReasons
{
    public const string Unsupported = "unsupported";
    public const string InvalidIdentity = "invalid_identity";
    public const string IdentityConflict = "identity_conflict";
    public const string StaleRevision = "stale_revision";
    public const string CarrierDestroyed = "carrier_destroyed";
    public const string BattleActive = "battle_active";
    public const string Unavailable = "unavailable";
    public const string AlreadyApplied = "already_applied";
}
