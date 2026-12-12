---
epic: EP-0049-aurora-sabotage
story: EP-0049-US-0006-rescue-retry
ticket: EP-0049-US-0006-TK-0006-rescue-identity
title: Разделить повторные эвакуации одного прохождения
stage: implemented
approval_kind: workflow
layer: engine
depends_on: [EP-0049-US-0006-TK-0005-retry-menu]
files_touched: 3
serves: [AC-01, AC-03]
---

# Разделить повторные эвакуации одного прохождения

## Why

[AC-01, AC-03](../EP-0049-US-0006-rescue-retry.md). После возврата в предшествующий слот изменённая траектория имела тот же campaignRunId. При восстановлении открывался первый полёт.

## Decisions

Отдельное исправление после 28e1790a96a0916f76d43556ba384457fe2a00b1 по разделу 3 промта.

## Assumptions

Сохранить прежние проверки и их критерии.

## Code context

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Engine/SimulationEngine.AuroraRescue.cs` | См. воспроизведение | Включить факт передачи, момент, квитанцию и владельца в стабильный отпечаток. Сверять при повторной записи и открытии. |
| `src/DeepSpaceSaga.Engine.LocalClient/LocalGameSessionConnection.Rescue.cs` | См. воспроизведение | Включить факт передачи, момент, квитанцию и владельца в стабильный отпечаток. Сверять при повторной записи и открытии. |
| `tests/DeepSpaceSaga.Engine.Tests/Aurora/Ep0049Us0006Tk0003Tests.cs` | См. воспроизведение | Включить факт передачи, момент, квитанцию и владельца в стабильный отпечаток. Сверять при повторной записи и открытии. |

## Public API after the change

Без изменений.

## Implementation steps

Включить факт передачи, момент, квитанцию и владельца в стабильный отпечаток. Сверять при повторной записи и открытии.

## Out of scope

Несвязанные изменения поведения.

## Invariants

Сохранить независимые проверки исходных данных.

## Tests

Ep0049Us0006Tk0003Tests.RescueRoundtrip. Лимит 300000 мс. TRX в validation.

## Definition of Done

Воспроизведение устранено. Повторены проверки истории.

## Self-containment check

Источники и тесты доступны в checkout.

## Реализация

Используется SHA-256 сериализации неизменяемых полей передачи и её подтверждения. В двух развилках одного запуска записи раздельны. При подмене отказ до публикации.

Сборка Debug, dotnet format whitespace для затронутых C# и git diff --cached --check. Тесты NOT RUN до проверки US-0006 по разделу Tests. [Реестр](../../Execution.md).
