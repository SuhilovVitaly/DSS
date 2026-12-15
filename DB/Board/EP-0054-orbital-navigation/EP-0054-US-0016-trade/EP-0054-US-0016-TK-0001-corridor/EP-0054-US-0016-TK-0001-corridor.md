---
epic: EP-0054-orbital-navigation
story: EP-0054-US-0016-trade
ticket: EP-0054-US-0016-TK-0001-corridor
title: "Считать доступность на эпоху отправления"
stage: approved
approval_kind: workflow
layer: engine
depends_on: [EP-0054-US-0010-TK-0004-reserve, EP-0054-US-0014-TK-0004-legs]
files_touched: 5
serves: [AC-1]
created: 2026-12-14T15:01:29Z
revision: 1
---

# Считать доступность на эпоху отправления

## Why

[US-0016 · Выбирать торговые рейсы с учётом движения районов](../EP-0054-US-0016-trade.md) · AC-1

Как торговец, я сравниваю доступность межстанционных рейсов сегодня и через месяц. Новый расчёт отражает вылет и груз, а уже принятый договор сохраняет условия.

**Проверяемый результат** — На двух эпохах тот же маршрут получает разные время и расход. После закрытия окна действующий договор не меняет сумму и срок, повтор просмотра не генерирует заказ.

## Decisions

D-1 · «Сделай эпик с сторисами и тикетами для внедрения предложенной тобой навигации» — поручение на планирование. Отдельных решений по этому тикету нет. Автоматическая готовность карты работ не утверждает родительскую историю.

## Assumptions

Новый профиль меняет прогноз достижимости и расход рейса. Публикация предложений, цены, проводки и штрафы продолжают исполняться в единственной экономике Engine.

Предшественники — [EP-0054-US-0010-TK-0004-reserve](../../EP-0054-US-0010-budget/EP-0054-US-0010-TK-0004-reserve/EP-0054-US-0010-TK-0004-reserve.md), [EP-0054-US-0014-TK-0004-legs](../../EP-0054-US-0014-assist/EP-0054-US-0014-TK-0004-legs/EP-0054-US-0014-TK-0004-legs.md).

## Code context

