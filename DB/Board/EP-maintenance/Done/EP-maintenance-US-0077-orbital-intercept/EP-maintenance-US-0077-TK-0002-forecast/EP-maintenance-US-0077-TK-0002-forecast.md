---
ticket: EP-maintenance-US-0077-TK-0002
story: EP-maintenance-US-0077
stage: done
---

# Проверить преследование за горизонтом

[История](../EP-maintenance-US-0077-orbital-intercept.md) · [EP-0055](../../../../EP-0055-navigation-commands/Documentation.md)

## Задача и проверка

Проверить линию и отсутствие ложной встречи при преследовании далёкого объекта. Снять повторные замеры на орбитальных объектах и сопоставить с шагом симуляции.

## Code context

- tests/DeepSpaceSaga.Client.Tests/OrbitalInterceptForecastTests.cs
- src/DeepSpaceSaga.Client/UI/Screens/GameSession/NavigationTrajectoryProjector.cs

## Результат

Линия преследования за горизонтом соответствует реальному движению и не выдаёт недостижимую встречу за рассчитанную.

Проверка выполнена в Release. Протокол — `D:/DeepSpaceSaga/artifacts/validation/solar-navigation/20261221-084853/OrbitClient.trx`.
