---
ticket: EP-maintenance-US-0082-TK-0002
story: EP-maintenance-US-0082
stage: done
---

# Построение пути до и после обновления

[История](../EP-maintenance-US-0082-approach-refresh.md) · [EP-0055](../../../../EP-0055-navigation-commands/Documentation.md)

## Задача и проверка

Сверить время и координаты встречи с исполнением после поворота цели. Сохранить последнюю дугу после 200 секунд разгона.

## Code context

- src/DeepSpaceSaga.Client/UI/Screens/GameSession/ManeuverThrottleForecast.cs
- src/DeepSpaceSaga.Client/UI/Screens/GameSession/NavigationTrajectoryProjector.cs
- tests/DeepSpaceSaga.Client.Tests/ApproachToThrottleForecastTests.cs

## Результат

Карта сохраняет начальную дугу и продолжает принятый маршрут после коррекции. У конечной дуги отдельный лимит точек.

Проверка выполнена в Release. Протокол — `D:/DeepSpaceSaga/artifacts/validation/solar-navigation/20261221-084853/TurnClient.trx`.
