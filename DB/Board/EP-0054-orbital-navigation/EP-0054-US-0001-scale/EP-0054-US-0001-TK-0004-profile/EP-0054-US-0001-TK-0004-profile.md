---
epic: EP-0054-orbital-navigation
story: EP-0054-US-0001-scale
ticket: EP-0054-US-0001-TK-0004-profile
title: "Изолировать экспериментальный профиль новой игры"
stage: approved
approval_kind: workflow
layer: engine
depends_on: [EP-0054-US-0001-TK-0003-matrix]
files_touched: 5
serves: [AC-4]
created: 2026-12-14T15:01:29Z
revision: 1
---

# Изолировать экспериментальный профиль новой игры

## Why

[US-0001 · Проверить темп перелётов до смены физики](../EP-0054-US-0001-scale.md) · AC-4

Как автор сценария, я сравниваю три режима тяги на одном старте и вижу, где обучение становится слишком длинным или опасным. Получаю воспроизводимую таблицу с временем, расходом и остатком после торможения.

**Проверяемый результат** — При отсутствии ссылки запускается прежнее движение. Тестовый профиль действует только в отмеченной новой игре. Неизвестная версия отклоняется без замены сессии.

## Decisions

D-1 · «Сделай эпик с сторисами и тикетами для внедрения предложенной тобой навигации» — поручение на планирование. Отдельных решений по этому тикету нет. Автоматическая готовность карты работ не утверждает родительскую историю.

## Assumptions

Точность эталона проверять на числах, а время обучения — по часам сессии. При провале матрицы оставить штатные настройки и записать набор причин.

Предшественники — [EP-0054-US-0001-TK-0003-matrix](../../EP-0054-US-0001-scale/EP-0054-US-0001-TK-0003-matrix/EP-0054-US-0001-TK-0003-matrix.md).

## Code context

Пути от корня DSS. Изменения ограничены 5 файлами вместе с тестами.

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Engine/Content/EngineContentLoader.cs` | `src/DeepSpaceSaga.Engine/Content/EngineContentLoader.cs:198` · `BuildRegistry` | Прочитать и проверить только затронутые данные |
| `src/DeepSpaceSaga.Engine/Content/GameDataRegistry.cs` | `src/DeepSpaceSaga.Engine/Content/GameDataRegistry.cs:10` · `internal sealed class GameDataRegistry` | Ограничить изменения задачей «Изолировать экспериментальный профиль новой игры» |
| `src/DeepSpaceSaga.Engine/Content/OrbitalProfile.cs` | Новый файл | Ограничить изменения задачей «Изолировать экспериментальный профиль новой игры» |
| `src/DeepSpaceSaga.Engine/SimulationEngine.cs` | `src/DeepSpaceSaga.Engine/SimulationEngine.cs:237` · `LoadScenario` | Подключить обработку к указанной точке входа |
| `tests/DeepSpaceSaga.Engine.Tests/Orbital/Ep0054Us0001Tk0004Tests.cs` | Новый тест | `ProfileMeetsCriterion`, `ProfileHandlesBoundary` |

## Public API after the change

Предлагаемая схема для реализации — `Settings.orbitalNavigation? → относительный путь к JSON {version,enabledScenarios,bodies,drives,navigatorGrades,limits}. За пределами каталога пакета чтение запрещено.`.

## Implementation steps

1. Загрузить необязательную ссылку orbitalNavigation из настроек, валидировать схему, конечность, единицы, сценарий и версию.
2. Передать в подготовку нового мира только для включённого пакета.
3. До поставки данных использовать тестовые входы.
4. Добавить оба именованных теста из таблицы и проверить AC-4 на контрольном входе.

## Out of scope

Условный эталон Terra и мгновенные импульсы не утверждают баланс. Не изменять другие слои, нормативные документы и не расширять список файлов без пересмотра карты.

## Invariants

Состояние меняет только Engine. Проверить повтор, отказ без частичного эффекта и одинаковый результат при эквивалентных входах. Основания — `DB/Documentation/00-Process/CLAUDE.md:9–20` и `DB/Documentation/01-Requirements/EngineRequirements.md:18–66`. F1, F4 в [grounding](../../Documentation.md).

## Tests

Будущие проверки в `tests/DeepSpaceSaga.Engine.Tests`. Имена методов фиксированы. В `ProfileMeetsCriterion` проверить основной результат AC-4, в `ProfileHandlesBoundary` — его граничный случай и сохранение инвариантов. При нескольких случаях использовать данные теста или проверки в том же классе. Полное имя класса — `DeepSpaceSaga.Engine.Tests.Orbital.Ep0054Us0001Tk0004Tests`. Выполнять в составе проверки истории.

```powershell
Set-Location 'D:/DeepSpaceSaga/DSS'
$run = 'D:/DeepSpaceSaga/artifacts/validation/ep-0054/us0001-tk0004-' + [guid]::NewGuid().ToString('N')
New-Item -ItemType Directory -Path $run -ErrorAction Stop | Out-Null
$env:DSS_VALIDATION_ROOT = $env:TEMP = $env:TMP = $run
$project = 'tests/DeepSpaceSaga.Engine.Tests'
dotnet build $project --artifacts-path "$run/build" -m:1 -nr:false
if ($LASTEXITCODE) { throw 'Build failed' }
dotnet format "$project/DeepSpaceSaga.Engine.Tests.csproj" --verify-no-changes --no-restore --include tests/DeepSpaceSaga.Engine.Tests/Orbital/Ep0054Us0001Tk0004Tests.cs
if ($LASTEXITCODE) { throw 'Test format failed' }
dotnet format 'src/DeepSpaceSaga.Engine/DeepSpaceSaga.Engine.csproj' --verify-no-changes --no-restore --include src/DeepSpaceSaga.Engine/Content/EngineContentLoader.cs src/DeepSpaceSaga.Engine/Content/GameDataRegistry.cs src/DeepSpaceSaga.Engine/Content/OrbitalProfile.cs src/DeepSpaceSaga.Engine/SimulationEngine.cs
if ($LASTEXITCODE) { throw 'Source format failed' }
$filter = 'FullyQualifiedName=DeepSpaceSaga.Engine.Tests.Orbital.Ep0054Us0001Tk0004Tests.ProfileMeetsCriterion|FullyQualifiedName=DeepSpaceSaga.Engine.Tests.Orbital.Ep0054Us0001Tk0004Tests.ProfileHandlesBoundary'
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

Вход дают перечисленные предшественники и таблица контекста. Выход — изолировать экспериментальный профиль новой игры. Точные границы и проверка заданы выше. Если исходная точка изменилась после среза, сверить её в Board до исполнения.
