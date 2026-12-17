---
epic: EP-0054-orbital-navigation
story: EP-0054-US-0007-pilot
ticket: EP-0054-US-0007-TK-0001-progress
title: "Сделать этапы рейса и отклонения наблюдаемыми"
stage: approved
approval_kind: workflow
layer: contracts
depends_on: [EP-0054-US-0006-TK-0005-compare]
files_touched: 4
serves: [AC-1]
created: 2026-12-14T15:01:29Z
revision: 1
---

# Сделать этапы рейса и отклонения наблюдаемыми

## Why

[US-0007 · Доверить автопилоту встречу и торможение](../EP-0054-US-0007-pilot.md) · AC-1

Как капитан, я подтверждаю один курс и передаю компьютеру разгон, поворот, коррекцию и синхронизацию. Прибыв, я самостоятельно запрашиваю стыковку.

**Проверяемый результат** — Сериализация отличает ожидание подтверждения, активный план, отказ и прибытие без Dock. Повтор результата несёт тот же ID.

## Decisions

D-1 · «Сделай эпик с сторисами и тикетами для внедрения предложенной тобой навигации» — поручение на планирование. Отдельных решений по этому тикету нет. Автоматическая готовность карты работ не утверждает родительскую историю.

## Assumptions

На каждом этапе проверять план, актуальную массу и доступ к цели. Любое незапланированное списание или утрата резерва торможения требуют остановки до следующего импульса.

Предшественники — [EP-0054-US-0006-TK-0005-compare](../../EP-0054-US-0006-routes/EP-0054-US-0006-TK-0005-compare/EP-0054-US-0006-TK-0005-compare.md).

## Code context

Пути от корня DSS. Изменения ограничены 4 файлами вместе с тестами.

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Contracts/OrbitPlanContracts.cs` | После `EP-0054-US-0006-TK-0001-offer` | Описать совместимую часть контракта |
| `src/DeepSpaceSaga.Contracts/PilotProgress.cs` | Новый файл | Описать совместимую часть контракта |
| `src/DeepSpaceSaga.Contracts/CommandResult.cs` | `src/DeepSpaceSaga.Contracts/CommandResult.cs:23` · `public enum CommandResultStatus` | Описать совместимую часть контракта |
| `tests/DeepSpaceSaga.Contracts.Tests/Orbital/Ep0054Us0007Tk0001Tests.cs` | Новый тест | `ProgressMeetsCriterion`, `ProgressHandlesBoundary` |

## Public API after the change

Предлагаемая схема для реализации — `NavigationView.Progress? → PilotProgress(planId,phase,nextMotionMs,brakeKg,relativeMps,stopReason)`.

## Implementation steps

1. Расширить проекцию текущим этапом, следующим событием, остатком торможения, относительной скоростью и кодом остановки.
2. Указать состояния ожидания, тяги, выбега, коррекции, торможения и встречи.
3. Предусмотреть запрос паузы у ближайшего события через действие pauseNext.
4. Добавить оба именованных теста из таблицы и проверить AC-1 на контрольном входе.

## Out of scope

Прибытие, выдача разрешения и стыковка остаются тремя событиями. Не изменять другие слои, нормативные документы и не расширять список файлов без пересмотра карты.

## Invariants

Неизменяемые DTO и совместимость прежнего конструктора. Проверить сериализацию, отсутствие новых полей и повторное чтение. Основания — `DB/Documentation/00-Process/CLAUDE.md:9–20` и `DB/Documentation/01-Requirements/EngineRequirements.md:18–66`. F1, F2, F8 в [grounding](../../Documentation.md).

## Tests

Будущие проверки в `tests/DeepSpaceSaga.Contracts.Tests`. Имена методов фиксированы. В `ProgressMeetsCriterion` проверить основной результат AC-1, в `ProgressHandlesBoundary` — его граничный случай и сохранение инвариантов. При нескольких случаях использовать данные теста или проверки в том же классе. Полное имя класса — `DeepSpaceSaga.Contracts.Tests.Orbital.Ep0054Us0007Tk0001Tests`. Выполнять в составе проверки истории.

```powershell
Set-Location 'D:/DeepSpaceSaga/DSS'
$run = 'D:/DeepSpaceSaga/artifacts/validation/ep-0054/us0007-tk0001-' + [guid]::NewGuid().ToString('N')
New-Item -ItemType Directory -Path $run -ErrorAction Stop | Out-Null
$env:DSS_VALIDATION_ROOT = $env:TEMP = $env:TMP = $run
$project = 'tests/DeepSpaceSaga.Contracts.Tests'
dotnet build $project --artifacts-path "$run/build" -m:1 -nr:false
if ($LASTEXITCODE) { throw 'Build failed' }
dotnet format "$project/DeepSpaceSaga.Contracts.Tests.csproj" --verify-no-changes --no-restore --include tests/DeepSpaceSaga.Contracts.Tests/Orbital/Ep0054Us0007Tk0001Tests.cs
if ($LASTEXITCODE) { throw 'Test format failed' }
dotnet format 'src/DeepSpaceSaga.Contracts/DeepSpaceSaga.Contracts.csproj' --verify-no-changes --no-restore --include src/DeepSpaceSaga.Contracts/OrbitPlanContracts.cs src/DeepSpaceSaga.Contracts/PilotProgress.cs src/DeepSpaceSaga.Contracts/CommandResult.cs
if ($LASTEXITCODE) { throw 'Source format failed' }
$filter = 'FullyQualifiedName=DeepSpaceSaga.Contracts.Tests.Orbital.Ep0054Us0007Tk0001Tests.ProgressMeetsCriterion|FullyQualifiedName=DeepSpaceSaga.Contracts.Tests.Orbital.Ep0054Us0007Tk0001Tests.ProgressHandlesBoundary'
$p = Start-Process dotnet -WindowStyle Hidden -PassThru -ArgumentList @('test',$project,'--artifacts-path',"$run/build",'--no-build','--no-restore','--filter',$filter,'--results-directory',$run,'--logger','trx;LogFileName=focused.trx') -RedirectStandardOutput "$run/test.log" -RedirectStandardError "$run/test.err"
if (-not $p.WaitForExit(300000)) { $p.Kill($true); throw 'Timeout 300000 ms' }
if ($p.ExitCode -ne 0) { throw 'Tests failed' }
[xml]$trx = Get-Content -Raw "$run/focused.trx"
if ([int]$trx.TestRun.ResultSummary.Counters.passed -lt 2) { throw 'Missing named tests' }
```

## Definition of Done

- В разрешённых файлах выполнены все шаги, соблюдены границы API, слоя и инварианты.
- AC-1 подтверждён обеими именованными проверками. Итог сверяется с разделом Why.
- Сборка и проверка формата проходят. Исходный сбой записывается отдельно, без фиктивного зачёта.
- Указаны фактический diff и путь к сохранённым доказательствам. Удалены временные результаты. Скрытых решений и незаявленной работы нет.

## Self-containment check

Вход дают перечисленные предшественники и таблица контекста. Выход — сделать этапы рейса и отклонения наблюдаемыми. Точные границы и проверка заданы выше. Если исходная точка изменилась после среза, сверить её в Board до исполнения.
