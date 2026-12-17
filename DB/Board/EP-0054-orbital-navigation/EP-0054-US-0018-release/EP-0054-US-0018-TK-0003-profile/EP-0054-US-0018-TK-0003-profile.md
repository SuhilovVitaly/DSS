---
epic: EP-0054-orbital-navigation
story: EP-0054-US-0018-release
ticket: EP-0054-US-0018-TK-0003-profile
title: "Поставить согласованный набор параметров новой игры"
stage: approved
approval_kind: workflow
layer: content-data
depends_on: [EP-0054-US-0018-TK-0002-words]
files_touched: 4
serves: [AC-3]
created: 2026-12-14T15:01:29Z
revision: 1
---

# Поставить согласованный набор параметров новой игры

## Why

[US-0018 · Начать новую игру с орбитальной навигацией](../EP-0054-US-0018-release.md) · AC-3

Как игрок, я запускаю новую Aurora или процедурную систему с проверенным профилем, вижу понятные команды на своём языке и могу продолжить сохранённый рейс. На крупной карте поиск не блокирует управление.

**Проверяемый результат** — Рабочие настройки указывают на существующий согласованный профиль. Отсутствующая пара тяги и расхода отклоняется. Отключённый профиль не подменяет сохранённую модель.

## Decisions

D-1 · «Сделай эпик с сторисами и тикетами для внедрения предложенной тобой навигации» — поручение на планирование. Отдельных решений по этому тикету нет. Автоматическая готовность карты работ не утверждает родительскую историю.

## Assumptions

Включение ограничить новыми рабочими Aurora v2 и Default. Отдельный Demo проверять через тестовый профиль встреч. Прежние слоты и публичный профиль не переключать автоматически.

Предшественники — [EP-0054-US-0018-TK-0002-words](../../EP-0054-US-0018-release/EP-0054-US-0018-TK-0002-words/EP-0054-US-0018-TK-0002-words.md).

## Code context

Пути от корня DSS. Изменения ограничены 4 файлами вместе с тестами.

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Client/Data/Maps/orbital-navigation.json` | Новый файл | Обновить данные по схеме тикета |
| `src/DeepSpaceSaga.Client/Data/Modules/Engine/modules-engine.json` | `src/DeepSpaceSaga.Client/Data/Modules/Engine/modules-engine.json:2` · `"moduleImplementations": [` | Обновить данные по схеме тикета |
| `src/DeepSpaceSaga.Client/Settings.json` | `src/DeepSpaceSaga.Client/Settings.json:2` · `"typeData": {` | Обновить данные по схеме тикета |
| `tests/DeepSpaceSaga.Client.Tests/Orbital/Ep0054Us0018Tk0003Tests.cs` | Новый тест | `ProfileMeetsCriterion`, `ProfileHandlesBoundary` |

## Public API after the change

Предлагаемая схема для реализации — `Settings.orbitalNavigation → Data/Maps/orbital-navigation.json с version, enabledScenarios, bodies, drives, navigatorGrades, limits. Параметры двигателей в modules-engine.json.`.

## Implementation steps

1. Занести прошедшие калибровку величины по типам кораблей, радиусы, μ, уровни советов и лимиты поиска.
2. Разрешить профиль для новых Aurora v2 и Default после проверок матрицы, сохранить путь отключения для новых запусков.
3. Остальные сценарии подключать только после эквивалентной проверки.
4. Значения тяги и расхода задаются в modules-engine.json, drives связывает типы по ID без копирования величин.
5. Добавить оба именованных теста из таблицы и проверить AC-3 на контрольном входе.

## Out of scope

Не публиковать сборку и не менять настройки уже созданного мира. Включение ограничено проверенными сценариями. Не изменять другие слои, нормативные документы и не расширять список файлов без пересмотра карты.

## Invariants

Только поставляемые данные. Проверить штатное чтение, ссылки, отсутствие дублирующихся ключей и несовместимых значений. Основания — `DB/Documentation/00-Process/CLAUDE.md:9–20` и `DB/Documentation/01-Requirements/EngineRequirements.md:18–66`. F1, F4, F8 в [grounding](../../Documentation.md).

## Tests

Будущие проверки в `tests/DeepSpaceSaga.Client.Tests`. Имена методов фиксированы. В `ProfileMeetsCriterion` проверить основной результат AC-3, в `ProfileHandlesBoundary` — его граничный случай и сохранение инвариантов. При нескольких случаях использовать данные теста или проверки в том же классе. Полное имя класса — `DeepSpaceSaga.Client.Tests.Orbital.Ep0054Us0018Tk0003Tests`. Выполнять в составе проверки истории.

```powershell
Set-Location 'D:/DeepSpaceSaga/DSS'
$run = 'D:/DeepSpaceSaga/artifacts/validation/ep-0054/us0018-tk0003-' + [guid]::NewGuid().ToString('N')
New-Item -ItemType Directory -Path $run -ErrorAction Stop | Out-Null
$env:DSS_VALIDATION_ROOT = $env:TEMP = $env:TMP = $run
$project = 'tests/DeepSpaceSaga.Client.Tests'
dotnet build $project --artifacts-path "$run/build" -m:1 -nr:false
if ($LASTEXITCODE) { throw 'Build failed' }
dotnet format "$project/DeepSpaceSaga.Client.Tests.csproj" --verify-no-changes --no-restore --include tests/DeepSpaceSaga.Client.Tests/Orbital/Ep0054Us0018Tk0003Tests.cs
if ($LASTEXITCODE) { throw 'Test format failed' }
Get-Content -LiteralPath 'src/DeepSpaceSaga.Client/Data/Maps/orbital-navigation.json' -Raw | ConvertFrom-Json -AsHashtable -ErrorAction Stop | Out-Null
Get-Content -LiteralPath 'src/DeepSpaceSaga.Client/Data/Modules/Engine/modules-engine.json' -Raw | ConvertFrom-Json -AsHashtable -ErrorAction Stop | Out-Null
Get-Content -LiteralPath 'src/DeepSpaceSaga.Client/Settings.json' -Raw | ConvertFrom-Json -AsHashtable -ErrorAction Stop | Out-Null
$filter = 'FullyQualifiedName=DeepSpaceSaga.Client.Tests.Orbital.Ep0054Us0018Tk0003Tests.ProfileMeetsCriterion|FullyQualifiedName=DeepSpaceSaga.Client.Tests.Orbital.Ep0054Us0018Tk0003Tests.ProfileHandlesBoundary'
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

Вход дают перечисленные предшественники и таблица контекста. Выход — поставить согласованный набор параметров новой игры. Точные границы и проверка заданы выше. Если исходная точка изменилась после среза, сверить её в Board до исполнения.
