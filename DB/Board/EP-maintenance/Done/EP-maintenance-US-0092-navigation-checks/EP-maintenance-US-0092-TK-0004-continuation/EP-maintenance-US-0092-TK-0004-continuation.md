---
story: EP-maintenance-US-0092-navigation-checks
ticket: EP-maintenance-US-0092-TK-0004-continuation
stage: done
layer: Engine
depends_on: []
---
# Проверять незавершённый шаг сближения при восстановлении полёта.

[История](../EP-maintenance-US-0092-navigation-checks.md) · [EP-0055](../../../../EP-0055-navigation-commands/Documentation.md)

## Code context

SimulationEngine.FlightSave.cs, SolarCycleTests.cs

## Проверка

SolarCycleTests.PartialContactSampleSurvivesSaveAndLoad прошёл для встречи и маршрута с подходом на дистанцию. Проверены координаты после восстановления.

Сводка проверок в истории.
