---
ticket: EP-maintenance-US-0086-TK-0003
story: EP-maintenance-US-0086
stage: done
---

# Прогноз прямого догона

[История](../EP-maintenance-US-0086-approach-wake.md) · [EP-0055](../../../../EP-0055-navigation-commands/Documentation.md)

## Задача и проверка

Проверить границу поворота, стоимость проекции и совпадение ETA с симуляцией.

## Code context

- src/DeepSpaceSaga.Client/UI/Screens/GameSession/NavigationTrajectoryProjector.cs
- tests/DeepSpaceSaga.Client.Tests/ApproachToThrottleForecastTests.cs

## Результат

Проектор и симуляция используют одну границу. Проверены точка встречи и отсутствие лишних отсчётов поворота на прямой.

Проверка выполнена в Release. Протокол — `D:/DeepSpaceSaga/artifacts/validation/approach-wake/20261221-145631/FinalClient.trx`.
