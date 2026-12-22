---
story: EP-maintenance-US-0090-flight-clock
ticket: EP-maintenance-US-0090-TK-0004-arrival
stage: done
layer: Client
depends_on: []
---
# Уточнить момент выхода на курс и перехода к удержанию или орбите.

[История](../EP-maintenance-US-0090-flight-clock.md) · [EP-0055](../../../../EP-0055-navigation-commands/Documentation.md)

## Code context

NavigationTrajectoryProjector.cs, SolarProjectionTests.cs

## Проверка

SolarProjectionTests и сравнение геометрии с шагами 137 и 500 мс прошли. Время перехода к удержанию, орбите и завершению разворота уточняется внутри последней выборки.

Сводка проверок в истории.
