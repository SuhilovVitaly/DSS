using DeepSpaceSaga.Client.UI;
using DeepSpaceSaga.Contracts;

namespace DeepSpaceSaga.Client.Tests;

public class Alpha5712
{
    internal static async Task<AuthoritativeSnapshot> First(IGameSessionConnection session)
    {
        using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(15));
        await using var snapshots = session.ReadSnapshotsAsync(timeout.Token).GetAsyncEnumerator();
        Assert.True(await snapshots.MoveNextAsync());
        return snapshots.Current;
    }

    [Fact]
    public async Task JournalPaused()
    {
        var profile = Directory.CreateTempSubdirectory();
        try
        {
            for (int i = 0; i < 2; i++)
            {
                var factory = new Program.LocalGameSessionFactory(AppContext.BaseDirectory, profile.FullName, true);
                Assert.True(SkiaWindow.DirectStart(factory.IsDemoProfile, () => true));
                Assert.Empty(factory.ListScenarios());
                await using var session = i == 0 ? factory.CreateSession() : factory.CreateSessionFromScenario(factory.GetTutorialScenarioPath()!);
                var world = await First(session);
                Assert.Equal("aurora", world.Scenario!.ScenarioId);
                Assert.Equal(2, world.Scenario.StoryVersion);
                Assert.Equal("Aurora.passage.bridge", world.ActiveDialogue!.TextKey);
                Assert.Equal(SimulationSpeed.Speed0, world.CurrentSpeed);
                Assert.True(SkiaWindow.StartsTutorialOnMap(world.DemoCampaign!.Opening));
            }
        }
        finally { profile.Delete(true); }
    }

    [Fact]
    public void RejectWrongOwner()
    {
        var factory = new Program.LocalGameSessionFactory(AppContext.BaseDirectory, Path.GetTempPath(), true);
        foreach (string other in new[] { "Demo", "Aurora", "Other" })
            Assert.Throws<InvalidOperationException>(() => factory.CreateSessionFromScenario(
                Path.Combine(AppContext.BaseDirectory, "Scenarios", other, "scenario.json")));
        Assert.Throws<InvalidDataException>(() => Program.LocalGameSessionFactory.RequireAlpha(new("aurora", 1, "old")));
        Assert.Throws<InvalidDataException>(() => Program.LocalGameSessionFactory.RequireAlpha(new("demo", 2, "other")));
        Assert.Throws<InvalidDataException>(() => Program.LocalGameSessionFactory.RequireAlpha(null));
    }

    [Fact]
    public void KeepExistingChannels()
    {
        var factory = new Program.LocalGameSessionFactory();
        string expected = PublicDemoProfile.Enabled && !PublicDemoProfile.IsAlpha ? "Demo" : "AuroraV2";
        Assert.Equal(Path.Combine(AppContext.BaseDirectory, "Scenarios", expected, "scenario.json"), factory.GetTutorialScenarioPath());
        Assert.Equal(!PublicDemoProfile.Enabled, factory.OffersScenarioChoice);
    }

    [Fact]
    public void WrongVerifierCreatesNothing()
    {
        string dir = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N"));
        Assert.False(Program.TryVerify(["--verify-unknown", dir]));
        Assert.False(Program.TryVerify([PublicDemoProfile.IsAlpha ? "--verify-demo-profile" : "--verify-aurora-alpha", dir]));
        Assert.False(Directory.Exists(dir));
    }
}
