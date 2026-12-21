---
ticket: EP-maintenance-US-0076-TK-0002
story: EP-maintenance-US-0076
stage: done
---

# Провести линию до порта без тысяч повторных поисков

[История](../EP-maintenance-US-0076-orbital-ports.md) · [EP-0055](../../../../EP-0055-navigation-commands/Documentation.md)

## Задача и проверка

После TK-0001 пройти поворот и прямой участок одним расчётом. Сопоставить ETA, длину и конечную позу с исполнением. Проверить изменение тяги.

## Code context

- src/DeepSpaceSaga.Client/UI/Screens/GameSession/NavigationTrajectoryProjector.cs
- src/DeepSpaceSaga.Client/UI/Screens/GameSession/ManeuverThrottleForecast.cs
- src/DeepSpaceSaga.Client/UI/Screens/GameSession/ManeuverForecastCache.cs
- tests/DeepSpaceSaga.Client.Tests/OrbitalPortForecastTests.cs

## Результат

Показаны дуга, прямая до входа в зону и синхронизация. При разгоне прогноз переиспользует общий расчёт в фоне.

Проверка выполнена в Release. Протокол — `D:/DeepSpaceSaga/artifacts/validation/solar-navigation/20261221-084853/PortClient.trx`.
