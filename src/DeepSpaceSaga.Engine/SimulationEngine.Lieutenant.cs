using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Engine.Dialogue;
using DeepSpaceSaga.Engine.Scenario;

namespace DeepSpaceSaga.Engine;

public sealed partial class SimulationEngine
{
    private static bool PersonName(string? value) => value is { Length: > 0 and <= 32 } &&
        System.Text.RegularExpressions.Regex.IsMatch(value,
            @"\A[A-Za-zÀ-ÖØ-öø-ɏА-Яа-яЁёЀ-ӿ]+(?:[- '’][A-Za-zÀ-ÖØ-öø-ɏА-Яа-яЁёЀ-ӿ]+)*\z") &&
        value.All(c => char.IsLetter(c) || c is ' ' or '-' or '\'' or '’');

    private bool ValidLieutenant(LieutenantProfile profile, bool restoring = false) =>
        _registry.Scope?.Manifest.Lieutenant is { } options && profile.Age >= options.MinAge && profile.Age <= options.MaxAge &&
        (options.Portraits.Contains(profile.PortraitId) ||
         // Old saves retain the exact shipped image. Only an equivalent current choice may authorize it.
         (restoring && profile.PortraitId is { } previous && options.Portraits.Contains(previous switch
         {
             CharacterPortraits.LegacyCaptain => CharacterPortraits.PlayerCaptain,
             _ when previous.StartsWith("Images/Persons/W10/", StringComparison.Ordinal) => "Images/Persons/W11/" + previous["Images/Persons/W10/".Length..],
             _ when previous.StartsWith("Images/Persons/M10/", StringComparison.Ordinal) => "Images/Persons/M11/" + previous["Images/Persons/M10/".Length..],
             _ => previous
         }))) &&
        Enum.IsDefined(profile.Specialty) &&
        PersonName(profile.FirstName) && PersonName(profile.LastName);

    private void PrepareLieutenant(ConfirmLieutenantCommand command, ref DemoCampaignData candidate,
        ref string? reason, ref Action? commit)
    {
        if (_dialogue.Active is not { DialogueDefinitionId: "shuttle", CurrentNodeId: "identity" } active ||
            active.InstanceId != command.DialogueInstanceId || active.Revision != command.DialogueRevision ||
            active.ParticipantId != LieutenantId || candidate.Lieutenant != null || candidate.AuroraRescue == null)
        { reason = "profile_phase"; return; }
        if (command.Profile is not { FirstName: { } first, LastName: { } last } input)
        { reason = "profile_invalid"; return; }
        var profile = input with { FirstName = first.Trim(' '), LastName = last.Trim(' ') };
        if (!ValidLieutenant(profile)) { reason = "profile_invalid"; return; }

        int index = _objects.FindIndex(o => o.InitialMotion.ObjectId == PlayerShipObjectId && o.ShipClassId == RescueClass);
        if (index < 0 || _objects[index].Crew is not [{ Id: LieutenantId } leader])
        { reason = "profile_ship"; return; }
        var ship = _objects[index] with
        {
            Crew = [leader with
            {
                DisplayName = profile.DisplayName,
                PortraitAssetId = profile.PortraitId,
                Gender = PackedPortraitCatalog.EditionFor(profile.PortraitId) switch
                {
                    PortraitEdition.M10 or PortraitEdition.M11 => "Male",
                    PortraitEdition.W10 or PortraitEdition.W11 => "Female",
                    _ => leader.Gender
                }
            }],
            CaptainDisplayName = profile.DisplayName,
            CaptainPortraitImage = profile.PortraitId
        };
        var scene = _registry.Scope!.Dialogues.Single(d => d.DialogueId == "shuttle");
        var target = scene.Node("identity").Choices.Single(c => c.ChoiceId == "confirm").NextNodeId!;
        var next = scene.Node(target);
        var speaker = FrameParticipant(active, next, [ship], PlayerShipObjectId, candidate);
        var frame = DialogueRuntime.Bind(active with { Revision = checked(active.Revision + 1) }, next, speaker);
        candidate = candidate with { Lieutenant = profile };
        commit = () =>
        {
            _objects[index] = ship;
            _dialogue.Active = frame;
            _dialogue.Emit(active.InstanceId, "dialogue_advanced", _processedWorldTimeMs, command.CommandId, frame.TextKey);
        };
    }
}
