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
    public async Task PerformanceVerdictRejectsInventedPass()
    {
        string dir = Directory.CreateDirectory(Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString())).FullName;
        try
        {
            string commit = new string('a', 40);
            var evidence = new { commit, startedFrom = "map", measuredFrames = 600, backend = "native window",
                context = new { Gpu = "test", VSync = false, MonitorRefreshHz = 144 }, intervalsMs = Enumerable.Repeat(30d, 600), targetVerdict = "passed" };
            await File.WriteAllTextAsync(Path.Combine(dir, "map.json"), System.Text.Json.JsonSerializer.Serialize(evidence));
            await Assert.ThrowsAsync<InvalidDataException>(() => DemoNativeAcceptance.Summarize(dir, commit, dir));
        }
        finally { Directory.Delete(dir, true); }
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
