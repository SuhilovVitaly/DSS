---
epic: EP-0054-orbital-navigation
story: EP-0054-US-0013-nodes
ticket: EP-0054-US-0013-TK-0003-validate
title: "Проверить изменённый план перед заменой"
stage: approved
approval_kind: workflow
layer: engine
depends_on: [EP-0054-US-0013-TK-0002-closest]
files_touched: 4
serves: [AC-3]
created: 2026-12-14T15:01:29Z
revision: 1
---

# Проверить изменённый план перед заменой

## Why

[US-0013 · Вручную задать время вылета и точки манёвра](../EP-0054-US-0013-nodes.md) · AC-3

Как опытный пилот, я меняю время вылета и прибытия, ставлю несколько узлов и наблюдаю минимальное сближение. Я могу отказаться от черновика без изменения исполняемого плана.

**Проверяемый результат** — Неудачный расчёт оставляет активный курс прежним. Ожидание двигает календарь и расходует питание, при недостатке резерва вылет остановлен с причиной.

## Decisions

D-1 · «Сделай эпик с сторисами и тикетами для внедрения предложенной тобой навигации» — поручение на планирование. Отдельных решений по этому тикету нет. Автоматическая готовность карты работ не утверждает родительскую историю.

## Assumptions

Для старта задать ограничение восемь ручных узлов на один черновик. Это параметр нового профиля. Положительное продольное изменение направлено по скорости, радиальное — от центра.

Предшественники — [EP-0054-US-0013-TK-0002-closest](../../EP-0054-US-0013-nodes/EP-0054-US-0013-TK-0002-closest/EP-0054-US-0013-TK-0002-closest.md).

## Code context

Пути от корня DSS. Изменения ограничены 4 файлами вместе с тестами.

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Engine/SimulationEngine.FlightOffers.cs` | После `EP-0054-US-0006-TK-0004-quote` | Проверить изменённый план перед заменой |
| `src/DeepSpaceSaga.Engine/SimulationEngine.FlightPlan.cs` | После `EP-0054-US-0007-TK-0002-commit` | Ограничить изменения задачей «Проверить изменённый план перед заменой» |
| `src/DeepSpaceSaga.Engine/SimulationEngine.FlightSteps.cs` | После `EP-0054-US-0007-TK-0003-execute` | Ограничить изменения задачей «Проверить изменённый план перед заменой» |
| `tests/DeepSpaceSaga.Engine.Tests/Orbital/Ep0054Us0013Tk0003Tests.cs` | Новый тест | `ValidateMeetsCriterion`, `ValidateHandlesBoundary` |

## Public API after the change

No API change. Сохранить внешние сигнатуры и существующие значения по умолчанию.

## Implementation steps

1. Ограничить размер и горизонт запроса, проверить время, коллизии, топливо и возможность коррекции.
2. Установить новый курс атомарно при подтверждении свежей ревизии.
3. Обработать ожидание на орбите до вылета.
4. Добавить оба именованных теста из таблицы и проверить AC-3 на контрольном входе.

## Out of scope

Редактор в плоскости карты. Произвольная телепортация и бесплатная смена скорости запрещены. Не изменять другие слои, нормативные документы и не расширять список файлов без пересмотра карты.

## Invariants

Состояние меняет только Engine. Проверить повтор, отказ без частичного эффекта и одинаковый результат при эквивалентных входах. Основания — `DB/Documentation/00-Process/CLAUDE.md:9–20` и `DB/Documentation/01-Requirements/EngineRequirements.md:18–66`. F1, F2 в [grounding](../../Documentation.md).

## Tests

Будущие проверки в `tests/DeepSpaceSaga.Engine.Tests`. Имена методов фиксированы. В `ValidateMeetsCriterion` проверить основной результат AC-3, в `ValidateHandlesBoundary` — его граничный случай и сохранение инвариантов. При нескольких случаях использовать данные теста или проверки в том же классе. Полное имя класса — `DeepSpaceSaga.Engine.Tests.Orbital.Ep0054Us0013Tk0003Tests`. Выполнять в составе проверки истории.

```powershell
Set-Location 'D:/DeepSpaceSaga/DSS'
$run = 'D:/DeepSpaceSaga/artifacts/validation/ep-0054/us0013-tk0003-' + [guid]::NewGuid().ToString('N')
New-Item -ItemType Directory -Path $run -ErrorAction Stop | Out-Null
$env:DSS_VALIDATION_ROOT = $env:TEMP = $env:TMP = $run
$project = 'tests/DeepSpaceSaga.Engine.Tests'
dotnet build $project --artifacts-path "$run/build" -m:1 -nr:false
if ($LASTEXITCODE) { throw 'Build failed' }
dotnet format "$project/DeepSpaceSaga.Engine.Tests.csproj" --verify-no-changes --no-restore --include tests/DeepSpaceSaga.Engine.Tests/Orbital/Ep0054Us0013Tk0003Tests.cs
if ($LASTEXITCODE) { throw 'Test format failed' }
dotnet format 'src/DeepSpaceSaga.Engine/DeepSpaceSaga.Engine.csproj' --verify-no-changes --no-restore --include src/DeepSpaceSaga.Engine/SimulationEngine.FlightOffers.cs src/DeepSpaceSaga.Engine/SimulationEngine.FlightPlan.cs src/DeepSpaceSaga.Engine/SimulationEngine.FlightSteps.cs
if ($LASTEXITCODE) { throw 'Source format failed' }
$filter = 'FullyQualifiedName=DeepSpaceSaga.Engine.Tests.Orbital.Ep0054Us0013Tk0003Tests.ValidateMeetsCriterion|FullyQualifiedName=DeepSpaceSaga.Engine.Tests.Orbital.Ep0054Us0013Tk0003Tests.ValidateHandlesBoundary'
$p = Start-Process dotnet -WindowStyle Hidden -PassThru -ArgumentList @('test',$project,'--artifacts-path',"$run/build",'--no-build','--no-restore','--filter',$filter,'--results-directory',$run,'--logger','trx;LogFileName=focused.trx') -RedirectStandardOutput "$run/test.log" -RedirectStandardError "$run/test.err"
if (-not $p.WaitForExit(300000)) { $p.Kill($true); throw 'Timeout 300000 ms' }
if ($p.ExitCode -ne 0) { throw 'Tests failed' }
[xml]$trx = Get-Content -Raw "$run/focused.trx"
if ([int]$trx.TestRun.ResultSummary.Counters.passed -lt 2) { throw 'Missing named tests' }
```

## Definition of Done

- В разрешённых файлах выполнены все шаги, соблюдены границы API, слоя и инварианты.
- AC-3 подтверждён обеими именованными проверками. Итог сверяется с разделом Why.
- Сборка и проверка формата проходят. Исходный сбой записывается отдельно, без фиктивного зачёта.
- Указаны фактический diff и путь к сохранённым доказательствам. Удалены временные результаты. Скрытых решений и незаявленной работы нет.

## Self-containment check

Вход дают перечисленные предшественники и таблица контекста. Выход — проверить изменённый план перед заменой. Точные границы и проверка заданы выше. Если исходная точка изменилась после среза, сверить её в Board до исполнения.
