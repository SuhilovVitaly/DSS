---
epic: EP-0048-aurora-system
story: EP-0048-US-0003-shuttle-approach
ticket: EP-0048-US-0003-TK-0006-arrival-integrity
title: Отвергнуть недостижимое прибытие и подтвердить Approach
stage: implemented
approval_kind: workflow
layer: engine
depends_on: [EP-0048-US-0003-TK-0005-market-clock]
files_touched: 3
serves: [AC-03]
---

# Отвергнуть недостижимое прибытие и подтвердить Approach

## Why

[AC-03](../EP-0048-US-0003-shuttle-approach.md). Ревью. Фиктивный вход в нулевой момент с 150 кг скрывал реальный переход, а совпадающий курс мог скрыть отказ команды.

## Decisions

Отдельное исправление после 5285e10ad6ee323565353dfa448f14fe2d1332db по разделу 3 промта.

## Assumptions

Сохранить прежние проверки и их критерии.

## Code context

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Engine/Scenario/ScenarioContext.cs` | См. воспроизведение | Проверить минимальный путь, время и остаток, направить приказ через локальную сессию и сверить авторитетный маршрут. |
| `tests/DeepSpaceSaga.Engine.Tests/Ep0048Us0003Tk0003FlightClockTests.cs` | См. воспроизведение | Проверить минимальный путь, время и остаток, направить приказ через локальную сессию и сверить авторитетный маршрут. |
| `tests/DeepSpaceSaga.Engine.Tests/Ep0048Us0003Tk0004MeasureTests.cs` | См. воспроизведение | Проверить минимальный путь, время и остаток, направить приказ через локальную сессию и сверить авторитетный маршрут. |

## Public API after the change

Без изменений.

## Implementation steps

Проверить минимальный путь, время и остаток, направить приказ через локальную сессию и сверить авторитетный маршрут.

## Out of scope

Несвязанные изменения поведения.

## Invariants

Сохранить независимые проверки исходных данных.

## Tests

VerifyFlightClock, VerifyMeasure, review3. Лимит 300000 мс. TRX в validation.

## Definition of Done

Воспроизведение устранено. Повторены проверки истории.

## Self-containment check

Источники и тесты доступны в checkout.

## Реализация

Физический предел расхода учитывает 15 км перемещения носителя и радиус входа. Тест проверяет установленный маршрут после отправки через локальную сессию.

Сборка Debug, dotnet format whitespace для затронутых C# и git diff --cached --check. Тесты NOT RUN до проверки US-0003 по разделу Tests. [Реестр](../../Execution.md).
