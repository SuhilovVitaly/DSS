---
ticket: EP-maintenance-US-0080-TK-0001
story: EP-maintenance-US-0080
stage: done
---

# Стабилизировать положение, время и дистанцию остановки

[История](../EP-maintenance-US-0080-waypoint-brake.md) · [EP-0055](../../../../EP-0055-navigation-commands/Documentation.md)

## Задача и проверка

При снижении скорости не менять кривизну уже начатого торможения. Для зоны проверить момент входа на дуге и движение изнутри. Отказаться от устаревшего участка при смене команды или ручном вмешательстве.

## Code context

- src/DeepSpaceSaga.Contracts/FlightContracts.cs
- src/DeepSpaceSaga.Motion/PilotNavigation.cs
- src/DeepSpaceSaga.Motion/WaypointBrake.cs
- tests/DeepSpaceSaga.Motion.Tests/WaypointBrakeTests.cs

## Результат

Сохраняются кривизна и остатки дуги и пути. Зона, в которую корабль уже вошёл, учитывает возможную полную остановку.

Проверка выполнена в Release. Протокол — `D:/DeepSpaceSaga/artifacts/validation/solar-navigation/20261221-084853/BrakeMotion.trx`.
