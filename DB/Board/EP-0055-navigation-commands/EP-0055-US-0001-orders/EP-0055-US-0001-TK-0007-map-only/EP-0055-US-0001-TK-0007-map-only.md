---
epic: EP-0055-navigation-commands
story: EP-0055-US-0001-orders
ticket: EP-0055-US-0001-TK-0007-map-only
title: "Разделить картографические сведения и подтверждённую цель"
stage: implemented
layer: engine
test_project: DeepSpaceSaga.Engine.Tests
depends_on: [EP-0055-US-0001-TK-0003-orders]
files_touched: 3
serves: [AC-1, AC-3]
approval: workflow
---

# Разделить картографические сведения и подтверждённую цель

## Why

Исправление по результатам [истории](../EP-0055-US-0001-orders.md) и [тикета](../../EP-0055-US-0001-orders/EP-0055-US-0001-TK-0003-orders/EP-0055-US-0001-TK-0003-orders.md). На сгенерированной карте объект с IsKnown=false может иметь известный тип. Видимость географии не даёт допуска к приказу по объекту.

## Code context

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Contracts/ObjectMotionSnapshot.cs` | Расширение при исполнении | Разделить картографические сведения и подтверждённую цель |
| `src/DeepSpaceSaga.Engine/SimulationEngine.cs` | Расширение при исполнении | Разделить картографические сведения и подтверждённую цель |
| `tests/DeepSpaceSaga.Engine.Tests/Ep0055Us0001Tk0007Tests.cs` | Расширение при исполнении | Разделить картографические сведения и подтверждённую цель |

## Implementation steps

1. Разделить картографические сведения и подтверждённую цель.
2. Повторить набор истории после публикации, сверить с AC-1, AC-3.

## Definition of Done

Сборка и форматирование без ошибок. Регрессия проверяется исходными именованными тестами EP-0055-US-0001-TK-0003-orders и полной выборкой истории. Осмотр в игре остаётся оператору.

## Tests

- `FullyQualifiedName=DeepSpaceSaga.Engine.Tests.Ep0055Us0001Tk0007Tests.MapOnlyPreservesGeography`

## Исполнение

Для видимой географии без идентификации добавлен флаг IsMapOnly. При ложном значении поле не меняет JSON. Проверка целевого объекта движком сохранена.

Release DeepSpaceSaga.Engine.Tests, dotnet format whitespace --folder --include (изменённые C#), git diff --check — PASS. Тесты NOT RUN до общего прогона US-0001. Игра — оператор.

Проверка истории на 59bc5f25b6c08671daa10a0e3212cf0e9a632192 — PASS для 1 именованных методов. См. [реестр](../../Tickets.md). Игровая проверка открыта.
