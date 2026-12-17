---
epic: EP-0055-navigation-commands
story: EP-0055-US-0014-dock
ticket: EP-0055-US-0014-TK-0006-ai-owner
title: "Проверить запрет на базе ИИ с фактическим кораблём MarketProfiles"
stage: implemented
layer: engine
test_project: DeepSpaceSaga.Engine.Tests
depends_on: [EP-0055-US-0014-TK-0002-execute-autodock]
files_touched: 1
serves: [AC-2]
approval: workflow
---

# Проверить запрет на базе ИИ с фактическим кораблём MarketProfiles

## Why

Исправление по результатам [истории](../EP-0055-US-0014-dock.md) и [тикета](../../EP-0055-US-0014-dock/EP-0055-US-0014-TK-0002-execute-autodock/EP-0055-US-0014-TK-0002-execute-autodock.md). Release 8d4a13846 Motion 4/4, Engine 8/9. WrongDestinationOrBase отправлял из MarketProfiles идентификаторы Default и получал unknown_object до проверки доступа. Client не запущен. D:/DeepSpaceSaga/artifacts/validation/ep-0055/20261217-impl-3a0fdc754/e5855b7263/DeepSpaceSaga.Motion.Tests0.trx и D:/DeepSpaceSaga/artifacts/validation/ep-0055/20261217-impl-3a0fdc754/e5855b7263/DeepSpaceSaga.Engine.Tests0.trx.

## Code context

| File | Current state | Allowed change |
|---|---|---|
| `tests/DeepSpaceSaga.Engine.Tests/Ep0055Us0014Tk0002Tests.cs` | Расширение при исполнении | Проверить запрет на базе ИИ с фактическим кораблём MarketProfiles |

## Implementation steps

1. Проверить запрет на базе ИИ с фактическим кораблём MarketProfiles.
2. Повторить набор истории после публикации, сверить с AC-2.

## Definition of Done

Сборка и форматирование без ошибок. Регрессия проверяется исходными именованными тестами EP-0055-US-0014-TK-0002-execute-autodock и полной выборкой истории. Осмотр в игре остаётся оператору.

## Исполнение

Идентификаторы отправителя и двигателя берутся из снимка MarketProfiles. Добавлена проверка отсутствия диалога и оплаты.

Release DeepSpaceSaga.Engine.Tests, dotnet format whitespace --folder --include (изменённые C#), git diff --check — PASS. Тесты NOT RUN до общего прогона US-0014. Игра — оператор.

Регрессия в наборе истории на 33ca26a6635b2f3859eaac0a054f143cdddb4f8a — PASS. См. [реестр](../../Tickets.md).
