---
epic: EP-0054-orbital-navigation
story: EP-0054-US-0010-budget
ticket: EP-0054-US-0010-TK-0002-estimate
title: "Оценить загруженный рейс и встречный курс"
stage: approved
approval_kind: workflow
layer: engine
depends_on: [EP-0054-US-0010-TK-0001-cost]
files_touched: 5
serves: [AC-2]
created: 2026-12-14T15:01:29Z
revision: 1
---

# Оценить загруженный рейс и встречный курс

## Why

[US-0010 · Понять, хватит ли топлива и пайков на возвращение](../EP-0054-US-0010-budget.md) · AC-2

Как торговец, я проверяю срок договора, расход с учётом груза и запас на обратный путь до подтверждения вылета. Я вижу разницу между прогнозом прибыли и уже проведёнными операциями.

**Проверяемый результат** — Пассажир увеличивает потребность в питании, опечатанный груз меняет тяговый расчёт. Вариант с превышением на 1 мс отмечен. Неизвестный возврат не получает зелёную отметку.

## Decisions

D-1 · «Сделай эпик с сторисами и тикетами для внедрения предложенной тобой навигации» — поручение на планирование. Отдельных решений по этому тикету нет. Автоматическая готовность карты работ не утверждает родительскую историю.

## Assumptions

Торможение уже входит в стоимость пути туда. Не складывать его повторно. Если обратная дата не указана, оценивать вылет сразу после передачи и явно подписывать это условие.

Предшественники — [EP-0054-US-0010-TK-0001-cost](../../EP-0054-US-0010-budget/EP-0054-US-0010-TK-0001-cost/EP-0054-US-0010-TK-0001-cost.md).

## Code context

