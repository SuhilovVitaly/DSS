---
epic: EP-0047-rescue-shuttle
story: EP-0047-US-0002-shuttle-capacity
ticket: EP-0047-US-0002-TK-0005-passenger-fixture
title: Восстановить проверку пассажиров Demo
stage: implemented
approval_kind: workflow
layer: engine
depends_on: [EP-0047-US-0002-TK-0004-summary]
files_touched: 1
serves: [AC-02]
---

# Восстановить проверку пассажиров Demo

## Why

[AC-02](../EP-0047-US-0002-shuttle-capacity.md). В us2-Engine два случая EP-0034 читали вынесенный из пакета scenario.json без диалогов капитана.

## Decisions

Отдельное исправление после 837f74c6dea42e2346f971e892c1db5fc2864aa5 по разделу 3 промта.

## Assumptions

Сохранить прежние проверки и их критерии.

## Code context

| File | Current state | Allowed change |
|---|---|---|
| `tests/DeepSpaceSaga.Engine.Tests/Demo/DemoEp0034Us0001Tk0003Tests.cs` | См. воспроизведение | Загружать поставляемую кампанию и помещать пассажиров через сохранение с теми же ожиданиями. |

## Public API after the change

Без изменений.

## Implementation steps

Загружать поставляемую кампанию и помещать пассажиров через сохранение с теми же ожиданиями.

## Out of scope

Несвязанные изменения поведения.

## Invariants

Сохранить независимые проверки исходных данных.

## Tests

DemoEp0034Us0001Tk0003Tests и Ep0047. Лимит 300000 мс. TRX в validation.

## Definition of Done

Воспроизведение устранено. Повторены проверки истории.

## Self-containment check

Источники и тесты доступны в checkout.

## Реализация

Контрольный порт и трюмы прошли первую проверку. Исправлен источник данных соседнего теста без изменения его утверждений. Использован штатный файловый путь.

Сборка Debug, dotnet format whitespace для затронутых C# и git diff --cached --check. Тесты NOT RUN до проверки US-0002 по разделу Tests. [Реестр](../../Execution.md).
