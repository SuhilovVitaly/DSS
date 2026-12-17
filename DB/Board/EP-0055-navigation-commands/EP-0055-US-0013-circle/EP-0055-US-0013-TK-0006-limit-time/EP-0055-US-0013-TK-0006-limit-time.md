---
epic: EP-0055-navigation-commands
story: EP-0055-US-0013-circle
ticket: EP-0055-US-0013-TK-0006-limit-time
title: "Зафиксировать момент изменения лимита на круге"
stage: implemented
layer: engine
test_project: DeepSpaceSaga.Engine.Tests
depends_on: [EP-0055-US-0013-TK-0003-execute-orbitobject]
files_touched: 1
serves: [AC-3]
approval: workflow
---

# Зафиксировать момент изменения лимита на круге

## Why

Исправление по результатам [истории](../EP-0055-US-0013-circle.md) и [тикета](../../EP-0055-US-0013-circle/EP-0055-US-0013-TK-0003-execute-orbitobject/EP-0055-US-0013-TK-0003-execute-orbitobject.md). Release fb64037a1, Motion 9/9, Engine 4/5, RecheckMidOrbit ожидал снижение к 120 с, но DrainPendingCommands применял новый лимит только на этом же снимке. Скорость 2.618 км/с сохраняется в момент принятия. Client ещё не запускался. D:/DeepSpaceSaga/artifacts/validation/ep-0055/20261217-impl-3a0fdc754/a3ad27977c/DeepSpaceSaga.Motion.Tests0.trx и D:/DeepSpaceSaga/artifacts/validation/ep-0055/20261217-impl-3a0fdc754/a3ad27977c/DeepSpaceSaga.Engine.Tests0.trx.

## Code context

| File | Current state | Allowed change |
|---|---|---|
| `tests/DeepSpaceSaga.Engine.Tests/Ep0055Us0013Tk0003Tests.cs` | Расширение при исполнении | Зафиксировать момент изменения лимита на круге |

## Implementation steps

1. Зафиксировать момент изменения лимита на круге.
2. Повторить набор истории после публикации, сверить с AC-3.

## Definition of Done

Сборка и форматирование без ошибок. Регрессия проверяется исходными именованными тестами EP-0055-US-0013-TK-0003-execute-orbitobject и полной выборкой истории. Осмотр в игре остаётся оператору.

## Исполнение

Добавлена фиксация команды в 60 с и проверка непрерывности, квитанции и фазы торможения. Проверки в 120 с сохранены.

Release DeepSpaceSaga.Engine.Tests, dotnet format whitespace --folder --include (изменённые C#), git diff --check — PASS. Тесты NOT RUN до общего прогона US-0013. Игра — оператор.

Регрессия в наборе истории на e96b34025c2e4e99033ff96d08aa32de76e235cb — PASS. См. [реестр](../../Tickets.md).
