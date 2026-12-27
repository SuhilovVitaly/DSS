namespace DeepSpaceSaga.Client.Tests;

[CollectionDefinition("Alpha profile environment", DisableParallelization = true)]
public class AlphaProfileEnvironment;

[Collection("Alpha profile environment")]
public class Alpha5733
{
    [Fact]
    public async Task ProtectCustomProfiles()
    {
        var temp = Directory.CreateTempSubdirectory();
        try
        {
            foreach (string name in new[] { "DSS_ALPHA_PROFILE_ROOT", "DSS_DEMO_PROFILE_ROOT" })
            {
                string? original = Environment.GetEnvironmentVariable(name);
                try
                {
                    Environment.SetEnvironmentVariable(name, temp.FullName);
                    string child = Path.Combine(temp.FullName, "probe");
                    await Assert.ThrowsAsync<InvalidDataException>(() =>
                        PublicDemoProfile.VerifyAlpha(AppContext.BaseDirectory, child, isolatedProcess: true));
                    Assert.Equal(temp.FullName, Environment.GetEnvironmentVariable(name));
                    Assert.False(Directory.Exists(child));
                }
                finally { Environment.SetEnvironmentVariable(name, original); }
            }
        }
        finally { temp.Delete(true); }
    }
}
