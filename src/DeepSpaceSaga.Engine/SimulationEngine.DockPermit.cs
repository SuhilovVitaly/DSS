using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Engine.Rng;
using DeepSpaceSaga.Engine.Scenario;
using DeepSpaceSaga.Motion;

namespace DeepSpaceSaga.Engine;

public sealed partial class SimulationEngine
{
    private bool AuroraPermit(DialogueState frame) =>
        _demoDefinitions.ChapterOne && _scenarioContext is { ScenarioId: "aurora", StoryVersion: 2 } &&
        frame is { DialogueDefinitionId: "freeport", CurrentNodeId: "permit", StationObjectId: "SPC-0002", Frame: not null };

    // Reconstructible from the world and dialogue identity, without advancing other RNG streams.
    internal static DockPermit Assignment(ulong seed, string instance, long revision, string ship, long fee)
    {
        string id = FormattableString.Invariant($"AuroraDock:{instance}:{revision}");
        Random Stream(string name) => RngStreamNames.CreateDeterministicRandom(RngStreamSeedDerivation.DeriveStreamSeed(seed, name));
        var layout = Stream("AuroraBerths:" + instance);
        var gates = Enumerable.Range(1, 6).ToArray();
        layout.Shuffle(gates.AsSpan());
        var flight = Stream(id);
        int[] rates = [-3, -2, -1, 1, 2, 3];
        return new(id, ship, "SPC-0002", gates[0], (1 << (gates[1] - 1)) | (1 << (gates[2] - 1)),
        flight.Next(2) * 2 - 1, flight.Next(360000), rates[flight.Next(6)], fee);
    }

    private void ValidateSavedPermit(GameStateData world, List<SpaceObjectRuntime> objects)
    {
        if (world.DialogueState?.ActiveDialogue is not { } active) return;
        const string message = "Invalid saved Aurora dock permit.";
        // Both the offer and the assigned berth are projected by BuildDialogueSnapshot.
        if (_demoDefinitions.ChapterOne && active is { DialogueDefinitionId: "freeport", CurrentNodeId: "permit", StationObjectId: "SPC-0002" })
        {
            // Only the original offer (including legacy saves) has no assigned attempt.
            if (active.Parameters == null || world.DialogueState.Progress?.StationAccessStates == null ||
                (active.Revision == 0) != (active.Docking == null))
                throw new ScenarioException(message);
        }
        if (active.Docking is not { } p) return;
        if (!_demoDefinitions.ChapterOne || world.ScenarioContext is not { ScenarioId: "aurora", StoryVersion: 2, ArrivalReached: true } context ||
           world.MasterSeed is not ulong seed || world.CurrentSpeed != "Speed0" ||
           active is not { DialogueDefinitionId: "freeport", CurrentNodeId: "permit", StationObjectId: "SPC-0002", Frame: not null, Revision: > 0 and < long.MaxValue } ||
           active.InstanceId != $"dialogue-{world.DialogueState.NextInstanceId}" ||
           world.DemoCampaign?.Lieutenant == null ||
           objects.FirstOrDefault(o => o.InitialMotion.ObjectId == world.PlayerShipObjectId) is not { IsDocked: false, IsDestroyed: false } ship ||
           objects.FirstOrDefault(o => o.InitialMotion.ObjectId == active.StationObjectId) is not { IsDestroyed: false, PortFeeCreditsPerDay: long fee } port ||
           !port.StationCrew.Any(c => c.Id == active.ParticipantId && c.Role == StationCrewRoles.DockOperator) ||
           world.DialogueState.Progress.StationAccessStates.GetValueOrDefault(active.StationObjectId)?.AccessDenied == true ||
           p != Assignment(seed, context.CampaignRunId + "/" + active.InstanceId, active.Revision, world.PlayerShipObjectId, fee))
            throw new ScenarioException(message);
        var a = PredictMotion(ship, Math.Max(0, world.MotionTimeMs - ship.StartGameTimeMs));
        var b = PredictMotion(port, Math.Max(0, world.MotionTimeMs - port.StartGameTimeMs));
        if (!VelocityPlan.Compatible(a, b) || double.Hypot(a.X - b.X, a.Y - b.Y) > ArrivalKm * WorldUnitsPerKm)
            throw new ScenarioException(message);
    }

    private bool HasDockProtocol(DialogueState active) => AuroraPermit(active) && active.Docking == null &&
        _scenarioContext is { FirstDocked: true, FreeportSection: not null };

    private string? CheckApproach(DialogueState active, DialogueCommand command, out bool issue)
    {
        issue = false;
        const string invalid = "invalid_dock_request";
        var request = command.Docking;
        if (active.Docking == null && command.ChoiceId == "refuse_fee" && request == null) return null;
        if (command.ChoiceId == "refuse_fee" && active.Docking is { } current &&
           request is { Operation: "cancel", Inputs.IsDefault: false, Inputs.Length: 0 } && request.AttemptId == current.AttemptId) return null;
        if (command.ChoiceId != "accept_fee" || PlayerShipObjectId is not { } ship ||
           _objects.FirstOrDefault(o => o.InitialMotion.ObjectId == active.StationObjectId && !o.IsDestroyed)?.PortFeeCreditsPerDay is not long fee ||
           fee < 0 || PlayerCredits < fee || !_objects.Any(o => o.InitialMotion.ObjectId == ship && !o.IsDestroyed && !o.IsDocked)) return invalid;
        if (active.Docking is not { } p)
        {
            if (request?.Operation == "auto" || request == null && HasDockProtocol(active))
            {
                if (!HasDockProtocol(active) || request is { AttemptId: not null } or { Inputs.IsDefault: true } or { Inputs.Length: not 0 } ||
                    PreparePermit(active)?.Docking is not { } assigned) return invalid;
                var run = DockingReferenceRun.Finish(assigned);
                return Motion.DockMotion.Replay(assigned, run.Inputs).Status == "lock" ? null : invalid;
            }
            if (request != null && request is not { Operation: "manual", AttemptId: null, Inputs.IsDefault: false, Inputs.Length: 0 }) return invalid;
            issue = true;
            return null;
        }
        if (p != Assignment(MasterSeed, _scenarioContext!.CampaignRunId + "/" + active.InstanceId, active.Revision, ship, fee) || request?.AttemptId != p.AttemptId) return invalid;
        if (request is { Operation: "retry", Inputs.IsDefault: false, Inputs.Length: 0 })
        {
            issue = true;
            return null;
        }
        if (request.Operation != "finish" || Motion.DockMotion.Replay(p, request.Inputs).Status != "lock") return invalid;
        return null;
    }

    // Called only after PrepareChoice has validated navigation, access and the proposed transfer.
    private DialogueState? PreparePermit(DialogueState active)
    {
        if (!AuroraPermit(active) || active.Revision >= long.MaxValue - 1 || PlayerShipObjectId is not { } ship ||
           !_objects.Any(o => o.InitialMotion.ObjectId == ship && !o.IsDestroyed && !o.IsDocked) ||
           _objects.FirstOrDefault(o => o.InitialMotion.ObjectId == active.StationObjectId && !o.IsDestroyed)?.PortFeeCreditsPerDay is not long fee || fee < 0)
            return null;
        long revision = active.Revision + 1;
        return active with { Revision = revision, Docking = Assignment(MasterSeed, _scenarioContext!.CampaignRunId + "/" + active.InstanceId, revision, ship, fee) };
    }
}
