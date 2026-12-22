---
ticket: EP-maintenance-US-0073-TK-0005
story: EP-maintenance-US-0073
stage: done
---

# Дать карте и автопилоту один расчёт

[История](../EP-maintenance-US-0073-approach-guidance.md) · [EP-0055](../../../../EP-0055-navigation-commands/Documentation.md)

## Задача и проверка

После TK-0003 сопоставить путь и ETA с реальным шагом Motion. Переиспользовать уже рассчитанную кривую и исключить подмену линии после изменения состояния. Проверить оба снимка и регрессии №50.

## Code context

- src/DeepSpaceSaga.Client/UI/Screens/GameSession/NavigationTrajectoryProjector.cs
- src/DeepSpaceSaga.Client/UI/Screens/GameSession/ManeuverThrottleForecast.cs
- src/DeepSpaceSaga.Client/UI/Screens/GameSession/ManeuverForecastCache.cs
- tests/DeepSpaceSaga.Client.Tests/ApproachToThrottleForecastTests.cs
- DB/Documentation/04-Engineering/ApproachRoutes.md

## Результат

Линия и оценка пути используют моменты поворотов из принятого плана. Пройдены проверки старых снимков, смены курса и перехода на постоянную скорость.

Проверка выполнена в Release. Протокол — `D:/DeepSpaceSaga/artifacts/validation/solar-navigation/20261221-084853/CheckClient.trx`.
