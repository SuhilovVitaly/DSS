---
epic: EP-0054-orbital-navigation
story: EP-0054-US-0012-jobs
ticket: EP-0054-US-0012-TK-0004-journal
title: "Проложить курс из журнала к актуальной цели"
stage: approved
approval_kind: workflow
layer: client
depends_on: [EP-0054-US-0012-TK-0003-upgrade]
files_touched: 4
serves: [AC-4]
created: 2026-12-14T15:01:29Z
revision: 1
---

# Проложить курс из журнала к актуальной цели

## Why

[US-0012 · Доставить пассажира и груз и вернуться к маяку 17б](../EP-0054-US-0012-jobs.md) · AC-4

Как капитан, я совмещаю два заказа на Пирс 7, получаю оплату, меняю шаттл и возвращаюсь со сканером к маяку. Навигация ведёт к объекту даже после смены эпохи.

**Проверяемый результат** — После изменения эпохи журнал выбирает движущийся Пирс. На месте доступны две независимые передачи, скан 17б требует подходящего модуля.

## Decisions

D-1 · «Сделай эпик с сторисами и тикетами для внедрения предложенной тобой навигации» — поручение на планирование. Отдельных решений по этому тикету нет. Автоматическая готовность карты работ не утверждает родительскую историю.

## Assumptions

Цель выбирается по ID. Для контакта учитывать обе движущиеся стороны, для выплаты, передачи и скана — отдельное действие и повторяемость команды без новых эффектов.

Предшественники — [EP-0054-US-0012-TK-0003-upgrade](../../EP-0054-US-0012-jobs/EP-0054-US-0012-TK-0003-upgrade/EP-0054-US-0012-TK-0003-upgrade.md).

## Code context

Пути от корня DSS. Изменения ограничены 4 файлами вместе с тестами.

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Client/UI/Screens/GameSession/GameSessionScreen.Journal.cs` | `src/DeepSpaceSaga.Client/UI/Screens/GameSession/GameSessionScreen.Journal.cs:10` · `public sealed partial class GameSessionScreen` | Проложить курс из журнала к актуальной цели |
| `src/DeepSpaceSaga.Client/UI/Screens/GameSession/FlightPlanPanel.cs` | После `EP-0054-US-0006-TK-0005-compare` | Отобразить данные и состояния действий |
| `src/DeepSpaceSaga.Client/UI/Demo/StationJobsPresentation.cs` | `src/DeepSpaceSaga.Client/UI/Demo/StationJobsPresentation.cs:8` · `public sealed record StationJobOfferRow(…)` | Ограничить изменения задачей «Проложить курс из журнала к актуальной цели» |
| `tests/DeepSpaceSaga.Client.Tests/Orbital/Ep0054Us0012Tk0004Tests.cs` | Новый тест | `JournalMeetsCriterion`, `JournalHandlesBoundary` |

## Public API after the change

No API change. Сохранить внешние сигнатуры и существующие значения по умолчанию.

## Implementation steps

1. Передать ID из поручения в общий выбор маршрута.
2. Показывать актуальные радиус, контакт и действия вручения или скана.
3. Удалить устаревший прогноз при обмене корабля.
4. Добавить оба именованных теста из таблицы и проверить AC-4 на контрольном входе.

## Out of scope

Передача и скан требуют отдельных действий. Сроки принятых договоров не пересчитываются. Не изменять другие слои, нормативные документы и не расширять список файлов без пересмотра карты.

## Invariants

Читать только доступный снимок и ответы сессии. Проверить устаревший ответ, сброс при смене мира и доступность ввода без запуска игры. Основания — `DB/Documentation/00-Process/CLAUDE.md:9–20` и `DB/Documentation/01-Requirements/EngineRequirements.md:18–66`. F4, F5, F6 в [grounding](../../Documentation.md).

## Tests

Будущие проверки в `tests/DeepSpaceSaga.Client.Tests`. Имена методов фиксированы. В `JournalMeetsCriterion` проверить основной результат AC-4, в `JournalHandlesBoundary` — его граничный случай и сохранение инвариантов. При нескольких случаях использовать данные теста или проверки в том же классе. Полное имя класса — `DeepSpaceSaga.Client.Tests.Orbital.Ep0054Us0012Tk0004Tests`. Выполнять в составе проверки истории.

```powershell
Set-Location 'D:/DeepSpaceSaga/DSS'
$run = 'D:/DeepSpaceSaga/artifacts/validation/ep-0054/us0012-tk0004-' + [guid]::NewGuid().ToString('N')
New-Item -ItemType Directory -Path $run -ErrorAction Stop | Out-Null
$env:DSS_VALIDATION_ROOT = $env:TEMP = $env:TMP = $run
$project = 'tests/DeepSpaceSaga.Client.Tests'
dotnet build $project --artifacts-path "$run/build" -m:1 -nr:false
if ($LASTEXITCODE) { throw 'Build failed' }
dotnet format "$project/DeepSpaceSaga.Client.Tests.csproj" --verify-no-changes --no-restore --include tests/DeepSpaceSaga.Client.Tests/Orbital/Ep0054Us0012Tk0004Tests.cs
if ($LASTEXITCODE) { throw 'Test format failed' }
dotnet format 'src/DeepSpaceSaga.Client/DeepSpaceSaga.Client.csproj' --verify-no-changes --no-restore --include src/DeepSpaceSaga.Client/UI/Screens/GameSession/GameSessionScreen.Journal.cs src/DeepSpaceSaga.Client/UI/Screens/GameSession/FlightPlanPanel.cs src/DeepSpaceSaga.Client/UI/Demo/StationJobsPresentation.cs
if ($LASTEXITCODE) { throw 'Source format failed' }
$filter = 'FullyQualifiedName=DeepSpaceSaga.Client.Tests.Orbital.Ep0054Us0012Tk0004Tests.JournalMeetsCriterion|FullyQualifiedName=DeepSpaceSaga.Client.Tests.Orbital.Ep0054Us0012Tk0004Tests.JournalHandlesBoundary'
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

Вход дают перечисленные предшественники и таблица контекста. Выход — проложить курс из журнала к актуальной цели. Точные границы и проверка заданы выше. Если исходная точка изменилась после среза, сверить её в Board до исполнения.
