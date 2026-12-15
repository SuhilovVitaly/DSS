using System.Collections.Immutable;

namespace DeepSpaceSaga.Contracts;

public enum FleetSpecialty { Engineer, Navigator, Coordinator }

public sealed record LieutenantProfile(string FirstName, string LastName, int Age, string PortraitId, FleetSpecialty Specialty)
{
    public const string DefaultFirstName = "Джерард";
    public const string DefaultLastName = "Дин";
    public const int DefaultAge = 27;

    public string DisplayName => $"{FirstName} {LastName}";
}

public sealed record LieutenantCatalog(int MinAge, int MaxAge, ImmutableArray<string> Portraits);

public sealed record ConfirmLieutenantCommand(string CommandId, long ExpectedRevision, string DialogueInstanceId,
    long DialogueRevision, LieutenantProfile Profile) : DemoCampaignCommand(CommandId, ExpectedRevision);
