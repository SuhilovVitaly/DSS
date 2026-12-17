---
ticket: EP-maintenance-US-0066-TK-0002
story: EP-maintenance-US-0066
stage: done
layer: Contracts Engine Motion
---

# Промежуточный снимок меняет траекторию перехвата

[История](../EP-maintenance-US-0066-navigation.md) · [Исходный тикет](../../../../EP-0055-navigation-commands/EP-0055-US-0009-intercept/EP-0055-US-0009-TK-0001-meeting-plan/EP-0055-US-0009-TK-0001-meeting-plan.md)

## Критерий приёмки

Сравнить 30 с полёта с разделением на 15125 мс и сохранением. Закрепить поведение автоматической проверкой EP-0055 в соответствующем проекте Tests.

## Проверка

Курс и скорость фиксируются до следующего шага управления. Полёт без промежуточных снимков сверяется со снимками через 25 мс и загрузкой на 15 125 мс.

- `Engine.Tests/Ep0055ReviewTests.InterceptIgnoresSnapshotCadence` — пройдено. Результат в `D:/DeepSpaceSaga/artifacts/validation/ep55-fixes/1797520170301/Engine.epic.trx`.
