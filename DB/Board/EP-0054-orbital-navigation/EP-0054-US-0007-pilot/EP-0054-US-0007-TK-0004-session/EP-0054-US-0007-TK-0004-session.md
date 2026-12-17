---
epic: EP-0054-orbital-navigation
story: EP-0054-US-0007-pilot
ticket: EP-0054-US-0007-TK-0004-session
title: "Передать команды и этапы через игровую сессию"
stage: approved
approval_kind: workflow
layer: local-client
depends_on: [EP-0054-US-0007-TK-0003-execute]
files_touched: 2
serves: [AC-4]
created: 2026-12-14T15:01:29Z
revision: 1
---

# Передать команды и этапы через игровую сессию

## Why

[US-0007 · Доверить автопилоту встречу и торможение](../EP-0054-US-0007-pilot.md) · AC-4

Как капитан, я подтверждаю один курс и передаю компьютеру разгон, поворот, коррекцию и синхронизацию. Прибыв, я самостоятельно запрашиваю стыковку.

**Проверяемый результат** — Интеграционный проход расчёт → подтверждение → прибытие даёт один результат каждой команды. Закрытая сессия не доставляет старый план в новую.

## Decisions

D-1 · «Сделай эпик с сторисами и тикетами для внедрения предложенной тобой навигации» — поручение на планирование. Отдельных решений по этому тикету нет. Автоматическая готовность карты работ не утверждает родительскую историю.

## Assumptions

На каждом этапе проверять план, актуальную массу и доступ к цели. Любое незапланированное списание или утрата резерва торможения требуют остановки до следующего импульса.

Предшественники — [EP-0054-US-0007-TK-0003-execute](../../EP-0054-US-0007-pilot/EP-0054-US-0007-TK-0003-execute/EP-0054-US-0007-TK-0003-execute.md).

## Code context

Пути от корня DSS. Изменения ограничены 2 файлами вместе с тестами.

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Engine.LocalClient/LocalGameSessionConnection.cs` | `src/DeepSpaceSaga.Engine.LocalClient/LocalGameSessionConnection.cs:158` · `SendCommandAsync` | Передать команды и этапы через игровую сессию |
| `tests/DeepSpaceSaga.Engine.Tests/Orbital/Ep0054Us0007Tk0004Tests.cs` | Новый тест | `SessionMeetsCriterion`, `SessionHandlesBoundary` |

## Public API after the change

No API change. Сохранить внешние сигнатуры и существующие значения по умолчанию.

## Implementation steps

1. Проверить передачу расширенного PlayerCommand и авторитетных снимков через обычную очередь.
2. При отмене ожидания не повторять команду.
3. Изолировать результаты предыдущей сессии после загрузки.
4. Добавить оба именованных теста из таблицы и проверить AC-4 на контрольном входе.

## Out of scope

Прибытие, выдача разрешения и стыковка остаются тремя событиями. Не изменять другие слои, нормативные документы и не расширять список файлов без пересмотра карты.

## Invariants

Использовать штатную локальную сессию в Engine.Tests, без окна игры. Проверить отмену, смену сессии и ошибку чтения. Основания — `DB/Documentation/00-Process/CLAUDE.md:9–20` и `DB/Documentation/01-Requirements/EngineRequirements.md:18–66`. F1, F2, F8 в [grounding](../../Documentation.md).

## Tests

Будущие проверки в `tests/DeepSpaceSaga.Engine.Tests`. Имена методов фиксированы. В `SessionMeetsCriterion` проверить основной результат AC-4, в `SessionHandlesBoundary` — его граничный случай и сохранение инвариантов. При нескольких случаях использовать данные теста или проверки в том же классе. Полное имя класса — `DeepSpaceSaga.Engine.Tests.Orbital.Ep0054Us0007Tk0004Tests`. Выполнять в составе проверки истории.

```powershell
Set-Location 'D:/DeepSpaceSaga/DSS'
$run = 'D:/DeepSpaceSaga/artifacts/validation/ep-0054/us0007-tk0004-' + [guid]::NewGuid().ToString('N')
New-Item -ItemType Directory -Path $run -ErrorAction Stop | Out-Null
$env:DSS_VALIDATION_ROOT = $env:TEMP = $env:TMP = $run
$project = 'tests/DeepSpaceSaga.Engine.Tests'
dotnet build $project --artifacts-path "$run/build" -m:1 -nr:false
if ($LASTEXITCODE) { throw 'Build failed' }
dotnet format "$project/DeepSpaceSaga.Engine.Tests.csproj" --verify-no-changes --no-restore --include tests/DeepSpaceSaga.Engine.Tests/Orbital/Ep0054Us0007Tk0004Tests.cs
if ($LASTEXITCODE) { throw 'Test format failed' }
dotnet format 'src/DeepSpaceSaga.Engine.LocalClient/DeepSpaceSaga.Engine.LocalClient.csproj' --verify-no-changes --no-restore --include src/DeepSpaceSaga.Engine.LocalClient/LocalGameSessionConnection.cs
if ($LASTEXITCODE) { throw 'Source format failed' }
$filter = 'FullyQualifiedName=DeepSpaceSaga.Engine.Tests.Orbital.Ep0054Us0007Tk0004Tests.SessionMeetsCriterion|FullyQualifiedName=DeepSpaceSaga.Engine.Tests.Orbital.Ep0054Us0007Tk0004Tests.SessionHandlesBoundary'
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

Вход дают перечисленные предшественники и таблица контекста. Выход — передать команды и этапы через игровую сессию. Точные границы и проверка заданы выше. Если исходная точка изменилась после среза, сверить её в Board до исполнения.
