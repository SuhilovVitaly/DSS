---
epic: EP-0055-navigation-commands
story: EP-0055-US-0002-axes
ticket: EP-0055-US-0002-TK-0003-step-time
title: "Проверить шаг и повтор на времени движения"
stage: implemented
layer: engine
test_project: DeepSpaceSaga.Engine.Tests
depends_on: [EP-0055-US-0002-TK-0001-axes]
files_touched: 1
serves: [AC-2]
approval: workflow
---

# Проверить шаг и повтор на времени движения

## Why

Исправление по результатам [истории](../EP-0055-US-0002-axes.md) и [тикета](../../EP-0055-US-0002-axes/EP-0055-US-0002-TK-0001-axes/EP-0055-US-0002-TK-0001-axes.md). 232becc45, Release, точный фильтр TK-0001, 4 PASS, 1 FAIL, пропусков нет. StepAndRepeat ожидал 1° при t=0 до завершения цикла. Соседняя проверка EngineCommandTests.Step_turns_change_direction_with_normalization фиксирует переход после начала движения. D:/DeepSpaceSaga/artifacts/validation/ep-0055/20261217-impl-3a0fdc754/8b7f13f777/DeepSpaceSaga.Engine.Tests0.trx

## Code context

| File | Current state | Allowed change |
|---|---|---|
| `tests/DeepSpaceSaga.Engine.Tests/Ep0055Us0002Tk0001Tests.cs` | Расширение при исполнении | Проверить шаг и повтор на времени движения |

## Implementation steps

1. Проверить шаг и повтор на времени движения.
2. Повторить набор истории после публикации, сверить с AC-2.

## Definition of Done

Сборка и форматирование без ошибок. Регрессия проверяется исходными именованными тестами EP-0055-US-0002-TK-0001-axes и полной выборкой истории. Осмотр в игре остаётся оператору.

## Исполнение

Зафиксированы поза до шага, ограничение частоты и два периода удержания. Код движка не изменён.

Release DeepSpaceSaga.Engine.Tests, dotnet format whitespace --folder --include (изменённые C#), git diff --check — PASS. Тесты NOT RUN до общего прогона US-0002. Игра — оператор.

Регрессия в наборе истории на a7550a62768e58a579acd4660768dd4397b29d6d — PASS. См. [реестр](../../Tickets.md).

Регрессия в наборе истории на dc9f25ec347da500f60a5f037c8dbd9959a4faef — PASS. См. [реестр](../../Tickets.md).
