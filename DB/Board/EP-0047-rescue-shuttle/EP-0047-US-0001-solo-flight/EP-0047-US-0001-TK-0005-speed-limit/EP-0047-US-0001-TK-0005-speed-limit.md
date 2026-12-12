---
epic: EP-0047-rescue-shuttle
story: EP-0047-US-0001-solo-flight
ticket: EP-0047-US-0001-TK-0005-speed-limit
title: Ограничить скорость при загрузке
stage: implemented
approval_kind: workflow
layer: engine
depends_on: [EP-0047-US-0001-TK-0004-marker-size]
files_touched: 2
serves: [AC-02]
---

# Ограничить скорость при загрузке

## Why

[AC-02](../EP-0047-US-0001-solo-flight.md). Значение 1001 м/с превышало профиль, 1e40 вызывало переполнение интеграла при первом движении.

## Decisions

Отдельное исправление после fa20e7172c6e4ac3360ca5de313f1b4097b1ea58 по разделу 3 промта.

## Assumptions

Сохранить прежние проверки и их критерии.

## Code context

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Engine/SimulationEngine.RescueShuttle.cs` | См. воспроизведение | Проверить конечность и границу по профилю до публикации мира. |
| `tests/DeepSpaceSaga.Engine.Tests/Ep0047Us0001Tk0002Tests.cs` | См. воспроизведение | Проверить конечность и границу по профилю до публикации мира. |

## Public API after the change

Без изменений.

## Implementation steps

Проверить конечность и границу по профилю до публикации мира.

## Out of scope

Несвязанные изменения поведения.

## Invariants

Сохранить независимые проверки исходных данных.

## Tests

Ep0047Us0001Tk0002Tests.SoloCaptainFlies. Лимит 300000 мс. TRX в validation.

## Definition of Done

Воспроизведение устранено. Повторены проверки истории.

## Self-containment check

Источники и тесты доступны в checkout.

## Реализация

Скорости 1001 и 1e40, NaN и отрицательная отклоняются до принятия мира. Фабричные 1000 м/с допустимы.

Сборка Debug, dotnet format whitespace для затронутых C# и git diff --cached --check. Тесты NOT RUN до проверки US-0001 по разделу Tests. [Реестр](../../Execution.md).
