---
epic: EP-0054-orbital-navigation
story: EP-0054-US-0010-budget
ticket: EP-0054-US-0010-TK-0004-reserve
title: "Показать риск опоздания и нехватки резерва"
stage: approved
approval_kind: workflow
layer: client
depends_on: [EP-0054-US-0010-TK-0003-ledger]
files_touched: 4
serves: [AC-4]
created: 2026-12-14T15:01:29Z
revision: 1
---

# Показать риск опоздания и нехватки резерва

## Why

[US-0010 · Понять, хватит ли топлива и пайков на возвращение](../EP-0054-US-0010-budget.md) · AC-4

Как торговец, я проверяю срок договора, расход с учётом груза и запас на обратный путь до подтверждения вылета. Я вижу разницу между прогнозом прибыли и уже проведёнными операциями.

**Проверяемый результат** — На одинаковой дальности видны разные сроки и остатки у двух траекторий. При неизвестной себестоимости прибыль не подменяется нулём, недостижимый вылет не подтверждается.

## Decisions

D-1 · «Сделай эпик с сторисами и тикетами для внедрения предложенной тобой навигации» — поручение на планирование. Отдельных решений по этому тикету нет. Автоматическая готовность карты работ не утверждает родительскую историю.

## Assumptions

Торможение уже входит в стоимость пути туда. Не складывать его повторно. Если обратная дата не указана, оценивать вылет сразу после передачи и явно подписывать это условие.

Предшественники — [EP-0054-US-0010-TK-0003-ledger](../../EP-0054-US-0010-budget/EP-0054-US-0010-TK-0003-ledger/EP-0054-US-0010-TK-0003-ledger.md).

## Code context

Пути от корня DSS. Изменения ограничены 4 файлами вместе с тестами.

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Client/UI/Screens/GameSession/FlightPlanPanel.cs` | После `EP-0054-US-0006-TK-0005-compare` | Отобразить данные и состояния действий |
| `src/DeepSpaceSaga.Client/UI/Demo/StationJobsPresentation.cs` | `src/DeepSpaceSaga.Client/UI/Demo/StationJobsPresentation.cs:8` · `public sealed record StationJobOfferRow(…)` | Ограничить изменения задачей «Показать риск опоздания и нехватки резерва» |
| `src/DeepSpaceSaga.Client/UI/Demo/VoyageProfitPresentation.cs` | `src/DeepSpaceSaga.Client/UI/Demo/VoyageProfitPresentation.cs:8` · `Text(…)` | Ограничить изменения задачей «Показать риск опоздания и нехватки резерва» |
| `tests/DeepSpaceSaga.Client.Tests/Orbital/Ep0054Us0010Tk0004Tests.cs` | Новый тест | `ReserveMeetsCriterion`, `ReserveHandlesBoundary` |

## Public API after the change

No API change. Сохранить внешние сигнатуры и существующие значения по умолчанию.

## Implementation steps

1. Вывести рядом с вариантом время до срока, кг туда и обратно, пайки и ожидаемые затраты.
2. Разделить недоступный вылет, предупреждение об обратном пути и неизвестные данные.
3. Нужен явный выбор при риске остаться без возврата.
4. Добавить оба именованных теста из таблицы и проверить AC-4 на контрольном входе.

## Out of scope

Обратный рейс — прогноз на эпоху прибытия. Он не бронирует чужие товары и не обещает будущую цену рынка. Не изменять другие слои, нормативные документы и не расширять список файлов без пересмотра карты.

## Invariants

Читать только доступный снимок и ответы сессии. Проверить устаревший ответ, сброс при смене мира и доступность ввода без запуска игры. Основания — `DB/Documentation/00-Process/CLAUDE.md:9–20` и `DB/Documentation/01-Requirements/EngineRequirements.md:18–66`. F5, F6 в [grounding](../../Documentation.md).

## Tests

Будущие проверки в `tests/DeepSpaceSaga.Client.Tests`. Имена методов фиксированы. В `ReserveMeetsCriterion` проверить основной результат AC-4, в `ReserveHandlesBoundary` — его граничный случай и сохранение инвариантов. При нескольких случаях использовать данные теста или проверки в том же классе. Полное имя класса — `DeepSpaceSaga.Client.Tests.Orbital.Ep0054Us0010Tk0004Tests`. Выполнять в составе проверки истории.

```powershell
Set-Location 'D:/DeepSpaceSaga/DSS'
$run = 'D:/DeepSpaceSaga/artifacts/validation/ep-0054/us0010-tk0004-' + [guid]::NewGuid().ToString('N')
New-Item -ItemType Directory -Path $run -ErrorAction Stop | Out-Null
$env:DSS_VALIDATION_ROOT = $env:TEMP = $env:TMP = $run
$project = 'tests/DeepSpaceSaga.Client.Tests'
dotnet build $project --artifacts-path "$run/build" -m:1 -nr:false
if ($LASTEXITCODE) { throw 'Build failed' }
dotnet format "$project/DeepSpaceSaga.Client.Tests.csproj" --verify-no-changes --no-restore --include tests/DeepSpaceSaga.Client.Tests/Orbital/Ep0054Us0010Tk0004Tests.cs
if ($LASTEXITCODE) { throw 'Test format failed' }
dotnet format 'src/DeepSpaceSaga.Client/DeepSpaceSaga.Client.csproj' --verify-no-changes --no-restore --include src/DeepSpaceSaga.Client/UI/Screens/GameSession/FlightPlanPanel.cs src/DeepSpaceSaga.Client/UI/Demo/StationJobsPresentation.cs src/DeepSpaceSaga.Client/UI/Demo/VoyageProfitPresentation.cs
if ($LASTEXITCODE) { throw 'Source format failed' }
$filter = 'FullyQualifiedName=DeepSpaceSaga.Client.Tests.Orbital.Ep0054Us0010Tk0004Tests.ReserveMeetsCriterion|FullyQualifiedName=DeepSpaceSaga.Client.Tests.Orbital.Ep0054Us0010Tk0004Tests.ReserveHandlesBoundary'
$p = Start-Process dotnet -WindowStyle Hidden -PassThru -ArgumentList @('test',$project,'--artifacts-path',"$run/build",'--no-build','--no-restore','--filter',$filter,'--results-directory',$run,'--logger','trx;LogFileName=focused.trx') -RedirectStandardOutput "$run/test.log" -RedirectStandardError "$run/test.err"
if (-not $p.WaitForExit(300000)) { $p.Kill($true); throw 'Timeout 300000 ms' }
if ($p.ExitCode -ne 0) { throw 'Tests failed' }
[xml]$trx = Get-Content -Raw "$run/focused.trx"
if ([int]$trx.TestRun.ResultSummary.Counters.passed -lt 2) { throw 'Missing named tests' }
```

## Definition of Done

- В разрешённых файлах выполнены все шаги, соблюдены границы API, слоя и инварианты.
- AC-4 подтверждён обеими именованными проверками. Итог сверяется с разделом Why.
- Сборка и проверка формата проходят. Исходный сбой записывается отдельно, без фиктивного зачёта.
- Указаны фактический diff и путь к сохранённым доказательствам. Удалены временные результаты. Скрытых решений и незаявленной работы нет.

## Self-containment check

Вход дают перечисленные предшественники и таблица контекста. Выход — показать риск опоздания и нехватки резерва. Точные границы и проверка заданы выше. Если исходная точка изменилась после среза, сверить её в Board до исполнения.
