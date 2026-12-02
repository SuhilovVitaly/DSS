public sealed class DemoEp0041Us0004Tk0001Tests
{
    private static string Sha => new('a', 40);
    private static DemoReleaseAcceptance.Gate[] Gates() => DemoReleaseAcceptance.GateIds.Select(id => new DemoReleaseAcceptance.Gate(id, "OPEN", Sha, null)).ToArray();

    [Fact]
    public void ReleaseMatrix_RejectsMissingGate() => Assert.Throws<InvalidDataException>(() =>
        DemoReleaseAcceptance.Evaluate(Sha, Gates().Skip(1).ToArray()));

    [Fact]
    public void Evidence_BindsExactBuild()
    {
        var gates = Gates();
        Assert.Equal("OPEN", DemoReleaseAcceptance.Evaluate(Sha, gates));
        gates[0] = gates[0] with { Commit = new string('b', 40) };
        Assert.Throws<InvalidDataException>(() => DemoReleaseAcceptance.Evaluate(Sha, gates));
    }

    [Fact]
    public async Task PassingCategoriesCannotCloseUnverifiedBoardCriteria()
    {
        var root = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N"));
        var story = "EP-0041-US-0001-test";
        var dir = Directory.CreateDirectory(Path.Combine(root, "DB", "Board", "EP-0041-test", story)).FullName;
        try
        {
            var evidence = Path.Combine(dir, story + ".md");
            await File.WriteAllTextAsync(evidence, "- **AC-01.** Observed");
            var input = Path.Combine(root, "input.json");
            var gates = Gates().ToList();
            string report = Path.Combine(root, "proof.json");
            await File.WriteAllTextAsync(report, System.Text.Json.JsonSerializer.Serialize(new { commit = Sha, id = story + "/AC-01", status = "PASS", observation = "Checked criterion", artifact = evidence }));
            foreach (var expectedCriterion in new[] { "OPEN", "PASS" })
            {
                await File.WriteAllTextAsync(input, System.Text.Json.JsonSerializer.Serialize(gates));
                await DemoReleaseAcceptance.WriteMatrix(root, root, Sha, input, committedBoard: false);
                using var matrix = System.Text.Json.JsonDocument.Parse(await File.ReadAllTextAsync(Path.Combine(root, "release-matrix.json")));
                Assert.Equal("OPEN", matrix.RootElement.GetProperty("result").GetString());
                Assert.Equal(expectedCriterion, matrix.RootElement.GetProperty("criteria")[0].GetProperty("status").GetString());
                gates.Add(new(story + "/AC-01", "PASS", Sha, report));
            }
        }
        finally { Directory.Delete(root, true); }
    }

    [Fact]
    public void OpenCriticalDefect_BlocksRelease()
    {
        var gates = Gates();
        gates[0] = gates[0] with { CriticalDefect = "P1 loss after load" };
        Assert.Equal("BLOCKED", DemoReleaseAcceptance.Evaluate(Sha, gates));
    }
}
