using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Client.UI.DebugConsole;
using DeepSpaceSaga.Client.UI.Screens.TacticalBattle;
using System.Reflection;
using DeepSpaceSaga.Engine.Content;
using DeepSpaceSaga.Engine.LocalClient;
using DeepSpaceSaga.Client.UI;
using DeepSpaceSaga.Client.UI.Screens.MainMenu;
namespace DeepSpaceSaga.Client.Tests;

public sealed class Ep0051Us0005Tk0005Tests
{
    [Fact]
    public async Task WorkingPackageAndPublicBoundary()
    {

        var root = TestPaths.ClientOutput;
        Assert.Equal(!PublicDemoProfile.Enabled, File.Exists(Path.Combine(root, "Scenarios/Aurora/DebugPoints/points.json")));
        Assert.Equal(PublicDemoProfile.DebugCommandsEnabled, DebugCommandCatalog.CreateDefault().TryGet("next", out _));
        if (PublicDemoProfile.Enabled) return;
        var temp = Directory.CreateTempSubdirectory();
        try
        {
            var settings = Path.Combine(root, "Settings.json");
            var engine = EngineContentLoader.CreateEngineFromScenarioFile(settings, Path.Combine(root, "Scenarios/Aurora/scenario.json"));
            foreach (string choice in new[] { "continue", "sound-alarm", "enter-battle" })
            {
                var d = engine.CaptureSnapshot().ActiveDialogue!;
                engine.ReceiveDialogueCommand(new(choice, DialogueAction.Choose, d.InstanceId, d.Revision, choice)); engine.CaptureSnapshot();
            }
            using var window = new SkiaWindow(new MainMenuScreen(), new Program.LocalGameSessionFactory(), null, false, settings);
            var local = new LocalGameSessionConnection(engine, Path.Combine(temp.FullName, "Saves"), true);
            var session = new GameSessionHandle(local, true);
            typeof(SkiaWindow).GetField("_session", BindingFlags.Instance | BindingFlags.NonPublic)!.SetValue(window, session);
            var console = window.DebugConsole;
            foreach (var (cmd, n) in new[] { ("next 1", 1), ("next 4", 4), ("next", 5) })
            {
                console.Open(); foreach (char c in cmd) console.Input.TryAppendChar(c);
                await console.SubmitAsync();
                Assert.True(!console.IsOpen, console.OutputText);
                var live = ((IDebugConsoleHost)window).Session!;
                Assert.Equal(n, (await live.ListScenarioPointsAsync(default)).LastReached);
                Assert.Contains($"Открыта точка {n}", console.Output);
            }
        }
        finally { temp.Delete(true); }
    }
}
