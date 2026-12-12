---
epic: EP-0048-aurora-system
story: EP-0048-US-0004-single-station
ticket: EP-0048-US-0004-TK-0007-transport-scope
title: Проверить рейсы отдельно от вместимости
stage: implemented
approval_kind: workflow
layer: engine
depends_on: [EP-0048-US-0004-TK-0006-empty-stock]
files_touched: 1
serves: [AC-03]
---

# Проверить рейсы отдельно от вместимости

## Why

[AC-03](../EP-0048-US-0004-single-station.md). us4b обнаружил общую вместимость кают в Transport. Она нужна для размещения пленника.

## Decisions

Отдельное исправление после 616d02ff7892f05ccb4a5929accadc083093080d по разделу 3 промта.

## Assumptions

Сохранить прежние проверки и их критерии.

## Code context

| File | Current state | Allowed change |
|---|---|---|
| `tests/DeepSpaceSaga.Engine.Tests/Ep0048Us0004Tk0005OpeningOnlyTests.cs` | См. воспроизведение | Проверить отдельно отсутствие грузов, пассажиров, предложений и наличие учёта пленника. |

## Public API after the change

Без изменений.

## Implementation steps

Проверить отдельно отсутствие грузов, пассажиров, предложений и наличие учёта пленника.

## Out of scope

Несвязанные изменения поведения.

## Invariants

Сохранить независимые проверки исходных данных.

## Tests

VerifyOpeningOnly, us4c. Лимит 300000 мс. TRX в validation.

## Definition of Done

Воспроизведение устранено. Повторены проверки истории.

## Self-containment check

Источники и тесты доступны в checkout.

## Реализация

Сверка по полям отдельно от вместимости.

Сборка Debug, dotnet format whitespace для затронутых C# и git diff --cached --check. Тесты NOT RUN до проверки US-0004 по разделу Tests. [Реестр](../../Execution.md).
