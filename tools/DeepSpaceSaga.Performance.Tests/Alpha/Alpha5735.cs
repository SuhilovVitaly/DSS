using System.Diagnostics;

public sealed class Alpha5735(AlphaPublish publish) : IClassFixture<AlphaPublish>
{
    [Fact]
    public void RejectNestedReports()
    {
        string install = publish.Folder;
        string commit = FileVersionInfo.GetVersionInfo(Path.Combine(install, "DeepSpaceSaga.Client.dll")).ProductVersion!.Split('+').Last();
        var files = AlphaPackage.Inventory(install);
        AlphaPackage.Inspect(install, files, commit);
        foreach (string path in new[] { "Data/verification.json", "Scenarios/AuroraV2/package.json",
            "Images/Persons/VeriFication.json", "Skins/theme/Package.json" })
            Assert.Contains(path, Assert.Throws<InvalidDataException>(() =>
                AlphaPackage.Inspect(install, [.. files, new(path, 20, "x", "extra")], commit)).Message);
    }
}
