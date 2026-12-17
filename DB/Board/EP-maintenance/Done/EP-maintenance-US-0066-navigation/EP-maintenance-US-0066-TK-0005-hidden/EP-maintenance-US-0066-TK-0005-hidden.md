---
ticket: EP-maintenance-US-0066-TK-0005
story: EP-maintenance-US-0066
stage: done
layer: Engine Client
---

# Синхронизация принимает скрытый контакт

[История](../EP-maintenance-US-0066-navigation.md) · [Исходный тикет](../../../../EP-0055-navigation-commands/EP-0055-US-0007-match/EP-0055-US-0007-TK-0002-execute-matchvelocity/EP-0055-US-0007-TK-0002-execute-matchvelocity.md)

## Критерий приёмки

Отклонить оба вида синхронизации без потери приказа. Закрепить поведение автоматической проверкой EP-0055 в соответствующем проекте Tests.

## Проверка

Обе команды синхронизации проверяют видимость до прерывания управления. Меню повторно проверяет наблюдение.

- `Engine.Tests/Ep0055ReviewTests.HiddenSynchronizationKeepsRoute` — пройдено. Результат в `D:/DeepSpaceSaga/artifacts/validation/ep55-fixes/1797520170301/Engine.epic.trx`.
