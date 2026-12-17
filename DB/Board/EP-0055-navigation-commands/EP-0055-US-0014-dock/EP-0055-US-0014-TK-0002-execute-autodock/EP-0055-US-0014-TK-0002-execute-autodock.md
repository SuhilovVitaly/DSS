---
epic: EP-0055-navigation-commands
story: EP-0055-US-0014-dock
ticket: EP-0055-US-0014-TK-0002-execute-autodock
title: "Разрешить один штатный запрос Dock после подхода"
stage: implemented
layer: engine
test_project: DeepSpaceSaga.Engine.Tests
depends_on: [EP-0055-US-0014-TK-0001-dock-plan]
files_touched: 6
serves: [AC-1, AC-2, AC-3, AC-4]
created: 2026-12-14T16:13:12Z
previous_approval: workflow
revision: 4
approval: workflow
updated: 2026-12-17T08:47:24Z
---

# Разрешить один штатный запрос Dock после подхода

## Why

[US-0014](../EP-0055-US-0014-dock.md) · [EP-0055](../../Documentation.md) · Входные тикеты — [EP-0055/US-0014/TK-0001](../EP-0055-US-0014-TK-0001-dock-plan/EP-0055-US-0014-TK-0001-dock-plan.md).

Как капитан, я выбираю Auto Dock у известной станции. Корабль проверяет доступность станции, рассчитывает траекторию, самостоятельно разгоняется с места, корректирует курс и заранее тормозит. После Match Velocity он отправляет один обычный запрос Dock. Я решаю, принимать ли условия порта. При готовности станции я могу сразу перейти к запросу.

Выделить общий вход AutoDock и один ID запроса для маршрута и прямого выбора. Перенос прежнего сценарного запуска завершает TK-0005.

## Decisions

Историческое утверждение US-0014 от 2026-12-14T15:50:16Z — «утверждаю».

