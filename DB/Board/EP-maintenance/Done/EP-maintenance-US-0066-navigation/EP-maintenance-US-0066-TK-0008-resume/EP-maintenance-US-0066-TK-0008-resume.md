---
ticket: EP-maintenance-US-0066-TK-0008
story: EP-maintenance-US-0066
stage: done
layer: Engine
---

# Возобновление пролёта сбрасывает идентификатор и замедление

[История](../EP-maintenance-US-0066-navigation.md) · [Исходный тикет](../../../../EP-0055-navigation-commands/EP-0055-US-0022-time-assist/EP-0055-US-0022-TK-0002-execute/EP-0055-US-0022-TK-0002-execute.md)

## Критерий приёмки

Сохранить ID и однократное событие после паузы. Закрепить поведение автоматической проверкой EP-0055 в соответствующем проекте Tests.

## Проверка

У команды продолжения отдельная квитанция. Цикл сохраняет исходный ID и исполненное замедление после загрузки.

- `Engine.Tests/Ep0055ReviewTests.ResumeKeepsIdAndSingleSlowdown` — пройдено. Результат в `D:/DeepSpaceSaga/artifacts/validation/ep55-fixes/1797520170301/Engine.epic.trx`.
