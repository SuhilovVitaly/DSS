using System.Reflection;
using DeepSpaceSaga.Client.UI;
using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Engine;
using DeepSpaceSaga.Engine.LocalClient;
using DeepSpaceSaga.Client.UI.Screens;
using DeepSpaceSaga.Client.UI.Screens.Dialogue;
using DeepSpaceSaga.Client.UI.Screens.GameSession;
using DeepSpaceSaga.Motion;
using Silk.NET.Input;

namespace DeepSpaceSaga.Client.Tests;

[Collection("InterfaceLog")]
public class DialogueIntegrationTests
{
    [Fact]
    public async Task Opening_keeps_the_dialogue_above_the_map_between_scenes()
    {
        string root = TestPaths.ClientOutput;
        string settings = Path.Combine(root, "Settings.json");
        var engine = SimulationEngine.CreateFromScenarioFile(settings, Path.Combine(root, "Scenarios/AuroraV2/scenario.json"));
        await using var handle = new GameSessionHandle(new LocalGameSessionConnection(engine), deferDebugTuningWrites: true);
        var initial = await WaitFor(handle, s => s.ActiveDialogue?.CurrentNodeId == "bridge");
        var map = new GameSessionScreen(handle.Buffer, new LinearMotionPredictor(), handle);
        using var window = new SkiaWindow(map, new Program.LocalGameSessionFactory(), null, createNativeWindow: false, settings);
        const BindingFlags flags = BindingFlags.Instance | BindingFlags.NonPublic;
        FieldInfo Field(string name) => typeof(SkiaWindow).GetField(name, flags)!;
        Field("_session").SetValue(window, handle);
        Field("_gameSessionScreen").SetValue(window, map);
        var stack = (ScreenStack)Field("_screens").GetValue(window)!;
        var poll = typeof(SkiaWindow).GetMethod("PollGameSessionAutoTransition", flags)!;
        void Tick() => poll.Invoke(window, null);
        Tick();
        foreach (string node in new[] { "bridge", "contact", "call", "trail", "collapse" })
        {
            var dialogue = Assert.IsType<DialogueScreen>(stack.Current);
            Assert.Same(map, stack.UnderCurrent);
            Assert.Equal(2, stack.Count);
            Assert.Equal(1, Field("_modalDepth").GetValue(window));
            Assert.Equal(node, dialogue.State.CurrentNodeId);
            if (node == "contact") Assert.NotEqual(initial.ActiveDialogue!.InstanceId, dialogue.State.InstanceId);
            Assert.Equal(ScreenEvent.None, dialogue.OnKeyDown(Key.Enter));
            await WaitFor(handle, s => s.ActiveDialogue?.CurrentNodeId != node);
            // Only one poll occurs between rendered frames. A second poll could hide a flash of the map.
            Tick();
        }
        Assert.Same(map, stack.Current);
        Assert.Equal(0, Field("_modalDepth").GetValue(window));
    }

