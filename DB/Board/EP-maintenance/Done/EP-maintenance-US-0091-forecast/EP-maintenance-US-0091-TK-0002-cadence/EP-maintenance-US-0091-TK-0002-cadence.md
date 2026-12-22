---
story: EP-maintenance-US-0091-forecast
ticket: EP-maintenance-US-0091-TK-0002-cadence
stage: done
layer: Client
depends_on: []
---
# Повторно использовать прогноз между публикациями при неизменных условиях движения.

[История](../EP-maintenance-US-0091-forecast.md) · [EP-0055](../../../../EP-0055-navigation-commands/Documentation.md)

## Code context

GameSessionScreen.Proposal.cs, GameSessionScreen.FlightPrediction.cs, NavigationTrajectoryProjector.cs, SolarProjectionTests.cs

## Проверка

77 прогонов при 60 кадрах в секунду и 525 проверок основной матрицы. Полных повторных проекций синхронной линии на том же снимке при совпадающем полёте за первую секунду нет. Новая публикация или расхождение допускают обновление.

Сводка проверок в истории.
