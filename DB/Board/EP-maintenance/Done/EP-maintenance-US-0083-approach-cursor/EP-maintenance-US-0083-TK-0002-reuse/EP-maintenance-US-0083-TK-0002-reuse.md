---
ticket: EP-maintenance-US-0083-TK-0002
story: EP-maintenance-US-0083
stage: done
---

# Предсказание до очередного решения

[История](../EP-maintenance-US-0083-approach-cursor.md) · [EP-0055](../../../../EP-0055-navigation-commands/Documentation.md)

## Задача и проверка

На одном снимке продвигать ApproachTo на прошедшее время. До следующей проверки не просчитывать повторно все 200 секунд преследования недостижимой цели при неизменном движении.

## Code context

- src/DeepSpaceSaga.Client/UI/Screens/GameSession/GameSessionScreen.FlightPrediction.cs
- src/DeepSpaceSaga.Client/UI/Screens/GameSession/NavigationTrajectoryProjector.cs

## Результат

Добавлено продвижение ApproachTo по разнице времени. Для недостижимой цели проверяются обе позиции и решение автопилота, прежняя линия не мутируется.

Проверка выполнена в Release. Протокол — `D:/DeepSpaceSaga/artifacts/validation/solar-navigation/20261221-084853/Pursuit.csv`.
