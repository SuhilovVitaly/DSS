using DeepSpaceSaga.Client.UI;
using DeepSpaceSaga.Motion;
using DeepSpaceSaga.Client.UI.Screens.Dialogue;
using Silk.NET.Input;
using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Engine;
using DeepSpaceSaga.Engine.LocalClient;
using DeepSpaceSaga.Engine.Scenario;

namespace DeepSpaceSaga.Client.Tests;

public class Alpha6012
{
    internal static string Settings => Path.Combine(TestPaths.ClientOutput, "Settings.json");

    internal static DockRequest Pilot(DockPermit p)
    {
        var view = new DockingView(p);
        view.KeyDown(Key.Space);
        void Pulse(long t, string key, int count = 1) { for (int i = 0; i < count; i++) view.Record(new(t, key)); }
        Pulse(0, "stop"); Pulse(0, "c");
        Pulse(0, p.OffsetSign == 1 ? "d" : "a", 4);
        Pulse(0, p.OffsetSign == 1 ? "w" : "s", 4);
        Pulse(4000, p.OffsetSign == 1 ? "s" : "w", 4);
        Pulse(6000, p.OffsetSign == 1 ? "a" : "d", 4);
        double error = DockMotion.RollError(p.AngleMilliDeg / 1000d);
        long at = 6000 + (long)Math.Round(Math.Abs(error) * 1000);
        if (at > 6000)
        {
            Pulse(6000, error > 0 ? "q" : "e");
            Pulse(at, "c");
        }
        Pulse(at, "capture");
        view.Update(at + 52000);
        for (int i = 0; i <= 3; i++) view.PresentContact(at + 52000 + i * 370);
        return Assert.IsType<DockRequest>(view.Finish(at + 53450));
    }

    internal static void Choose(SimulationEngine game, params string[] choices)
    {
        foreach (var choice in choices)
        {
            var d = game.CaptureSnapshot().ActiveDialogue!;
            game.ReceiveDialogueCommand(new(Guid.NewGuid().ToString("N"), DialogueAction.Choose, d.InstanceId, d.Revision, choice));
            if (game.CaptureSnapshot().ActiveDialogue is { Docking: { } permit } sight && choice == "accept_fee")
            {
                Assert.False(game.CaptureSnapshot().Objects.Single(o => o.ObjectId == game.PlayerShipObjectId).IsDocked);
                game.ReceiveDialogueCommand(new(Guid.NewGuid().ToString("N"), DialogueAction.Choose, sight.InstanceId, sight.Revision, choice) { Docking = Pilot(permit) });
                Assert.True(game.CaptureSnapshot().Objects.Single(o => o.ObjectId == game.PlayerShipObjectId).IsDocked);
            }
        }
    }

    internal static ConfirmLieutenantCommand Profile(SimulationEngine game)
    {
        var results = game.CaptureSnapshot().DemoCampaign!;
        Assert.True(game.ExecuteDemoCampaign(new AcknowledgeBattleResultsCommand("close", results.Revision,
            results.BattleResults!.BattleId, true)).Applied);
        Choose(game, "wait", "orders", "cell", "wake");
        var snap = game.CaptureSnapshot();
        var scene = snap.ActiveDialogue!;
        return new("profile", snap.DemoCampaign!.Revision, scene.InstanceId, scene.Revision,
            new("Ева", "Ли", 29, snap.DemoCampaign.LieutenantOptions!.Portraits[0], FleetSpecialty.Navigator));
    }

    internal static void Advance(SimulationEngine game, long milliseconds)
    {
        var s = game.CaptureSnapshot();
        game.LoadScenario(game.CaptureSaveStateForTests(s.GameTimeMs + milliseconds * 300,
            SimulationSpeed.Speed0, s.MotionTimeMs + milliseconds), true);
    }

    internal static void Send(SimulationEngine game, string type, string? target = "SPC-0002")
    {
        bool hold = type == ShipEngineCommandTypes.SpeedHold;
        game.ReceiveCommand(new(Guid.NewGuid().ToString("N"), 1, game.PlayerShipObjectId!,
            type == NavigationComputerCommandTypes.Dock || type == NavigationComputerCommandTypes.Undock
                ? "rescue-bridge" : "rescue-engine", type, TargetObjectId: target,
            SpeedDirection: hold ? SpeedDirection.Accelerate : null, Active: hold, Latched: hold));
        game.CaptureSnapshot();
    }

    internal static void Arrive(SimulationEngine game, SimulationSpeed dockingSpeed = SimulationSpeed.Speed0)
    {
        Choose(game, "course", "fly");
        game.LoadScenario(game.CaptureSaveStateForTests(259200000, SimulationSpeed.Speed0, 864000), true);
        Choose(game, "identify", "help", "ready");
        Send(game, ShipEngineCommandTypes.SpeedSynchronization);
        Advance(game, 10000);
        if (Math.Abs(game.CaptureSnapshot().Objects.Single(o => o.ObjectId == game.PlayerShipObjectId).Direction) > 1e-6)
        {
            Send(game, ShipEngineCommandTypes.DirectionSynchronization);
            Advance(game, 20000);
        }
        Assert.Null(game.TrySetSpeed(dockingSpeed));
        Send(game, NavigationComputerCommandTypes.Dock);
        Assert.Equal(dockingSpeed, game.CaptureSaveState().GameState.DialogueState!.ResumeSpeed);
    }

