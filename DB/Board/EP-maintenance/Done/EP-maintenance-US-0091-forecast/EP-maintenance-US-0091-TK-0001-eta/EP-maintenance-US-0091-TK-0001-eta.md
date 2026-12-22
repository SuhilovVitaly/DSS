---
story: EP-maintenance-US-0091-forecast
ticket: EP-maintenance-US-0091-TK-0001-eta
stage: done
layer: Client
depends_on: []
---
# Убирать пройденный путь и отсчитывать оставшееся время на ручных и автоматических маршрутах и при синхронизации.

[История](../EP-maintenance-US-0091-forecast.md) · [EP-0055](../../../../EP-0055-navigation-commands/Documentation.md)

## Code context

GameSessionScreen.Proposal.cs, GameSessionScreen.RouteEditor.cs, NavigationTrajectoryProjector.cs, SolarProjectionTests.cs

## Проверка

SolarProjectionTests и 49 прогонов автоматического маршрута прошли. Синхронизация длительностью 20 с завершает отсчёт через 800 мс на ×100.

Сводка проверок в истории.
