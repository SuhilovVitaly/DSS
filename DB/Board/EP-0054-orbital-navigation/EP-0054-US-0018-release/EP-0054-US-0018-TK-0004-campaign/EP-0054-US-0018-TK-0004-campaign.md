---
epic: EP-0054-orbital-navigation
story: EP-0054-US-0018-release
ticket: EP-0054-US-0018-TK-0004-campaign
title: "Проверить запуск и продолжение через штатную сессию"
stage: approved
approval_kind: workflow
layer: local-client
depends_on: [EP-0054-US-0018-TK-0003-profile]
files_touched: 4
serves: [AC-4]
created: 2026-12-14T15:01:29Z
revision: 1
---

# Проверить запуск и продолжение через штатную сессию

## Why

[US-0018 · Начать новую игру с орбитальной навигацией](../EP-0054-US-0018-release.md) · AC-4

Как игрок, я запускаю новую Aurora или процедурную систему с проверенным профилем, вижу понятные команды на своём языке и могу продолжить сохранённый рейс. На крупной карте поиск не блокирует управление.

**Проверяемый результат** — Из настроек воспроизводятся путь Aurora до 17б и рейс между районами с загрузкой на торможении. Сломанный профиль не оставляет частично созданного мира, прежний слот продолжает прежний полёт.

## Decisions

D-1 · «Сделай эпик с сторисами и тикетами для внедрения предложенной тобой навигации» — поручение на планирование. Отдельных решений по этому тикету нет. Автоматическая готовность карты работ не утверждает родительскую историю.

## Assumptions

Включение ограничить новыми рабочими Aurora v2 и Default. Отдельный Demo проверять через тестовый профиль встреч. Прежние слоты и публичный профиль не переключать автоматически.

Предшественники — [EP-0054-US-0018-TK-0003-profile](../../EP-0054-US-0018-release/EP-0054-US-0018-TK-0003-profile/EP-0054-US-0018-TK-0003-profile.md).

## Code context

Пути от корня DSS. Изменения ограничены 4 файлами вместе с тестами.

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Engine.LocalClient/LocalGameSessionConnection.cs` | `src/DeepSpaceSaga.Engine.LocalClient/LocalGameSessionConnection.cs:158` · `SendCommandAsync` | Проверить запуск и продолжение через штатную сессию |
| `src/DeepSpaceSaga.Engine.LocalClient/SaveSlotRepository.cs` | `src/DeepSpaceSaga.Engine.LocalClient/SaveSlotRepository.cs:12` · `DefeatFile(…)` | Ограничить изменения задачей «Проверить запуск и продолжение через штатную сессию» |
| `src/DeepSpaceSaga.Engine.LocalClient/LocalGameSessionConnection.ScenarioPoints.cs` | `src/DeepSpaceSaga.Engine.LocalClient/LocalGameSessionConnection.ScenarioPoints.cs:8` · `ListScenarioPointsAsync(…)` | Ограничить изменения задачей «Проверить запуск и продолжение через штатную сессию» |
| `tests/DeepSpaceSaga.Engine.Tests/Orbital/Ep0054Us0018Tk0004Tests.cs` | Новый тест | `CampaignMeetsCriterion`, `CampaignHandlesBoundary` |

## Public API after the change

No API change. Сохранить внешние сигнатуры и существующие значения по умолчанию.

## Implementation steps

1. Проверить выбор профиля при New Game, повторе урока, загрузке и входе через контрольную точку.
2. Пройти в headless сессии два маршрута на фиксированных seed.
3. При ошибке загрузки оставить прежнюю сессию открытой.
4. Добавить оба именованных теста из таблицы и проверить AC-4 на контрольном входе.

## Out of scope

Не публиковать сборку и не менять настройки уже созданного мира. Включение ограничено проверенными сценариями. Не изменять другие слои, нормативные документы и не расширять список файлов без пересмотра карты.

## Invariants

Использовать штатную локальную сессию в Engine.Tests, без окна игры. Проверить отмену, смену сессии и ошибку чтения. Основания — `DB/Documentation/00-Process/CLAUDE.md:9–20` и `DB/Documentation/01-Requirements/EngineRequirements.md:18–66`. F1, F4, F8 в [grounding](../../Documentation.md).

## Tests

Будущие проверки в `tests/DeepSpaceSaga.Engine.Tests`. Имена методов фиксированы. В `CampaignMeetsCriterion` проверить основной результат AC-4, в `CampaignHandlesBoundary` — его граничный случай и сохранение инвариантов. При нескольких случаях использовать данные теста или проверки в том же классе. Полное имя класса — `DeepSpaceSaga.Engine.Tests.Orbital.Ep0054Us0018Tk0004Tests`. Выполнять в составе проверки истории.

```powershell
Set-Location 'D:/DeepSpaceSaga/DSS'
$run = 'D:/DeepSpaceSaga/artifacts/validation/ep-0054/us0018-tk0004-' + [guid]::NewGuid().ToString('N')
New-Item -ItemType Directory -Path $run -ErrorAction Stop | Out-Null
$env:DSS_VALIDATION_ROOT = $env:TEMP = $env:TMP = $run
$project = 'tests/DeepSpaceSaga.Engine.Tests'
dotnet build $project --artifacts-path "$run/build" -m:1 -nr:false
if ($LASTEXITCODE) { throw 'Build failed' }
dotnet format "$project/DeepSpaceSaga.Engine.Tests.csproj" --verify-no-changes --no-restore --include tests/DeepSpaceSaga.Engine.Tests/Orbital/Ep0054Us0018Tk0004Tests.cs
if ($LASTEXITCODE) { throw 'Test format failed' }
dotnet format 'src/DeepSpaceSaga.Engine.LocalClient/DeepSpaceSaga.Engine.LocalClient.csproj' --verify-no-changes --no-restore --include src/DeepSpaceSaga.Engine.LocalClient/LocalGameSessionConnection.cs src/DeepSpaceSaga.Engine.LocalClient/SaveSlotRepository.cs src/DeepSpaceSaga.Engine.LocalClient/LocalGameSessionConnection.ScenarioPoints.cs
if ($LASTEXITCODE) { throw 'Source format failed' }
$filter = 'FullyQualifiedName=DeepSpaceSaga.Engine.Tests.Orbital.Ep0054Us0018Tk0004Tests.CampaignMeetsCriterion|FullyQualifiedName=DeepSpaceSaga.Engine.Tests.Orbital.Ep0054Us0018Tk0004Tests.CampaignHandlesBoundary'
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

Вход дают перечисленные предшественники и таблица контекста. Выход — проверить запуск и продолжение через штатную сессию. Точные границы и проверка заданы выше. Если исходная точка изменилась после среза, сверить её в Board до исполнения.