    internal sealed class Visit : IAsyncDisposable
    {
        internal readonly DirectoryInfo Root = Directory.CreateTempSubdirectory();
        internal readonly SimulationEngine Game = Alpha5813.Opening(true);
        internal readonly LocalGameSessionConnection Local;
        internal string Slot => Path.Combine(Root.FullName, SaveSlotNaming.ToFileName(SaveSlotNaming.ContinuationSlotId));
        internal string Pin => Path.Combine(Root.FullName, "Freeport", Game.PointOwner!.CampaignRunId + ".json");

        internal readonly ScenarioFile BeforeProfile;
        internal readonly ConfirmLieutenantCommand Pilot;

        internal Visit(bool enabled = true, SimulationSpeed dockingSpeed = SimulationSpeed.Speed0)
        {
            Pilot = Profile(Game);
            BeforeProfile = Game.CaptureSaveState();
            Assert.True(Game.ExecuteDemoCampaign(Pilot).Applied);
            Arrive(Game, dockingSpeed);
            Choose(Game, "accept_fee", "passage", "origin", "home");
            Local = new(Game, Root.FullName, true);
            if (enabled) Local.EnableFreeportRecovery();
        }

        internal async Task Enter()
        {
            var d = Game.CaptureSnapshot().ActiveDialogue!;
            Assert.Equal("security", d.DialogueDefinitionId);
            await Local.SendDialogueCommandAsync(new("port", DialogueAction.Choose, d.InstanceId, d.Revision, "orders"));
            Assert.Null(Game.CaptureSnapshot().ActiveDialogue);
        }

        public async ValueTask DisposeAsync()
        {
            await Local.DisposeAsync();
            Root.Delete(true);
        }
    }

