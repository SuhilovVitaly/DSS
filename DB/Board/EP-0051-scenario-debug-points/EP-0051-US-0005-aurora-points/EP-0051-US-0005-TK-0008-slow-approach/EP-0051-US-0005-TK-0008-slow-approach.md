---
epic: EP-0051-scenario-debug-points
story: EP-0051-US-0005-aurora-points
ticket: EP-0051-US-0005-TK-0008-slow-approach
title: Рассчитывать время подлёта по текущей скорости
stage: implemented
approval_kind: workflow
layer: engine
depends_on: [EP-0051-US-0005-TK-0007-dialogue-progress]
files_touched: 2
serves: [AC-03]
---

# Рассчитывать время подлёта по текущей скорости

## Why

[AC-03](../EP-0051-US-0005-aurora-points.md). Ревью P1. На 600 м/с за 1600 с пролёт 960 км не даёт добраться до зоны при достаточном топливе.

## Decisions

Отдельное исправление после b753a31fa8221b7744cbe0553295e666828495ae по разделу 3 промта.

## Assumptions

Сохранить прежние проверки и их критерии.

## Code context

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Engine/ScenarioPointStoryActions.cs` | См. воспроизведение | Ограничить расчёт протяжённостью маршрута, скоростью и дальностью, проверять продвижение мира и точный момент входа. |
| `tests/DeepSpaceSaga.Engine.Tests/Ep0051Us0005Tk0003Tests.cs` | См. воспроизведение | Ограничить расчёт протяжённостью маршрута, скоростью и дальностью, проверять продвижение мира и точный момент входа. |

## Public API after the change

Без изменений.

## Implementation steps

Ограничить расчёт протяжённостью маршрута, скоростью и дальностью, проверять продвижение мира и точный момент входа.

## Out of scope

Несвязанные изменения поведения.

## Invariants

Сохранить независимые проверки исходных данных.

## Tests

SlowFlightUsesActualRouteDuration и FuelFoodAndArrival. Лимит 300000 мс. TRX в validation.

## Definition of Done

Воспроизведение устранено. Повторены проверки истории.

## Self-containment check

Источники и тесты доступны в checkout.

## Реализация

Ограничить расчёт протяжённостью маршрута, скоростью и дальностью, проверять продвижение мира и точный момент входа.

Сборка Debug, dotnet format whitespace для затронутых C# и git diff --cached --check. Тесты NOT RUN до проверки US-0005 по разделу Tests. [Реестр](../../Execution.md).
