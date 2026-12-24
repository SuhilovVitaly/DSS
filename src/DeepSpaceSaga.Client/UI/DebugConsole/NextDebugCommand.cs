using DeepSpaceSaga.Contracts;
namespace DeepSpaceSaga.Client.UI.DebugConsole;

internal sealed class NextDebugCommand : IDebugCommand
{
    public DebugCommandDescriptor Descriptor { get; } = new("next", "next | next N | next list", "Контрольные точки", "Загруженный сценарий");
    public async Task<DebugCommandResult> ExecuteAsync(DebugCommandContext context, string arguments, CancellationToken cancellationToken)
    {
        if (!PublicDemoProfile.DebugCommandsEnabled) return DebugCommandResult.Error("Отладка недоступна");
        if (context.Session is not { } session) return DebugCommandResult.Error("Сначала откройте сценарий");
        if (string.IsNullOrWhiteSpace(arguments)) return await context.Host.GoToPointAsync(context, null, cancellationToken);
        if (arguments.Trim() != "list") return TryNumber(arguments, out int n) ? await context.Host.GoToPointAsync(context, n, cancellationToken) : DebugCommandResult.Error(Descriptor.Syntax);
        var result = await session.ListScenarioPointsAsync(cancellationToken);
        cancellationToken.ThrowIfCancellationRequested();
        if (!context.IsCurrent) return DebugCommandResult.Error("Сценарий изменился");
        return Format(result);
    }
    internal static bool CanLeaveBattle(bool opening, bool pending, bool presentation, bool over) => opening && !pending && !presentation && !over;
    internal static bool TryNumber(string arguments, out int n)
    {
        n = 0;
        var value = arguments.Trim();
        return value.Length > 0 && value[0] != '0' && value.All(char.IsAsciiDigit) && int.TryParse(value, out n);
    }
    internal static DebugCommandResult Rejection(PointFailure? reason) => DebugCommandResult.Error(reason switch
    {
        PointFailure.NoPoints => "У сценария нет контрольных точек",
        PointFailure.Busy => DebugCommandResult.BusyText,
        PointFailure.Dialogue => "Сначала завершите диалог",
        PointFailure.End => "Следующей точки нет",
        PointFailure.Stale => "Состояние изменилось. Повторите команду",
        PointFailure.InvalidNumber => "Нет точки с таким номером",
        PointFailure.Terminal => "Сценарий завершён",
        PointFailure.StorageFailed => "Не удалось записать отладочное сохранение",
        PointFailure.ChooseCaptive => "Сначала выберите и арестуйте пленника",
        PointFailure.NoFuel => "Недостаточно топлива для подлёта",
        PointFailure.Unsupported => "Отладка недоступна",
        _ => "Событие недоступно в текущем состоянии"
    });
    internal static DebugCommandResult Format(ScenarioPointList result)
    {
        if (result.Error != null) return DebugCommandResult.Error(result.Error switch { "empty" => "У сценария нет контрольных точек", "ended" => "Сценарий завершён", _ => "Отладка недоступна" });
        var lines = new List<string>();
        foreach (var p in result.Entries)
        {
            string name = Localization.Get(p.TitleKey), description = Localization.Get(p.DescriptionKey);
            if (name == p.TitleKey || description == p.DescriptionKey) return DebugCommandResult.Error("Нет перевода контрольной точки");
            lines.Add($"{p.Number}. {name} — {description}");
        }
        string where = result.Position switch { PointPosition.At => $"На точке {result.LastReached}", PointPosition.Between => $"После {result.LastReached}", PointPosition.After => "После последней точки", _ => "До первой точки" };
        lines.Add(where + (result.Next is int n ? $". Следующая {n}" : ". Следующей точки нет"));
        return new(lines);
    }
}