[Поручение D-4](../../Documentation.md#сокращение-команд) — сократить и оптимизировать команды.

2026-12-16T07:35:30Z · «Создай все без моего утверждения и дай мне результат как саммари сторис с пояснением того что в них». Поручение относится к подготовке полного плана. Индивидуального согласования содержания не было.

2026-12-17T08:47:24Z · D-5. «Давай переделаем эпик 55 по твоим рекомендациям. Обнови все сторисы и тикеты и проверь, что нужно изменить в эпике 56 с учетом новых команд.»

## Assumptions

Граница текущей истории. В единой «Стыковке» сохранить ручной запрос и автоматический подход после урока. Обобщать действующий сценарий «Авроры» без второй очереди запросов и запуска старого выхода за кормой.

A-1. Применять подтверждённую позу на времени движения и передавать причину через состояние приказа или штатную квитанцию. Схема данных приведена в [US-0001/TK-0001](../../EP-0055-US-0001-orders/EP-0055-US-0001-TK-0001-flight-dto/EP-0055-US-0001-TK-0001-flight-dto.md).

## Code context

Пути от корня DSS. Исходные ориентиры сверены по рабочему дереву при HEAD `cb376a7fd`. Новые файлы зависимостей должны появиться к началу тикета.

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Engine/SimulationEngine.AuroraDock.cs` | Расширение при исполнении | Передать единственный запрос после фиксации часов в существующем FinishDockStep и сохранить результат повторной проверки. |
| `src/DeepSpaceSaga.Engine/SimulationEngine.FlightOrders.cs` | Запланирован в `EP-0055-US-0001-TK-0003-orders` | Подключить AutoDock к проверке, прерыванию и продвижению приказа |
| `src/DeepSpaceSaga.Engine/SimulationEngine.AutoDock.cs` | Новый файл в этом тикете | При старте проверить запрет сценария, доступ, назначение, тип станции и готовность модулей |
| `src/DeepSpaceSaga.Engine/SimulationEngine.cs` | `src/DeepSpaceSaga.Engine/SimulationEngine.cs:2752` · Проверки Dock и открытие диалога | Разделить неизменные условия допуска и динамическую проверку дальности и синхронизации |
| `src/DeepSpaceSaga.Engine/SimulationEngine.FlightSave.cs` | Запланирован в `EP-0055-US-0001-TK-0004-persist` | Сохранить ID, стадию ожидания и связь с активным диалогом |
| `tests/DeepSpaceSaga.Engine.Tests/Ep0055Us0014Tk0002Tests.cs` | Новый файл в этом тикете | Именованные тесты результата |

## Public API after the change

No API change. Изменения ограничены внутренней реализацией и тестами.

## Implementation steps

1. `SimulationEngine.FlightOrders.cs` — Подключить AutoDock к проверке, прерыванию и продвижению приказа. Сверять ID владельца и актуальность цели до каждого шага.
2. `SimulationEngine.AutoDock.cs` — При старте проверить запрет сценария, доступ, назначение, тип станции и готовность модулей. Для главы Aurora опереться на FirstDocked. При исчерпании топлива, потере контакта или ручном управлении остановиться. После DockPlan запросить проверку на одном времени и сохранить уникальный ID запроса. Для условия обучения использовать уже записанный признак из `src/DeepSpaceSaga.Engine/SimulationEngine.StoryFlow.cs:76–80`.
3. `SimulationEngine.cs` — Разделить неизменные условия допуска и динамическую проверку дальности и синхронизации. Вызвать TryStartNavigationCommand для модуля навигации один раз, включая старт в зоне. На границе 200 км применять действующее правило. Сохранить решение оператора, обычный Dock и движение после Undock. Передать в проекцию доступность Auto Dock, причину и дальность из определения Dock, не раскрывая скрытых станций.
4. `SimulationEngine.FlightSave.cs` — Сохранить ID, стадию ожидания и связь с активным диалогом. Отказ или загрузка не создают повторного запроса и нового резерва.
5. `Ep0055Us0014Tk0002Tests.cs` — Добавить проверки `InsideAndBoundary`, `WrongDestinationOrBase`, `RejectedOnce`, `OwnerConsent`.
6. В пределах перечисленных файлов выполнить проверку D-5. Выделить общий вход AutoDock и один ID запроса для маршрута и прямого выбора. Перенос прежнего сценарного запуска завершает TK-0005. В Ep0055Us0014Tk0002Tests.cs добавить отдельный [Fact] OnePortRequestEngine.

## Out of scope

Не принимать условия порта за капитана и не менять тарифы. Не изменять файлы других слоёв и нормативные документы.

## Invariants

Движок проверяет владельца, цель, модуль и ресурсы. Повторная доставка не повторяет эффект. Источник — `DB/Documentation/01-Requirements/EngineRequirements.md:50–66`.

Автоматизация останавливается на обязательном диалоге. В обучении Aurora первую стыковку игрок выполняет вручную. Auto Dock открывается после её успешного завершения. Вход в зону станции или отказ оператора команду не открывает.

## Tests

Целевые критерии истории для проверки своей части результата

- **AC-1.** Проверить неподвижную и орбитальную станции. Запрос возможен только после проверки фактической дальности и синхронизации в один момент. На границе 200 км штатная проверка доступна, за ней запрос преждевременен.
- **AC-2.** Внутри зоны пропустить лишний заход. Если движение уже синхронизировано, сразу запросить стыковку. При запрете доступа, неверной станции рейса, базе ИИ, отказе оператора или отмене нет повторного запроса, оплаты и обхода ограничений. При отказе станции уведомить игрока. Нехватка топлива прерывает манёвр с предупреждением, ручное вмешательство отменяет автоматическое управление.
- **AC-3.** Обычные Dock и Undock остаются доступны по правилам сценария. После согласия выполняется одна стыковка. Отстыковка сохраняет движение станции и резервирует топливо только по правилам текущего рейса.

Добавить отдельные методы [Fact] без параметров в `DeepSpaceSaga.Engine.Tests.Ep0055Us0014Tk0002Tests`. Сравнить паузу, ×1 и ×100 в один момент движения. Сверить непрерывный проход с сохранением и продолжением. Проверить отсутствие двойного расхода, повторной доставки эффекта и новых управляющих импульсов отменённого приказа. Сохранить движение по инерции. Ориентир для тестовой среды — `tests/DeepSpaceSaga.Engine.Tests/EngineCommandTests.cs:197–244`.

- **AC-4.** `OnePortRequestEngine` — Выделить общий вход AutoDock и один ID запроса для маршрута и прямого выбора. Перенос прежнего сценарного запуска завершает TK-0005.

**Общий сценарий.** Открыть станцию из карты и через финиш маршрута. Первый визит требует ручных действий. После разблокировки предложить автоподход, при готовности запрос, после согласия отстыковку. Оба пути используют один запрос, в том числе при загрузке.

Будущая проверка из корня DSS. Предел дерева процесса 300000 мс.

```powershell
Set-Location 'D:/DeepSpaceSaga/DSS'
$run = 'D:/DeepSpaceSaga/artifacts/validation/ep-0055-us0014-tk0002/' + [guid]::NewGuid().ToString('N')
New-Item -ItemType Directory -Path $run -ErrorAction Stop | Out-Null
$env:DSS_VALIDATION_ROOT = $run
$env:ArtifactsPath = "$run/build"
$env:UseArtifactsOutput = "true"
$env:TEMP = $run
$env:TMP = $run
dotnet build tests/DeepSpaceSaga.Engine.Tests/DeepSpaceSaga.Engine.Tests.csproj -c Release --artifacts-path "$run/build" -m:1 -nr:false
if ($LASTEXITCODE -ne 0) { throw 'Build failed' }
dotnet format src/DeepSpaceSaga.Engine/DeepSpaceSaga.Engine.csproj --verify-no-changes --no-restore --include src/DeepSpaceSaga.Engine/SimulationEngine.FlightOrders.cs src/DeepSpaceSaga.Engine/SimulationEngine.AutoDock.cs src/DeepSpaceSaga.Engine/SimulationEngine.cs src/DeepSpaceSaga.Engine/SimulationEngine.FlightSave.cs --report "$run/format-0"
if ($LASTEXITCODE -ne 0) { throw 'Format failed' }
dotnet format tests/DeepSpaceSaga.Engine.Tests/DeepSpaceSaga.Engine.Tests.csproj --verify-no-changes --no-restore --include tests/DeepSpaceSaga.Engine.Tests/Ep0055Us0014Tk0002Tests.cs --report "$run/format-1"
if ($LASTEXITCODE -ne 0) { throw 'Format failed' }
$dll = "$run/build/bin/DeepSpaceSaga.Engine.Tests/release/DeepSpaceSaga.Engine.Tests.dll"
$filter = 'FullyQualifiedName=DeepSpaceSaga.Engine.Tests.Ep0055Us0014Tk0002Tests.InsideAndBoundary|FullyQualifiedName=DeepSpaceSaga.Engine.Tests.Ep0055Us0014Tk0002Tests.WrongDestinationOrBase|FullyQualifiedName=DeepSpaceSaga.Engine.Tests.Ep0055Us0014Tk0002Tests.RejectedOnce|FullyQualifiedName=DeepSpaceSaga.Engine.Tests.Ep0055Us0014Tk0002Tests.OwnerConsent|FullyQualifiedName=DeepSpaceSaga.Engine.Tests.Ep0055Us0014Tk0002Tests.OnePortRequestEngine'
$proc = Start-Process dotnet -WindowStyle Hidden -PassThru -ArgumentList @('test',$dll,'--filter',$filter,'--results-directory',$run,'--logger','trx;LogFileName=focused.trx')
if (-not $proc.WaitForExit(300000)) { $proc.Kill($true); $proc.WaitForExit(); throw 'Timeout 300000 ms' }
if ($proc.ExitCode -ne 0) { throw 'Tests failed' }
$trx = [xml](Get-Content -Raw -LiteralPath "$run/focused.trx")
if ([int]$trx.TestRun.ResultSummary.Counters.passed -ne 5) { throw 'Missing or skipped test' }
```

## Definition of Done

- Изменения ограничены файлами из Code context. Выполнены все шаги, сохранены границы API и инварианты.
- Для AC-1, AC-2, AC-3, AC-4 в пределах engine зафиксированы ожидаемый и фактический результаты. Все именованные тесты обнаружены и прошли без пропусков.
- Сборка и проверка форматирования проходят. Исходные сбои воспроизведены и описаны отдельно, если они есть.
- Нет скрытых правок или открытых блокирующих решений. Приложены diff и путь к TRX. Проверка в игре оформляется отдельно владельцем.

## Self-containment check

Цель, исходные точки кода, разрешённые файлы, границы изменений и команды проверки перечислены выше. Входы предыдущих тикетов перечислены в зависимостях. При несовпадении базы сверить указанные символы и зафиксировать расхождение в Board.

## Исполнение

Разделены проверка допуска и штатный запрос при достижении зоны. Остановка в момент готовности, один ID запроса и сверка фактической стыковки после диалога.

Release DeepSpaceSaga.Engine.Tests, dotnet format whitespace --folder --include (изменённые C#), git diff --check — PASS. Тесты NOT RUN до общего прогона US-0014. Игра — оператор.

Проверка истории на 33ca26a6635b2f3859eaac0a054f143cdddb4f8a — PASS для 5 именованных методов. См. [реестр](../../Tickets.md). Игровая проверка открыта.
