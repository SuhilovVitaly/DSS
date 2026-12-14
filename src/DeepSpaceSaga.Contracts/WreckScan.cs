namespace DeepSpaceSaga.Contracts;

public sealed record ScanWrecksCommand(string CommandId, long ExpectedRevision, string BeaconId, string ModuleId)
    : DemoCampaignCommand(CommandId, ExpectedRevision);

public sealed record WreckScan(string BeaconId, string? ModuleId, string? Blocker,
    string? FieldId = null, bool ChapterComplete = false, double RadiusKm = 0);
