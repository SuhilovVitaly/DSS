---
epic: EP-0054-orbital-navigation
story: EP-0054-US-0002-sky
ticket: EP-0054-US-0002-TK-0003-catalog
title: "Построить проверяемую систему новой игры"
stage: approved
approval_kind: workflow
layer: engine
depends_on: [EP-0054-US-0002-TK-0002-kepler]
files_touched: 5
serves: [AC-3]
created: 2026-12-14T15:01:29Z
revision: 1
---

# Построить проверяемую систему новой игры

## Why

[US-0002 · Увидеть движение планет и спутников во времени](../EP-0054-US-0002-sky.md) · AC-3

Как капитан, я перемещаю метку времени на карте и вижу, где окажутся известные планеты, спутники и астероиды. После возврата к настоящему мир остаётся в исходном состоянии.

**Проверяемый результат** — Два запуска с одним seed дают одинаковую геометрию. Неоткрытая луна не появляется в публичном дереве. Невалидная иерархия отклонена до замены мира.

## Decisions

D-1 · «Сделай эпик с сторисами и тикетами для внедрения предложенной тобой навигации» — поручение на планирование. Отдельных решений по этому тикету нет. Автоматическая готовность карты работ не утверждает родительскую историю.

## Assumptions

Фазу задаёт эпоха движения. В UI смещение времени существует только как параметр просмотра и не меняет знания, команды или RNG.

Предшественники — [EP-0054-US-0002-TK-0002-kepler](../../EP-0054-US-0002-sky/EP-0054-US-0002-TK-0002-kepler/EP-0054-US-0002-TK-0002-kepler.md).

## Code context

Пути от корня DSS. Изменения ограничены 5 файлами вместе с тестами.

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Engine/Scenario/SolarSystemGenerator.cs` | `src/DeepSpaceSaga.Engine/Scenario/SolarSystemGenerator.cs:107` · `groupPeriod` | Построить проверяемую систему новой игры |
| `src/DeepSpaceSaga.Engine/Scenario/AuroraSystem.cs` | `src/DeepSpaceSaga.Engine/Scenario/AuroraSystem.cs:49` · `AR-TERRA` | Ограничить изменения задачей «Построить проверяемую систему новой игры» |
| `src/DeepSpaceSaga.Engine/Scenario/OrbitalHierarchy.cs` | Новый файл | Ограничить изменения задачей «Построить проверяемую систему новой игры» |
| `src/DeepSpaceSaga.Engine/SimulationEngine.SolarSystem.cs` | `src/DeepSpaceSaga.Engine/SimulationEngine.SolarSystem.cs:11` · `SynchronizeOrbitalBindings(…)` | Ограничить изменения задачей «Построить проверяемую систему новой игры» |
| `tests/DeepSpaceSaga.Engine.Tests/Orbital/Ep0054Us0002Tk0003Tests.cs` | Новый тест | `CatalogMeetsCriterion`, `CatalogHandlesBoundary` |

## Public API after the change

No API change. Сохранить внешние сигнатуры и существующие значения по умолчанию.

## Implementation steps

1. Для отмеченного нового мира материализовать дерево от звезды до лун, планет и поясных астероидов с отдельным потоком seed.
2. До публикации проверить родителей, периоды от μ, безопасные размеры и вложенность сфер.
3. Проецировать только известные цепочки.
4. Регистрировать дерево в отдельном поле мира и при подготовке снимка.
5. Добавить оба именованных теста из таблицы и проверить AC-3 на контрольном входе.

## Out of scope

Только открытые объекты. Настоящие часы не перематываются. Не изменять другие слои, нормативные документы и не расширять список файлов без пересмотра карты.

## Invariants

Состояние меняет только Engine. Проверить повтор, отказ без частичного эффекта и одинаковый результат при эквивалентных входах. Основания — `DB/Documentation/00-Process/CLAUDE.md:9–20` и `DB/Documentation/01-Requirements/EngineRequirements.md:18–66`. F2, F3, F4 в [grounding](../../Documentation.md).

## Tests

Будущие проверки в `tests/DeepSpaceSaga.Engine.Tests`. Имена методов фиксированы. В `CatalogMeetsCriterion` проверить основной результат AC-3, в `CatalogHandlesBoundary` — его граничный случай и сохранение инвариантов. При нескольких случаях использовать данные теста или проверки в том же классе. Полное имя класса — `DeepSpaceSaga.Engine.Tests.Orbital.Ep0054Us0002Tk0003Tests`. Выполнять в составе проверки истории.

```powershell
Set-Location 'D:/DeepSpaceSaga/DSS'
$run = 'D:/DeepSpaceSaga/artifacts/validation/ep-0054/us0002-tk0003-' + [guid]::NewGuid().ToString('N')
New-Item -ItemType Directory -Path $run -ErrorAction Stop | Out-Null
$env:DSS_VALIDATION_ROOT = $env:TEMP = $env:TMP = $run
$project = 'tests/DeepSpaceSaga.Engine.Tests'
dotnet build $project --artifacts-path "$run/build" -m:1 -nr:false
if ($LASTEXITCODE) { throw 'Build failed' }
dotnet format "$project/DeepSpaceSaga.Engine.Tests.csproj" --verify-no-changes --no-restore --include tests/DeepSpaceSaga.Engine.Tests/Orbital/Ep0054Us0002Tk0003Tests.cs
if ($LASTEXITCODE) { throw 'Test format failed' }
dotnet format 'src/DeepSpaceSaga.Engine/DeepSpaceSaga.Engine.csproj' --verify-no-changes --no-restore --include src/DeepSpaceSaga.Engine/Scenario/SolarSystemGenerator.cs src/DeepSpaceSaga.Engine/Scenario/AuroraSystem.cs src/DeepSpaceSaga.Engine/Scenario/OrbitalHierarchy.cs src/DeepSpaceSaga.Engine/SimulationEngine.SolarSystem.cs
if ($LASTEXITCODE) { throw 'Source format failed' }
$filter = 'FullyQualifiedName=DeepSpaceSaga.Engine.Tests.Orbital.Ep0054Us0002Tk0003Tests.CatalogMeetsCriterion|FullyQualifiedName=DeepSpaceSaga.Engine.Tests.Orbital.Ep0054Us0002Tk0003Tests.CatalogHandlesBoundary'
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

Вход дают перечисленные предшественники и таблица контекста. Выход — построить проверяемую систему новой игры. Точные границы и проверка заданы выше. Если исходная точка изменилась после среза, сверить её в Board до исполнения.
