---
ticket: EP-maintenance-US-0075-TK-0002
story: EP-maintenance-US-0075
stage: done
---

# Продолжить интервал от исходного наблюдения

[История](../EP-maintenance-US-0075-tracking-cadence.md) · [EP-0055](../../../../EP-0055-navigation-commands/Documentation.md)

## Задача и проверка

После TK-0001 восстановить начало интервала для движущихся и орбитальных целей, включая дробление тяги. Проверить одинаковый путь при разном шаге снимков.

## Code context

- src/DeepSpaceSaga.Motion/GuidanceSampling.cs
- src/DeepSpaceSaga.Motion/PilotNavigation.cs
- tests/DeepSpaceSaga.Motion.Tests/TrackingCadenceTests.cs

## Результат

Восстанавливается начало неполного интервала, включая время орбитальной цели. Проверены короткие шаги во время разгона и после выхода на заданную скорость.

Проверка выполнена в Release. Протокол — `D:/DeepSpaceSaga/artifacts/validation/solar-navigation/20261221-084853/Track1Motion.trx`.
