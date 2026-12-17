---
epic: EP-0054-orbital-navigation
story: EP-0054-US-0012-jobs
ticket: EP-0054-US-0012-TK-0002-handoff
title: "Зафиксировать реальное прибытие и передачу"
stage: approved
approval_kind: workflow
layer: engine
depends_on: [EP-0054-US-0012-TK-0001-sites]
files_touched: 5
serves: [AC-2]
created: 2026-12-14T15:01:29Z
revision: 1
---

# Зафиксировать реальное прибытие и передачу

## Why

[US-0012 · Доставить пассажира и груз и вернуться к маяку 17б](../EP-0054-US-0012-jobs.md) · AC-2

Как капитан, я совмещаю два заказа на Пирс 7, получаю оплату, меняю шаттл и возвращаюсь со сканером к маяку. Навигация ведёт к объекту даже после смены эпохи.

**Проверяемый результат** — Пирс 7 принимает обе передачи внутри 5 км при сроке 48 ч, повтор не платит. В старых координатах вне зоны передачи нет. Скан в 10 км открывает обломки один раз.

## Decisions

D-1 · «Сделай эпик с сторисами и тикетами для внедрения предложенной тобой навигации» — поручение на планирование. Отдельных решений по этому тикету нет. Автоматическая готовность карты работ не утверждает родительскую историю.

## Assumptions

Цель выбирается по ID. Для контакта учитывать обе движущиеся стороны, для выплаты, передачи и скана — отдельное действие и повторяемость команды без новых эффектов.

Предшественники — [EP-0054-US-0012-TK-0001-sites](../../EP-0054-US-0012-jobs/EP-0054-US-0012-TK-0001-sites/EP-0054-US-0012-TK-0001-sites.md).

## Code context

Пути от корня DSS. Изменения ограничены 5 файлами вместе с тестами.

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Engine/SimulationEngine.AuroraDelivery.cs` | `src/DeepSpaceSaga.Engine/SimulationEngine.AuroraDelivery.cs:9` · `UpdateLedger(…)` | Зафиксировать реальное прибытие и передачу |
| `src/DeepSpaceSaga.Engine/SimulationEngine.AuroraOrders.cs` | `src/DeepSpaceSaga.Engine/SimulationEngine.AuroraOrders.cs:13` · `ChapterBoard(…)` | Ограничить изменения задачей «Зафиксировать реальное прибытие и передачу» |
| `src/DeepSpaceSaga.Engine/SimulationEngine.WreckScan.cs` | `src/DeepSpaceSaga.Engine/SimulationEngine.WreckScan.cs:12` · `ProjectWreckScan(…)` | Ограничить изменения задачей «Зафиксировать реальное прибытие и передачу» |
| `src/DeepSpaceSaga.Engine/SimulationEngine.AuroraBase.cs` | `src/DeepSpaceSaga.Engine/SimulationEngine.AuroraBase.cs:11` · `ChapterWingReady(…)` | Ограничить изменения задачей «Зафиксировать реальное прибытие и передачу» |
| `tests/DeepSpaceSaga.Engine.Tests/Orbital/Ep0054Us0012Tk0002Tests.cs` | Новый тест | `HandoffMeetsCriterion`, `HandoffHandlesBoundary` |

## Public API after the change

No API change. Сохранить внешние сигнатуры и существующие значения по умолчанию.

## Implementation steps

1. Искать первое вхождение в движущийся радиус на непрерывной дуге, включая касание.
2. Использовать время контакта для срока и положение при явной передаче.
3. Отделить радиус скана и проверку установленного модуля.
4. Добавить оба именованных теста из таблицы и проверить AC-2 на контрольном входе.

## Out of scope

Передача и скан требуют отдельных действий. Сроки принятых договоров не пересчитываются. Не изменять другие слои, нормативные документы и не расширять список файлов без пересмотра карты.

## Invariants

Состояние меняет только Engine. Проверить повтор, отказ без частичного эффекта и одинаковый результат при эквивалентных входах. Основания — `DB/Documentation/00-Process/CLAUDE.md:9–20` и `DB/Documentation/01-Requirements/EngineRequirements.md:18–66`. F4, F5, F6 в [grounding](../../Documentation.md).

## Tests

Будущие проверки в `tests/DeepSpaceSaga.Engine.Tests`. Имена методов фиксированы. В `HandoffMeetsCriterion` проверить основной результат AC-2, в `HandoffHandlesBoundary` — его граничный случай и сохранение инвариантов. При нескольких случаях использовать данные теста или проверки в том же классе. Полное имя класса — `DeepSpaceSaga.Engine.Tests.Orbital.Ep0054Us0012Tk0002Tests`. Выполнять в составе проверки истории.

```powershell
Set-Location 'D:/DeepSpaceSaga/DSS'
$run = 'D:/DeepSpaceSaga/artifacts/validation/ep-0054/us0012-tk0002-' + [guid]::NewGuid().ToString('N')
New-Item -ItemType Directory -Path $run -ErrorAction Stop | Out-Null
$env:DSS_VALIDATION_ROOT = $env:TEMP = $env:TMP = $run
$project = 'tests/DeepSpaceSaga.Engine.Tests'
dotnet build $project --artifacts-path "$run/build" -m:1 -nr:false
if ($LASTEXITCODE) { throw 'Build failed' }
dotnet format "$project/DeepSpaceSaga.Engine.Tests.csproj" --verify-no-changes --no-restore --include tests/DeepSpaceSaga.Engine.Tests/Orbital/Ep0054Us0012Tk0002Tests.cs
if ($LASTEXITCODE) { throw 'Test format failed' }
dotnet format 'src/DeepSpaceSaga.Engine/DeepSpaceSaga.Engine.csproj' --verify-no-changes --no-restore --include src/DeepSpaceSaga.Engine/SimulationEngine.AuroraDelivery.cs src/DeepSpaceSaga.Engine/SimulationEngine.AuroraOrders.cs src/DeepSpaceSaga.Engine/SimulationEngine.WreckScan.cs src/DeepSpaceSaga.Engine/SimulationEngine.AuroraBase.cs
if ($LASTEXITCODE) { throw 'Source format failed' }
$filter = 'FullyQualifiedName=DeepSpaceSaga.Engine.Tests.Orbital.Ep0054Us0012Tk0002Tests.HandoffMeetsCriterion|FullyQualifiedName=DeepSpaceSaga.Engine.Tests.Orbital.Ep0054Us0012Tk0002Tests.HandoffHandlesBoundary'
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

Вход дают перечисленные предшественники и таблица контекста. Выход — зафиксировать реальное прибытие и передачу. Точные границы и проверка заданы выше. Если исходная точка изменилась после среза, сверить её в Board до исполнения.
