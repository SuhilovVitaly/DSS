using DeepSpaceSaga.Contracts;
namespace DeepSpaceSaga.Client.Tests;

internal static class AuroraPresentationPath
{
    internal static async Task Start(bool demo)
    {
        var factory = new Program.LocalGameSessionFactory();
        var path = PublicDemoProfile.StartPath(AppContext.BaseDirectory, demo);
        if (PublicDemoProfile.Enabled && !demo)
        {
            Assert.Empty(factory.ListScenarios());
            Assert.Throws<InvalidOperationException>(() => factory.CreateSessionFromScenario(path)); return;
        }
        await using var session = factory.CreateSessionFromScenario(path);
        using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(30));
        await using var feed = session.ReadSnapshotsAsync(timeout.Token).GetAsyncEnumerator();
        Assert.True(await feed.MoveNextAsync());
        var first = feed.Current;
        Assert.Equal(demo ? "demo" : "aurora", first.Scenario!.ScenarioId);
        Assert.Equal(demo ? 5 : 1, first.DemoCampaign!.Start!.Stations.Length);
        var resources = ((IScenarioResourceSource)session).ScenarioResources!;
        using var owner = new ScenarioResources(resources);
        bool chapter = path.Contains("AuroraV2");
        using var atlas = owner.Copy(chapter ? "asset:bridge" : "asset:sabotage");
        Assert.Equal(demo, atlas == null);
        foreach (string language in new[] { "English", "Russian" })
        {
            var dictionary = language == "English" ? resources.English : resources.Russian;
            using var locale = Localization.UseLocaleForTests(language, dictionary);
            Assert.Equal(dictionary[first.ActiveDialogue!.TextKey], Localization.Get(first.ActiveDialogue.TextKey));
            if (!demo)
            {
                if (chapter)
                    Assert.Equal("Aurora.passage.bridge", first.ActiveDialogue.TextKey);
                else
                    foreach (string suffix in new[] { "Captive", "Explosion", "Escape" })
                        Assert.Equal(dictionary["Aurora.Sabotage." + suffix], Localization.Get("Aurora.Sabotage." + suffix));
                Assert.Equal(dictionary["Aurora.Target"], Localization.Get("Aurora.Target"));
                Assert.Equal(dictionary["Aurora.Retry.Title"], Localization.Get("Aurora.Retry.Title"));
            }
        }
    }
}
