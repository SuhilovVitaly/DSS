---
ticket: EP-maintenance-US-0078-TK-0001
story: EP-maintenance-US-0078
stage: done
---

# Не обрывать линию на нулевой скорости и временных ограничениях

[История](../EP-maintenance-US-0078-tracking-throttle.md) · [EP-0055](../../../../EP-0055-navigation-commands/Documentation.md)

## Задача и проверка

Старт из покоя с установленной скоростью, разгон и торможение для Follow, KeepDistance, OrbitObject и Escape. Воспроизводить исполняемую траекторию, не выдавать завершение ухода за встречу. Перепроверить временные отказы при достижении скорости.

## Code context

- src/DeepSpaceSaga.Client/UI/Screens/GameSession/ManeuverThrottleForecast.cs
- src/DeepSpaceSaga.Client/UI/Screens/GameSession/ManeuverForecastCache.cs
- tests/DeepSpaceSaga.Client.Tests/TrackingBurnTests.cs

## Результат

Прогноз проходит разгон в фоне, учитывает уже пройденный путь и не подменяет уход встречей.

Проверка выполнена в Release. Протокол — `D:/DeepSpaceSaga/artifacts/validation/solar-navigation/20261221-084853/BurnClient.trx`.
