---
epic: EP-0055-navigation-commands
story: EP-0055-US-0009-intercept
ticket: EP-0055-US-0009-TK-0005-immediate-capture
title: "Прерывать полёт при захвате до первого шага"
stage: implemented
layer: engine
test_project: DeepSpaceSaga.Engine.Tests
depends_on: [EP-0055-US-0009-TK-0002-execute-intercept]
files_touched: 2
serves: [AC-4]
approval: workflow
---

# Прерывать полёт при захвате до первого шага

## Why

Исправление по результатам [истории](../EP-0055-US-0009-intercept.md) и [тикета](../../EP-0055-US-0009-intercept/EP-0055-US-0009-TK-0002-execute-intercept/EP-0055-US-0009-TK-0002-execute-intercept.md). На 866b3d58e Release проверка AC-4 выявила активный перехват при захвате на нулевом времени. Motion 4/4, Engine 3/4, EarlierContactEngine получил null вместо encounter_captured, Client ещё не запускался. D:/DeepSpaceSaga/artifacts/validation/ep-0055/20261217-impl-3a0fdc754/89811581ee/DeepSpaceSaga.Motion.Tests0.trx и D:/DeepSpaceSaga/artifacts/validation/ep-0055/20261217-impl-3a0fdc754/89811581ee/DeepSpaceSaga.Engine.Tests0.trx.

## Code context

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Engine/SimulationEngine.WorldEncounterBattle.cs` | Расширение при исполнении | Прерывать полёт при захвате до первого шага |
| `tests/DeepSpaceSaga.Engine.Tests/Ep0055Us0009Tk0002Tests.cs` | Расширение при исполнении | Прерывать полёт при захвате до первого шага |

## Implementation steps

1. Прерывать полёт при захвате до первого шага.
2. Повторить набор истории после публикации, сверить с AC-4.

## Definition of Done

Сборка и форматирование без ошибок. Регрессия проверяется исходными именованными тестами EP-0055-US-0009-TK-0002-execute-intercept и полной выборкой истории. Осмотр в игре остаётся оператору.

## Исполнение

При фиксации встречи сбрасываются обе оси и прогноз активного полёта даже при отсутствии шага. Тест проверяет время и отмену.

Release DeepSpaceSaga.Engine.Tests, dotnet format whitespace --folder --include (изменённые C#), git diff --check — PASS. Тесты NOT RUN до общего прогона US-0009. Игра — оператор.

Регрессия в наборе истории на a81b790b68c60e5cfad2d440fff413f48e9c046f — PASS. См. [реестр](../../Tickets.md).