Пути от корня DSS. Изменения ограничены 5 файлами вместе с тестами.

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Engine/SimulationEngine.ClusterVoyages.cs` | `src/DeepSpaceSaga.Engine/SimulationEngine.ClusterVoyages.cs:10` · `CurrentVoyageMap(…)` | Считать доступность на эпоху отправления |
| `src/DeepSpaceSaga.Engine/SimulationEngine.TradingRoutes.cs` | `src/DeepSpaceSaga.Engine/SimulationEngine.TradingRoutes.cs:10` · `BuildActiveRouteModifiers(…)` | Ограничить изменения задачей «Считать доступность на эпоху отправления» |
| `src/DeepSpaceSaga.Engine/SimulationEngine.TripBudget.cs` | После `EP-0054-US-0010-TK-0002-estimate` | Ограничить изменения задачей «Считать доступность на эпоху отправления» |
| `src/DeepSpaceSaga.Engine/SimulationEngine.StationJobs.cs` | `src/DeepSpaceSaga.Engine/SimulationEngine.StationJobs.cs:32` · `PublishStationJobs(…)` | Ограничить изменения задачей «Считать доступность на эпоху отправления» |
| `tests/DeepSpaceSaga.Engine.Tests/Orbital/Ep0054Us0016Tk0001Tests.cs` | Новый тест | `CorridorMeetsCriterion`, `CorridorHandlesBoundary` |

## Public API after the change

No API change. Сохранить внешние сигнатуры и существующие значения по умолчанию.

## Implementation steps

1. Оценивать направленные рёбра графа по текущим орбитам и параметрам корабля.
2. Пересчитывать доступность при смене эпохи или груза.
3. Скрывать недостижимые новые обещания по сроку, сохраняя принятые обязательства.
4. Добавить оба именованных теста из таблицы и проверить AC-1 на контрольном входе.

## Out of scope

Прогноз доступности в пределах горизонта поиска. Экономика производства и формула рыночной цены остаются общими. Не изменять другие слои, нормативные документы и не расширять список файлов без пересмотра карты.

## Invariants

Состояние меняет только Engine. Проверить повтор, отказ без частичного эффекта и одинаковый результат при эквивалентных входах. Основания — `DB/Documentation/00-Process/CLAUDE.md:9–20` и `DB/Documentation/01-Requirements/EngineRequirements.md:18–66`. F3, F6 в [grounding](../../Documentation.md).

## Tests

Будущие проверки в `tests/DeepSpaceSaga.Engine.Tests`. Имена методов фиксированы. В `CorridorMeetsCriterion` проверить основной результат AC-1, в `CorridorHandlesBoundary` — его граничный случай и сохранение инвариантов. При нескольких случаях использовать данные теста или проверки в том же классе. Полное имя класса — `DeepSpaceSaga.Engine.Tests.Orbital.Ep0054Us0016Tk0001Tests`. Выполнять в составе проверки истории.

```powershell
Set-Location 'D:/DeepSpaceSaga/DSS'
$run = 'D:/DeepSpaceSaga/artifacts/validation/ep-0054/us0016-tk0001-' + [guid]::NewGuid().ToString('N')
New-Item -ItemType Directory -Path $run -ErrorAction Stop | Out-Null
$env:DSS_VALIDATION_ROOT = $env:TEMP = $env:TMP = $run
$project = 'tests/DeepSpaceSaga.Engine.Tests'
dotnet build $project --artifacts-path "$run/build" -m:1 -nr:false
if ($LASTEXITCODE) { throw 'Build failed' }
dotnet format "$project/DeepSpaceSaga.Engine.Tests.csproj" --verify-no-changes --no-restore --include tests/DeepSpaceSaga.Engine.Tests/Orbital/Ep0054Us0016Tk0001Tests.cs
if ($LASTEXITCODE) { throw 'Test format failed' }
dotnet format 'src/DeepSpaceSaga.Engine/DeepSpaceSaga.Engine.csproj' --verify-no-changes --no-restore --include src/DeepSpaceSaga.Engine/SimulationEngine.ClusterVoyages.cs src/DeepSpaceSaga.Engine/SimulationEngine.TradingRoutes.cs src/DeepSpaceSaga.Engine/SimulationEngine.TripBudget.cs src/DeepSpaceSaga.Engine/SimulationEngine.StationJobs.cs
if ($LASTEXITCODE) { throw 'Source format failed' }
$filter = 'FullyQualifiedName=DeepSpaceSaga.Engine.Tests.Orbital.Ep0054Us0016Tk0001Tests.CorridorMeetsCriterion|FullyQualifiedName=DeepSpaceSaga.Engine.Tests.Orbital.Ep0054Us0016Tk0001Tests.CorridorHandlesBoundary'
$p = Start-Process dotnet -WindowStyle Hidden -PassThru -ArgumentList @('test',$project,'--artifacts-path',"$run/build",'--no-build','--no-restore','--filter',$filter,'--results-directory',$run,'--logger','trx;LogFileName=focused.trx') -RedirectStandardOutput "$run/test.log" -RedirectStandardError "$run/test.err"
if (-not $p.WaitForExit(300000)) { $p.Kill($true); throw 'Timeout 300000 ms' }
if ($p.ExitCode -ne 0) { throw 'Tests failed' }
[xml]$trx = Get-Content -Raw "$run/focused.trx"
if ([int]$trx.TestRun.ResultSummary.Counters.passed -lt 2) { throw 'Missing named tests' }
```

## Definition of Done

- В разрешённых файлах выполнены все шаги, соблюдены границы API, слоя и инварианты.
- AC-1 подтверждён обеими именованными проверками. Итог сверяется с разделом Why.
- Сборка и проверка формата проходят. Исходный сбой записывается отдельно, без фиктивного зачёта.
- Указаны фактический diff и путь к сохранённым доказательствам. Удалены временные результаты. Скрытых решений и незаявленной работы нет.

## Self-containment check

Вход дают перечисленные предшественники и таблица контекста. Выход — считать доступность на эпоху отправления. Точные границы и проверка заданы выше. Если исходная точка изменилась после среза, сверить её в Board до исполнения.
