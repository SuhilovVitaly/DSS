---
epic: EP-0054-orbital-navigation
story: EP-0054-US-0006-routes
ticket: EP-0054-US-0006-TK-0005-compare
title: "Открыть сравнение рейсов на карте"
stage: approved
approval_kind: workflow
layer: client
depends_on: [EP-0054-US-0006-TK-0004-quote]
files_touched: 5
serves: [AC-5]
created: 2026-12-14T15:01:29Z
revision: 1
---

# Открыть сравнение рейсов на карте

## Why

[US-0006 · Сравнить срочный, стандартный и экономичный курс](../EP-0054-US-0006-routes.md) · AC-5

Как капитан, я выбираю известную движущуюся цель и сравниваю достижимые варианты по сроку прибытия и цене манёвров. Для невозможного рейса вижу конкретную причину.

**Проверяемый результат** — При переключении строк меняются дуга и время встречи. При одном варианте показана одна строка, при отказе — причина. Просмотр не включает тягу.

## Decisions

D-1 · «Сделай эпик с сторисами и тикетами для внедрения предложенной тобой навигации» — поручение на планирование. Отдельных решений по этому тикету нет. Автоматическая готовность карты работ не утверждает родительскую историю.

## Assumptions

Время вылета и встречи имеет явную шкалу. По умолчанию расчёт на паузе, при движении — на будущий момент с проверкой актуальности. Если набор пуст, объяснить отказ, не обещать глобальный оптимум.

Предшественники — [EP-0054-US-0006-TK-0004-quote](../../EP-0054-US-0006-routes/EP-0054-US-0006-TK-0004-quote/EP-0054-US-0006-TK-0004-quote.md).

## Code context

