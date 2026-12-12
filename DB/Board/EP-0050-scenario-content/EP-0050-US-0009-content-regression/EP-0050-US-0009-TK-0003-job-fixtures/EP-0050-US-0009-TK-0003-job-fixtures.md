---
epic: EP-0050-scenario-content
story: EP-0050-US-0009-content-regression
ticket: EP-0050-US-0009-TK-0003-job-fixtures
title: "Регрессия двух заказов и брифинга"
stage: implemented
approval_kind: delegated-planning
layer: client
depends_on: [EP-0050-US-0009-TK-0002-opening-fixtures]
files_touched: 4
serves: [AC-02, AC-03]
created: 2026-12-12T08:52:17Z
revision: 1
---

# Регрессия двух заказов и брифинга

## Why

[Проверка прежних сценариев без привязки к расположению файлов](../EP-0050-US-0009-content-regression.md). Сохранить проверку исходного поведения при переносе контента из Data в каталоги сценариев.

## Decisions

D. «Все диалоги и сценарные скрипты нужно перенести в папку сценария». По уникальным ресурсам — «да переносим. если они уникальные. подумай некоторые возможно можно будет переиспользовать». Время записи см. в [журнале эпика](../../Documentation.md).

## Assumptions

A. До активации пакетов тесты используют объявленные источники текущих настроек. Когда локальный каталог активен, отсутствие файла вызывает отказ. Выбор определения по ID заменяет индекс ноль. Повторять эти проверки после US-0007, US-0008 и US-0003.

## Code context

| File | Current state | Allowed change |
|---|---|---|
| `tests/DeepSpaceSaga.Client.Tests/Demo/DemoEp0039Us0001Tk0002Tests.cs` | `tests/DeepSpaceSaga.Client.Tests/Demo/DemoEp0039Us0001Tk0002Tests.cs:14` · `using var quest = JsonDocument.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "D` | Первый заказ |
| `tests/DeepSpaceSaga.Client.Tests/Demo/DemoEp0039Us0002Tk0002Tests.cs` | `tests/DeepSpaceSaga.Client.Tests/Demo/DemoEp0039Us0002Tk0002Tests.cs:14` · `using var quest = JsonDocument.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "D` | Опасный заказ |
| `tests/DeepSpaceSaga.Client.Tests/Demo/DemoEp0039Us0005Tk0002Tests.cs` | `tests/DeepSpaceSaga.Client.Tests/Demo/DemoEp0039Us0005Tk0002Tests.cs:14` · `using var doc = JsonDocument.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Dat` | Брифинг |
| `tests/DeepSpaceSaga.Client.Tests/Ep0050Us0009Tk0003JobFixturesTests.cs` | Новый набор DeepSpaceSaga.Client.Tests | смена позиции в массиве допустима. Подмена станции или оплаты обнаруживается. |

## Public API after the change

No API change.

## Implementation steps

1. Применить помощник выбора к основным квестам, первому и опасному заданию и вступлению.
2. Сохранить контроль маршрутов, флагов и проверку отсутствия прямых выплат.

## Out of scope

Ослабление утверждений, изменение продуктивных правил и поддержка скрытого резервного каталога в игре.

## Invariants

Активен ровно один сценарный контекст. Невалидный кандидат не меняет мир, язык, кэши или слоты. Без приватных зависимостей между сценариями. Engine применяет эффекты. Требования к авторитету состояния, валидации до замены сессии и повторам команд заданы в `DB/Documentation/01-Requirements/EngineRequirements.md:13–19,44–51`.

## Tests

Проект `DeepSpaceSaga.Client.Tests`, новый набор `Ep0050Us0009Tk0003JobFixturesTests`. Проверка `Ep0050Us0009Tk0003JobFixturesTests.VerifyJobFixtures` — смена позиции в массиве допустима. Подмена станции или оплаты обнаруживается.

План после реализации истории из корня DSS. Для долгих наборов запускать по одному методу, лимит процесса 300000 мс с остановкой дерева. Проверить состав TRX и охват всех заявленных случаев.

```powershell
$r = 'D:/DeepSpaceSaga/artifacts/validation/ep-0050/' + [guid]::NewGuid().ToString('N')
New-Item -ItemType Directory -Path $r -ErrorAction Stop | Out-Null
$env:TEMP = $env:TMP = $env:DSS_VALIDATION_ROOT = $r
dotnet build tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj -m:1 -nr:false
if ($LASTEXITCODE) { throw 'build' }
dotnet format whitespace tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj --verify-no-changes --no-restore --include tests/DeepSpaceSaga.Client.Tests/Demo/DemoEp0039Us0001Tk0002Tests.cs tests/DeepSpaceSaga.Client.Tests/Demo/DemoEp0039Us0002Tk0002Tests.cs tests/DeepSpaceSaga.Client.Tests/Demo/DemoEp0039Us0005Tk0002Tests.cs tests/DeepSpaceSaga.Client.Tests/Ep0050Us0009Tk0003JobFixturesTests.cs
if ($LASTEXITCODE) { throw 'format' }
foreach ($profile in @('false')) {
    $dir = Join-Path $r $profile
    New-Item -ItemType Directory -Path $dir -ErrorAction Stop | Out-Null
    $p = Start-Process dotnet -WindowStyle Hidden -PassThru -ArgumentList @('test','tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj','-m:1','-nr:false',"-p:DssPublicDemo=$profile",'--filter','FullyQualifiedName~Ep0050Us0009Tk0003JobFixturesTests.|FullyQualifiedName~DemoEp0039Us0001Tk0002Tests.|FullyQualifiedName~DemoEp0039Us0002Tk0002Tests.|FullyQualifiedName~DemoEp0039Us0005Tk0002Tests.','--results-directory',$dir,'--logger','trx;LogFileName=focused.trx') -RedirectStandardOutput "$dir/test.log" -RedirectStandardError "$dir/test.err"
    if (!$p.WaitForExit(300000)) { $p.Kill($true); throw 'timeout' }
    if ($p.ExitCode) { throw 'test' }
    [xml]$trx = Get-Content -LiteralPath "$dir/focused.trx" -Raw
    if ([int]$trx.TestRun.ResultSummary.Counters.passed -lt 1) { throw 'No passing tests' }
}
git diff --check
```

## Definition of Done

- **AC-02.** Старые проверки заданий, маршрутов, отсутствия прямой выдачи денег, радио и финала по-прежнему обнаруживают потерю любого ожидаемого ID.
- **AC-03.** При сборке без исходных Data/Dialogues и Data/Quests все перенесённые проверки читают активные данные. Пропуск обязательного определения вызывает провал теста.

- Наблюдаемый вклад тикета подтверждён именованной проверкой выше. Смежные части тех же критериев сверены по карте истории при интеграции.
- Все шаги выполнены в пределах таблицы. Сборка, формат, целевой тест и diff проверены, исходные сбои выделены отдельно. Границы API и инварианты соблюдены, новых скрытых зависимостей нет.

## Self-containment check

Вход — EP-0050-US-0009-TK-0002-opening-fixtures. Результат — регрессия двух заказов и брифинга. В таблице перечислены все разрешённые файлы, ожидаемый эффект указан в Tests. Статус относится только к плану.

## Реализация

Проверки двух заказов и вступления используют ID основной цепочки и отдельных реплик. Проверка прямых выплат ограничена нужной сценой. Включены отрицательные случаи подмены станции и награды.

Сборка Debug, dotnet format whitespace для затронутых C# и git diff --cached --check. Тесты NOT RUN до проверки US-0009 по разделу Tests. [Реестр](../../Execution.md).
