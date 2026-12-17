---
epic: EP-0055-navigation-commands
story: EP-0055-US-0022-time-assist
ticket: EP-0055-US-0022-TK-0006-intercept-time
title: "Считать замедление от времени контакта внутри шага"
stage: implemented
layer: engine
test_project: DeepSpaceSaga.Engine.Tests
depends_on: [EP-0055-US-0022-TK-0002-execute]
files_touched: 2
serves: [AC-1]
approval: workflow
---

# Считать замедление от времени контакта внутри шага

## Why

Исправление по результатам [истории](../EP-0055-US-0022-time-assist.md) и [тикета](../../EP-0055-US-0022-time-assist/EP-0055-US-0022-TK-0002-execute/EP-0055-US-0022-TK-0002-execute.md). Независимое ревью 532997b51. Быстрый перехват оставлял в UsedMs весь шаг с инерционным остатком и опаздывал с переходом на ×1.

## Code context

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Motion/MeetingPlan.cs` | Расширение при исполнении | Считать замедление от времени контакта внутри шага |
| `tests/DeepSpaceSaga.Engine.Tests/Ep0055Us0022Tk0006Tests.cs` | Расширение при исполнении | Считать замедление от времени контакта внутри шага |

## Implementation steps

1. Считать замедление от времени контакта внутри шага.
2. Повторить набор истории после публикации, сверить с AC-1.

## Definition of Done

Сборка и форматирование без ошибок. Регрессия проверяется исходными именованными тестами EP-0055-US-0022-TK-0002-execute и полной выборкой истории. Осмотр в игре остаётся оператору.

## Tests

- `FullyQualifiedName=DeepSpaceSaga.Engine.Tests.Ep0055Us0022Tk0006Tests.FirstContactNotEndOfStep`
- `FullyQualifiedName=DeepSpaceSaga.Engine.Tests.Ep0055Us0022Tk0006Tests.CoastAfterContact`

## Исполнение

Для первого контакта возвращается точный момент входа. Длина и конечная поза по-прежнему включают последующий полёт по инерции.

Release DeepSpaceSaga.Engine.Tests, dotnet format whitespace --folder --include (изменённые C#), git diff --check — PASS. Тесты NOT RUN до общего прогона US-0022. Игра — оператор.

Проверка истории на 2cc530065b4c774cb73d305f584265b7c16c2699 — PASS для 2 именованных методов. См. [реестр](../../Tickets.md). Игровая проверка открыта.
