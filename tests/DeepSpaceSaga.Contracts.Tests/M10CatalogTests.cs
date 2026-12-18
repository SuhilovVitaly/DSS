namespace DeepSpaceSaga.Contracts.Tests;

public sealed class M10CatalogTests
{
    [Theory]
    [InlineData(PortraitEdition.M11, PortraitEdition.M10)]
    [InlineData(PortraitEdition.W11, PortraitEdition.W10)]
    [InlineData(PortraitEdition.M10, PortraitEdition.W10)]
    [InlineData(PortraitEdition.W10, PortraitEdition.M10)]
    public void OnlyTheDeclaredEditionCanOwnTheFrame(PortraitEdition edition, PortraitEdition other)
    {
        const string archive = "Whole/Marek_Havel.zip";
        string hash = new('a', 64);
        string id = $"Images/Persons/{edition}/Whole/Marek_Havel/IVORYFLIGHT/portrait/indifference.png";
        var manifest = new PackedPortraitManifest(PackedPortraitCatalog.FormatName, PackedPortraitCatalog.CurrentVersion,
            [new(archive, 1024, hash)], [new(id, archive, PackedPortraitCatalog.FullKind, null, 512, 512, hash)]);
        PackedPortraitCatalog.Validate(manifest, edition);
        Assert.Throws<InvalidDataException>(() => PackedPortraitCatalog.Validate(manifest, other));
        if (edition is PortraitEdition.M11 or PortraitEdition.W11)
        {
            var master = manifest.Frames[0] with { Id = id.Replace("/portrait/", "/full/") };
            Assert.Throws<InvalidDataException>(() => PackedPortraitCatalog.Validate(manifest with { Frames = [master] }, edition));
            PackedPortraitCatalog.Validate(manifest with { Frames = [master with { Width = 1024, Height = 2048 }] }, edition);
        }
        Assert.NotEqual(PackedPortraitCatalog.ManifestPath("root", edition), PackedPortraitCatalog.ManifestPath("root", other));
    }
}
