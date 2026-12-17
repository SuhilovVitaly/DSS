---
epic: EP-0055-navigation-commands
story: EP-0055-US-0007-match
ticket: EP-0055-US-0007-TK-0002-execute-matchvelocity
title: "Проверить полную синхронизацию по правилам Dock"
stage: implemented
layer: engine
test_project: DeepSpaceSaga.Engine.Tests
depends_on: [EP-0055-US-0007-TK-0001-velocity-plan]
files_touched: 4
serves: [AC-1, AC-2, AC-3, AC-4]
created: 2026-12-14T16:13:12Z
previous_approval: workflow
revision: 4
approval: workflow
updated: 2026-12-17T08:47:24Z
---

# Проверить полную синхронизацию по правилам Dock

## Why

[US-0007](../EP-0055-US-0007-match.md) · [EP-0055](../../Documentation.md) · Входные тикеты — [EP-0055/US-0007/TK-0001](../EP-0055-US-0007-TK-0001-velocity-plan/EP-0055-US-0007-TK-0001-velocity-plan.md).

Как капитан, я использую Match Velocity для одновременного выравнивания скорости и направления с целью. Для частичной коррекции оставляю Speed Synchronization и Direction Synchronization. Вижу остаточную относительную скорость. Диспетчер показывает каждый шаг отдельно.

Не заменять ручную последовательность урока одной автоматической командой. Согласование не выдаёт разрешение порта.

## Decisions

Историческое утверждение US-0007 от 2026-12-14T15:40:45Z — «утверждаю».

