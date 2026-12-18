using DeepSpaceSaga.Client.UI.Portraits;
using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Engine;
using DeepSpaceSaga.Engine.Content;

namespace DeepSpaceSaga.Client.Tests;

public sealed class EventPortraitTests
{
    [Theory]
    [InlineData("dispatch", "Marina_Ayala")]
    [InlineData("buyer", "Abril_Cervantes")]
    [InlineData("collector", "Aiko_Fujisawa")]
    public void FreeportRoleKeepsActor(string alias, string person)
    {
        string root = TestPaths.ClientOutput;
        var scope = ScenarioContent.Load(Path.Combine(root, "Scenarios/AuroraV2/scenario.json"), "aurora")!;
        var path = $"Images/Persons/W11/Whole/{person}/OXBLOODAEGIS/portrait/indifference.png";
        Assert.Equal("shared:" + path, scope.Manifest.Assets![alias]);
        using var image = DialoguePortraitComposer.Compose(path, PersonSex.Female, alias, root);
        Assert.NotNull(image);
    }

    [Fact]
    public void PrisonerCardDecodesBothEditions()
    {
        using var card = new PrisonerPortraits(TestPaths.ClientOutput);
        foreach (var (name, edition, gender) in new[] { ("Tamar_Levin", "W11", CrewGender.Female), ("Jonas_Falk", "M11", CrewGender.Male) })
        {
            var path = $"Images/Persons/{edition}/Whole/{name}/ONYXWING/portrait/indifference.png";
            var image = card.Get(new(name, name, path, true, null, Gender: gender));
            Assert.NotNull(image);
            Assert.Equal((512, 512), (image.Width, image.Height));
        }
    }
}
