---
ticket: EP-maintenance-US-0080-TK-0003
story: EP-maintenance-US-0080
stage: done
---

# Сопоставить остановку в прогнозе с реальным полётом

[История](../EP-maintenance-US-0080-waypoint-brake.md) · [EP-0055](../../../../EP-0055-navigation-commands/Documentation.md)

## Задача и проверка

Проверить совпадение времени и конечной позиции на выборке остановок у точки, в зоне и у заданной вручную границы.

## Code context

- src/DeepSpaceSaga.Client/UI/Screens/GameSession/NavigationTrajectoryProjector.cs
- tests/DeepSpaceSaga.Client.Tests/WaypointBrakeForecastTests.cs

## Результат

Сопоставлены полный прогноз и остаток маршрута с физикой движения.

Проверка выполнена в Release. Протокол — `D:/DeepSpaceSaga/artifacts/validation/solar-navigation/20261221-084853/BrakeClient.trx`.
