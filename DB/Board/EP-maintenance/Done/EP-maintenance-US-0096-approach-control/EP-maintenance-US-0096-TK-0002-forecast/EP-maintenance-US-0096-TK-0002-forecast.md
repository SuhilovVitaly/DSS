---
story: EP-maintenance-US-0096-approach-control
ticket: EP-maintenance-US-0096-TK-0002-forecast
layer: Client
stage: done
---
# Продолжение расчётной линии при публикациях

[История](../EP-maintenance-US-0096-approach-control.md) · [Правило выбора](../../EP-maintenance-US-0086-approach-wake/EP-maintenance-US-0086-approach-wake.md)

## Code context

ManeuverForecastCache.cs, NavigationTrajectoryProjector.cs, ApproachToThrottleForecastTests.cs

## Проверка

Повторно использовать проверенную кривую при подтверждении и паузе, с разгоном и без. Не показывать старый путь при изменении цели или тяги. Зависит от TK-0001.

Проверено в Release. Указанные проверки прошли. Состав прогонов и ограничения приведены в истории.