Пути от корня DSS. Изменения ограничены 5 файлами вместе с тестами.

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Engine/SimulationEngine.FlightOffers.cs` | После `EP-0054-US-0006-TK-0004-quote` | Оценить загруженный рейс и встречный курс |
| `src/DeepSpaceSaga.Engine/SimulationEngine.AuroraOrders.cs` | `src/DeepSpaceSaga.Engine/SimulationEngine.AuroraOrders.cs:13` · `ChapterBoard(…)` | Ограничить изменения задачей «Оценить загруженный рейс и встречный курс» |
| `src/DeepSpaceSaga.Engine/SimulationEngine.TradingRoutes.cs` | `src/DeepSpaceSaga.Engine/SimulationEngine.TradingRoutes.cs:10` · `BuildActiveRouteModifiers(…)` | Ограничить изменения задачей «Оценить загруженный рейс и встречный курс» |
| `src/DeepSpaceSaga.Engine/SimulationEngine.TripBudget.cs` | Новый файл | Ограничить изменения задачей «Оценить загруженный рейс и встречный курс» |
| `tests/DeepSpaceSaga.Engine.Tests/Orbital/Ep0054Us0010Tk0002Tests.cs` | Новый тест | `EstimateMeetsCriterion`, `EstimateHandlesBoundary` |

## Public API after the change

No API change. Сохранить внешние сигнатуры и существующие значения по умолчанию.

## Implementation steps

1. Считать возврат из будущего места встречи после выгрузки с фактической массой.
2. Сопоставить календарь, расход людей и обязательства.
3. Срок ровно на границе допустим.
4. Не менять принятые договоры, цены и RNG.
5. Добавить оба именованных теста из таблицы и проверить AC-2 на контрольном входе.

## Out of scope

Обратный рейс — прогноз на эпоху прибытия. Он не бронирует чужие товары и не обещает будущую цену рынка. Не изменять другие слои, нормативные документы и не расширять список файлов без пересмотра карты.

## Invariants

Состояние меняет только Engine. Проверить повтор, отказ без частичного эффекта и одинаковый результат при эквивалентных входах. Основания — `DB/Documentation/00-Process/CLAUDE.md:9–20` и `DB/Documentation/01-Requirements/EngineRequirements.md:18–66`. F5, F6 в [grounding](../../Documentation.md).

## Tests

Будущие проверки в `tests/DeepSpaceSaga.Engine.Tests`. Имена методов фиксированы. В `EstimateMeetsCriterion` проверить основной результат AC-2, в `EstimateHandlesBoundary` — его граничный случай и сохранение инвариантов. При нескольких случаях использовать данные теста или проверки в том же классе. Полное имя класса — `DeepSpaceSaga.Engine.Tests.Orbital.Ep0054Us0010Tk0002Tests`. Выполнять в составе проверки истории.

```powershell
Set-Location 'D:/DeepSpaceSaga/DSS'
$run = 'D:/DeepSpaceSaga/artifacts/validation/ep-0054/us0010-tk0002-' + [guid]::NewGuid().ToString('N')
New-Item -ItemType Directory -Path $run -ErrorAction Stop | Out-Null
$env:DSS_VALIDATION_ROOT = $env:TEMP = $env:TMP = $run
$project = 'tests/DeepSpaceSaga.Engine.Tests'
dotnet build $project --artifacts-path "$run/build" -m:1 -nr:false
if ($LASTEXITCODE) { throw 'Build failed' }
dotnet format "$project/DeepSpaceSaga.Engine.Tests.csproj" --verify-no-changes --no-restore --include tests/DeepSpaceSaga.Engine.Tests/Orbital/Ep0054Us0010Tk0002Tests.cs
if ($LASTEXITCODE) { throw 'Test format failed' }
dotnet format 'src/DeepSpaceSaga.Engine/DeepSpaceSaga.Engine.csproj' --verify-no-changes --no-restore --include src/DeepSpaceSaga.Engine/SimulationEngine.FlightOffers.cs src/DeepSpaceSaga.Engine/SimulationEngine.AuroraOrders.cs src/DeepSpaceSaga.Engine/SimulationEngine.TradingRoutes.cs src/DeepSpaceSaga.Engine/SimulationEngine.TripBudget.cs
if ($LASTEXITCODE) { throw 'Source format failed' }
$filter = 'FullyQualifiedName=DeepSpaceSaga.Engine.Tests.Orbital.Ep0054Us0010Tk0002Tests.EstimateMeetsCriterion|FullyQualifiedName=DeepSpaceSaga.Engine.Tests.Orbital.Ep0054Us0010Tk0002Tests.EstimateHandlesBoundary'
$p = Start-Process dotnet -WindowStyle Hidden -PassThru -ArgumentList @('test',$project,'--artifacts-path',"$run/build",'--no-build','--no-restore','--filter',$filter,'--results-directory',$run,'--logger','trx;LogFileName=focused.trx') -RedirectStandardOutput "$run/test.log" -RedirectStandardError "$run/test.err"
if (-not $p.WaitForExit(300000)) { $p.Kill($true); throw 'Timeout 300000 ms' }
if ($p.ExitCode -ne 0) { throw 'Tests failed' }
[xml]$trx = Get-Content -Raw "$run/focused.trx"
if ([int]$trx.TestRun.ResultSummary.Counters.passed -lt 2) { throw 'Missing named tests' }
```

## Definition of Done

- В разрешённых файлах выполнены все шаги, соблюдены границы API, слоя и инварианты.
- AC-2 подтверждён обеими именованными проверками. Итог сверяется с разделом Why.
- Сборка и проверка формата проходят. Исходный сбой записывается отдельно, без фиктивного зачёта.
- Указаны фактический diff и путь к сохранённым доказательствам. Удалены временные результаты. Скрытых решений и незаявленной работы нет.

## Self-containment check

Вход дают перечисленные предшественники и таблица контекста. Выход — оценить загруженный рейс и встречный курс. Точные границы и проверка заданы выше. Если исходная точка изменилась после среза, сверить её в Board до исполнения.
