using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Client.UI.DebugConsole;
using DeepSpaceSaga.Client.UI.Screens.TacticalBattle;
namespace DeepSpaceSaga.Client.Tests;

public sealed class Ep0051Us0001Tk0004Tests
{
    [Fact]
    public async Task ListInConsole()
    {

        var registry = DebugCommandCatalog.CreateDefault();
        Assert.Equal(PublicDemoProfile.DebugCommandsEnabled, registry.TryGet("next", out _));
        var response = await new NextDebugCommand().ExecuteAsync(new DebugCommandContext(registry, new Host()), "list", default);
        Assert.True(response.IsError); Assert.Contains(PublicDemoProfile.DebugCommandsEnabled ? "Сначала" : "недоступна", response.Lines[0]);
        foreach (var text in new[] { "Старт", "Start" })
        {
            using var language = Localization.UseLocaleForTests(text == "Start" ? "English" : "Russian", new Dictionary<string, string> { { "k", text }, { "d", "description" } });
            var list = NextDebugCommand.Format(new("a", 1, Guid.NewGuid(), 1, PointPosition.Before, null, 1, [new(1, "k", "d")]));
            Assert.Contains(text, list.Lines[0]); Assert.Contains("description", list.Lines[0]); Assert.Contains("1", list.Lines[1]);
        }
    }
    internal sealed class Host : IDebugConsoleHost
    {
        public GameSessionHandle? Session { get; set; }
        public bool IsTransitionBusy => false;
        public TacticalBattleScreen? ActiveBattle => null;
        public Task<DebugCommandResult> RunExclusiveAsync(Func<CancellationToken, Task<DebugCommandResult>> operation, CancellationToken token) => operation(token);
        public Task<DebugCommandResult> ExitTutorialBattleAsync(GameSessionHandle? session, CancellationToken token) => throw new NotSupportedException();
    }
}
