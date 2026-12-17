---
epic: EP-0054-orbital-navigation
story: EP-0054-US-0017-intercept
ticket: EP-0054-US-0017-TK-0003-capture
title: "Прервать автопилот при подтверждённом захвате"
stage: approved
approval_kind: workflow
layer: engine
depends_on: [EP-0054-US-0017-TK-0002-pursuit]
files_touched: 5
serves: [AC-3]
created: 2026-12-14T15:01:29Z
revision: 1
---

# Прервать автопилот при подтверждённом захвате

## Why

[US-0017 · Увидеть угрозу перехвата и изменить траекторию](../EP-0054-US-0017-intercept.md) · AC-3

Как капитан, я вижу прогноз сближения с обнаруженной группой и решаю, расходовать ли резерв на уклонение. После подтверждённого захвата сохраняется штатный переход в тактический бой.

**Проверяемый результат** — При входе в 20 км с действующим сенсором вне исключённых зон возникает одна пауза. Загрузка не обходит захват. После боя нет автоматического двойного расхода.

## Decisions

D-1 · «Сделай эпик с сторисами и тикетами для внедрения предложенной тобой навигации» — поручение на планирование. Отдельных решений по этому тикету нет. Автоматическая готовность карты работ не утверждает родительскую историю.

## Assumptions

Внешний прогноз использует только последнее разрешённое наблюдение. После состоявшегося захвата отклонение курса не снимает обязательный бой.

Предшественники — [EP-0054-US-0017-TK-0002-pursuit](../../EP-0054-US-0017-intercept/EP-0054-US-0017-TK-0002-pursuit/EP-0054-US-0017-TK-0002-pursuit.md).

## Code context

Пути от корня DSS. Изменения ограничены 5 файлами вместе с тестами.

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Engine/SimulationEngine.WorldEncounterBattle.cs` | `src/DeepSpaceSaga.Engine/SimulationEngine.WorldEncounterBattle.cs:13` · `SetEncounterStoragePending(…)` | Прервать автопилот при подтверждённом захвате |
| `src/DeepSpaceSaga.Engine/SimulationEngine.EconomyTime.cs` | `src/DeepSpaceSaga.Engine/SimulationEngine.EconomyTime.cs:13` · `AdvanceWorldCore(…)` | Ограничить изменения задачей «Прервать автопилот при подтверждённом захвате» |
| `src/DeepSpaceSaga.Engine/SimulationEngine.FlightPlan.cs` | После `EP-0054-US-0007-TK-0002-commit` | Ограничить изменения задачей «Прервать автопилот при подтверждённом захвате» |
| `src/DeepSpaceSaga.Engine/SimulationEngine.ThreatRoutes.cs` | `src/DeepSpaceSaga.Engine/SimulationEngine.ThreatRoutes.cs:13` · `BuildThreatRoutes(…)` | Ограничить изменения задачей «Прервать автопилот при подтверждённом захвате» |
| `tests/DeepSpaceSaga.Engine.Tests/Orbital/Ep0054Us0017Tk0003Tests.cs` | Новый тест | `CaptureMeetsCriterion`, `CaptureHandlesBoundary` |

## Public API after the change

No API change. Сохранить внешние сигнатуры и существующие значения по умолчанию.

## Implementation steps

1. Применить действующие сенсорные и зональные условия.
2. До захвата разрешить новый подтверждённый манёвр.
3. На захвате приостановить будущие сегменты и записать состояние перехода.
4. После исхода переоценить курс по текущей массе.
5. Для предупреждения использовать проекцию существующего сенсорного контакта.
6. Добавить оба именованных теста из таблицы и проверить AC-3 на контрольном входе.

## Out of scope

Механика встреч только в сценариях, где она включена. Не менять правила тактического боя и не добавлять пиратов в учебный рейс. Не изменять другие слои, нормативные документы и не расширять список файлов без пересмотра карты.

## Invariants

Состояние меняет только Engine. Проверить повтор, отказ без частичного эффекта и одинаковый результат при эквивалентных входах. Основания — `DB/Documentation/00-Process/CLAUDE.md:9–20` и `DB/Documentation/01-Requirements/EngineRequirements.md:18–66`. F7 в [grounding](../../Documentation.md).

## Tests

Будущие проверки в `tests/DeepSpaceSaga.Engine.Tests`. Имена методов фиксированы. В `CaptureMeetsCriterion` проверить основной результат AC-3, в `CaptureHandlesBoundary` — его граничный случай и сохранение инвариантов. При нескольких случаях использовать данные теста или проверки в том же классе. Полное имя класса — `DeepSpaceSaga.Engine.Tests.Orbital.Ep0054Us0017Tk0003Tests`. Выполнять в составе проверки истории.

```powershell
Set-Location 'D:/DeepSpaceSaga/DSS'
$run = 'D:/DeepSpaceSaga/artifacts/validation/ep-0054/us0017-tk0003-' + [guid]::NewGuid().ToString('N')
New-Item -ItemType Directory -Path $run -ErrorAction Stop | Out-Null
$env:DSS_VALIDATION_ROOT = $env:TEMP = $env:TMP = $run
$project = 'tests/DeepSpaceSaga.Engine.Tests'
dotnet build $project --artifacts-path "$run/build" -m:1 -nr:false
if ($LASTEXITCODE) { throw 'Build failed' }
dotnet format "$project/DeepSpaceSaga.Engine.Tests.csproj" --verify-no-changes --no-restore --include tests/DeepSpaceSaga.Engine.Tests/Orbital/Ep0054Us0017Tk0003Tests.cs
if ($LASTEXITCODE) { throw 'Test format failed' }
dotnet format 'src/DeepSpaceSaga.Engine/DeepSpaceSaga.Engine.csproj' --verify-no-changes --no-restore --include src/DeepSpaceSaga.Engine/SimulationEngine.WorldEncounterBattle.cs src/DeepSpaceSaga.Engine/SimulationEngine.EconomyTime.cs src/DeepSpaceSaga.Engine/SimulationEngine.FlightPlan.cs src/DeepSpaceSaga.Engine/SimulationEngine.ThreatRoutes.cs
if ($LASTEXITCODE) { throw 'Source format failed' }
$filter = 'FullyQualifiedName=DeepSpaceSaga.Engine.Tests.Orbital.Ep0054Us0017Tk0003Tests.CaptureMeetsCriterion|FullyQualifiedName=DeepSpaceSaga.Engine.Tests.Orbital.Ep0054Us0017Tk0003Tests.CaptureHandlesBoundary'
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

Вход дают перечисленные предшественники и таблица контекста. Выход — прервать автопилот при подтверждённом захвате. Точные границы и проверка заданы выше. Если исходная точка изменилась после среза, сверить её в Board до исполнения.
