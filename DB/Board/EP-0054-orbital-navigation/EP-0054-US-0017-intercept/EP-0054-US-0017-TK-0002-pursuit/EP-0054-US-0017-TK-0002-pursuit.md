---
epic: EP-0054-orbital-navigation
story: EP-0054-US-0017-intercept
ticket: EP-0054-US-0017-TK-0002-pursuit
title: "Планировать погоню по последнему наблюдению"
stage: approved
approval_kind: workflow
layer: engine
depends_on: [EP-0054-US-0017-TK-0001-contact]
files_touched: 5
serves: [AC-2]
created: 2026-12-14T15:01:29Z
revision: 1
---

# Планировать погоню по последнему наблюдению

## Why

[US-0017 · Увидеть угрозу перехвата и изменить траекторию](../EP-0054-US-0017-intercept.md) · AC-2

Как капитан, я вижу прогноз сближения с обнаруженной группой и решаю, расходовать ли резерв на уклонение. После подтверждённого захвата сохраняется штатный переход в тактический бой.

**Проверяемый результат** — Два скрытых будущих курса игрока при одинаковом наблюдении дают один выбор группы. При недостатке запаса группа не телепортируется. Повтор с тем же seed даёт то же время встречи.

## Decisions

D-1 · «Сделай эпик с сторисами и тикетами для внедрения предложенной тобой навигации» — поручение на планирование. Отдельных решений по этому тикету нет. Автоматическая готовность карты работ не утверждает родительскую историю.

## Assumptions

Внешний прогноз использует только последнее разрешённое наблюдение. После состоявшегося захвата отклонение курса не снимает обязательный бой.

Предшественники — [EP-0054-US-0017-TK-0001-contact](../../EP-0054-US-0017-intercept/EP-0054-US-0017-TK-0001-contact/EP-0054-US-0017-TK-0001-contact.md).

## Code context

Пути от корня DSS. Изменения ограничены 5 файлами вместе с тестами.

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Engine/SimulationEngine.MapEvasion.cs` | `src/DeepSpaceSaga.Engine/SimulationEngine.MapEvasion.cs:11` · `NextPirateControlTime(…)` | Планировать погоню по последнему наблюдению |
| `src/DeepSpaceSaga.Engine/SimulationEngine.PirateWorldStep.cs` | `src/DeepSpaceSaga.Engine/SimulationEngine.PirateWorldStep.cs:11` · `PreparePirateWorldStep(…)` | Ограничить изменения задачей «Планировать погоню по последнему наблюдению» |
| `src/DeepSpaceSaga.Engine/SimulationEngine.PirateObservations.cs` | `src/DeepSpaceSaga.Engine/SimulationEngine.PirateObservations.cs:7` · `RememberPirateObservations(…)` | Ограничить изменения задачей «Планировать погоню по последнему наблюдению» |
| `src/DeepSpaceSaga.Engine/SimulationEngine.Sensors.cs` | `src/DeepSpaceSaga.Engine/SimulationEngine.Sensors.cs:7` · `BuildPlayerSensorProjection(…)` | Ограничить изменения задачей «Планировать погоню по последнему наблюдению» |
| `tests/DeepSpaceSaga.Engine.Tests/Orbital/Ep0054Us0017Tk0002Tests.cs` | Новый тест | `PursuitMeetsCriterion`, `PursuitHandlesBoundary` |

## Public API after the change

No API change. Сохранить внешние сигнатуры и существующие значения по умолчанию.

## Implementation steps

1. Применить ограничения тяги и бюджета к орбитальной группе.
2. При потере контакта использовать только последнее наблюдение.
3. Ограничить частоту перепланирования, разрешать равные решения стабильным ID.
4. Добавить оба именованных теста из таблицы и проверить AC-2 на контрольном входе.

## Out of scope

Механика встреч только в сценариях, где она включена. Не менять правила тактического боя и не добавлять пиратов в учебный рейс. Не изменять другие слои, нормативные документы и не расширять список файлов без пересмотра карты.

## Invariants

Состояние меняет только Engine. Проверить повтор, отказ без частичного эффекта и одинаковый результат при эквивалентных входах. Основания — `DB/Documentation/00-Process/CLAUDE.md:9–20` и `DB/Documentation/01-Requirements/EngineRequirements.md:18–66`. F7 в [grounding](../../Documentation.md).

## Tests

Будущие проверки в `tests/DeepSpaceSaga.Engine.Tests`. Имена методов фиксированы. В `PursuitMeetsCriterion` проверить основной результат AC-2, в `PursuitHandlesBoundary` — его граничный случай и сохранение инвариантов. При нескольких случаях использовать данные теста или проверки в том же классе. Полное имя класса — `DeepSpaceSaga.Engine.Tests.Orbital.Ep0054Us0017Tk0002Tests`. Выполнять в составе проверки истории.

```powershell
Set-Location 'D:/DeepSpaceSaga/DSS'
$run = 'D:/DeepSpaceSaga/artifacts/validation/ep-0054/us0017-tk0002-' + [guid]::NewGuid().ToString('N')
New-Item -ItemType Directory -Path $run -ErrorAction Stop | Out-Null
$env:DSS_VALIDATION_ROOT = $env:TEMP = $env:TMP = $run
$project = 'tests/DeepSpaceSaga.Engine.Tests'
dotnet build $project --artifacts-path "$run/build" -m:1 -nr:false
if ($LASTEXITCODE) { throw 'Build failed' }
dotnet format "$project/DeepSpaceSaga.Engine.Tests.csproj" --verify-no-changes --no-restore --include tests/DeepSpaceSaga.Engine.Tests/Orbital/Ep0054Us0017Tk0002Tests.cs
if ($LASTEXITCODE) { throw 'Test format failed' }
dotnet format 'src/DeepSpaceSaga.Engine/DeepSpaceSaga.Engine.csproj' --verify-no-changes --no-restore --include src/DeepSpaceSaga.Engine/SimulationEngine.MapEvasion.cs src/DeepSpaceSaga.Engine/SimulationEngine.PirateWorldStep.cs src/DeepSpaceSaga.Engine/SimulationEngine.PirateObservations.cs src/DeepSpaceSaga.Engine/SimulationEngine.Sensors.cs
if ($LASTEXITCODE) { throw 'Source format failed' }
$filter = 'FullyQualifiedName=DeepSpaceSaga.Engine.Tests.Orbital.Ep0054Us0017Tk0002Tests.PursuitMeetsCriterion|FullyQualifiedName=DeepSpaceSaga.Engine.Tests.Orbital.Ep0054Us0017Tk0002Tests.PursuitHandlesBoundary'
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

Вход дают перечисленные предшественники и таблица контекста. Выход — планировать погоню по последнему наблюдению. Точные границы и проверка заданы выше. Если исходная точка изменилась после среза, сверить её в Board до исполнения.