Пути от корня DSS. Изменения ограничены 5 файлами вместе с тестами.

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Client/GameSessionHandle.cs` | `src/DeepSpaceSaga.Client/GameSessionHandle.cs:161` · `SubmitCommandAsync` | Передать запрос с identity по существующему каналу |
| `src/DeepSpaceSaga.Client/UI/Screens/GameSession/GameSessionScreen.MapView.cs` | `src/DeepSpaceSaga.Client/UI/Screens/GameSession/GameSessionScreen.MapView.cs:14` · `GameSessionScreen` | Связать ввод и слой карты с текущим снимком |
| `src/DeepSpaceSaga.Client/UI/Screens/GameSession/FlightPlanPanel.cs` | Новый файл | Отобразить данные и состояния действий |
| `src/DeepSpaceSaga.Client/UI/Screens/GameSession/NavigationTrajectoryProjector.cs` | `src/DeepSpaceSaga.Client/UI/Screens/GameSession/NavigationTrajectoryProjector.cs:16` · `internal sealed class NavigationTrajectoryProjector` | Спроецировать разрешённую геометрию |
| `tests/DeepSpaceSaga.Client.Tests/Orbital/Ep0054Us0006Tk0005Tests.cs` | Новый тест | `CompareMeetsCriterion`, `CompareHandlesBoundary` |

## Public API after the change

No API change. Сохранить внешние сигнатуры и существующие значения по умолчанию.

## Implementation steps

1. Из выбора объекта отправить запрос по сессии.
2. Показать локализованные сроки, кг, Δv, упреждение и торможение.
3. Отрисовать выбранный вариант и будущую позицию цели.
4. Отбросить запоздалый ответ на другую цель.
5. Добавить оба именованных теста из таблицы и проверить AC-5 на контрольном входе.

## Out of scope

Один участок вокруг общего центра. Сложные переходы добавляются отдельно. Дубликаты вариантов можно объединять. Не изменять другие слои, нормативные документы и не расширять список файлов без пересмотра карты.

## Invariants

Читать только доступный снимок и ответы сессии. Проверить устаревший ответ, сброс при смене мира и доступность ввода без запуска игры. Основания — `DB/Documentation/00-Process/CLAUDE.md:9–20` и `DB/Documentation/01-Requirements/EngineRequirements.md:18–66`. F1, F2, F6 в [grounding](../../Documentation.md).

## Tests

Будущие проверки в `tests/DeepSpaceSaga.Client.Tests`. Имена методов фиксированы. В `CompareMeetsCriterion` проверить основной результат AC-5, в `CompareHandlesBoundary` — его граничный случай и сохранение инвариантов. При нескольких случаях использовать данные теста или проверки в том же классе. Полное имя класса — `DeepSpaceSaga.Client.Tests.Orbital.Ep0054Us0006Tk0005Tests`. Выполнять в составе проверки истории.

```powershell
Set-Location 'D:/DeepSpaceSaga/DSS'
$run = 'D:/DeepSpaceSaga/artifacts/validation/ep-0054/us0006-tk0005-' + [guid]::NewGuid().ToString('N')
New-Item -ItemType Directory -Path $run -ErrorAction Stop | Out-Null
$env:DSS_VALIDATION_ROOT = $env:TEMP = $env:TMP = $run
$project = 'tests/DeepSpaceSaga.Client.Tests'
dotnet build $project --artifacts-path "$run/build" -m:1 -nr:false
if ($LASTEXITCODE) { throw 'Build failed' }
dotnet format "$project/DeepSpaceSaga.Client.Tests.csproj" --verify-no-changes --no-restore --include tests/DeepSpaceSaga.Client.Tests/Orbital/Ep0054Us0006Tk0005Tests.cs
if ($LASTEXITCODE) { throw 'Test format failed' }
dotnet format 'src/DeepSpaceSaga.Client/DeepSpaceSaga.Client.csproj' --verify-no-changes --no-restore --include src/DeepSpaceSaga.Client/GameSessionHandle.cs src/DeepSpaceSaga.Client/UI/Screens/GameSession/GameSessionScreen.MapView.cs src/DeepSpaceSaga.Client/UI/Screens/GameSession/FlightPlanPanel.cs src/DeepSpaceSaga.Client/UI/Screens/GameSession/NavigationTrajectoryProjector.cs
if ($LASTEXITCODE) { throw 'Source format failed' }
$filter = 'FullyQualifiedName=DeepSpaceSaga.Client.Tests.Orbital.Ep0054Us0006Tk0005Tests.CompareMeetsCriterion|FullyQualifiedName=DeepSpaceSaga.Client.Tests.Orbital.Ep0054Us0006Tk0005Tests.CompareHandlesBoundary'
$p = Start-Process dotnet -WindowStyle Hidden -PassThru -ArgumentList @('test',$project,'--artifacts-path',"$run/build",'--no-build','--no-restore','--filter',$filter,'--results-directory',$run,'--logger','trx;LogFileName=focused.trx') -RedirectStandardOutput "$run/test.log" -RedirectStandardError "$run/test.err"
if (-not $p.WaitForExit(300000)) { $p.Kill($true); throw 'Timeout 300000 ms' }
if ($p.ExitCode -ne 0) { throw 'Tests failed' }
[xml]$trx = Get-Content -Raw "$run/focused.trx"
if ([int]$trx.TestRun.ResultSummary.Counters.passed -lt 2) { throw 'Missing named tests' }
```

## Definition of Done

- В разрешённых файлах выполнены все шаги, соблюдены границы API, слоя и инварианты.
- AC-5 подтверждён обеими именованными проверками. Итог сверяется с разделом Why.
- Сборка и проверка формата проходят. Исходный сбой записывается отдельно, без фиктивного зачёта.
- Указаны фактический diff и путь к сохранённым доказательствам. Удалены временные результаты. Скрытых решений и незаявленной работы нет.

## Self-containment check

Вход дают перечисленные предшественники и таблица контекста. Выход — открыть сравнение рейсов на карте. Точные границы и проверка заданы выше. Если исходная точка изменилась после среза, сверить её в Board до исполнения.
