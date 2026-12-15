---
epic: EP-0054-orbital-navigation
story: EP-0054-US-0017-intercept
ticket: EP-0054-US-0017-TK-0004-warning
title: "Показать наблюдаемый риск и цену отклонения"
stage: approved
approval_kind: workflow
layer: client
depends_on: [EP-0054-US-0017-TK-0003-capture]
files_touched: 4
serves: [AC-4]
created: 2026-12-14T15:01:29Z
revision: 1
---

# Показать наблюдаемый риск и цену отклонения

## Why

[US-0017 · Увидеть угрозу перехвата и изменить траекторию](../EP-0054-US-0017-intercept.md) · AC-4

Как капитан, я вижу прогноз сближения с обнаруженной группой и решаю, расходовать ли резерв на уклонение. После подтверждённого захвата сохраняется штатный переход в тактический бой.

**Проверяемый результат** — У скрытой группы нет линии или точного ETA. После потери наблюдения видна давность данных. Подмена курса после захвата недоступна.

## Decisions

D-1 · «Сделай эпик с сторисами и тикетами для внедрения предложенной тобой навигации» — поручение на планирование. Отдельных решений по этому тикету нет. Автоматическая готовность карты работ не утверждает родительскую историю.

## Assumptions

Внешний прогноз использует только последнее разрешённое наблюдение. После состоявшегося захвата отклонение курса не снимает обязательный бой.

Предшественники — [EP-0054-US-0017-TK-0003-capture](../../EP-0054-US-0017-intercept/EP-0054-US-0017-TK-0003-capture/EP-0054-US-0017-TK-0003-capture.md).

## Code context

Пути от корня DSS. Изменения ограничены 4 файлами вместе с тестами.

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Client/UI/Screens/GameSession/FlightPlanPanel.cs` | После `EP-0054-US-0006-TK-0005-compare` | Отобразить данные и состояния действий |
| `src/DeepSpaceSaga.Client/UI/Screens/GameSession/GameSessionScreen.MapView.cs` | `src/DeepSpaceSaga.Client/UI/Screens/GameSession/GameSessionScreen.MapView.cs:14` · `GameSessionScreen` | Связать ввод и слой карты с текущим снимком |
| `src/DeepSpaceSaga.Client/UI/Screens/GameSession/NavigationTrajectoryProjector.cs` | `src/DeepSpaceSaga.Client/UI/Screens/GameSession/NavigationTrajectoryProjector.cs:16` · `internal sealed class NavigationTrajectoryProjector` | Спроецировать разрешённую геометрию |
| `tests/DeepSpaceSaga.Client.Tests/Orbital/Ep0054Us0017Tk0004Tests.cs` | Новый тест | `WarningMeetsCriterion`, `WarningHandlesBoundary` |

## Public API after the change

No API change. Сохранить внешние сигнатуры и существующие значения по умолчанию.

## Implementation steps

1. По разрешённым данным отобразить время и дистанцию прогнозируемого контакта с границей достоверности.
2. Сравнить с альтернативным курсом и остатком резерва.
3. Закрыть редактор при состоявшемся захвате.
4. Добавить оба именованных теста из таблицы и проверить AC-4 на контрольном входе.

## Out of scope

Механика встреч только в сценариях, где она включена. Не менять правила тактического боя и не добавлять пиратов в учебный рейс. Не изменять другие слои, нормативные документы и не расширять список файлов без пересмотра карты.

## Invariants

Читать только доступный снимок и ответы сессии. Проверить устаревший ответ, сброс при смене мира и доступность ввода без запуска игры. Основания — `DB/Documentation/00-Process/CLAUDE.md:9–20` и `DB/Documentation/01-Requirements/EngineRequirements.md:18–66`. F7 в [grounding](../../Documentation.md).

## Tests

Будущие проверки в `tests/DeepSpaceSaga.Client.Tests`. Имена методов фиксированы. В `WarningMeetsCriterion` проверить основной результат AC-4, в `WarningHandlesBoundary` — его граничный случай и сохранение инвариантов. При нескольких случаях использовать данные теста или проверки в том же классе. Полное имя класса — `DeepSpaceSaga.Client.Tests.Orbital.Ep0054Us0017Tk0004Tests`. Выполнять в составе проверки истории.

```powershell
Set-Location 'D:/DeepSpaceSaga/DSS'
$run = 'D:/DeepSpaceSaga/artifacts/validation/ep-0054/us0017-tk0004-' + [guid]::NewGuid().ToString('N')
New-Item -ItemType Directory -Path $run -ErrorAction Stop | Out-Null
$env:DSS_VALIDATION_ROOT = $env:TEMP = $env:TMP = $run
$project = 'tests/DeepSpaceSaga.Client.Tests'
dotnet build $project --artifacts-path "$run/build" -m:1 -nr:false
if ($LASTEXITCODE) { throw 'Build failed' }
dotnet format "$project/DeepSpaceSaga.Client.Tests.csproj" --verify-no-changes --no-restore --include tests/DeepSpaceSaga.Client.Tests/Orbital/Ep0054Us0017Tk0004Tests.cs
if ($LASTEXITCODE) { throw 'Test format failed' }
dotnet format 'src/DeepSpaceSaga.Client/DeepSpaceSaga.Client.csproj' --verify-no-changes --no-restore --include src/DeepSpaceSaga.Client/UI/Screens/GameSession/FlightPlanPanel.cs src/DeepSpaceSaga.Client/UI/Screens/GameSession/GameSessionScreen.MapView.cs src/DeepSpaceSaga.Client/UI/Screens/GameSession/NavigationTrajectoryProjector.cs
if ($LASTEXITCODE) { throw 'Source format failed' }
$filter = 'FullyQualifiedName=DeepSpaceSaga.Client.Tests.Orbital.Ep0054Us0017Tk0004Tests.WarningMeetsCriterion|FullyQualifiedName=DeepSpaceSaga.Client.Tests.Orbital.Ep0054Us0017Tk0004Tests.WarningHandlesBoundary'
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

Вход дают перечисленные предшественники и таблица контекста. Выход — показать наблюдаемый риск и цену отклонения. Точные границы и проверка заданы выше. Если исходная точка изменилась после среза, сверить её в Board до исполнения.
