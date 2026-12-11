using System.Collections.Immutable;
using System.Text.Json.Serialization;

namespace DeepSpaceSaga.Contracts;

public sealed record ChooseSpecializationCommand(string CommandId, long ExpectedRevision, string CrewId, string SpecializationId)
    : DemoCampaignCommand(CommandId, ExpectedRevision);

public sealed record PilotSkillSnapshot(int Accuracy, int Maneuver);
public sealed record PilotSpecializationOption(string Id, PilotSkillSnapshot After);
public sealed record PilotPromotionSnapshot(string CrewId, int Rank, PilotSkillSnapshot BeforeSkills, PilotSkillSnapshot AfterSkills,
    [property: JsonConverter(typeof(ImmutableArrayDefaultJsonConverter<PilotSpecializationOption>))]
    ImmutableArray<PilotSpecializationOption> Choices, string? Selected, string? UnavailableReason);

public sealed partial record DemoProgressionSnapshot
{
    public ImmutableArray<PilotPromotionSnapshot> Promotions { get; init; } = [];
}

public static class PilotPromotionReasons
{
    public const string NeedsAssignment = "promotion_needs_assignment";
    public const string UnknownPilot = "promotion_unknown_pilot";
    public const string NotEarned = "promotion_not_earned";
    public const string AlreadyChosen = "promotion_already_chosen";
    public const string InvalidChoice = "promotion_invalid_choice";
}
