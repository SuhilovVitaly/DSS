---
epic: EP-0055-navigation-commands
story: EP-0055-US-0020-escape
ticket: EP-0055-US-0020-TK-0006-restart
title: "Проверять продолжение захваченной встречи в новой сессии"
stage: implemented
layer: engine
test_project: DeepSpaceSaga.Engine.Tests
depends_on: [EP-0055-US-0020-TK-0002-execute]
files_touched: 1
serves: [AC-3]
approval: workflow
---

# Проверять продолжение захваченной встречи в новой сессии

## Why

Исправление по результатам [истории](../EP-0055-US-0020-escape.md) и [тикета](../../EP-0055-US-0020-escape/EP-0055-US-0020-TK-0002-execute/EP-0055-US-0020-TK-0002-execute.md). На 175f2c22564a9570f7a109d4258105c313361ead CaptureWins загружал сейв поверх захвата, который по контракту блокирует замену мира. Motion 3 PASS, Engine 2 PASS / 1 FAIL, пропусков нет. D:/DeepSpaceSaga/artifacts/validation/ep-0055/20261217-impl-3a0fdc754/e4471e8245/DeepSpaceSaga.Motion.Tests0.trx и D:/DeepSpaceSaga/artifacts/validation/ep-0055/20261217-impl-3a0fdc754/e4471e8245/DeepSpaceSaga.Engine.Tests0.trx. Client не начат.

## Code context

| File | Current state | Allowed change |
|---|---|---|
| `tests/DeepSpaceSaga.Engine.Tests/Ep0055Us0020Tk0002Tests.cs` | Расширение при исполнении | Проверять продолжение захваченной встречи в новой сессии |

## Implementation steps

1. Проверять продолжение захваченной встречи в новой сессии.
2. Повторить набор истории после публикации, сверить с AC-3.

## Definition of Done

Сборка и форматирование без ошибок. Регрессия проверяется исходными именованными тестами EP-0055-US-0020-TK-0002-execute и полной выборкой истории. Осмотр в игре остаётся оператору.

## Исполнение

Проверены запрет замены мира, восстановление встречи и сохранение причины завершения попытки.

Release DeepSpaceSaga.Engine.Tests, dotnet format whitespace --folder --include (изменённые C#), git diff --check — PASS. Тесты NOT RUN до общего прогона US-0020. Игра — оператор.

Регрессия в наборе истории на 69ae068f867974d309bc6de892eb66d60349d0bc — PASS. См. [реестр](../../Tickets.md).
