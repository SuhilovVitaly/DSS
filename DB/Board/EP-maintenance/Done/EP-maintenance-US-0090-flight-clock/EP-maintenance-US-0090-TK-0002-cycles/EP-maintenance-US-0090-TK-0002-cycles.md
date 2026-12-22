---
story: EP-maintenance-US-0090-flight-clock
ticket: EP-maintenance-US-0090-TK-0002-cycles
stage: done
layer: Engine
depends_on: []
---
# Не применять разовые команды раньше срока из-за внутренних экономических шагов.

[История](../EP-maintenance-US-0090-flight-clock.md) · [EP-0055](../../../../EP-0055-navigation-commands/Documentation.md)

## Code context

SimulationEngine.cs, SimulationEngine.EconomyTime.cs, SolarCycleTests.cs

## Проверка

SolarCycleTests и CombatForecastEngineManeuverTests прошли. Позиции совпадают при доставке каждого снимка с частотой 1 и 10 Гц. При пропусках публикаций точный момент исполнения разовой команды до подтверждения неизвестен.

Сводка проверок в истории.
