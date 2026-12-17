---
epic: EP-0055-navigation-commands
story: EP-0055-US-0007-match
ticket: EP-0055-US-0007-TK-0005-dock-regression
title: "Достигать станции действующей командой маршрута"
stage: implemented
layer: engine
test_project: DeepSpaceSaga.Engine.Tests
depends_on: [EP-0055-US-0007-TK-0002-execute-matchvelocity]
files_touched: 1
serves: [AC-2]
approval: workflow
---

# Достигать станции действующей командой маршрута

## Why

Исправление по результатам [истории](../EP-0055-US-0007-match.md) и [тикета](../../EP-0055-US-0007-match/EP-0055-US-0007-TK-0002-execute-matchvelocity/EP-0055-US-0007-TK-0002-execute-matchvelocity.md). На d5493062c, Release, 3 PASS, 1 FAIL, 0 пропусков. DockHeadingWrapAndValidationRace не дошёл до проверки стыковки, так как подготовка отправляла исключённый внешний Approach. Фильтр из OrbitalDockingDepartureTests.DockHeadingWrapAndValidationRace, DockCommandTests.Dock_in_range_and_synchronized_succeeds_and_snaps_ship_onto_station, DockCommandTests.Dock_with_unsynchronized_speed_is_rejected и EngineCommandTests.Match_cycle_captured_scalars_survive_save_load. D:/DeepSpaceSaga/artifacts/validation/ep-0055/20261217-impl-3a0fdc754/173379f9bf/DeepSpaceSaga.Engine.Tests0.trx. Достигать той же дальности под управлением маршрута, сохраняя сроки, ручные команды и проверки транзакции.

## Code context

| File | Current state | Allowed change |
|---|---|---|
| `tests/DeepSpaceSaga.Engine.Tests/OrbitalDockingDepartureTests.cs` | Расширение при исполнении | Достигать станции действующей командой маршрута |

## Implementation steps

1. Достигать станции действующей командой маршрута.
2. Повторить набор истории после публикации, сверить с AC-2.

## Definition of Done

Сборка и форматирование без ошибок. Регрессия проверяется исходными именованными тестами EP-0055-US-0007-TK-0002-execute-matchvelocity и полной выборкой истории. Осмотр в игре остаётся оператору.

## Исполнение

Тестовая подготовка достигает той же дистанции через StopAtEnd по координатам движущейся станции. Повторный заход выполняется после завершения предыдущего. Срок, частичная синхронизация и проверки диалога сохранены.

Release DeepSpaceSaga.Engine.Tests, dotnet format whitespace --folder --include (изменённые C#), git diff --check — PASS. Тесты NOT RUN до общего прогона US-0007. Игра — оператор.

Регрессия в наборе истории на 05aa1a9dc9dee49d57e6e994db21aa63bb45b9d9 — PASS. См. [реестр](../../Tickets.md).
