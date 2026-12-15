using DeepSpaceSaga.Client.UI.Screens.Dialogue;
using DeepSpaceSaga.Contracts;
using Silk.NET.Input;

namespace DeepSpaceSaga.Client.Tests;

public sealed class Ep0053Us0007Tk0004Tests
{
    [Fact]
    public void DefaultProfileIsReadyAndAgeCanBeReplaced()
    {
        using var form = new LieutenantForm(new(18, 60, ["a", "b"]));
        Assert.Equal("Джерард", form.FirstName);
        Assert.Equal("Дин", form.LastName);
        var profile = Assert.IsType<LieutenantProfile>(form.Validate());
        Assert.Equal("Джерард Дин", profile.DisplayName);
        Assert.Equal(27, profile.Age);
        form.KeyDown(Key.Tab);
        form.KeyDown(Key.Tab);
        form.Insert("35");
        Assert.Equal(35, form.Validate()!.Age);
    }

    [Fact]
    public void FormAcceptance()
    {
        using var form = new LieutenantForm(new(18, 60, ["a", "b"]));
        form.Insert("Анна-Мария");
        form.KeyDown(Key.Tab);
        form.Insert("O'Brien");
        form.KeyDown(Key.Tab);
        form.Insert("17");
        Assert.Null(form.Validate());
        Assert.Equal("Invalid", form.Error);
        form.KeyDown(Key.Backspace);
        form.Insert("8");
        form.KeyDown(Key.Tab);
        form.KeyDown(Key.Right);
        form.KeyDown(Key.Tab);
        form.KeyDown(Key.Right);
        Assert.Equal(new LieutenantProfile("Анна-Мария", "O'Brien", 18, "b", FleetSpecialty.Navigator), form.Validate());
        Assert.True(form.KeyDown(Key.Enter));
    }
}
