---
epic: EP-0055-navigation-commands
story: EP-0055-US-0023-cruise-limit
ticket: EP-0055-US-0023-TK-0005-cap-phase
title: "Пересчитать фазу на границе правки лимита"
stage: implemented
layer: engine
test_project: DeepSpaceSaga.Engine.Tests
depends_on: [EP-0055-US-0023-TK-0002-execute]
files_touched: 2
serves: [AC-2]
approval: workflow
---

# Пересчитать фазу на границе правки лимита

## Why

Исправление по результатам [истории](../EP-0055-US-0023-cruise-limit.md) и [тикета](../../EP-0055-US-0023-cruise-limit/EP-0055-US-0023-TK-0002-execute/EP-0055-US-0023-TK-0002-execute.md). На 1b6158983 Release 3/3 Motion, 2/3 Engine, 1 FAIL PreservedIntent, 0 пропусков. Первая публикация после изменения содержала прежний Accelerate, следующая уже Brake. TRX в D:/DeepSpaceSaga/artifacts/validation/ep-0055/20261217-impl-3a0fdc754/475f77ecb8/DeepSpaceSaga.Motion.Tests0.trx и D:/DeepSpaceSaga/artifacts/validation/ep-0055/20261217-impl-3a0fdc754/475f77ecb8/DeepSpaceSaga.Engine.Tests0.trx.

## Code context

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Engine/SimulationEngine.CruiseControl.cs` | Расширение при исполнении | Пересчитать фазу на границе правки лимита |
| `tests/DeepSpaceSaga.Engine.Tests/Ep0055Us0023Tk0002Tests.cs` | Расширение при исполнении | Пересчитать фазу на границе правки лимита |

## Implementation steps

1. Пересчитать фазу на границе правки лимита.
2. Повторить набор истории после публикации, сверить с AC-2.

## Definition of Done

Сборка и форматирование без ошибок. Регрессия проверяется исходными именованными тестами EP-0055-US-0023-TK-0002-execute и полной выборкой истории. Осмотр в игре остаётся оператору.

## Исполнение

После изменения потолка активная фаза пересчитывается с нулевым интервалом до первой публикации. Регрессия проверяет Brake сразу и совпадение двух снимков.

Release DeepSpaceSaga.Engine.Tests, dotnet format whitespace --folder --include (изменённые C#), git diff --check — PASS. Тесты NOT RUN до общего прогона US-0023. Игра — оператор.

Регрессия в наборе истории на aa5364452690b7e4896d63107b0220aedef94d4b — PASS. См. [реестр](../../Tickets.md).
