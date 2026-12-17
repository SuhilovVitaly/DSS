---
epic: EP-0054-orbital-navigation
story: EP-0054-US-0009-resume
ticket: EP-0054-US-0009-TK-0002-restore
title: "Восстановить точный остаток этапа и ресурсов"
stage: approved
approval_kind: workflow
layer: engine
depends_on: [EP-0054-US-0009-TK-0001-schema]
files_touched: 5
serves: [AC-2]
created: 2026-12-14T15:01:29Z
revision: 1
---

# Восстановить точный остаток этапа и ресурсов

## Why

[US-0009 · Продолжить рейс после сохранения](../EP-0054-US-0009-resume.md) · AC-2

Как игрок, я закрываю сеанс в середине торможения и продолжаю его с тем же расходом и временем прибытия. Старый слот сохраняет прежний способ движения.

**Проверяемый результат** — Непрерывный рейс и загрузки до, на и после торможения дают одинаковые остатки, фазу и время прибытия до 1 мс. Повтор команды не расходует топливо снова.

## Decisions

D-1 · «Сделай эпик с сторисами и тикетами для внедрения предложенной тобой навигации» — поручение на планирование. Отдельных решений по этому тикету нет. Автоматическая готовность карты работ не утверждает родительскую историю.

## Assumptions

Сохранять только исполнение принятого плана. Загрузка проверяет весь граф до замены мира и аннулирует черновики. Старые часы, миры и полученные эффекты сохраняются.

Предшественники — [EP-0054-US-0009-TK-0001-schema](../../EP-0054-US-0009-resume/EP-0054-US-0009-TK-0001-schema/EP-0054-US-0009-TK-0001-schema.md).

## Code context

Пути от корня DSS. Изменения ограничены 5 файлами вместе с тестами.

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Engine/SimulationEngine.cs` | `src/DeepSpaceSaga.Engine/SimulationEngine.cs:1234` · `CaptureSaveState` | Подключить обработку к указанной точке входа |
| `src/DeepSpaceSaga.Engine/SimulationEngine.FlightPlan.cs` | После `EP-0054-US-0007-TK-0002-commit` | Ограничить изменения задачей «Восстановить точный остаток этапа и ресурсов» |
| `src/DeepSpaceSaga.Engine/SimulationEngine.FlightSteps.cs` | После `EP-0054-US-0007-TK-0003-execute` | Ограничить изменения задачей «Восстановить точный остаток этапа и ресурсов» |
| `src/DeepSpaceSaga.Engine/Scenario/FlightContinuation.cs` | После `EP-0054-US-0009-TK-0001-schema` | Хранить и проверять продолжение |
| `tests/DeepSpaceSaga.Engine.Tests/Orbital/Ep0054Us0009Tk0002Tests.cs` | Новый тест | `RestoreMeetsCriterion`, `RestoreHandlesBoundary` |

## Public API after the change

No API change. Сохранить внешние сигнатуры и существующие значения по умолчанию.

## Implementation steps

1. Связать захват состояния и загрузку, проверить ссылки, монотонность времени, стоимость и границы сегментов.
2. Не сохранять временные предложения, пересоздать ревизию после загрузки.
3. Проверить восстановление при смене сферы.
4. Добавить оба именованных теста из таблицы и проверить AC-2 на контрольном входе.

## Out of scope

Версию нового формата резервировать по фактическому writer. Не менять исходные слоты при чтении. Не изменять другие слои, нормативные документы и не расширять список файлов без пересмотра карты.

## Invariants

Состояние меняет только Engine. Проверить повтор, отказ без частичного эффекта и одинаковый результат при эквивалентных входах. Основания — `DB/Documentation/00-Process/CLAUDE.md:9–20` и `DB/Documentation/01-Requirements/EngineRequirements.md:18–66`. F6, F8 в [grounding](../../Documentation.md).

## Tests

Будущие проверки в `tests/DeepSpaceSaga.Engine.Tests`. Имена методов фиксированы. В `RestoreMeetsCriterion` проверить основной результат AC-2, в `RestoreHandlesBoundary` — его граничный случай и сохранение инвариантов. При нескольких случаях использовать данные теста или проверки в том же классе. Полное имя класса — `DeepSpaceSaga.Engine.Tests.Orbital.Ep0054Us0009Tk0002Tests`. Выполнять в составе проверки истории.

```powershell
Set-Location 'D:/DeepSpaceSaga/DSS'
$run = 'D:/DeepSpaceSaga/artifacts/validation/ep-0054/us0009-tk0002-' + [guid]::NewGuid().ToString('N')
New-Item -ItemType Directory -Path $run -ErrorAction Stop | Out-Null
$env:DSS_VALIDATION_ROOT = $env:TEMP = $env:TMP = $run
$project = 'tests/DeepSpaceSaga.Engine.Tests'
dotnet build $project --artifacts-path "$run/build" -m:1 -nr:false
if ($LASTEXITCODE) { throw 'Build failed' }
dotnet format "$project/DeepSpaceSaga.Engine.Tests.csproj" --verify-no-changes --no-restore --include tests/DeepSpaceSaga.Engine.Tests/Orbital/Ep0054Us0009Tk0002Tests.cs
if ($LASTEXITCODE) { throw 'Test format failed' }
dotnet format 'src/DeepSpaceSaga.Engine/DeepSpaceSaga.Engine.csproj' --verify-no-changes --no-restore --include src/DeepSpaceSaga.Engine/SimulationEngine.cs src/DeepSpaceSaga.Engine/SimulationEngine.FlightPlan.cs src/DeepSpaceSaga.Engine/SimulationEngine.FlightSteps.cs src/DeepSpaceSaga.Engine/Scenario/FlightContinuation.cs
if ($LASTEXITCODE) { throw 'Source format failed' }
$filter = 'FullyQualifiedName=DeepSpaceSaga.Engine.Tests.Orbital.Ep0054Us0009Tk0002Tests.RestoreMeetsCriterion|FullyQualifiedName=DeepSpaceSaga.Engine.Tests.Orbital.Ep0054Us0009Tk0002Tests.RestoreHandlesBoundary'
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

Вход дают перечисленные предшественники и таблица контекста. Выход — восстановить точный остаток этапа и ресурсов. Точные границы и проверка заданы выше. Если исходная точка изменилась после среза, сверить её в Board до исполнения.
