using DeepSpaceSaga.Client.UI;

namespace DeepSpaceSaga.Client.Tests;

public sealed class WindowFrameMonitorTests
{
    [Theory]
    [InlineData("Draw")]
    [InlineData("Flush")]
    [InlineData("SwapBuffers")]
    [InlineData("Pointer")]
    [InlineData("Events")]
    [InlineData("Focus")]
    [InlineData("Keyboard")]
    [InlineData("Surface")]
    [InlineData("Update")]
    public void StallAndResumeAreReportedOnceWithActualGap(string phase)
    {
        long now = 10;
        List<string> lines = [];
        var monitor = new WindowFrameMonitor(lines.Add, () => now);
        monitor.Presented(GetType(), true);
        monitor.Mark(Enum.Parse<WindowFrameStage>(phase));
        now += WindowFrameMonitor.ThresholdMs - 1;
        monitor.Sample();
        Assert.Empty(lines);

        now++;
        monitor.Sample();
        now += 9000;
        monitor.Sample();
        var stall = Assert.Single(lines);
        Assert.Contains("FrameStall", stall);
        Assert.Contains("stage=" + phase, stall);
        Assert.Contains("lastScreen=WindowFrameMonitorTests", stall);
        Assert.Contains("lastFocused=True", stall);
        monitor.Presented(GetType(), false);
        now += 15;
        monitor.Presented(GetType(), false);
        monitor.Sample();
        monitor.Sample();
        Assert.Equal(2, lines.Count);
        Assert.Contains("FrameResumed gapMs=11000 ", lines[1]);

        now += 2500;
        monitor.Sample();
        Assert.Equal(3, lines.Count);
        Assert.Contains("lastFocused=False", lines[2]);
    }

    [Fact]
    public void NoReportsDuringStartupSteadyFramesAndPause()
    {
        long now = 45000;
        List<string> lines = [];
        var monitor = new WindowFrameMonitor(lines.Add, () => now);
        monitor.Sample();
        for (int i = 0; i < 500; i++)
        {
            monitor.Presented(GetType(), true);
            now += 10;
            monitor.Sample();
        }
        monitor.Pause();
        now += 60000;
        monitor.Sample();
        monitor.Presented(GetType(), false);
        monitor.Sample();
        Assert.Empty(lines);
    }

    [Fact]
    public void FrameMarksDoNotAllocate()
    {
        long now = 1;
        var monitor = new WindowFrameMonitor(_ => { }, () => now);
        monitor.Presented(GetType(), true);
        monitor.Mark(WindowFrameStage.Flush);
        long before = GC.GetAllocatedBytesForCurrentThread();
        for (int i = 0; i < 10000; i++)
        {
            now += 10;
            monitor.Mark(WindowFrameStage.Flush);
            monitor.Mark(WindowFrameStage.SwapBuffers);
            monitor.Presented(GetType(), true);
        }
        long bytes = GC.GetAllocatedBytesForCurrentThread() - before;
        Assert.Equal(0, bytes);
    }

    [Fact]
    public void TimerReentryAndFailedWriteDoNotEscalate()
    {
        int writes = 0;
        long now = 0;
        WindowFrameMonitor? monitor = null;
        monitor = new WindowFrameMonitor(_ =>
        {
            writes++;
            monitor!.Sample();
            throw new IOException();
        }, () => now);
        monitor.Presented(GetType(), true);
        now = 3000;
        monitor.Sample();
        monitor.Sample();
        Assert.Equal(1, writes);
        monitor.Pause();
        monitor.Sample();
        Assert.Equal(1, writes);
    }
}
