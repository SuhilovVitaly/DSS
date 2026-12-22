---
ticket: EP-maintenance-US-0084-TK-0002
story: EP-maintenance-US-0084
stage: done
---

# Проверка карты и сохранений

[История](../EP-maintenance-US-0084-slow-orbital-pass.md) · [EP-0055](../../../../EP-0055-navigation-commands/Documentation.md)

## Задача и проверка

Сравнить прогноз и полёт по снимку seq25 на 1, 5, 10, 20 м/с, проверить восстановление. Сохранить единицы времени и профиля.

## Code context

- tests/DeepSpaceSaga.Client.Tests/ApproachToThrottleForecastTests.cs
- src/DeepSpaceSaga.Engine/SimulationEngine.FlightSave.cs
- tests/DeepSpaceSaga.Engine.Tests/ApproachToEngineTests.cs

## Результат

Проверены время и позиция на карте при 1 и 5 м/с, в Engine проверено сохранение курсов и переключений после повторной загрузки.

Проверка выполнена в Release. Протокол — `D:/DeepSpaceSaga/artifacts/validation/solar-navigation/20261221-084853/SlowVerifiedClient.trx`.
