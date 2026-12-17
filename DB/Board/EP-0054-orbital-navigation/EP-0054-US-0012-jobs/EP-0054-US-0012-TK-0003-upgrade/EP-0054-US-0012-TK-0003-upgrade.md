---
epic: EP-0054-orbital-navigation
story: EP-0054-US-0012-jobs
ticket: EP-0054-US-0012-TK-0003-upgrade
title: "Сохранить возможность возвращения после обмена шаттла"
stage: approved
approval_kind: workflow
layer: engine
depends_on: [EP-0054-US-0012-TK-0002-handoff]
files_touched: 5
serves: [AC-3]
created: 2026-12-14T15:01:29Z
revision: 1
---

# Сохранить возможность возвращения после обмена шаттла

## Why

[US-0012 · Доставить пассажира и груз и вернуться к маяку 17б](../EP-0054-US-0012-jobs.md) · AC-3

Как капитан, я совмещаю два заказа на Пирс 7, получаю оплату, меняю шаттл и возвращаюсь со сканером к маяку. Навигация ведёт к объекту даже после смены эпохи.

**Проверяемый результат** — Два заказа, обмен, заправка, установка сканера и возвращение завершаются без телепорта и обязательного боя. Старое предложение шаттла отклонено.

## Decisions

D-1 · «Сделай эпик с сторисами и тикетами для внедрения предложенной тобой навигации» — поручение на планирование. Отдельных решений по этому тикету нет. Автоматическая готовность карты работ не утверждает родительскую историю.

## Assumptions

Цель выбирается по ID. Для контакта учитывать обе движущиеся стороны, для выплаты, передачи и скана — отдельное действие и повторяемость команды без новых эффектов.

Предшественники — [EP-0054-US-0012-TK-0002-handoff](../../EP-0054-US-0012-jobs/EP-0054-US-0012-TK-0002-handoff/EP-0054-US-0012-TK-0002-handoff.md).

## Code context

Пути от корня DSS. Изменения ограничены 5 файлами вместе с тестами.

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Engine/SimulationEngine.AuroraShop.cs` | `src/DeepSpaceSaga.Engine/SimulationEngine.AuroraShop.cs:14` · `PlatformReady(…)` | Сохранить возможность возвращения после обмена шаттла |
| `src/DeepSpaceSaga.Engine/SimulationEngine.DriveBudget.cs` | После `EP-0054-US-0005-TK-0003-mass` | Ограничить изменения задачей «Сохранить возможность возвращения после обмена шаттла» |
| `src/DeepSpaceSaga.Engine/SimulationEngine.FlightOffers.cs` | После `EP-0054-US-0006-TK-0004-quote` | Ограничить изменения задачей «Сохранить возможность возвращения после обмена шаттла» |
| `src/DeepSpaceSaga.Engine/ScenarioPointChapter.cs` | `src/DeepSpaceSaga.Engine/ScenarioPointChapter.cs:10` · `ReachedChapterPoint(…)` | Ограничить изменения задачей «Сохранить возможность возвращения после обмена шаттла» |
| `tests/DeepSpaceSaga.Engine.Tests/Orbital/Ep0054Us0012Tk0003Tests.cs` | Новый тест | `UpgradeMeetsCriterion`, `UpgradeHandlesBoundary` |

## Public API after the change

No API change. Сохранить внешние сигнатуры и существующие значения по умолчанию.

## Implementation steps

1. После покупки перенести позу причала, заново собрать массу и характеристики тяги, сбросить предложения старого корабля.
2. Актуализировать штатный путь контрольных точек главы до маяка через команды.
3. Добавить оба именованных теста из таблицы и проверить AC-3 на контрольном входе.

## Out of scope

Передача и скан требуют отдельных действий. Сроки принятых договоров не пересчитываются. Не изменять другие слои, нормативные документы и не расширять список файлов без пересмотра карты.

## Invariants

Состояние меняет только Engine. Проверить повтор, отказ без частичного эффекта и одинаковый результат при эквивалентных входах. Основания — `DB/Documentation/00-Process/CLAUDE.md:9–20` и `DB/Documentation/01-Requirements/EngineRequirements.md:18–66`. F4, F5, F6 в [grounding](../../Documentation.md).

## Tests

Будущие проверки в `tests/DeepSpaceSaga.Engine.Tests`. Имена методов фиксированы. В `UpgradeMeetsCriterion` проверить основной результат AC-3, в `UpgradeHandlesBoundary` — его граничный случай и сохранение инвариантов. При нескольких случаях использовать данные теста или проверки в том же классе. Полное имя класса — `DeepSpaceSaga.Engine.Tests.Orbital.Ep0054Us0012Tk0003Tests`. Выполнять в составе проверки истории.

```powershell
Set-Location 'D:/DeepSpaceSaga/DSS'
$run = 'D:/DeepSpaceSaga/artifacts/validation/ep-0054/us0012-tk0003-' + [guid]::NewGuid().ToString('N')
New-Item -ItemType Directory -Path $run -ErrorAction Stop | Out-Null
$env:DSS_VALIDATION_ROOT = $env:TEMP = $env:TMP = $run
$project = 'tests/DeepSpaceSaga.Engine.Tests'
dotnet build $project --artifacts-path "$run/build" -m:1 -nr:false
if ($LASTEXITCODE) { throw 'Build failed' }
dotnet format "$project/DeepSpaceSaga.Engine.Tests.csproj" --verify-no-changes --no-restore --include tests/DeepSpaceSaga.Engine.Tests/Orbital/Ep0054Us0012Tk0003Tests.cs
if ($LASTEXITCODE) { throw 'Test format failed' }
dotnet format 'src/DeepSpaceSaga.Engine/DeepSpaceSaga.Engine.csproj' --verify-no-changes --no-restore --include src/DeepSpaceSaga.Engine/SimulationEngine.AuroraShop.cs src/DeepSpaceSaga.Engine/SimulationEngine.DriveBudget.cs src/DeepSpaceSaga.Engine/SimulationEngine.FlightOffers.cs src/DeepSpaceSaga.Engine/ScenarioPointChapter.cs
if ($LASTEXITCODE) { throw 'Source format failed' }
$filter = 'FullyQualifiedName=DeepSpaceSaga.Engine.Tests.Orbital.Ep0054Us0012Tk0003Tests.UpgradeMeetsCriterion|FullyQualifiedName=DeepSpaceSaga.Engine.Tests.Orbital.Ep0054Us0012Tk0003Tests.UpgradeHandlesBoundary'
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

Вход дают перечисленные предшественники и таблица контекста. Выход — сохранить возможность возвращения после обмена шаттла. Точные границы и проверка заданы выше. Если исходная точка изменилась после среза, сверить её в Board до исполнения.
