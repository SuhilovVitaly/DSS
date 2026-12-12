---
epic: EP-0048-aurora-system
story: EP-0048-US-0003-shuttle-approach
ticket: EP-0048-US-0003-TK-0005-market-clock
title: Согласовать момент эвакуации с рынком
stage: implemented
approval_kind: workflow
layer: engine
depends_on: [EP-0048-US-0003-TK-0004-measure]
files_touched: 2
serves: [AC-02]
---

# Согласовать момент эвакуации с рынком

## Why

[AC-02](../EP-0048-US-0003-shuttle-approach.md). us3 отклонил разницу курсора рынка и календаря в исходном состоянии.

## Decisions

Отдельное исправление после bb3df3d82331f5cc16745903cb8dea4dfb34a1a0 по разделу 3 промта.

## Assumptions

Сохранить прежние проверки и их критерии.

## Code context

| File | Current state | Allowed change |
|---|---|---|
| `tests/DeepSpaceSaga.Engine.Tests/Ep0048Us0003Tk0003FlightClockTests.cs` | См. воспроизведение | Снять полный снимок на 750000 мс до замены корабля. |
| `tests/DeepSpaceSaga.Engine.Tests/Ep0048Us0003Tk0004MeasureTests.cs` | См. воспроизведение | Снять полный снимок на 750000 мс до замены корабля. |

## Public API after the change

Без изменений.

## Implementation steps

Снять полный снимок на 750000 мс до замены корабля.

## Out of scope

Несвязанные изменения поведения.

## Invariants

Сохранить независимые проверки исходных данных.

## Tests

VerifyFlightClock, VerifyMeasure, us3b. Лимит 300000 мс. TRX в validation.

## Definition of Done

Воспроизведение устранено. Повторены проверки истории.

## Self-containment check

Источники и тесты доступны в checkout.

## Реализация

Время задаётся движку до захвата мира. Проверки штатной загрузки не менялись.

Сборка Debug, dotnet format whitespace для затронутых C# и git diff --cached --check. Тесты NOT RUN до проверки US-0003 по разделу Tests. [Реестр](../../Execution.md).
