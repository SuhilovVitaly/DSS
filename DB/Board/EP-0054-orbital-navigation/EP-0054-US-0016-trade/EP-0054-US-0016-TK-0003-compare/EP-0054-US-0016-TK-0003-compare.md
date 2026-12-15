---
epic: EP-0054-orbital-navigation
story: EP-0054-US-0016-trade
ticket: EP-0054-US-0016-TK-0003-compare
title: "Сопоставить прибыль и срок на торговом экране"
stage: approved
approval_kind: workflow
layer: client
depends_on: [EP-0054-US-0016-TK-0002-voyage]
files_touched: 5
serves: [AC-3]
created: 2026-12-14T15:01:29Z
revision: 1
---

# Сопоставить прибыль и срок на торговом экране

## Why

[US-0016 · Выбирать торговые рейсы с учётом движения районов](../EP-0054-US-0016-trade.md) · AC-3

Как торговец, я сравниваю доступность межстанционных рейсов сегодня и через месяц. Новый расчёт отражает вылет и груз, а уже принятый договор сохраняет условия.

**Проверяемый результат** — Изменение даты меняет оценку рейса, но не выдаёт удалённую котировку. Передача цели на карту сохраняет ID станции.

## Decisions

D-1 · «Сделай эпик с сторисами и тикетами для внедрения предложенной тобой навигации» — поручение на планирование. Отдельных решений по этому тикету нет. Автоматическая готовность карты работ не утверждает родительскую историю.

## Assumptions

Новый профиль меняет прогноз достижимости и расход рейса. Публикация предложений, цены, проводки и штрафы продолжают исполняться в единственной экономике Engine.

Предшественники — [EP-0054-US-0016-TK-0002-voyage](../../EP-0054-US-0016-trade/EP-0054-US-0016-TK-0002-voyage/EP-0054-US-0016-TK-0002-voyage.md).

## Code context

Пути от корня DSS. Изменения ограничены 5 файлами вместе с тестами.

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Client/UI/Screens/Trade/TradeModel.cs` | `src/DeepSpaceSaga.Client/UI/Screens/Trade/TradeModel.cs:5` · `internal enum TradeMode { Buy, Sell, Refuel }` | Сопоставить прибыль и срок на торговом экране |
| `src/DeepSpaceSaga.Client/UI/Screens/Trade/TradeScreen.Render.cs` | `src/DeepSpaceSaga.Client/UI/Screens/Trade/TradeScreen.Render.cs:10` · `R(…)` | Ограничить изменения задачей «Сопоставить прибыль и срок на торговом экране» |
| `src/DeepSpaceSaga.Client/UI/StationTradeNavigation.cs` | `src/DeepSpaceSaga.Client/UI/StationTradeNavigation.cs:8` · `internal sealed class StationTradeNavigation(…)` | Ограничить изменения задачей «Сопоставить прибыль и срок на торговом экране» |
| `src/DeepSpaceSaga.Client/UI/Screens/GameSession/FlightPlanPanel.cs` | После `EP-0054-US-0006-TK-0005-compare` | Отобразить данные и состояния действий |
| `tests/DeepSpaceSaga.Client.Tests/Orbital/Ep0054Us0016Tk0003Tests.cs` | Новый тест | `CompareMeetsCriterion`, `CompareHandlesBoundary` |

## Public API after the change

No API change. Сохранить внешние сигнатуры и существующие значения по умолчанию.

## Implementation steps

1. Связать выбранное направление с общим предложением навигации.
2. Показать эпоху оценки, расход, дату прибытия и источник последней цены.
3. Различать прогноз и текущую доступную сделку.
4. Добавить оба именованных теста из таблицы и проверить AC-3 на контрольном входе.

## Out of scope

Прогноз доступности в пределах горизонта поиска. Экономика производства и формула рыночной цены остаются общими. Не изменять другие слои, нормативные документы и не расширять список файлов без пересмотра карты.

## Invariants

Читать только доступный снимок и ответы сессии. Проверить устаревший ответ, сброс при смене мира и доступность ввода без запуска игры. Основания — `DB/Documentation/00-Process/CLAUDE.md:9–20` и `DB/Documentation/01-Requirements/EngineRequirements.md:18–66`. F3, F6 в [grounding](../../Documentation.md).

## Tests

Будущие проверки в `tests/DeepSpaceSaga.Client.Tests`. Имена методов фиксированы. В `CompareMeetsCriterion` проверить основной результат AC-3, в `CompareHandlesBoundary` — его граничный случай и сохранение инвариантов. При нескольких случаях использовать данные теста или проверки в том же классе. Полное имя класса — `DeepSpaceSaga.Client.Tests.Orbital.Ep0054Us0016Tk0003Tests`. Выполнять в составе проверки истории.

```powershell
Set-Location 'D:/DeepSpaceSaga/DSS'
$run = 'D:/DeepSpaceSaga/artifacts/validation/ep-0054/us0016-tk0003-' + [guid]::NewGuid().ToString('N')
New-Item -ItemType Directory -Path $run -ErrorAction Stop | Out-Null
$env:DSS_VALIDATION_ROOT = $env:TEMP = $env:TMP = $run
$project = 'tests/DeepSpaceSaga.Client.Tests'
dotnet build $project --artifacts-path "$run/build" -m:1 -nr:false
if ($LASTEXITCODE) { throw 'Build failed' }
dotnet format "$project/DeepSpaceSaga.Client.Tests.csproj" --verify-no-changes --no-restore --include tests/DeepSpaceSaga.Client.Tests/Orbital/Ep0054Us0016Tk0003Tests.cs
if ($LASTEXITCODE) { throw 'Test format failed' }
dotnet format 'src/DeepSpaceSaga.Client/DeepSpaceSaga.Client.csproj' --verify-no-changes --no-restore --include src/DeepSpaceSaga.Client/UI/Screens/Trade/TradeModel.cs src/DeepSpaceSaga.Client/UI/Screens/Trade/TradeScreen.Render.cs src/DeepSpaceSaga.Client/UI/StationTradeNavigation.cs src/DeepSpaceSaga.Client/UI/Screens/GameSession/FlightPlanPanel.cs
if ($LASTEXITCODE) { throw 'Source format failed' }
$filter = 'FullyQualifiedName=DeepSpaceSaga.Client.Tests.Orbital.Ep0054Us0016Tk0003Tests.CompareMeetsCriterion|FullyQualifiedName=DeepSpaceSaga.Client.Tests.Orbital.Ep0054Us0016Tk0003Tests.CompareHandlesBoundary'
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

Вход дают перечисленные предшественники и таблица контекста. Выход — сопоставить прибыль и срок на торговом экране. Точные границы и проверка заданы выше. Если исходная точка изменилась после среза, сверить её в Board до исполнения.
