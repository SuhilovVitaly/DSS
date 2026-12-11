public sealed class DemoEp0041Us0003Tk0002Tests
{
    [Fact]
    public void PublishManifest_ContainsRequiredFiles()
    {
        Assert.Contains("coreclr.dll", DemoReleaseAcceptance.Required);
        Assert.Contains("Scenarios/Demo/scenario.json", DemoReleaseAcceptance.Required);
        Assert.Contains("Data/Audio/demo-audio.json", DemoReleaseAcceptance.Required);
        Assert.Throws<InvalidDataException>(() => DemoReleaseAcceptance.ValidateRequired(Path.GetTempPath()));
    }

    [Fact]
    public async Task FreshProfile_CanPersistOutsideInstall_AndCorruptSaveFallsBack()
    {
        string dir = Directory.CreateDirectory(Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString())).FullName;
        try
        {
            string package = Path.GetDirectoryName(typeof(DeepSpaceSaga.Client.Program).Assembly.Location)!;
            await DemoReleaseAcceptance.CheckSaveFallback(package, dir);
            Assert.True(File.Exists(Path.Combine(dir, "valid.json")));
        }
        finally { Directory.Delete(dir, true); }
    }
}
