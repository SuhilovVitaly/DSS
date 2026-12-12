---
epic: EP-0051-scenario-debug-points
story: EP-0051-US-0002-debug-continuation
ticket: EP-0051-US-0002-TK-0005-source-change
title: Не терять ввод между подготовкой и публикацией
stage: implemented
approval_kind: workflow
layer: engine
depends_on: [EP-0051-US-0002-TK-0004-next-console]
files_touched: 2
serves: [AC-03]
---

# Не терять ввод между подготовкой и публикацией

## Why

[AC-03](../EP-0051-US-0002-debug-continuation.md). Самопроверка выявила окно гонки. Смена скорости и уже обработанная команда на паузе могли не изменить исходную ревизию.

## Decisions

Отдельное исправление после af691d8bb2dbaa6b48e258f6e1e7d44c557dab88 по разделу 3 промта.

## Assumptions

Сохранить прежние проверки и их критерии.

## Code context

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Engine/SimulationEngine.ScenarioPoints.cs` | См. воспроизведение | Сверять скорость, идентичность запуска и число полученных команд. Объединить проверку и фиксацию под блокировками мира и ввода. |
| `tests/DeepSpaceSaga.Engine.Tests/Ep0051Us0002Tk0002Tests.cs` | См. воспроизведение | Сверять скорость, идентичность запуска и число полученных команд. Объединить проверку и фиксацию под блокировками мира и ввода. |

## Public API after the change

Без изменений.

## Implementation steps

Сверять скорость, идентичность запуска и число полученных команд. Объединить проверку и фиксацию под блокировками мира и ввода.

## Out of scope

Несвязанные изменения поведения.

## Invariants

Сохранить независимые проверки исходных данных.

## Tests

RejectLateSourceChanges и AtomicPointPublish. Лимит 300000 мс. TRX в validation.

## Definition of Done

Воспроизведение устранено. Повторены проверки истории.

## Self-containment check

Источники и тесты доступны в checkout.

## Реализация

Сверять скорость, идентичность запуска и число полученных команд. Объединить проверку и фиксацию под блокировками мира и ввода.

Сборка Debug, dotnet format whitespace для затронутых C# и git diff --cached --check. Тесты NOT RUN до проверки US-0002 по разделу Tests. [Реестр](../../Execution.md).
