---
epic: EP-0055-navigation-commands
story: EP-0055-US-0001-orders
ticket: EP-0055-US-0001-TK-0008-cancelled-receipt
title: "Освободить управление после вытеснения пролёта до первого снимка"
stage: implemented
layer: client
test_project: DeepSpaceSaga.Client.Tests
depends_on: [EP-0055-US-0001-TK-0005-card]
files_touched: 2
serves: [AC-1, AC-3]
approval: workflow
---

# Освободить управление после вытеснения пролёта до первого снимка

## Why

Исправление по результатам [истории](../EP-0055-US-0001-orders.md) и [тикета](../../EP-0055-US-0001-orders/EP-0055-US-0001-TK-0005-card/EP-0055-US-0001-TK-0005-card.md). Повторное независимое ревью R7. Замена пролёта A пролётом B в одном шаге оставляла Pending=A, если квитанция A уже Cancelled.

## Code context

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Client/UI/Screens/GameSession/GameSessionScreen.FlightOrders.cs` | Расширение при исполнении | Освободить управление после вытеснения пролёта до первого снимка |
| `tests/DeepSpaceSaga.Client.Tests/Ep0055Us0001Tk0008Tests.cs` | Расширение при исполнении | Освободить управление после вытеснения пролёта до первого снимка |

## Implementation steps

1. Освободить управление после вытеснения пролёта до первого снимка.
2. Повторить набор истории после публикации, сверить с AC-1, AC-3.

## Definition of Done

Сборка и форматирование без ошибок. Регрессия проверяется исходными именованными тестами EP-0055-US-0001-TK-0005-card и полной выборкой истории. Осмотр в игре остаётся оператору.

## Tests

- `FullyQualifiedName=DeepSpaceSaga.Client.Tests.Ep0055Us0001Tk0008Tests.CancelledBeforeFirstFrame`

## Исполнение

Квитанция Cancelled завершает ожидание прежнего приказа и закрывает его черновик. Новое активное состояние берётся из снимка.

Release DeepSpaceSaga.Client.Tests, dotnet format whitespace --folder --include (изменённые C#), git diff --check — PASS. Тесты NOT RUN до общего прогона US-0001. Игра — оператор.

Проверка истории на 59bc5f25b6c08671daa10a0e3212cf0e9a632192 — PASS для 1 именованных методов. См. [реестр](../../Tickets.md). Игровая проверка открыта.
