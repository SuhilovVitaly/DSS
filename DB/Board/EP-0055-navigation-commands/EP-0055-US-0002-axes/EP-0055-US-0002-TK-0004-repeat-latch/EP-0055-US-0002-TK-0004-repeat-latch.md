---
epic: EP-0055-navigation-commands
story: EP-0055-US-0002-axes
ticket: EP-0055-US-0002-TK-0004-repeat-latch
title: "Распознать новый Shift после автоматического сброса разгона"
stage: implemented
layer: client
test_project: DeepSpaceSaga.Client.Tests
depends_on: [EP-0055-US-0002-TK-0002-keys]
files_touched: 2
serves: [AC-3]
approval: workflow
---

# Распознать новый Shift после автоматического сброса разгона

## Why

Исправление по результатам [истории](../EP-0055-US-0002-axes.md) и [тикета](../../EP-0055-US-0002-axes/EP-0055-US-0002-TK-0002-keys/EP-0055-US-0002-TK-0002-keys.md). Независимое ревью 532997b51. После Shift и полёта по точке на скорости ниже предела клиент хранил старый признак разгона и не принимал повторное нажатие.

## Code context

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Client/UI/Screens/GameSession/GameSessionScreen.ManualAxes.cs` | Расширение при исполнении | Распознать новый Shift после автоматического сброса разгона |
| `tests/DeepSpaceSaga.Client.Tests/Ep0055Us0002Tk0004Tests.cs` | Расширение при исполнении | Распознать новый Shift после автоматического сброса разгона |

## Implementation steps

1. Распознать новый Shift после автоматического сброса разгона.
2. Повторить набор истории после публикации, сверить с AC-3.

## Definition of Done

Сборка и форматирование без ошибок. Регрессия проверяется исходными именованными тестами EP-0055-US-0002-TK-0002-keys и полной выборкой истории. Осмотр в игре остаётся оператору.

## Tests

- `FullyQualifiedName=DeepSpaceSaga.Client.Tests.Ep0055Us0002Tk0004Tests.ShiftAfterRoute`

## Исполнение

Клиент после квитанции сверяет защёлку со снимком при любой скорости. Новый Shift после перехода на маршрут вновь отправляет разгон.

Release DeepSpaceSaga.Client.Tests, dotnet format whitespace --folder --include (изменённые C#), git diff --check — PASS. Тесты NOT RUN до общего прогона US-0002. Игра — оператор.

Проверка истории на dc9f25ec347da500f60a5f037c8dbd9959a4faef — PASS для 1 именованных методов. См. [реестр](../../Tickets.md). Игровая проверка открыта.
