using System.Text.Json;
using DeepSpaceSaga.Contracts;

namespace DeepSpaceSaga.Client.Tests;

public sealed class Alpha5731 : IDisposable
{
    private readonly DirectoryInfo _temp = Directory.CreateTempSubdirectory();
    private string Profile => Path.Combine(_temp.FullName, "Проверка главы");
    private static string Install => Environment.GetEnvironmentVariable("DSS_ALPHA_INSTALL") ?? AppContext.BaseDirectory;

    [Fact]
    public async Task FreshProfileFallback()
    {
        await PublicDemoProfile.VerifyAlpha(Install, Profile);
        using var report = JsonDocument.Parse(File.ReadAllBytes(Path.Combine(Profile, "verification.json")));
        var result = report.RootElement;
        Assert.Equal("PASS", result.GetProperty("status").GetString());
        Assert.Equal(PublicDemoProfile.Revision, result.GetProperty("commit").GetString());
        Assert.Equal("control", result.GetProperty("slot").GetString());
        Assert.Equal("aurora", result.GetProperty("owner").GetProperty("scenarioId").GetString());
        Assert.Equal(2, result.GetProperty("owner").GetProperty("storyVersion").GetInt32());
        Assert.Equal("{", File.ReadAllText(Path.Combine(Profile, "Saves/campaign-continuation.json")));
        Assert.All(result.GetProperty("checks").EnumerateObject(), check => Assert.True(check.Value.GetBoolean()));
    }

    [Fact]
    public async Task RejectExistingRoot()
    {
        Directory.CreateDirectory(Profile);
        string sentinel = Path.Combine(Profile, "untouched");
        File.WriteAllText(sentinel, "existing");
        string child = Path.Combine(Install, Guid.NewGuid().ToString("N"));
        foreach (string bad in new[] { Profile, Install, child, "relative" })
            await Assert.ThrowsAsync<InvalidDataException>(() => PublicDemoProfile.VerifyAlpha(Install, bad));
        Assert.False(Directory.Exists(child));
        Assert.Equal(sentinel, Assert.Single(Directory.GetFiles(Profile)));
        Assert.Equal("existing", File.ReadAllText(sentinel));
    }

    [Fact]
    public async Task VerifySecondLoad()
    {
        await PublicDemoProfile.VerifyAlpha(Install, Profile);
        var factory = new Program.LocalGameSessionFactory(Install, Profile, true);
        await using var session = factory.CreateSessionFromSave("verified");
        var world = await Alpha5712.First(session);
        using var report = JsonDocument.Parse(File.ReadAllText(Path.Combine(Profile, "verification.json")));
        Assert.Equal(report.RootElement.GetProperty("runId").GetString(), world.Scenario!.CampaignRunId);
        Assert.Equal(SimulationSpeed.Speed0, world.CurrentSpeed);
        Assert.Equal("Aurora.passage.bridge", world.ActiveDialogue!.TextKey);
        await Assert.ThrowsAsync<InvalidDataException>(() => PublicDemoProfile.VerifyAlpha(Install, Profile));
    }

    public void Dispose() => _temp.Delete(true);
}
