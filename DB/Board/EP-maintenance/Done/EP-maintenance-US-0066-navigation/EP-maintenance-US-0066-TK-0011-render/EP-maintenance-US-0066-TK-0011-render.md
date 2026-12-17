---
ticket: EP-maintenance-US-0066-TK-0011
story: EP-maintenance-US-0066
stage: done
layer: Client Motion Engine
---

# Между снимками корабль летит по инерции вопреки приказу

[История](../EP-maintenance-US-0066-navigation.md) · [Исходный тикет](../../../../EP-0055-navigation-commands/EP-0055-US-0016-panel/EP-0055-US-0016-TK-0002-forecast/EP-0055-US-0016-TK-0002-forecast.md)

## Критерий приёмки

Проверить разгон из покоя и прогноз поворота. Закрепить поведение автоматической проверкой EP-0055 в соответствующем проекте Tests.

## Проверка

Текущая и предыдущая опорные позиции учитывают подтверждённый приказ своего снимка через общую математику Motion.

- `Client.Tests/Ep0055ReviewTests.RenderUsesConfirmedMotorOnly` — пройдено. Результат в `D:/DeepSpaceSaga/artifacts/validation/ep55-fixes/1797520170301/Client.epic.trx`.
