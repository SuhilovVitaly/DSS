---
ticket: EP-maintenance-US-0084-TK-0001
story: EP-maintenance-US-0084
stage: done
---

# Расчёт времени встречи

[История](../EP-maintenance-US-0084-slow-orbital-pass.md) · [EP-0055](../../../../EP-0055-navigation-commands/Documentation.md)

## Задача и проверка

Найти первую доступную точку орбиты при скорости корабля меньше скорости станции. Проверить подходы в обе стороны, эллипс, медленный ход, симуляцию по найденному времени.

## Code context

- src/DeepSpaceSaga.Motion/ApproachPlanner.cs
- tests/DeepSpaceSaga.Motion.Tests/PoweredApproachTests.cs
- src/DeepSpaceSaga.Motion/ApproachGuidance.cs

## Результат

Введена нижняя оценка времени закрытия дистанции с ограничением по ускорению цели. На круговых и эллиптических орбитах правильно учитывается возвращение цели. Проверены прежний профиль и отказ при подмене координат.

Проверка выполнена в Release. Протокол — `D:/DeepSpaceSaga/artifacts/validation/solar-navigation/20261221-084853/SlowVerifiedMotion.trx`.
