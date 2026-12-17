---
epic: EP-0054-orbital-navigation
story: EP-0054-US-0007-pilot
ticket: EP-0054-US-0007-TK-0003-execute
title: "Исполнить последовательность до выравнивания скоростей"
stage: approved
approval_kind: workflow
layer: engine
depends_on: [EP-0054-US-0007-TK-0002-commit]
files_touched: 5
serves: [AC-3]
created: 2026-12-14T15:01:29Z
revision: 1
---

# Исполнить последовательность до выравнивания скоростей

## Why

[US-0007 · Доверить автопилоту встречу и торможение](../EP-0054-US-0007-pilot.md) · AC-3

Как капитан, я подтверждаю один курс и передаю компьютеру разгон, поворот, коррекцию и синхронизацию. Прибыв, я самостоятельно запрашиваю стыковку.

**Проверяемый результат** — На контрольной станции ошибка до 1 км и относительная скорость до 1 м/с либо действующие более строгие пределы. Пролёт без синхронизации не завершает план. Dock не отправлен.

## Decisions

D-1 · «Сделай эпик с сторисами и тикетами для внедрения предложенной тобой навигации» — поручение на планирование. Отдельных решений по этому тикету нет. Автоматическая готовность карты работ не утверждает родительскую историю.

## Assumptions

На каждом этапе проверять план, актуальную массу и доступ к цели. Любое незапланированное списание или утрата резерва торможения требуют остановки до следующего импульса.

Предшественники — [EP-0054-US-0007-TK-0002-commit](../../EP-0054-US-0007-pilot/EP-0054-US-0007-TK-0002-commit/EP-0054-US-0007-TK-0002-commit.md).

## Code context

Пути от корня DSS. Изменения ограничены 5 файлами вместе с тестами.

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Engine/SimulationEngine.FlightPlan.cs` | После `EP-0054-US-0007-TK-0002-commit` | Исполнить последовательность до выравнивания скоростей |
| `src/DeepSpaceSaga.Engine/SimulationEngine.EconomyTime.cs` | `src/DeepSpaceSaga.Engine/SimulationEngine.EconomyTime.cs:13` · `AdvanceWorldCore(…)` | Ограничить изменения задачей «Исполнить последовательность до выравнивания скоростей» |
| `src/DeepSpaceSaga.Engine/SimulationEngine.OrbitalCoast.cs` | После `EP-0054-US-0004-TK-0004-depart` | Ограничить изменения задачей «Исполнить последовательность до выравнивания скоростей» |
| `src/DeepSpaceSaga.Engine/SimulationEngine.FlightSteps.cs` | Новый файл | Ограничить изменения задачей «Исполнить последовательность до выравнивания скоростей» |
| `tests/DeepSpaceSaga.Engine.Tests/Orbital/Ep0054Us0007Tk0003Tests.cs` | Новый тест | `ExecuteMeetsCriterion`, `ExecuteHandlesBoundary` |

## Public API after the change

No API change. Сохранить внешние сигнатуры и существующие значения по умолчанию.

## Implementation steps

1. Разрезать шаг в моменты начала и конца тяги, поворота и коррекции.
2. Перед торможением пересчитать невязку.
3. Допускать только коррекцию внутри согласованного бюджета.
4. При превышении остановиться для пересчёта.
5. Добавить оба именованных теста из таблицы и проверить AC-3 на контрольном входе.

## Out of scope

Прибытие, выдача разрешения и стыковка остаются тремя событиями. Не изменять другие слои, нормативные документы и не расширять список файлов без пересмотра карты.

## Invariants

Состояние меняет только Engine. Проверить повтор, отказ без частичного эффекта и одинаковый результат при эквивалентных входах. Основания — `DB/Documentation/00-Process/CLAUDE.md:9–20` и `DB/Documentation/01-Requirements/EngineRequirements.md:18–66`. F1, F2, F8 в [grounding](../../Documentation.md).

## Tests

Будущие проверки в `tests/DeepSpaceSaga.Engine.Tests`. Имена методов фиксированы. В `ExecuteMeetsCriterion` проверить основной результат AC-3, в `ExecuteHandlesBoundary` — его граничный случай и сохранение инвариантов. При нескольких случаях использовать данные теста или проверки в том же классе. Полное имя класса — `DeepSpaceSaga.Engine.Tests.Orbital.Ep0054Us0007Tk0003Tests`. Выполнять в составе проверки истории.

```powershell
Set-Location 'D:/DeepSpaceSaga/DSS'
$run = 'D:/DeepSpaceSaga/artifacts/validation/ep-0054/us0007-tk0003-' + [guid]::NewGuid().ToString('N')
New-Item -ItemType Directory -Path $run -ErrorAction Stop | Out-Null
$env:DSS_VALIDATION_ROOT = $env:TEMP = $env:TMP = $run
$project = 'tests/DeepSpaceSaga.Engine.Tests'
dotnet build $project --artifacts-path "$run/build" -m:1 -nr:false
if ($LASTEXITCODE) { throw 'Build failed' }
dotnet format "$project/DeepSpaceSaga.Engine.Tests.csproj" --verify-no-changes --no-restore --include tests/DeepSpaceSaga.Engine.Tests/Orbital/Ep0054Us0007Tk0003Tests.cs
if ($LASTEXITCODE) { throw 'Test format failed' }
dotnet format 'src/DeepSpaceSaga.Engine/DeepSpaceSaga.Engine.csproj' --verify-no-changes --no-restore --include src/DeepSpaceSaga.Engine/SimulationEngine.FlightPlan.cs src/DeepSpaceSaga.Engine/SimulationEngine.EconomyTime.cs src/DeepSpaceSaga.Engine/SimulationEngine.OrbitalCoast.cs src/DeepSpaceSaga.Engine/SimulationEngine.FlightSteps.cs
if ($LASTEXITCODE) { throw 'Source format failed' }
$filter = 'FullyQualifiedName=DeepSpaceSaga.Engine.Tests.Orbital.Ep0054Us0007Tk0003Tests.ExecuteMeetsCriterion|FullyQualifiedName=DeepSpaceSaga.Engine.Tests.Orbital.Ep0054Us0007Tk0003Tests.ExecuteHandlesBoundary'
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

Вход дают перечисленные предшественники и таблица контекста. Выход — исполнить последовательность до выравнивания скоростей. Точные границы и проверка заданы выше. Если исходная точка изменилась после среза, сверить её в Board до исполнения.
