---
ticket: EP-maintenance-US-0080-TK-0002
story: EP-maintenance-US-0080
stage: done
---

# Проверить состояние торможения при загрузке

[История](../EP-maintenance-US-0080-waypoint-brake.md) · [EP-0055](../../../../EP-0055-navigation-commands/Documentation.md)

## Задача и проверка

Сохранения без нового поля остаются совместимы. Проверить разрыв тяги, недопустимые значения и сохранение в повороте.

## Code context

- src/DeepSpaceSaga.Engine/SimulationEngine.FlightSave.cs
- tests/DeepSpaceSaga.Engine.Tests/WaypointBrakeSaveTests.cs

## Результат

Проверена загрузка внутри торможения, добавлена валидация соответствия приказу и геометрии.

Проверка выполнена в Release. Протокол — `D:/DeepSpaceSaga/artifacts/validation/solar-navigation/20261221-084853/BrakeEngine.trx`.
