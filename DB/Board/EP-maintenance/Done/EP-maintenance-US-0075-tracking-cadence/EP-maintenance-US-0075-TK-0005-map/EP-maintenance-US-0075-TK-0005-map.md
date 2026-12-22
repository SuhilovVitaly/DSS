---
ticket: EP-maintenance-US-0075-TK-0005
story: EP-maintenance-US-0075
stage: done
---

# Сверить линии с реальными манёврами

[История](../EP-maintenance-US-0075-tracking-cadence.md) · [EP-0055](../../../../EP-0055-navigation-commands/Documentation.md)

## Задача и проверка

После TK-0003 проверить траектории на снимке 25 и длительные проходы. Устранить разницу между просмотром и полётом при одинаковых начальных данных.

## Code context

- src/DeepSpaceSaga.Client/UI/Screens/GameSession/NavigationTrajectoryProjector.cs
- tests/DeepSpaceSaga.Client.Tests/TrackingTrajectoryTests.cs

## Результат

Сопоставлены фаза и координаты в момент присоединения. Исправление общего расчёта устранило рассогласование на карте.

Проверка выполнена в Release. Протокол — `D:/DeepSpaceSaga/artifacts/validation/solar-navigation/20261221-084853/Track1Client.trx`.
