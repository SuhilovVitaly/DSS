---
epic: EP-0048-aurora-system
story: EP-0048-US-0004-single-station
ticket: EP-0048-US-0004-TK-0006-empty-stock
title: Сохранить нулевые строки рынка
stage: implemented
approval_kind: workflow
layer: engine
depends_on: [EP-0048-US-0004-TK-0005-opening-only]
files_touched: 1
serves: [AC-03]
---

# Сохранить нулевые строки рынка

## Why

[AC-03](../EP-0048-US-0004-single-station.md). us4-Engine отклонил отсутствие обязательного ассортимента.

## Decisions

Отдельное исправление после b9de4213272c10d9c02a987354c8395a5da1496b по разделу 3 промта.

## Assumptions

Сохранить прежние проверки и их критерии.

## Code context

| File | Current state | Allowed change |
|---|---|---|
| `tests/DeepSpaceSaga.Engine.Tests/Ep0048Us0004Tk0005OpeningOnlyTests.cs` | См. воспроизведение | Сохранить ID всех товаров и обнулить количества. |

## Public API after the change

Без изменений.

## Implementation steps

Сохранить ID всех товаров и обнулить количества.

## Out of scope

Несвязанные изменения поведения.

## Invariants

Сохранить независимые проверки исходных данных.

## Tests

VerifyOpeningOnly, us4b. Лимит 300000 мс. TRX в validation.

## Definition of Done

Воспроизведение устранено. Повторены проверки истории.

## Self-containment check

Источники и тесты доступны в checkout.

## Реализация

Изменены только количества в валидном сохранении.

Сборка Debug, dotnet format whitespace для затронутых C# и git diff --cached --check. Тесты NOT RUN до проверки US-0004 по разделу Tests. [Реестр](../../Execution.md).
