public sealed class DemoEp0041Us0004Tk0002Tests
{
    [Fact]
    public void LargestMonitor_IsRejected_AndNoSmallMonitorLeavesNativeOpen()
    {
        Assert.False(DemoNativeAcceptance.Smaller(0, [(3440,1440),(1920,1080)]));
        Assert.True(DemoNativeAcceptance.Smaller(1, [(3440,1440),(1920,1080)]));
        Assert.False(DemoNativeAcceptance.Smaller(0, [(1920,1080)]));
        Assert.False(DemoNativeAcceptance.Smaller(-1, []));
    }

    [Fact]
    public async Task MissingMeasurementsRemainUnrun()
    {
        var dir = Directory.CreateDirectory(Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString())).FullName;
        try
        {
            await DemoNativeAcceptance.Summarize(dir, new string('a',40), dir);
            string report = await File.ReadAllTextAsync(Path.Combine(dir, "native-performance.json"));
            Assert.Contains("NOT RUN", report);
            Assert.DoesNotContain("passed", report);
        }
        finally { Directory.Delete(dir, true); }
    }
}
