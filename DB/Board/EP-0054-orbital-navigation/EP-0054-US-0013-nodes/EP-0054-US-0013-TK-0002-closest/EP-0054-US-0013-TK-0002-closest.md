---
epic: EP-0054-orbital-navigation
story: EP-0054-US-0013-nodes
ticket: EP-0054-US-0013-TK-0002-closest
title: "Найти минимум дистанции на редактируемой дуге"
stage: approved
approval_kind: workflow
layer: motion
depends_on: [EP-0054-US-0013-TK-0001-draft]
files_touched: 3
serves: [AC-2]
created: 2026-12-14T15:01:29Z
revision: 1
---

# Найти минимум дистанции на редактируемой дуге

## Why

[US-0013 · Вручную задать время вылета и точки манёвра](../EP-0054-US-0013-nodes.md) · AC-2

Как опытный пилот, я меняю время вылета и прибытия, ставлю несколько узлов и наблюдаю минимальное сближение. Я могу отказаться от черновика без изменения исполняемого плана.

**Проверяемый результат** — Внутренний минимум найден между двумя отсчётами до 1 м и 1 мс на эталонной дуге. Наложенные импульсы, нулевой базис и прошедший узел отклонены.

## Decisions

D-1 · «Сделай эпик с сторисами и тикетами для внедрения предложенной тобой навигации» — поручение на планирование. Отдельных решений по этому тикету нет. Автоматическая готовность карты работ не утверждает родительскую историю.

## Assumptions

Для старта задать ограничение восемь ручных узлов на один черновик. Это параметр нового профиля. Положительное продольное изменение направлено по скорости, радиальное — от центра.

Предшественники — [EP-0054-US-0013-TK-0001-draft](../../EP-0054-US-0013-nodes/EP-0054-US-0013-TK-0001-draft/EP-0054-US-0013-TK-0001-draft.md).

## Code context

Пути от корня DSS. Изменения ограничены 3 файлами вместе с тестами.

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Motion/NodeSequence.cs` | Новый файл | Найти минимум дистанции на редактируемой дуге |
| `src/DeepSpaceSaga.Motion/ClosestEncounter.cs` | Новый файл | Ограничить изменения задачей «Найти минимум дистанции на редактируемой дуге» |
| `tests/DeepSpaceSaga.Motion.Tests/Orbital/Ep0054Us0013Tk0002Tests.cs` | Новый тест | `ClosestMeetsCriterion`, `ClosestHandlesBoundary` |

## Public API after the change

Предлагаемая схема для реализации — `NodeSequence.Preview(ManeuverDraft draft, TransferInput input) → TransferCandidate с ближайшим сближением`.

## Implementation steps

1. Преобразовать продольный и радиальный запрос в ограниченные по тяге этапы.
2. Искать минимум квадрата расстояния на концах и в стационарных точках каждого участка относительно движущейся цели.
3. Добавить оба именованных теста из таблицы и проверить AC-2 на контрольном входе.

## Out of scope

Редактор в плоскости карты. Произвольная телепортация и бесплатная смена скорости запрещены. Не изменять другие слои, нормативные документы и не расширять список файлов без пересмотра карты.

## Invariants

Чистый расчёт на явных входах, без системных часов, I/O и RNG. Проверить граничные значения, единицы и повторяемость. Основания — `DB/Documentation/00-Process/CLAUDE.md:9–20` и `DB/Documentation/01-Requirements/EngineRequirements.md:18–66`. F1, F2 в [grounding](../../Documentation.md).

## Tests

Будущие проверки в `tests/DeepSpaceSaga.Motion.Tests`. Имена методов фиксированы. В `ClosestMeetsCriterion` проверить основной результат AC-2, в `ClosestHandlesBoundary` — его граничный случай и сохранение инвариантов. При нескольких случаях использовать данные теста или проверки в том же классе. Полное имя класса — `DeepSpaceSaga.Motion.Tests.Orbital.Ep0054Us0013Tk0002Tests`. Выполнять в составе проверки истории.

```powershell
Set-Location 'D:/DeepSpaceSaga/DSS'
$run = 'D:/DeepSpaceSaga/artifacts/validation/ep-0054/us0013-tk0002-' + [guid]::NewGuid().ToString('N')
New-Item -ItemType Directory -Path $run -ErrorAction Stop | Out-Null
$env:DSS_VALIDATION_ROOT = $env:TEMP = $env:TMP = $run
$project = 'tests/DeepSpaceSaga.Motion.Tests'
dotnet build $project --artifacts-path "$run/build" -m:1 -nr:false
if ($LASTEXITCODE) { throw 'Build failed' }
dotnet format "$project/DeepSpaceSaga.Motion.Tests.csproj" --verify-no-changes --no-restore --include tests/DeepSpaceSaga.Motion.Tests/Orbital/Ep0054Us0013Tk0002Tests.cs
if ($LASTEXITCODE) { throw 'Test format failed' }
dotnet format 'src/DeepSpaceSaga.Motion/DeepSpaceSaga.Motion.csproj' --verify-no-changes --no-restore --include src/DeepSpaceSaga.Motion/NodeSequence.cs src/DeepSpaceSaga.Motion/ClosestEncounter.cs
if ($LASTEXITCODE) { throw 'Source format failed' }
$filter = 'FullyQualifiedName=DeepSpaceSaga.Motion.Tests.Orbital.Ep0054Us0013Tk0002Tests.ClosestMeetsCriterion|FullyQualifiedName=DeepSpaceSaga.Motion.Tests.Orbital.Ep0054Us0013Tk0002Tests.ClosestHandlesBoundary'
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

Вход дают перечисленные предшественники и таблица контекста. Выход — найти минимум дистанции на редактируемой дуге. Точные границы и проверка заданы выше. Если исходная точка изменилась после среза, сверить её в Board до исполнения.
