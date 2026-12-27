using DeepSpaceSaga.Client.UI.Screens.Dialogue;
using Silk.NET.Input;

namespace DeepSpaceSaga.Client.Tests;

public class Alpha5825
{
    [Fact]
    public void RejectOverflow()
    {
        using var form = new LieutenantForm(new(18, 60, ["one"]));
        string name = new('А', 32);
        form.Insert(name);
        form.Insert("В");
        form.Insert("Г");
        Assert.Equal(name, form.FirstName);
        form.Submit("id", 1, 1, _ => throw new InvalidOperationException());
        form.Insert("А҂");
        Assert.Null(form.Validate());
        form.Insert("Анна");
        form.Insert(new string('Я', 33));
        Assert.Equal("Анна", form.FirstName);
        Assert.Null(form.Validate());
        form.Insert("Анна");
        form.KeyDown(Key.Tab);
        form.KeyDown(Key.Tab);
        foreach (char digit in "12345") form.Insert(digit.ToString());
        Assert.Null(form.Validate());
        form.Insert("35");
        Assert.Equal(35, form.Validate()!.Age);
    }
}
