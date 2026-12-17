---
epic: EP-0054-orbital-navigation
story: EP-0054-US-0008-control
ticket: EP-0054-US-0008-TK-0002-interrupt
title: "Передать управление без скачка и скрытого перезапуска"
stage: approved
approval_kind: workflow
layer: engine
depends_on: [EP-0054-US-0008-TK-0001-clock]
files_touched: 5
serves: [AC-2]
created: 2026-12-14T15:01:29Z
revision: 1
---

# Передать управление без скачка и скрытого перезапуска

## Why

[US-0008 · Прервать рейс и не проскочить важное событие](../EP-0054-US-0008-control.md) · AC-2

Как капитан, я ускоряю время до манёвра или контакта и могу вернуть управление вручную. Если цель потеряна или двигатель отказал, компьютер останавливает время и объясняет, что произошло.

**Проверяемый результат** — Отмена на тяге сохраняет уже потраченные кг, позицию и скорость. После восстановления двигателя старый импульс не исполняется, повтор отмены не меняет баланс.

## Decisions

D-1 · «Сделай эпик с сторисами и тикетами для внедрения предложенной тобой навигации» — поручение на планирование. Отдельных решений по этому тикету нет. Автоматическая готовность карты работ не утверждает родительскую историю.

## Assumptions

Обрабатывать границы на интервале (начало, конец]. Согласовать приоритет с существующими обязательными событиями. Запрещено проходить сквозь остановку ради завершения большого шага.

Предшественники — [EP-0054-US-0008-TK-0001-clock](../../EP-0054-US-0008-control/EP-0054-US-0008-TK-0001-clock/EP-0054-US-0008-TK-0001-clock.md).

## Code context

Пути от корня DSS. Изменения ограничены 5 файлами вместе с тестами.

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Engine/SimulationEngine.FlightPlan.cs` | После `EP-0054-US-0007-TK-0002-commit` | Передать управление без скачка и скрытого перезапуска |
| `src/DeepSpaceSaga.Engine/SimulationEngine.FlightSteps.cs` | После `EP-0054-US-0007-TK-0003-execute` | Ограничить изменения задачей «Передать управление без скачка и скрытого перезапуска» |
| `src/DeepSpaceSaga.Engine/SimulationEngine.SpeedHold.cs` | `src/DeepSpaceSaga.Engine/SimulationEngine.SpeedHold.cs:7` · `HasManualHolds(…)` | Ограничить изменения задачей «Передать управление без скачка и скрытого перезапуска» |
| `src/DeepSpaceSaga.Engine/SimulationEngine.TurnHold.cs` | `src/DeepSpaceSaga.Engine/SimulationEngine.TurnHold.cs:7` · `TryTurnHold(…)` | Ограничить изменения задачей «Передать управление без скачка и скрытого перезапуска» |
| `tests/DeepSpaceSaga.Engine.Tests/Orbital/Ep0054Us0008Tk0002Tests.cs` | Новый тест | `InterruptMeetsCriterion`, `InterruptHandlesBoundary` |

## Public API after the change

No API change. Сохранить внешние сигнатуры и существующие значения по умолчанию.

## Implementation steps

1. Отменить будущие сегменты на текущей позе при команде пилота.
2. Остановить время при отказе модуля, потере допустимого решения или цели.
3. Разрешить пересчёт из фактического состояния и только новое подтверждение.
4. Добавить оба именованных теста из таблицы и проверить AC-2 на контрольном входе.

## Out of scope

Отмена курса не отматывает расход и не устраняет инерцию. Обычные этапы продолжаются без обязательных подтверждений. Не изменять другие слои, нормативные документы и не расширять список файлов без пересмотра карты.

## Invariants

Состояние меняет только Engine. Проверить повтор, отказ без частичного эффекта и одинаковый результат при эквивалентных входах. Основания — `DB/Documentation/00-Process/CLAUDE.md:9–20` и `DB/Documentation/01-Requirements/EngineRequirements.md:18–66`. F1, F6, F7 в [grounding](../../Documentation.md).

## Tests

Будущие проверки в `tests/DeepSpaceSaga.Engine.Tests`. Имена методов фиксированы. В `InterruptMeetsCriterion` проверить основной результат AC-2, в `InterruptHandlesBoundary` — его граничный случай и сохранение инвариантов. При нескольких случаях использовать данные теста или проверки в том же классе. Полное имя класса — `DeepSpaceSaga.Engine.Tests.Orbital.Ep0054Us0008Tk0002Tests`. Выполнять в составе проверки истории.

```powershell
Set-Location 'D:/DeepSpaceSaga/DSS'
$run = 'D:/DeepSpaceSaga/artifacts/validation/ep-0054/us0008-tk0002-' + [guid]::NewGuid().ToString('N')
New-Item -ItemType Directory -Path $run -ErrorAction Stop | Out-Null
$env:DSS_VALIDATION_ROOT = $env:TEMP = $env:TMP = $run
$project = 'tests/DeepSpaceSaga.Engine.Tests'
dotnet build $project --artifacts-path "$run/build" -m:1 -nr:false
if ($LASTEXITCODE) { throw 'Build failed' }
dotnet format "$project/DeepSpaceSaga.Engine.Tests.csproj" --verify-no-changes --no-restore --include tests/DeepSpaceSaga.Engine.Tests/Orbital/Ep0054Us0008Tk0002Tests.cs
if ($LASTEXITCODE) { throw 'Test format failed' }
dotnet format 'src/DeepSpaceSaga.Engine/DeepSpaceSaga.Engine.csproj' --verify-no-changes --no-restore --include src/DeepSpaceSaga.Engine/SimulationEngine.FlightPlan.cs src/DeepSpaceSaga.Engine/SimulationEngine.FlightSteps.cs src/DeepSpaceSaga.Engine/SimulationEngine.SpeedHold.cs src/DeepSpaceSaga.Engine/SimulationEngine.TurnHold.cs
if ($LASTEXITCODE) { throw 'Source format failed' }
$filter = 'FullyQualifiedName=DeepSpaceSaga.Engine.Tests.Orbital.Ep0054Us0008Tk0002Tests.InterruptMeetsCriterion|FullyQualifiedName=DeepSpaceSaga.Engine.Tests.Orbital.Ep0054Us0008Tk0002Tests.InterruptHandlesBoundary'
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

Вход дают перечисленные предшественники и таблица контекста. Выход — передать управление без скачка и скрытого перезапуска. Точные границы и проверка заданы выше. Если исходная точка изменилась после среза, сверить её в Board до исполнения.
