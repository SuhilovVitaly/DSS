---
epic: EP-0049-aurora-sabotage
story: EP-0049-US-0003-sabotage-scene
ticket: EP-0049-US-0003-TK-0007-motion-quarter
title: Учитывать остаток физической миллисекунды
stage: implemented
approval_kind: workflow
layer: engine
depends_on: [EP-0049-US-0003-TK-0006-clock-rate]
files_touched: 3
serves: [AC-01, AC-02]
---

# Учитывать остаток физической миллисекунды

## Why

[AC-01, AC-02](../EP-0049-US-0003-sabotage-scene.md). Обновление на 10 001 реальной мс при 1× добавляло к моменту события лишние 75 календарных мс.

## Decisions

Отдельное исправление после b1e610a111fa60f94d79320d77009fa22763d1ed по разделу 3 промта.

## Assumptions

Сохранить прежние проверки и их критерии.

## Code context

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Engine/SimulationEngine.AuroraMotion.cs` | См. воспроизведение | Передать остаток часов и отсекать избыток четвертей на пороге до расчётов мира. |
| `src/DeepSpaceSaga.Engine/SimulationEngine.cs` | См. воспроизведение | Передать остаток часов и отсекать избыток четвертей на пороге до расчётов мира. |
| `tests/DeepSpaceSaga.Engine.Tests/Aurora/Ep0049Us0003Tk0001Tests.cs` | См. воспроизведение | Передать остаток часов и отсекать избыток четвертей на пороге до расчётов мира. |

## Public API after the change

Без изменений.

## Implementation steps

Передать остаток часов и отсекать избыток четвертей на пороге до расчётов мира.

## Out of scope

Несвязанные изменения поведения.

## Invariants

Сохранить независимые проверки исходных данных.

## Tests

Ep0049Us0003Tk0001Tests.MotionBoundary. Лимит 300000 мс. TRX в validation.

## Definition of Done

Воспроизведение устранено. Повторены проверки истории.

## Self-containment check

Источники и тесты доступны в checkout.

## Реализация

Избыток отбрасывается до продвижения календаря. Проверены границы 9999, 10001, 10003 и 10007 мс.

Сборка Debug, dotnet format whitespace для затронутых C# и git diff --cached --check. Тесты NOT RUN до проверки US-0003 по разделу Tests. [Реестр](../../Execution.md).