    [Fact]
    public async Task Local_connection_publishes_paused_dialogue_then_paid_docking_and_resumes()
    {
        string root = Path.Combine(TestPaths.Repository, "src/DeepSpaceSaga.Client");
        string scenario = Path.Combine(root, "Scenarios/Default/scenario.json");
        var engine = SimulationEngine.CreateFromScenarioFile(Path.Combine(root, "Settings.json"), scenario);
        // Use the authored station and its dock operator, without solar-system generation.
        engine.LoadScenario(DeepSpaceSaga.Engine.Scenario.ScenarioLoader.LoadFromFile(scenario));
        engine.SetSpeed(SimulationSpeed.Speed0);
        var save = engine.CaptureSaveState();
        var station = save.GameState.SpaceObjects.Single(o => o.ObjectId == "SPC-0002");
        var player = save.GameState.SpaceObjects.Single(o => o.ObjectId == save.GameState.PlayerShipObjectId);
        var nav = player.Modules!.Single(m => m.ModuleTypeId == "module.bridge.navigation.computer.basic");
        engine.LoadScenario(save with
        {
            GameState = save.GameState with
            {
                CurrentSpeed = "Speed2",
                SpaceObjects = save.GameState.SpaceObjects.Select(o => o.ObjectId == player.ObjectId ? o with
                { PositionX = station.PositionX + 10, PositionY = station.PositionY, SpeedMps = station.SpeedMps, DirectionDegrees = station.DirectionDegrees } : o).ToArray()
            }
        });
        await using var connection = new LocalGameSessionConnection(engine);
        await using var handle = new GameSessionHandle(connection);
        var initial = await WaitFor(handle, s => true);
        await handle.SendCommandAsync(player.ObjectId, nav.ModuleId, NavigationComputerCommandTypes.Dock, station.ObjectId);
        var request = await WaitFor(handle, s => s.ActiveDialogue?.CurrentNodeId == "request_ship_id");
        Assert.False(request.Objects.Single(o => o.ObjectId == player.ObjectId).IsDocked);
        Assert.Equal(SimulationSpeed.Speed0, request.CurrentSpeed);
        Assert.Equal(2, request.ActiveDialogue!.Choices.Length);
        Assert.NotNull(request.ActiveDialogue.SpeakerPortraitImage);
        Assert.StartsWith(CharacterPortraits.FemaleFolder + "/", request.ActiveDialogue.SpeakerPortraitImage);
        Assert.Equal(CharacterPortraits.PlayerCaptain, request.Objects.Single(o => o.ObjectId == player.ObjectId).CaptainPortraitImage);
        var screen = new GameSessionScreen(handle.Buffer, new LinearMotionPredictor(), handle);
        Assert.Equal(ScreenEvent.OpenDialogue, screen.ConsumePendingAutoTransition());
        var paused = await WaitFor(handle, s => s.SnapshotSequence > request.SnapshotSequence);
        Assert.Equal(request.GameTimeMs, paused.GameTimeMs);
        await Send(handle, paused, "truthful_id", "truthful");
        var fee = await WaitFor(handle, s => s.ActiveDialogue?.CurrentNodeId == "offer_port_fee");
        await Send(handle, fee, "accept_fee", "pay"); await Send(handle, fee, "accept_fee", "pay");
        var paid = await WaitFor(handle, s => s.ActiveDialogue?.CurrentNodeId == "welcome");
        Assert.Equal(initial.PlayerCredits - 100, paid.PlayerCredits);
        Assert.True(paid.Objects.Single(o => o.ObjectId == player.ObjectId).IsDocked);
        await Send(handle, paid, "continue", "finish");
        var completed = await WaitFor(handle, s => s.ActiveDialogue is null && s.SnapshotSequence > paid.SnapshotSequence);
        Assert.Equal(SimulationSpeed.Speed2, completed.CurrentSpeed);
        Assert.Equal(ScreenEvent.OpenStation, screen.ConsumePendingAutoTransition());
        var resumed = await WaitFor(handle, s => s.SnapshotSequence > completed.SnapshotSequence);
        Assert.True(resumed.GameTimeMs > completed.GameTimeMs);
    }
    private static ValueTask Send(GameSessionHandle handle, AuthoritativeSnapshot snapshot, string choice, string id) =>
        handle.SendDialogueCommandAsync(new(id, DialogueAction.Choose, snapshot.ActiveDialogue!.InstanceId, snapshot.ActiveDialogue.Revision, choice));
    private static async Task<AuthoritativeSnapshot> WaitFor(GameSessionHandle handle, Func<AuthoritativeSnapshot, bool> predicate)
    {
        using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(6));
        while (true)
        {
            if (handle.Buffer.Presented?.Snapshot is { } snapshot && predicate(snapshot)) return snapshot;
            await Task.Delay(20, timeout.Token);
        }
    }
}
