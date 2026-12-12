---
epic: EP-0049-aurora-sabotage
story: EP-0049-US-0003-sabotage-scene
ticket: EP-0049-US-0003-TK-0008-modal-save
title: Проверить целостность обязательного кадра
stage: implemented
approval_kind: workflow
layer: engine
depends_on: [EP-0049-US-0003-TK-0007-motion-quarter]
files_touched: 2
serves: [AC-02, AC-03]
---

# Проверить целостность обязательного кадра

## Why

[AC-02, AC-03](../EP-0049-US-0003-sabotage-scene.md). Подмена CanAbort позволяла закрыть сцену и остаться в остановленном мире.

## Decisions

Отдельное исправление после 20edbea55d7ec4fd526010f112ad92c099e0ac58 по разделу 3 промта.

## Assumptions

Сохранить прежние проверки и их критерии.

## Code context

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Engine/SimulationEngine.OpeningInvestigation.cs` | См. воспроизведение | Проверять квитанцию движения и запрет отмены до принятия мира, испытать подмену в каждом кадре. |
| `tests/DeepSpaceSaga.Engine.Tests/Aurora/Ep0049Us0003Tk0002Tests.cs` | См. воспроизведение | Проверять квитанцию движения и запрет отмены до принятия мира, испытать подмену в каждом кадре. |

## Public API after the change

Без изменений.

## Implementation steps

Проверять квитанцию движения и запрет отмены до принятия мира, испытать подмену в каждом кадре.

## Out of scope

Несвязанные изменения поведения.

## Invariants

Сохранить независимые проверки исходных данных.

## Tests

Ep0049Us0003Tk0002Tests.RestoreFrame. Лимит 300000 мс. TRX в validation.

## Definition of Done

Воспроизведение устранено. Повторены проверки истории.

## Self-containment check

Источники и тесты доступны в checkout.

## Реализация

Проверять квитанцию движения и запрет отмены до принятия мира, испытать подмену в каждом кадре.

Сборка Debug, dotnet format whitespace для затронутых C# и git diff --cached --check. Тесты NOT RUN до проверки US-0003 по разделу Tests. [Реестр](../../Execution.md).
