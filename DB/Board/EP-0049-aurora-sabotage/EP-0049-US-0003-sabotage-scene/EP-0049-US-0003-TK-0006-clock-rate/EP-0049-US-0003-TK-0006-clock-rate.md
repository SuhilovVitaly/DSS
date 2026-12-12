---
epic: EP-0049-aurora-sabotage
story: EP-0049-US-0003-sabotage-scene
ticket: EP-0049-US-0003-TK-0006-clock-rate
title: Проверить физический множитель 2×
stage: implemented
approval_kind: workflow
layer: engine
depends_on: [EP-0049-US-0003-TK-0005-scene-view]
files_touched: 1
serves: [AC-01]
---

# Проверить физический множитель 2×

## Why

[AC-01](../EP-0049-US-0003-sabotage-scene.md). MotionBoundary получил 6250 вместо 2500 из-за выбора Speed2 (5×).

## Decisions

Отдельное исправление после 0cfb43106f34a678fc48beec704256eefa461176 по разделу 3 промта.

## Assumptions

Сохранить прежние проверки и их критерии.

## Code context

| File | Current state | Allowed change |
|---|---|---|
| `tests/DeepSpaceSaga.Engine.Tests/Aurora/Ep0049Us0003Tk0001Tests.cs` | См. воспроизведение | Выбрать SpeedDouble и отдельно проверить переход через паузу. |

## Public API after the change

Без изменений.

## Implementation steps

Выбрать SpeedDouble и отдельно проверить переход через паузу.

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

Исправлена тестовая константа. Добавлен смешанный ход времени.

Сборка Debug, dotnet format whitespace для затронутых C# и git diff --cached --check. Тесты NOT RUN до проверки US-0003 по разделу Tests. [Реестр](../../Execution.md).
