---
ticket: EP-maintenance-US-0075-TK-0003
story: EP-maintenance-US-0075
stage: done
---

# Удерживать курс на всём физическом интервале

[История](../EP-maintenance-US-0075-tracking-cadence.md) · [EP-0055](../../../../EP-0055-navigation-commands/Documentation.md)

## Задача и проверка

После TK-0002 проверять непрерывность Follow, KeepDistance и OrbitObject при дроблении 100 и 50 мс. Проверить поворот ухода от угрозы до заданного курса.

## Code context

- src/DeepSpaceSaga.Motion/FormationPlan.cs
- src/DeepSpaceSaga.Motion/RangePlan.cs
- src/DeepSpaceSaga.Motion/OrbitPlan.cs
- src/DeepSpaceSaga.Motion/MeetingPlan.cs
- src/DeepSpaceSaga.Motion/EscapePlan.cs

## Результат

Исправлены границы обновления курса и длительность последнего поворота. Проверены 11 комбинаций при дробном шаге.

Проверка выполнена в Release. Протокол — `D:/DeepSpaceSaga/artifacts/validation/solar-navigation/20261221-084853/Track1Motion.trx`.
