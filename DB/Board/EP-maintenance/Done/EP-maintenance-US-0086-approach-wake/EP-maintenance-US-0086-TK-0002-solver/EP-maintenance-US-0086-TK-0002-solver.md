---
ticket: EP-maintenance-US-0086-TK-0002
story: EP-maintenance-US-0086
stage: done
---

# Раннее выравнивание при ограничении ETA

[История](../EP-maintenance-US-0086-approach-wake.md) · [EP-0055](../../../../EP-0055-navigation-commands/Documentation.md)

## Задача и проверка

Проверить достижимость линии позади цели, время встречи и сохранение плана на шагах симуляции. Проверить снимки 25, 68, 79.

## Code context

- src/DeepSpaceSaga.Motion/ApproachAlignment.cs
- src/DeepSpaceSaga.Motion/ApproachGuidance.cs
- src/DeepSpaceSaga.Motion/ApproachKinematics.cs
- tests/DeepSpaceSaga.Motion.Tests/ApproachAlignmentTests.cs
- tests/DeepSpaceSaga.Motion.Tests/PoweredApproachTests.cs

## Результат

Реализованы расчёт курса и поиск раннего выравнивания с ограничением времени. Навигационные проверки прошли, отдельный сбой статической проверки TacticalBattle описан в истории.

Проверка выполнена в Release. Протокол — `D:/DeepSpaceSaga/artifacts/validation/approach-wake/20261221-145631/FinalMotion.trx`.
