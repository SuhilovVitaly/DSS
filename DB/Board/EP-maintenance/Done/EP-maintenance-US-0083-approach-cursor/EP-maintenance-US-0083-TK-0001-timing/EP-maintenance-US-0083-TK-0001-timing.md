---
ticket: EP-maintenance-US-0083-TK-0001
story: EP-maintenance-US-0083
stage: done
---

# Измерение повторных вычислений

[История](../EP-maintenance-US-0083-approach-cursor.md) · [EP-0055](../../../../EP-0055-navigation-commands/Documentation.md)

## Задача и проверка

Проверить продвижение прогноза от последней позиции при нескольких кадрах на один снимок, отмену при изменении цели, скорости и коррекции позиции.

## Code context

- tests/DeepSpaceSaga.Client.Tests/NavigationTimingTests.cs
- tests/DeepSpaceSaga.Client.Tests/ApproachToThrottleForecastTests.cs

## Результат

Подтверждено равенство полному расчёту для разгона и преследования между снимками. Смена курса, скорости, коррекция позиции и следующая секунда сбрасывают линию.

Проверка выполнена в Release. Протокол — `D:/DeepSpaceSaga/artifacts/validation/solar-navigation/20261221-084853/ReuseClient.trx`.
