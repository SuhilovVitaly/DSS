---
epic: EP-0055-navigation-commands
story: EP-0055-US-0015-waypoints
ticket: EP-0055-US-0015-TK-0006-single-port-slot
title: "Проверить единственный источник цели для стыковочного финиша"
stage: implemented
layer: engine
test_project: DeepSpaceSaga.Engine.Tests
depends_on: [EP-0055-US-0015-TK-0002-execute-waypoints]
files_touched: 1
serves: [AC-4]
approval: workflow
---

# Проверить единственный источник цели для стыковочного финиша

## Why

Исправление по результатам [истории](../EP-0055-US-0015-waypoints.md) и [тикета](../../EP-0055-US-0015-waypoints/EP-0055-US-0015-TK-0002-execute-waypoints/EP-0055-US-0015-TK-0002-execute-waypoints.md). Release 1d87e8094, Motion 4/4, Engine 4/5. FinalActionEngine некорректно дублировал TargetObjectId отдельной команды AutoDock и объект в последнем слоте маршрута. Client не запущен. D:/DeepSpaceSaga/artifacts/validation/ep-0055/20261217-impl-3a0fdc754/490030f456/DeepSpaceSaga.Motion.Tests0.trx и D:/DeepSpaceSaga/artifacts/validation/ep-0055/20261217-impl-3a0fdc754/490030f456/DeepSpaceSaga.Engine.Tests0.trx.

## Code context

| File | Current state | Allowed change |
|---|---|---|
| `tests/DeepSpaceSaga.Engine.Tests/Ep0055Us0015Tk0002Tests.cs` | Расширение при исполнении | Проверить единственный источник цели для стыковочного финиша |

## Implementation steps

1. Проверить единственный источник цели для стыковочного финиша.
2. Повторить набор истории после публикации, сверить с AC-4.

## Definition of Done

Сборка и форматирование без ошибок. Регрессия проверяется исходными именованными тестами EP-0055-US-0015-TK-0002-execute-waypoints и полной выборкой истории. Осмотр в игре остаётся оператору.

## Исполнение

Сохранён негативный сценарий дублированной цели. Положительный путь отправляет только ссылку в слоте и проверяет ID единственного запроса.

Release DeepSpaceSaga.Engine.Tests, dotnet format whitespace --folder --include (изменённые C#), git diff --check — PASS. Тесты NOT RUN до общего прогона US-0015. Игра — оператор.

Регрессия в наборе истории на 88d817d12d726193d740cec56423a8f106f698f4 — PASS. См. [реестр](../../Tickets.md).
