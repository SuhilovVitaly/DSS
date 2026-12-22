---
story: EP-maintenance-US-0095-meeting-control
ticket: EP-maintenance-US-0095-TK-0004-forecast
layer: Client
stage: done
---
# Непрерывный прогноз на карте

[История](../EP-maintenance-US-0095-meeting-control.md) · [Условия встречи](../../../../EP-0055-navigation-commands/EP-0055-US-0019-rendezvous/EP-0055-US-0019-rendezvous.md)

## Code context

ManeuverForecastCache.cs, ManeuverThrottleForecast.cs, MeetingGuidanceTests.cs, ContactThrottleForecastTests.cs

## Проверка

Не терять пригодную линию и время на смене расчёта. Сбросить устаревшие данные при смене цели. Проверить прогноз, частоту и паузу на всех скоростях. Зависит от TK-0002.

Проверено в Release. Указанные проверки прошли. Состав прогонов и ограничения приведены в истории.