    [Fact]
    public async Task OnceAfterSecurity()
    {
        await using var v = new Visit();
        Assert.False(File.Exists(v.Pin));
        await v.Enter();
        Assert.Equal(RescueCheckpointStatus.Ready, v.Local.FreeportStatus);
        var first = File.ReadAllBytes(v.Pin);
        Assert.Equal(first, File.ReadAllBytes(v.Slot));
        File.SetLastWriteTimeUtc(v.Pin, DateTime.UnixEpoch);
        await v.Local.SaveAsync("manual");
        Assert.Equal(2, SaveSlotRepository.ListSlots(v.Root.FullName).Length);
        await using var loaded = LocalGameSessionConnection.CreateFromSaveFile(Settings, v.Slot);
        loaded.EnableFreeportRecovery();
        await WaitForProbe(loaded);
        Assert.Equal(RescueCheckpointStatus.Ready, loaded.FreeportStatus);
        await loaded.SaveAsync("later");
        Assert.Equal(DateTime.UnixEpoch, File.GetLastWriteTimeUtc(v.Pin));
        Assert.Equal(first, File.ReadAllBytes(v.Pin));
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => loaded.OpenFreeportAsync(new(true)).AsTask());
        Assert.Equal(RescueCheckpointStatus.Ready, loaded.FreeportStatus);
    }

    [Fact]
    public async Task FirstVisitAfterDockingAtSpeed()
    {
        await using var v = new Visit(dockingSpeed: SimulationSpeed.Speed1);
        var security = v.Game.CaptureSaveState().GameState;
        Assert.Equal(SimulationSpeed.Speed0, security.DialogueState!.ResumeSpeed);
        await v.Enter();
        Assert.Equal(RescueCheckpointStatus.Ready, v.Local.FreeportStatus);
        var first = ScenarioLoader.LoadFromFile(v.Pin, allowNonZeroGameTime: true, isSave: true).GameState;
        var ship = first.SpaceObjects.Single(o => o.ObjectId == first.PlayerShipObjectId);
        Assert.Equal(security.GameTimeMs, first.GameTimeMs);
        Assert.Equal(first.GameTimeMs, ship.FirstPortFeeGameTimeMs);
        await using var candidate = await v.Local.OpenFreeportAsync();
        Assert.Equal(SimulationSpeed.Speed0, candidate.EffectiveSimulationSpeed);
    }

    internal static async Task WaitForProbe(LocalGameSessionConnection local)
    {
        using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(15));
        while (local.FreeportStatus == RescueCheckpointStatus.Pending) await Task.Delay(10, timeout.Token);
    }

    [Fact]
    public async Task SameRunDifferentPilot()
    {
        await using var v = new Visit();
        await v.Enter();
        var bytes = File.ReadAllBytes(v.Pin);
        var early = Path.Combine(v.Root.FullName, "early.json");
        File.WriteAllText(early, ScenarioLoader.Serialize(v.BeforeProfile));
        var fork = SimulationEngine.CreateFromSaveFile(Settings, early);
        await using var owner = new LocalGameSessionConnection(fork, v.Root.FullName);
        owner.EnableFreeportRecovery();
        var other = v.Pilot with { Profile = v.Pilot.Profile with { FirstName = "Мира" } };
        Assert.True(fork.ExecuteDemoCampaign(other).Applied);
        Arrive(fork);
        Choose(fork, "accept_fee", "passage", "origin", "home");
        var scene = fork.CaptureSnapshot().ActiveDialogue!;
        await owner.SendDialogueCommandAsync(new("fork", DialogueAction.Choose, scene.InstanceId, scene.Revision, "shop"));
        Assert.Equal(v.Game.PointOwner!.CampaignRunId, fork.PointOwner!.CampaignRunId);
        Assert.NotEqual(v.Game.RescueIdentity, fork.RescueIdentity);
        Assert.Equal(RescueCheckpointStatus.Failed, owner.FreeportStatus);
        Assert.Equal(bytes, File.ReadAllBytes(v.Pin));
        using var current = SimulationEngine.CreateFromSaveFile(Settings, v.Slot);
        Assert.Equal(fork.RescueIdentity, current.RescueIdentity);
    }

    [Fact]
    public async Task NoCrossRun()
    {
        await using var a = new Visit();
        await using var b = new Visit();
        await a.Enter();
        await b.Enter();
        Assert.NotEqual(a.Game.PointOwner!.CampaignRunId, b.Game.PointOwner!.CampaignRunId);
        File.Copy(a.Pin, b.Pin, true);
        await Assert.ThrowsAsync<InvalidDataException>(() => b.Local.OpenFreeportAsync().AsTask());
        Assert.Equal(RescueCheckpointStatus.Failed, b.Local.FreeportStatus);
        Assert.Equal(File.ReadAllBytes(a.Pin), File.ReadAllBytes(b.Pin));
    }

    [Fact]
    public async Task InterruptedPin()
    {
        await using var v = new Visit();
        v.Local.SaveStageForTests = stage => { if (stage == "before_freeport") throw new IOException(); };
        await v.Enter();
        Assert.Equal(RescueCheckpointStatus.Failed, v.Local.FreeportStatus);
        Assert.Empty(Directory.GetFiles(Path.GetDirectoryName(v.Pin)!));
        await using var loaded = LocalGameSessionConnection.CreateFromSaveFile(Settings, v.Slot);
        loaded.EnableFreeportRecovery();
        await WaitForProbe(loaded);
        Assert.Equal(RescueCheckpointStatus.Unavailable, loaded.FreeportStatus);
        await loaded.SaveAsync("later");
        Assert.False(File.Exists(v.Pin));
    }

    [Theory]
    [InlineData(1, SimulationSpeed.Speed0)]
    [InlineData(0, SimulationSpeed.Speed1)]
    public async Task FirstVisitRequiresPausedDockTime(long elapsedMs, SimulationSpeed speed)
    {
        await using var v = new Visit();
        await v.Enter();
        var first = v.Game.CaptureSnapshot();
        var later = v.Game.CaptureSaveStateForTests(first.GameTimeMs + elapsedMs * 300,
            speed, first.MotionTimeMs + elapsedMs);
        Assert.Null(later.GameState.DemoCampaign!.Ledger);
        File.WriteAllText(v.Pin, ScenarioLoader.Serialize(later));
        using var candidate = SimulationEngine.CreateFromSaveFile(Settings, v.Pin);
        Assert.True(candidate.CanReturnToFreeport());
        await Assert.ThrowsAsync<InvalidDataException>(() => v.Local.OpenFreeportAsync().AsTask());
        Assert.Equal(RescueCheckpointStatus.Failed, v.Local.FreeportStatus);
    }

    [Fact]
    public async Task LaterSaveCannotForgeOrigin()
    {
        await using var v = new Visit(false);
        await v.Enter();
        Assert.False(File.Exists(v.Pin));
        var campaign = v.Game.CaptureSnapshot().DemoCampaign!;
        var job = campaign.Transport!.StationJobs!.Offers.First(o => o.Type == "passenger");
        Assert.True(v.Game.ExecuteDemoCampaign(new AcceptJobOfferCommand("job", campaign.Revision, job.Id)).Applied);
        Directory.CreateDirectory(Path.GetDirectoryName(v.Pin)!);
        File.WriteAllText(v.Pin, ScenarioLoader.Serialize(v.Game.CaptureSaveState()));
        v.Local.EnableFreeportRecovery();
        await WaitForProbe(v.Local);
        Assert.Equal(RescueCheckpointStatus.Failed, v.Local.FreeportStatus);
    }
}
