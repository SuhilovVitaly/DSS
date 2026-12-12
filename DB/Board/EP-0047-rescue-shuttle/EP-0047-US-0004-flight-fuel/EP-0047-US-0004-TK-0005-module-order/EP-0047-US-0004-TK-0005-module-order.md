---
epic: EP-0047-rescue-shuttle
story: EP-0047-US-0004-flight-fuel
ticket: EP-0047-US-0004-TK-0005-module-order
title: Сохранить порядок каталога двигателей
stage: implemented
approval_kind: workflow
layer: engine
depends_on: [EP-0047-US-0004-TK-0004-fuel-ui]
files_touched: 1
serves: [AC-02]
---

# Сохранить порядок каталога двигателей

## Why

[AC-02](../EP-0047-US-0004-flight-fuel.md). us4-Engine. Вставка перед basic изменила первый элемент, поэтому проверка допустимой эффективности меняла запись другого двигателя.

## Decisions

Отдельное исправление после c4ee78702eac798014bf15b09fe19a8f0c939048 по разделу 3 промта.

## Assumptions

Сохранить прежние проверки и их критерии.

## Code context

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Client/Data/Modules/Engine/modules-engine.json` | См. воспроизведение | Перенести новую запись в конец, сохранить исходные индексы. |

## Public API after the change

Без изменений.

## Implementation steps

Перенести новую запись в конец, сохранить исходные индексы.

## Out of scope

Несвязанные изменения поведения.

## Invariants

Сохранить независимые проверки исходных данных.

## Tests

VoyageFuelAccountingTests и Ep0047. Лимит 300000 мс. TRX в validation.

## Definition of Done

Воспроизведение устранено. Повторены проверки истории.

## Self-containment check

Источники и тесты доступны в checkout.

## Реализация

Сверены JSON, порядок исходных записей и параметры шаттла. Остальные ошибки шаблона проверяются отдельно.

Сборка Debug, dotnet format whitespace для затронутых C# и git diff --cached --check. Тесты NOT RUN до проверки US-0004 по разделу Tests. [Реестр](../../Execution.md).
