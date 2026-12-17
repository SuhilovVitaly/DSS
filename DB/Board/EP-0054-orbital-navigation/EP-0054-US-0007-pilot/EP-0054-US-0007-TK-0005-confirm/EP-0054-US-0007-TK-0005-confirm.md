---
epic: EP-0054-orbital-navigation
story: EP-0054-US-0007-pilot
ticket: EP-0054-US-0007-TK-0005-confirm
title: "Подтвердить курс и запросить стыковку по прибытии"
stage: approved
approval_kind: workflow
layer: client
depends_on: [EP-0054-US-0007-TK-0004-session]
files_touched: 5
serves: [AC-5]
created: 2026-12-14T15:01:29Z
revision: 1
---

# Подтвердить курс и запросить стыковку по прибытии

## Why

[US-0007 · Доверить автопилоту встречу и торможение](../EP-0054-US-0007-pilot.md) · AC-5

Как капитан, я подтверждаю один курс и передаю компьютеру разгон, поворот, коррекцию и синхронизацию. Прибыв, я самостоятельно запрашиваю стыковку.

**Проверяемый результат** — Двойной клик не запускает второй рейс. Отказ возвращает к выбору. После встречи видна отдельная кнопка запроса, отказ порта не перемещает корабль.

## Decisions

D-1 · «Сделай эпик с сторисами и тикетами для внедрения предложенной тобой навигации» — поручение на планирование. Отдельных решений по этому тикету нет. Автоматическая готовность карты работ не утверждает родительскую историю.

## Assumptions

На каждом этапе проверять план, актуальную массу и доступ к цели. Любое незапланированное списание или утрата резерва торможения требуют остановки до следующего импульса.

Предшественники — [EP-0054-US-0007-TK-0004-session](../../EP-0054-US-0007-pilot/EP-0054-US-0007-TK-0004-session/EP-0054-US-0007-TK-0004-session.md).

## Code context

Пути от корня DSS. Изменения ограничены 5 файлами вместе с тестами.

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Client/GameSessionHandle.cs` | `src/DeepSpaceSaga.Client/GameSessionHandle.cs:161` · `SubmitCommandAsync` | Передать запрос с identity по существующему каналу |
| `src/DeepSpaceSaga.Client/UI/Screens/GameSession/FlightPlanPanel.cs` | После `EP-0054-US-0006-TK-0005-compare` | Отобразить данные и состояния действий |
| `src/DeepSpaceSaga.Client/UI/Screens/GameSession/GameSessionScreen.MapView.cs` | `src/DeepSpaceSaga.Client/UI/Screens/GameSession/GameSessionScreen.MapView.cs:14` · `GameSessionScreen` | Связать ввод и слой карты с текущим снимком |
| `src/DeepSpaceSaga.Client/UI/Screens/GameSession/GameSessionScreen.EnginePanel.cs` | `src/DeepSpaceSaga.Client/UI/Screens/GameSession/GameSessionScreen.EnginePanel.cs:10` · `GetEnginePanelDetails(…)` | Отобразить данные и состояния действий |
| `tests/DeepSpaceSaga.Client.Tests/Orbital/Ep0054Us0007Tk0005Tests.cs` | Новый тест | `ConfirmMeetsCriterion`, `ConfirmHandlesBoundary` |

## Public API after the change

No API change. Сохранить внешние сигнатуры и существующие значения по умолчанию.

## Implementation steps

1. Включать подтверждение только на валидной строке.
2. Показать pending, фактическую фазу, коррекцию и остаток до встречи.
3. После согласования скорости предложить штатный запрос Dock.
4. Добавить оба именованных теста из таблицы и проверить AC-5 на контрольном входе.

## Out of scope

Прибытие, выдача разрешения и стыковка остаются тремя событиями. Не изменять другие слои, нормативные документы и не расширять список файлов без пересмотра карты.

## Invariants

Читать только доступный снимок и ответы сессии. Проверить устаревший ответ, сброс при смене мира и доступность ввода без запуска игры. Основания — `DB/Documentation/00-Process/CLAUDE.md:9–20` и `DB/Documentation/01-Requirements/EngineRequirements.md:18–66`. F1, F2, F8 в [grounding](../../Documentation.md).

## Tests

Будущие проверки в `tests/DeepSpaceSaga.Client.Tests`. Имена методов фиксированы. В `ConfirmMeetsCriterion` проверить основной результат AC-5, в `ConfirmHandlesBoundary` — его граничный случай и сохранение инвариантов. При нескольких случаях использовать данные теста или проверки в том же классе. Полное имя класса — `DeepSpaceSaga.Client.Tests.Orbital.Ep0054Us0007Tk0005Tests`. Выполнять в составе проверки истории.

```powershell
Set-Location 'D:/DeepSpaceSaga/DSS'
$run = 'D:/DeepSpaceSaga/artifacts/validation/ep-0054/us0007-tk0005-' + [guid]::NewGuid().ToString('N')
New-Item -ItemType Directory -Path $run -ErrorAction Stop | Out-Null
$env:DSS_VALIDATION_ROOT = $env:TEMP = $env:TMP = $run
$project = 'tests/DeepSpaceSaga.Client.Tests'
dotnet build $project --artifacts-path "$run/build" -m:1 -nr:false
if ($LASTEXITCODE) { throw 'Build failed' }
dotnet format "$project/DeepSpaceSaga.Client.Tests.csproj" --verify-no-changes --no-restore --include tests/DeepSpaceSaga.Client.Tests/Orbital/Ep0054Us0007Tk0005Tests.cs
if ($LASTEXITCODE) { throw 'Test format failed' }
dotnet format 'src/DeepSpaceSaga.Client/DeepSpaceSaga.Client.csproj' --verify-no-changes --no-restore --include src/DeepSpaceSaga.Client/GameSessionHandle.cs src/DeepSpaceSaga.Client/UI/Screens/GameSession/FlightPlanPanel.cs src/DeepSpaceSaga.Client/UI/Screens/GameSession/GameSessionScreen.MapView.cs src/DeepSpaceSaga.Client/UI/Screens/GameSession/GameSessionScreen.EnginePanel.cs
if ($LASTEXITCODE) { throw 'Source format failed' }
$filter = 'FullyQualifiedName=DeepSpaceSaga.Client.Tests.Orbital.Ep0054Us0007Tk0005Tests.ConfirmMeetsCriterion|FullyQualifiedName=DeepSpaceSaga.Client.Tests.Orbital.Ep0054Us0007Tk0005Tests.ConfirmHandlesBoundary'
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

Вход дают перечисленные предшественники и таблица контекста. Выход — подтвердить курс и запросить стыковку по прибытии. Точные границы и проверка заданы выше. Если исходная точка изменилась после среза, сверить её в Board до исполнения.
