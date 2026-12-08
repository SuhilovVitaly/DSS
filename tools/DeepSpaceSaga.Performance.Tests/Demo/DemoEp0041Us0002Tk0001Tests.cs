public sealed class DemoEp0041Us0002Tk0001Tests
{
    [Fact]
    public void Protocol_HasAllLossCases()
    {
        var cases = DemoPlaytestProtocol.New();
        Assert.Equal(7, cases.Select(c => c.Id).Distinct().Count());
        foreach (string id in new[] { "empty-wing", "pilot-loss", "deadline" })
            Assert.Contains(cases, c => c.Id == id && c.Owner.StartsWith("EP-"));
    }

    [Fact]
    public void Protocol_SeparatesWallAndGameTime()
    {
        var start = DateTimeOffset.UnixEpoch;
        var result = DemoPlaytestProtocol.New()[0] with { Observation = new(new string('a',40), 11, "workstation", "isolated", "English",
            start, start.AddMinutes(4), 0, 86400000, "short", 2000, 2450, 50, 0, "PASS", "operator transcript", LedgerNet: 400, Before: new(2, 2, 400, 20, 0), After: new(2, 1, 100, 12, 0)) };
        DemoPlaytestProtocol.Validate(result);
        Assert.Equal(4, result.WallMinutes);
        Assert.Equal(86400000, result.GameElapsedMs);
        Assert.Equal(450, result.CashDelta);
        Assert.Throws<InvalidDataException>(() => DemoPlaytestProtocol.Validate(result with { Observation = result.Observation! with { Evidence = "" } }));
    }

    [Fact]
    public async Task GeneratingAnEmptyProtocolPreservesExistingObservations()
    {
        string dir = Directory.CreateDirectory(Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString())).FullName;
        try
        {
            string file = Path.Combine(dir, "first-playtest.json");
            await File.WriteAllTextAsync(file, "participant notes");
            await DemoPlaytestProtocol.Write(dir, DemoPlaytestProtocol.New());
            Assert.Equal("participant notes", await File.ReadAllTextAsync(file));
        }
        finally { Directory.Delete(dir, true); }
    }

    [Fact]
    public void UnrunCase_CannotBePass() => Assert.All(DemoPlaytestProtocol.New(), c =>
    {
        Assert.Equal("OPEN", c.Status);
        Assert.Null(c.WallMinutes);
        Assert.Null(c.CashDelta);
    });
}