[Поручение D-4](../../Documentation.md#сокращение-команд) — сократить и оптимизировать команды.

2026-12-16T07:35:30Z · «Создай все без моего утверждения и дай мне результат как саммари сторис с пояснением того что в них». Поручение относится к подготовке полного плана. Индивидуального согласования содержания не было.

2026-12-17T08:47:24Z · D-5. «Давай переделаем эпик 55 по твоим рекомендациям. Обнови все сторисы и тикеты и проверь, что нужно изменить в эпике 56 с учетом новых команд.»

## Assumptions

Граница текущей истории. Одна «Синхронизация» с выбором составляющих. Для двух частичных вариантов сохранить используемые уроком входы и штатную проверку результата.

A-1. Применять подтверждённую позу на времени движения и передавать причину через состояние приказа или штатную квитанцию. Схема данных приведена в [US-0001/TK-0001](../../EP-0055-US-0001-orders/EP-0055-US-0001-TK-0001-flight-dto/EP-0055-US-0001-TK-0001-flight-dto.md).

## Code context

Пути от корня DSS. Исходные ориентиры сверены по рабочему дереву при HEAD `cb376a7fd`. Новые файлы зависимостей должны появиться к началу тикета.

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Engine/SimulationEngine.FlightOrders.cs` | Запланирован в `EP-0055-US-0001-TK-0003-orders` | Подключить MatchVelocity к проверке, прерыванию и продвижению приказа |
| `src/DeepSpaceSaga.Engine/SimulationEngine.MatchVelocity.cs` | Новый файл в этом тикете | Согласовать обе оси через VelocityPlan |
| `src/DeepSpaceSaga.Engine/SimulationEngine.cs` | `src/DeepSpaceSaga.Engine/SimulationEngine.cs:2752` · Проверки Dock и открытие диалога | Выделить из проверки Dock чистое условие кинематической совместимости в один момент |
| `tests/DeepSpaceSaga.Engine.Tests/Ep0055Us0007Tk0002Tests.cs` | Новый файл в этом тикете | Именованные тесты результата |

## Public API after the change

No API change. Изменения ограничены внутренней реализацией и тестами.

## Implementation steps

1. `SimulationEngine.FlightOrders.cs` — Подключить MatchVelocity к проверке, прерыванию и продвижению приказа. Сверять ID владельца и актуальность цели до каждого шага.
2. `SimulationEngine.MatchVelocity.cs` — Согласовать обе оси через VelocityPlan. При превышении максимума вернуть явный исход. При потере цели остановить управление. Проверить неподвижную станцию, орбитальную станцию и встречный корабль.
3. `SimulationEngine.cs` — Выделить из проверки Dock чистое условие кинематической совместимости в один момент. Применить его к Match Velocity без проверки дистанции и без запуска диалога. Сохранить прежние однокомпонентные синхронизации и их пределы. Использовать пороги из `src/DeepSpaceSaga.Engine/SimulationEngine.cs:2786–2802`.
4. `Ep0055Us0007Tk0002Tests.cs` — Добавить проверки `PartialSyncPreserved`, `MatchAtSameTime`, `UnreachableNeverDocks`.
5. В пределах перечисленных файлов выполнить проверку D-5. Не заменять ручную последовательность урока одной автоматической командой. Согласование не выдаёт разрешение порта. В Ep0055Us0007Tk0002Tests.cs добавить отдельный [Fact] TutorialModesEngine.

## Out of scope

Не ускорять старые циклы и не инициировать стыковку. Не изменять файлы других слоёв и нормативные документы.

## Invariants

Движок проверяет владельца, цель, модуль и ресурсы. Повторная доставка не повторяет эффект. Источник — `DB/Documentation/01-Requirements/EngineRequirements.md:50–66`.

Разовое выравнивание не удерживает строй. Новая команда учитывает ограничения двигателя. Изменения старых мгновенных синхронизаций требуют отдельного решения.

## Tests

Целевые критерии истории для проверки своей части результата

- **AC-1.** При одинаковой скорости и противоположных курсах синхронизация только скорости не убирает расхождение, синхронизация только направления не меняет величины скорости. Общая команда согласует обе составляющие.
- **AC-2.** При разгоне, торможении и повороте Match Velocity учитывает ограничения двигателя и уточняет скорость и курс цели. Игрок видит остаточную относительную скорость. В момент завершения обе составляющие движения соответствуют штатному допуску синхронизации для стыковки. У орбитальной станции проверяется движение в этот же момент, у неподвижной — полная остановка и требуемый Dock курс. Команда завершается без автоматической стыковки.
- **AC-3.** Если цель быстрее доступного максимума, полное совпадение не заявляется. Старая синхронизация скорости сохраняет ограничение максимума. Исчезновение цели не создаёт автоматической стыковки.

Добавить отдельные методы [Fact] без параметров в `DeepSpaceSaga.Engine.Tests.Ep0055Us0007Tk0002Tests`. Сравнить паузу, ×1 и ×100 в один момент движения. Сверить непрерывный проход с сохранением и продолжением. Проверить отсутствие двойного расхода, повторной доставки эффекта и новых управляющих импульсов отменённого приказа. Сохранить движение по инерции. Ориентир для тестовой среды — `tests/DeepSpaceSaga.Engine.Tests/EngineCommandTests.cs:197–244`.

- **AC-4.** `TutorialModesEngine` — Не заменять ручную последовательность урока одной автоматической командой. Согласование не выдаёт разрешение порта.

**Общий сценарий.** Обычное нажатие согласует обе составляющие. В меню можно выбрать одну. В первом уроке видны оба частичных действия сразу, общая команда не пропускает учебные шаги.

Будущая проверка из корня DSS. Предел дерева процесса 300000 мс.

```powershell
Set-Location 'D:/DeepSpaceSaga/DSS'
$run = 'D:/DeepSpaceSaga/artifacts/validation/ep-0055-us0007-tk0002/' + [guid]::NewGuid().ToString('N')
New-Item -ItemType Directory -Path $run -ErrorAction Stop | Out-Null
$env:DSS_VALIDATION_ROOT = $run
$env:ArtifactsPath = "$run/build"
$env:UseArtifactsOutput = "true"
$env:TEMP = $run
$env:TMP = $run
dotnet build tests/DeepSpaceSaga.Engine.Tests/DeepSpaceSaga.Engine.Tests.csproj -c Release --artifacts-path "$run/build" -m:1 -nr:false
if ($LASTEXITCODE -ne 0) { throw 'Build failed' }
dotnet format src/DeepSpaceSaga.Engine/DeepSpaceSaga.Engine.csproj --verify-no-changes --no-restore --include src/DeepSpaceSaga.Engine/SimulationEngine.FlightOrders.cs src/DeepSpaceSaga.Engine/SimulationEngine.MatchVelocity.cs src/DeepSpaceSaga.Engine/SimulationEngine.cs --report "$run/format-0"
if ($LASTEXITCODE -ne 0) { throw 'Format failed' }
dotnet format tests/DeepSpaceSaga.Engine.Tests/DeepSpaceSaga.Engine.Tests.csproj --verify-no-changes --no-restore --include tests/DeepSpaceSaga.Engine.Tests/Ep0055Us0007Tk0002Tests.cs --report "$run/format-1"
if ($LASTEXITCODE -ne 0) { throw 'Format failed' }
$dll = "$run/build/bin/DeepSpaceSaga.Engine.Tests/release/DeepSpaceSaga.Engine.Tests.dll"
$filter = 'FullyQualifiedName=DeepSpaceSaga.Engine.Tests.Ep0055Us0007Tk0002Tests.PartialSyncPreserved|FullyQualifiedName=DeepSpaceSaga.Engine.Tests.Ep0055Us0007Tk0002Tests.MatchAtSameTime|FullyQualifiedName=DeepSpaceSaga.Engine.Tests.Ep0055Us0007Tk0002Tests.UnreachableNeverDocks|FullyQualifiedName=DeepSpaceSaga.Engine.Tests.Ep0055Us0007Tk0002Tests.TutorialModesEngine'
$proc = Start-Process dotnet -WindowStyle Hidden -PassThru -ArgumentList @('test',$dll,'--filter',$filter,'--results-directory',$run,'--logger','trx;LogFileName=focused.trx')
if (-not $proc.WaitForExit(300000)) { $proc.Kill($true); $proc.WaitForExit(); throw 'Timeout 300000 ms' }
if ($proc.ExitCode -ne 0) { throw 'Tests failed' }
$trx = [xml](Get-Content -Raw -LiteralPath "$run/focused.trx")
if ([int]$trx.TestRun.ResultSummary.Counters.passed -ne 4) { throw 'Missing or skipped test' }
```

## Definition of Done

- Изменения ограничены файлами из Code context. Выполнены все шаги, сохранены границы API и инварианты.
- Для AC-1, AC-2, AC-3, AC-4 в пределах engine зафиксированы ожидаемый и фактический результаты. Все именованные тесты обнаружены и прошли без пропусков.
- Сборка и проверка форматирования проходят. Исходные сбои воспроизведены и описаны отдельно, если они есть.
- Нет скрытых правок или открытых блокирующих решений. Приложены diff и путь к TRX. Проверка в игре оформляется отдельно владельцем.

## Self-containment check

Цель, исходные точки кода, разрешённые файлы, границы изменений и команды проверки перечислены выше. Входы предыдущих тикетов перечислены в зависимостях. При несовпадении базы сверить указанные символы и зафиксировать расхождение в Board.

## Исполнение

Dock и полная синхронизация используют общее условие кинематики. Без подхода и диалога. При первой стыковке Aurora полная команда отклоняется в учебной зоне, обе ручные команды остаются доступны.

Release DeepSpaceSaga.Engine.Tests, dotnet format whitespace --folder --include (изменённые C#), git diff --check — PASS. Тесты NOT RUN до общего прогона US-0007. Игра — оператор.

Проверка истории на 05aa1a9dc9dee49d57e6e994db21aa63bb45b9d9 — PASS для 4 именованных методов. См. [реестр](../../Tickets.md). Игровая проверка открыта.
