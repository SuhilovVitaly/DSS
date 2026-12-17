---
epic: EP-0055-navigation-commands
story: EP-0055-US-0022-time-assist
ticket: EP-0055-US-0022-TK-0005-swept-zone
title: "Найти первый вход при перелёте зоны"
stage: implemented
layer: engine
test_project: DeepSpaceSaga.Engine.Tests
depends_on: [EP-0055-US-0022-TK-0002-execute]
files_touched: 3
serves: [AC-2]
approval: workflow
---

# Найти первый вход при перелёте зоны

## Why

Исправление по результатам [истории](../EP-0055-US-0022-time-assist.md) и [тикета](../../EP-0055-US-0022-time-assist/EP-0055-US-0022-TK-0002-execute/EP-0055-US-0022-TK-0002-execute.md). Ревью bf6220101c14997340971fd71bd7413682aa200d после 12 PASS. У корабля 4 км/с в 1 км от точки тормозной путь 8 км. Через секунду он уже за зоной, хотя первый вход приходится на 232 мс. Проверка концов шага пропускала его.

## Code context

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Engine/SimulationEngine.ArrivalEvents.cs` | Расширение при исполнении | Найти первый вход при перелёте зоны |
| `tests/DeepSpaceSaga.Engine.Tests/Ep0055Us0022Tk0002Tests.cs` | Расширение при исполнении | Найти первый вход при перелёте зоны |
| `src/DeepSpaceSaga.Engine/SimulationEngine.cs` | Расширение при исполнении | Найти первый вход при перелёте зоны |

## Implementation steps

1. Найти первый вход при перелёте зоны.
2. Повторить набор истории после публикации, сверить с AC-2.

## Definition of Done

Сборка и форматирование без ошибок. Регрессия проверяется исходными именованными тестами EP-0055-US-0022-TK-0002-execute и полной выборкой истории. Осмотр в игре остаётся оператору.

## Исполнение

Поиск по достижимому расстоянию на интервале с приоритетом ранней границы. Ручное изменение темпа снимает старое сообщение, сохраняя отметку события.

Release DeepSpaceSaga.Engine.Tests, dotnet format whitespace --folder --include (изменённые C#), git diff --check — PASS. Тесты NOT RUN до общего прогона US-0022. Игра — оператор.

Регрессия в наборе истории на 6986f883d93dbc142f9541eea7e1f480503ab37d — PASS. См. [реестр](../../Tickets.md).

Регрессия в наборе истории на 2cc530065b4c774cb73d305f584265b7c16c2699 — PASS. См. [реестр](../../Tickets.md).
