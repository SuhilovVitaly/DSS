using DeepSpaceSaga.Engine.LocalClient;

namespace DeepSpaceSaga.Engine.Tests;

public sealed class WorkingScenarioCatalogTests : IDisposable
{
    private readonly DirectoryInfo _root = Directory.CreateTempSubdirectory("picker-");
    private readonly WorkingScenarioCatalog _catalog;
    private string Scenarios => Path.Combine(_root.FullName, "Scenarios");

    public WorkingScenarioCatalogTests()
    {
        _catalog = new WorkingScenarioCatalog(Scenarios);
    }

    public void Dispose() => _root.Delete(true);

    // Deliberately omit world-generation data, module libraries and campaign scripts.
    private string Install(string relative)
    {
        string path = Path.GetFullPath(Path.Combine(_root.FullName, relative));
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        File.Copy(Path.Combine(TestPaths.Repository, "src/DeepSpaceSaga.Client", relative), path, true);
        return path;
    }

    private string Package(string folder)
    {
        Install($"Scenarios/{folder}/ScenarioContent.json");
        return Install($"Scenarios/{folder}/scenario.json");
    }

    [Fact]
    public void RefreshesInlineCrewAndPackageAvailabilityWithoutWorldFiles()
    {
        Assert.Empty(_catalog.List());
        string path = Package("Default_500");
        var first = _catalog.List();
        var row = Assert.Single(first);
        Assert.Equal(2, row.CrewCount);
        first[0] = row with { Name = "mutated" };
        Assert.Same(row, Assert.Single(_catalog.List()));

        string json = File.ReadAllText(path);
        File.WriteAllText(path, json.Replace("Maneuver Range", "Updated Maneuver Range"));
        Assert.StartsWith("Updated", Assert.Single(_catalog.List()).Name);
        File.WriteAllText(path, json.Replace("\"scenarioMetadata\": {", "\"scenarioMetadata\": { \"hidden\": true,"));
        Assert.Empty(_catalog.List());
        File.WriteAllText(path, json);
        string other = Directory.CreateDirectory(Path.Combine(Scenarios, "Duplicate")).FullName;
        File.Copy(path, Path.Combine(other, "scenario.json"));
        Assert.Empty(_catalog.List());
        Directory.Delete(other, true);
        Assert.Single(_catalog.List());
        File.WriteAllText(Path.Combine(Scenarios, "Default_500", "ScenarioContent.json"), "{}");
        Assert.Empty(_catalog.List());
        Package("Default_500");
        Assert.Single(_catalog.List());
        File.Delete(path);
        Assert.Empty(_catalog.List());
    }

    [Fact]
    public void BadStarterOrSaveDisguisedAsScenarioDoesNotHideOtherPackages()
    {
        string path = Package("Demo");
        Package("Default_500");
        Install("Data/Ships/demo-starter-carrier.json");
        string source = File.ReadAllText(path);
        Assert.Equal(2, _catalog.List().Length);
        foreach (var invalid in new[]
        {
            source.Replace("Data/Ships/", "../Data/Ships/"),
            source.Replace("ship.tetrarch", "ship.other"),
            source.Replace("\"gameTimeMs\": 0", "\"gameTimeMs\": 350"),
            source.Insert(source.IndexOf('{') + 1, "\"saveFormatVersion\": 22,"),
            "{}"
        })
        {
            File.WriteAllText(path, invalid);
            Assert.Equal("default_500", Assert.Single(_catalog.List()).ScenarioId);
            File.WriteAllText(path, source);
            Assert.Equal(2, _catalog.List().Length);
        }
    }

    [Fact]
    public void ObservesVersionAndStarterChangesEvenAfterMissingOrBrokenFiles()
    {
        string legacy = Package("Aurora");
        string latest = Package("AuroraV2");
        Package("Demo");
        Assert.Empty(_catalog.List());
        Install("Data/Ships/demo-starter-carrier.json");
        Assert.Equal(legacy, _catalog.List().First().ScenarioPath);
        File.WriteAllText(Path.Combine(_root.FullName, "Settings.json"),
            """{"defaultScenario":"Scenarios/AuroraV2/scenario.json"}""");
        Assert.Equal("demo", Assert.Single(_catalog.List()).ScenarioId);
        const string ship = "Scenarios/AuroraV2/Ships/research.json";
        string path = Install(ship);
        Assert.Equal(latest, _catalog.List().First().ScenarioPath);
        File.WriteAllText(path, "{");
        Assert.Equal("demo", Assert.Single(_catalog.List()).ScenarioId);
        Install(ship);
        Assert.Equal(7, _catalog.List().First().CrewCount);
        File.Delete(path);
        Assert.Equal("demo", Assert.Single(_catalog.List()).ScenarioId);
    }
}
