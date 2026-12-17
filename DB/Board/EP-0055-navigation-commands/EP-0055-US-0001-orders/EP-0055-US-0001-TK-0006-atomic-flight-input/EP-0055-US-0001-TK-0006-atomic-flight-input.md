---
epic: EP-0055-navigation-commands
story: EP-0055-US-0001-orders
ticket: EP-0055-US-0001-TK-0006-atomic-flight-input
title: "Отклонять чужие параметры и возобновлять маршрут только после проверок"
stage: implemented
layer: engine
test_project: DeepSpaceSaga.Engine.Tests
depends_on: [EP-0055-US-0001-TK-0003-orders]
files_touched: 4
serves: [AC-1, AC-3]
approval: workflow
---

# Отклонять чужие параметры и возобновлять маршрут только после проверок

## Why

Исправление по результатам [истории](../EP-0055-US-0001-orders.md) и [тикета](../../EP-0055-US-0001-orders/EP-0055-US-0001-TK-0003-orders/EP-0055-US-0001-TK-0003-orders.md). Независимое ревью на 532997b51. SetSpeed с точками мог нарушить последующую загрузку. После отхода отказ возобновления при потере цели заменял состояние преждевременно.

## Code context

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Engine/SimulationEngine.FlightOrders.cs` | Расширение при исполнении | Отклонять чужие параметры и возобновлять маршрут только после проверок |
| `src/DeepSpaceSaga.Engine/SimulationEngine.FlightSave.cs` | Расширение при исполнении | Отклонять чужие параметры и возобновлять маршрут только после проверок |
| `src/DeepSpaceSaga.Engine/SimulationEngine.Waypoints.cs` | Расширение при исполнении | Отклонять чужие параметры и возобновлять маршрут только после проверок |
| `tests/DeepSpaceSaga.Engine.Tests/Ep0055Us0001Tk0006Tests.cs` | Расширение при исполнении | Отклонять чужие параметры и возобновлять маршрут только после проверок |

## Implementation steps

1. Отклонять чужие параметры и возобновлять маршрут только после проверок.
2. Повторить набор истории после публикации, сверить с AC-1, AC-3.

## Definition of Done

Сборка и форматирование без ошибок. Регрессия проверяется исходными именованными тестами EP-0055-US-0001-TK-0003-orders и полной выборкой истории. Осмотр в игре остаётся оператору.

## Tests

- `FullyQualifiedName=DeepSpaceSaga.Engine.Tests.Ep0055Us0001Tk0006Tests.RejectForeignParameters`
- `FullyQualifiedName=DeepSpaceSaga.Engine.Tests.Ep0055Us0001Tk0006Tests.LostDestinationAfterEscape`

## Исполнение

Структура параметров согласована у ввода и восстановления. При отказе после отхода не заменяется состояние приказа.

Release DeepSpaceSaga.Engine.Tests, dotnet format whitespace --folder --include (изменённые C#), git diff --check — PASS. Тесты NOT RUN до общего прогона US-0001. Игра — оператор.

Проверка истории на 7e48b9578a1d1ac789d105df9eb557bdbb053323 — PASS для 2 именованных методов. См. [реестр](../../Tickets.md). Игровая проверка открыта.

Проверка истории на 59bc5f25b6c08671daa10a0e3212cf0e9a632192 — PASS для 2 именованных методов. См. [реестр](../../Tickets.md). Игровая проверка открыта.
