using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Engine.Content;
using DeepSpaceSaga.Engine.LocalClient;

namespace DeepSpaceSaga.Engine.Tests;

public sealed class Ep0050Us0001Tk0003SwitchWorldsTests
{
    [Fact]
    public async Task VerifySwitchWorlds()
    {
        using var pair = new ScenarioPair();
        using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(30));
        await using var a = LocalGameSessionConnection.CreateFromSettingsFile(pair.Settings);
        await using (var b = LocalGameSessionConnection.CreateFromScenarioFile(pair.Settings, pair.FileFor("b")))
            await VerifyPath(b, "b", timeout.Token);
        File.WriteAllText(pair.Manifest("b"), "{}");
        Assert.Throws<ContentException>(() => LocalGameSessionConnection.CreateFromScenarioFile(pair.Settings, pair.FileFor("b")));
        await VerifyPath(a, "a", timeout.Token);
        Directory.Delete(pair.Folder("b"), true);
        await using var again = LocalGameSessionConnection.CreateFromScenarioFile(pair.Settings, pair.FileFor("a"));
        await VerifyPath(again, "a", timeout.Token);
    }

    private static async Task VerifyPath(LocalGameSessionConnection session, string id, CancellationToken token)
    {
        await using var stream = session.ReadSnapshotsAsync(token).GetAsyncEnumerator();
        Assert.True(await stream.MoveNextAsync());
        Assert.Null(stream.Current.ActiveDialogue);
        await session.SendDialogueCommandAsync(ScenarioPair.Start, token);
        while (stream.Current.ActiveDialogue is null) Assert.True(await stream.MoveNextAsync());
        var active = stream.Current.ActiveDialogue;
        Assert.Equal(id, active.TextKey);
        await session.SendDialogueCommandAsync(new("next", DialogueAction.Choose, active.InstanceId,
            active.Revision, "continue"), token);
        while (stream.Current.ActiveDialogue?.Revision == active.Revision) Assert.True(await stream.MoveNextAsync());
        Assert.Equal(id + "2", stream.Current.ActiveDialogue?.CurrentNodeId);
    }
}
