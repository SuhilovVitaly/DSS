---
story: EP-maintenance-US-0090-flight-clock
ticket: EP-maintenance-US-0090-TK-0003-dock
stage: done
layer: Motion
depends_on: []
---
# Устранить расхождение при попадании на границу зоны стыковки.

[История](../EP-maintenance-US-0090-flight-clock.md) · [EP-0055](../../../../EP-0055-navigation-commands/Documentation.md)

## Code context

DockPlan.cs, CoastIntercept.cs, SolarGuidanceTests.cs

## Проверка

SolarGuidanceTests и 92 прогона стыковки прошли. На 520 с обе команды переходят к запросу разрешения, в том числе на шагах 137 и 1600 мс.

Сводка проверок в истории.
