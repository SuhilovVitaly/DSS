---
epic: EP-0054-orbital-navigation
story: EP-0054-US-0006-routes
ticket: EP-0054-US-0006-TK-0002-transfer
title: "Решить задачу встречи с движущейся целью"
stage: approved
approval_kind: workflow
layer: motion
depends_on: [EP-0054-US-0006-TK-0001-offer]
files_touched: 3
serves: [AC-2]
created: 2026-12-14T15:01:29Z
revision: 1
---

# Решить задачу встречи с движущейся целью

## Why

[US-0006 · Сравнить срочный, стандартный и экономичный курс](../EP-0054-US-0006-routes.md) · AC-2

Как капитан, я выбираю известную движущуюся цель и сравниваю достижимые варианты по сроку прибытия и цене манёвров. Для невозможного рейса вижу конкретную причину.

**Проверяемый результат** — Контроль круговой четверти оборота даёт почти нулевой Δv при совпадающих орбитах. Пересечение с высокой относительной скоростью требует ненулевого торможения.

## Decisions

D-1 · «Сделай эпик с сторисами и тикетами для внедрения предложенной тобой навигации» — поручение на планирование. Отдельных решений по этому тикету нет. Автоматическая готовность карты работ не утверждает родительскую историю.

## Assumptions

Время вылета и встречи имеет явную шкалу. По умолчанию расчёт на паузе, при движении — на будущий момент с проверкой актуальности. Если набор пуст, объяснить отказ, не обещать глобальный оптимум.

Предшественники — [EP-0054-US-0006-TK-0001-offer](../../EP-0054-US-0006-routes/EP-0054-US-0006-TK-0001-offer/EP-0054-US-0006-TK-0001-offer.md).

## Code context

Пути от корня DSS. Изменения ограничены 3 файлами вместе с тестами.

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Motion/LambertTransfer.cs` | Новый файл | Решить задачу встречи с движущейся целью |
| `src/DeepSpaceSaga.Motion/TransferSearch.cs` | Новый файл | Ограничить изменения задачей «Решить задачу встречи с движущейся целью» |
| `tests/DeepSpaceSaga.Motion.Tests/Orbital/Ep0054Us0006Tk0002Tests.cs` | Новый тест | `TransferMeetsCriterion`, `TransferHandlesBoundary` |

## Public API after the change

Предлагаемая схема для реализации — `TransferSearch.Find(TransferInput input, SearchLimits limits) → упорядоченные TransferSeed с векторами вылета и прибытия. TransferInput объединяет вектор старта, орбиту цели, пределы тяги и эпохи. SearchLimits задаёт горизонт, число проб и итераций.`.

## Implementation steps

1. Для сетки эпох получить положение и скорость цели на прибытии, найти короткую и длинную дуги Ламберта.
2. Включить в Δv разницу скоростей у обоих концов.
3. Обработать почти коллинеарные случаи и ограничить число итераций.
4. Добавить оба именованных теста из таблицы и проверить AC-2 на контрольном входе.

## Out of scope

Один участок вокруг общего центра. Сложные переходы добавляются отдельно. Дубликаты вариантов можно объединять. Не изменять другие слои, нормативные документы и не расширять список файлов без пересмотра карты.

## Invariants

Чистый расчёт на явных входах, без системных часов, I/O и RNG. Проверить граничные значения, единицы и повторяемость. Основания — `DB/Documentation/00-Process/CLAUDE.md:9–20` и `DB/Documentation/01-Requirements/EngineRequirements.md:18–66`. F1, F2, F6 в [grounding](../../Documentation.md).

## Tests

Будущие проверки в `tests/DeepSpaceSaga.Motion.Tests`. Имена методов фиксированы. В `TransferMeetsCriterion` проверить основной результат AC-2, в `TransferHandlesBoundary` — его граничный случай и сохранение инвариантов. При нескольких случаях использовать данные теста или проверки в том же классе. Полное имя класса — `DeepSpaceSaga.Motion.Tests.Orbital.Ep0054Us0006Tk0002Tests`. Выполнять в составе проверки истории.

```powershell
Set-Location 'D:/DeepSpaceSaga/DSS'
$run = 'D:/DeepSpaceSaga/artifacts/validation/ep-0054/us0006-tk0002-' + [guid]::NewGuid().ToString('N')
New-Item -ItemType Directory -Path $run -ErrorAction Stop | Out-Null
$env:DSS_VALIDATION_ROOT = $env:TEMP = $env:TMP = $run
$project = 'tests/DeepSpaceSaga.Motion.Tests'
dotnet build $project --artifacts-path "$run/build" -m:1 -nr:false
if ($LASTEXITCODE) { throw 'Build failed' }
dotnet format "$project/DeepSpaceSaga.Motion.Tests.csproj" --verify-no-changes --no-restore --include tests/DeepSpaceSaga.Motion.Tests/Orbital/Ep0054Us0006Tk0002Tests.cs
if ($LASTEXITCODE) { throw 'Test format failed' }
dotnet format 'src/DeepSpaceSaga.Motion/DeepSpaceSaga.Motion.csproj' --verify-no-changes --no-restore --include src/DeepSpaceSaga.Motion/LambertTransfer.cs src/DeepSpaceSaga.Motion/TransferSearch.cs
if ($LASTEXITCODE) { throw 'Source format failed' }
$filter = 'FullyQualifiedName=DeepSpaceSaga.Motion.Tests.Orbital.Ep0054Us0006Tk0002Tests.TransferMeetsCriterion|FullyQualifiedName=DeepSpaceSaga.Motion.Tests.Orbital.Ep0054Us0006Tk0002Tests.TransferHandlesBoundary'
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

Вход дают перечисленные предшественники и таблица контекста. Выход — решить задачу встречи с движущейся целью. Точные границы и проверка заданы выше. Если исходная точка изменилась после среза, сверить её в Board до исполнения.
