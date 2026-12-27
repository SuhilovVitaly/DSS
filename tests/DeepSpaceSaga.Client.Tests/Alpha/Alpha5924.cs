using System.Runtime.CompilerServices;
using DeepSpaceSaga.Client.UI.Screens;
using DeepSpaceSaga.Client.UI.Screens.Station;
using DeepSpaceSaga.Contracts;
using Silk.NET.Input;
using SkiaSharp;

namespace DeepSpaceSaga.Client.Tests;

public class Alpha5924
{
    private static readonly JobObligation Order = Alpha5832.Job("a");
    private static readonly StationJobsSnapshot Board = new([], [Order], 100)
    {
        Cancellations = [new("a", 10, 15, true), new("b", 0, 0, false)]
    };

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task CancellationThroughJournalInput(bool escape)
    {
        using var locale = Localization.UseLocaleForTests("English", Alpha5811.Read("English"));
        var connection = new ShopScreenConnection();
        await using var session = new GameSessionHandle(connection, deferDebugTuningWrites: true);
        var screen = new AuroraShopScreen(session, "orders", alpha: true);
        using var bitmap = new SKBitmap(1280, 720);
        using var canvas = new SKCanvas(bitmap);
        const float x = 135, y = 40; // Top left of the journal at 1280 × 720.
        var confirm = AuroraShopScreen.CancelChoice(x, y, true);
        void ClickConfirm() => Assert.Equal(ScreenEvent.None, screen.OnMouseDown(confirm.MidX, confirm.MidY, MouseButton.Left));
        void Render() => screen.Render(canvas, bitmap.Width, bitmap.Height);

        session.Buffer.Update(new(1, 100, SimulationSpeed.Speed0, [],
            DemoCampaign: new(3, 1, Transport: new() { StationJobs = Board })));
        Render();
        Assert.Equal(ScreenEvent.None, screen.OnMouseDown(x + 910, y + 181, MouseButton.Left));
        Render();
        // Only the modal consumes a click outside the journal.
        Assert.Equal(ScreenEvent.None, screen.OnMouseDown(0, 0, MouseButton.Left));
        Assert.Empty(connection.Commands);
        if (escape)
        {
            Assert.Equal(ScreenEvent.None, screen.OnKeyDown(Key.Escape));
            ClickConfirm();
            Assert.Empty(connection.Commands);
            Assert.Equal(ScreenEvent.CloseContracts, screen.OnKeyDown(Key.Escape));
            return;
        }

        ClickConfirm();
        var command = Assert.IsType<CancelTransportCommand>(Assert.Single(connection.Commands));
        Assert.Equal(Order.ContractId, command.ContractId);
        Assert.Equal(Board.Cancellations[0], command.ExpectedCancellation);
        Assert.Equal(3, command.ExpectedRevision);
        Assert.True(screen.Writing);

        var updated = Board with { Obligations = [Order with { Status = "cancelled" }], Cancellations = [] };
        session.Buffer.Update(new(2, 101, SimulationSpeed.Speed0, [],
            DemoCampaign: new(4, 2, Transport: new() { StationJobs = updated })));
        Render();
        Assert.False(screen.Writing);
        Assert.Equal("Job.sent", screen.Message);
        ClickConfirm();
        Assert.Single(connection.Commands);
    }

    [Fact]
    public void BackNeverSends()
    {
        var prompt = new CancelOrderPrompt();
        Assert.False(prompt.Begin(Board with { Cancellations = [] }, 3, Order));
        Assert.True(prompt.Begin(Board, 3, Order));
        prompt.Back();
        Assert.Null(prompt.Confirm(Board, 3));
        Assert.False(prompt.Open);
    }

    [Fact]
    public void DoubleClickSendsOnce()
    {
        var prompt = new CancelOrderPrompt();
        Assert.True(prompt.Begin(Board, 3, Order));
        var command = prompt.Confirm(Board, 3)!;
        Assert.Equal(Board.Cancellations[0], command.ExpectedCancellation);
        Assert.Equal("a", command.ContractId);
        Assert.Equal(3, command.ExpectedRevision);
        Assert.Null(prompt.Confirm(Board, 3));
    }

    [Fact]
    public void SecondClickMissesOrders()
    {
        foreach (int width in new[] { 1280, 1920 })
        {
            float x = width / 2f - 505;
            var back = AuroraShopScreen.CancelChoice(x, 40, false);
            var confirm = AuroraShopScreen.CancelChoice(x, 40, true);
            Assert.True(back.Right < confirm.Left);
            Assert.True(confirm.Right < x + 690);
            Assert.False(confirm.Contains(x + 760, 480));
        }
        Assert.Contains("Added debt", Alpha5811.Read("English")["Aurora.Alpha.cancel.debt"]);
    }

    [Fact]
    public void StalePromptCloses()
    {
        void Reject(StationJobsSnapshot board, long revision = 3)
        {
            var prompt = new CancelOrderPrompt();
            Assert.True(prompt.Begin(Board, 3, Order));
            Assert.Null(prompt.Confirm(board, revision));
            Assert.False(prompt.Open);
        }
        Reject(Board, 4);
        Reject(Board with { Obligations = [Alpha5832.Job("b")] });
        Reject(Board with { Obligations = [Order with { Status = "completed" }] });
        Reject(Board with { Cancellations = [new("a", 12, 13, true)] });
        Reject(Board with { Cancellations = [new("a", 10, 15, false)] });
    }
}

internal sealed class ShopScreenConnection : IGameSessionConnection
{
    internal List<DemoCampaignCommand> Commands { get; } = [];

    public ValueTask<DemoCampaignResponse> ExecuteDemoCampaignAsync(DemoCampaignCommand command, CancellationToken cancellationToken = default)
    {
        Commands.Add(command);
        return ValueTask.FromResult(new DemoCampaignResponse(command.CommandId, true, null, command.ExpectedRevision + 1));
    }

    public async IAsyncEnumerable<AuthoritativeSnapshot> ReadSnapshotsAsync([EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        await Task.Delay(Timeout.Infinite, cancellationToken);
        yield break;
    }

    public ValueTask SendDialogueCommandAsync(DialogueCommand command, CancellationToken cancellationToken = default) => ValueTask.CompletedTask;
    public ValueTask SendCommandAsync(PlayerCommand command, CancellationToken cancellationToken = default) => ValueTask.CompletedTask;
    public ValueTask SetSimulationSpeedAsync(SimulationSpeed speed, CancellationToken cancellationToken = default) => ValueTask.CompletedTask;
    public ValueTask SetObjectInteractionStateAsync(string? activeObjectId, string? selectedObjectId, CancellationToken cancellationToken = default) => ValueTask.CompletedTask;
    public ValueTask SaveAsync(string slotId, CancellationToken cancellationToken = default) => ValueTask.CompletedTask;
    public ValueTask DisposeAsync() => ValueTask.CompletedTask;
}
