---
epic: EP-0055-navigation-commands
story: EP-0055-US-0017-resume
ticket: EP-0055-US-0017-TK-0004-legacy-fixture
title: "Исключить состояние кампании Save22 из контрольных слотов Save20 и Save21"
stage: implemented
layer: engine
test_project: DeepSpaceSaga.Engine.Tests
depends_on: [EP-0055-US-0017-TK-0002-compatibility]
files_touched: 1
serves: [AC-2]
approval: workflow
---

# Исключить состояние кампании Save22 из контрольных слотов Save20 и Save21

## Why

Исправление по результатам [истории](../EP-0055-US-0017-resume.md) и [тикета](../../EP-0055-US-0017-resume/EP-0055-US-0017-TK-0002-compatibility/EP-0055-US-0017-TK-0002-compatibility.md). На 0636bba7ddb97381f9235b153906d2a387c7f454 SupportedVersions отклонён по ожидаемой защите Save21 от метаданных кампании Save22. Engine 8 PASS, 1 FAIL, пропусков нет, Client не запущен. D:/DeepSpaceSaga/artifacts/validation/ep-0055/20261217-impl-3a0fdc754/20adb0f241/DeepSpaceSaga.Engine.Tests0.trx.

## Code context

| File | Current state | Allowed change |
|---|---|---|
| `tests/DeepSpaceSaga.Engine.Tests/Ep0055Us0017Tk0002Tests.cs` | Расширение при исполнении | Исключить состояние кампании Save22 из контрольных слотов Save20 и Save21 |

## Implementation steps

1. Исключить состояние кампании Save22 из контрольных слотов Save20 и Save21.
2. Повторить набор истории после публикации, сверить с AC-2.

## Definition of Done

Сборка и форматирование без ошибок. Регрессия проверяется исходными именованными тестами EP-0055-US-0017-TK-0002-compatibility и полной выборкой истории. Осмотр в игре остаётся оператору.

## Исполнение

В контрольных слотах 20 и 21 исключены сведения, введённые в 22. Защита загрузчика сохранена.

Release DeepSpaceSaga.Engine.Tests, dotnet format whitespace --folder --include (изменённые C#), git diff --check — PASS. Тесты NOT RUN до общего прогона US-0017. Игра — оператор.

Регрессия в наборе истории на 225b1a1b6e30d68bb3369e60a2996a5963b6a115 — PASS. См. [реестр](../../Tickets.md).
