using System.Collections.Immutable;
using DeepSpaceSaga.Client.UI.Screens.Dialogue;
using DeepSpaceSaga.Contracts;
using Silk.NET.Input;

namespace DeepSpaceSaga.Client.Tests;

public class Alpha5822
{
    [Fact]
    public void AgeEdges()
    {
        using var locale = Localization.UseLocaleForTests("English", Alpha5811.Read("English").ToImmutableDictionary());
        using var form = new LieutenantForm(new(18, 60, ["face"]));
        form.KeyDown(Key.Tab);
        form.KeyDown(Key.Tab);
        foreach (string value in new[] { "17", "61" })
        {
            form.Insert(value);
            Assert.Null(form.Validate());
            Assert.Equal("Enter an age between 18 and 60.", form.ErrorText);
        }
        form.Insert("18");
        Assert.Equal(18, form.Validate()!.Age);
        form.KeyDown(Key.Backspace);
        form.KeyDown(Key.Backspace);
        form.Insert("60");
        Assert.Equal(60, form.Validate()!.Age);
    }

    [Fact]
    public void KeepIdentity()
    {
        using var form = new LieutenantForm(new(20, 50, ["one", "two"]));
        form.Insert("Анна-Мария");
        form.KeyDown(Key.Tab);
        form.Insert("O'Brien");
        form.KeyDown(Key.Tab);
        form.Insert("18");
        form.KeyDown(Key.Tab);
        form.KeyDown(Key.Right);
        form.KeyDown(Key.Tab);
        form.KeyDown(Key.Right);
        Assert.Null(form.Validate());
        form.Insert("20");
        Assert.Equal(new LieutenantProfile("Анна-Мария", "O'Brien", 20, "two", FleetSpecialty.Navigator), form.Validate());
    }

    [Fact]
    public void RetrySingleCommand()
    {
        using var form = new LieutenantForm(new(18, 60, ["face"]));
        var sent = new List<ConfirmLieutenantCommand>();
        var reply = new TaskCompletionSource<DemoCampaignResponse>();
        Task<DemoCampaignResponse> Send(ConfirmLieutenantCommand command)
        {
            sent.Add(command);
            return reply.Task;
        }
        form.Submit("d", 4, 5, Send);
        form.Submit("d", 4, 5, Send);
        var original = Assert.Single(sent);
        reply.SetResult(new(original.CommandId, false, DemoCampaignReasons.Unavailable, 5));
        form.Poll();
        form.Insert("Other");
        reply = new();
        form.Submit("d", 6, 7, Send);
        Assert.Same(original, sent[1]);
        reply.SetResult(new(original.CommandId, true, null, 6));
        form.Poll();
        form.Submit("d", 6, 7, Send);
        Assert.Equal(2, sent.Count);
        Assert.False(form.Waiting);
    }
}
