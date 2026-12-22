---
ticket: EP-maintenance-US-0073-TK-0002
story: EP-maintenance-US-0073
stage: done
---

# Выбрать короткий проход при разгоне и торможении

[История](../EP-maintenance-US-0073-approach-guidance.md) · [EP-0055](../../../../EP-0055-navigation-commands/Documentation.md)

## Задача и проверка

После TK-0001 решить задачу для трёх участков, включая окончание разгона, с выходом на курс цели. Сравнить время шести семейств. Снимок №25 AST-0018 до 90 с, №68 SPC-1053 до 110 с. Проверить ограничения двигателя и дробные шаги времени.

## Code context

- src/DeepSpaceSaga.Motion/ApproachPlanner.cs
- src/DeepSpaceSaga.Motion/ApproachLineCaptureMath.cs
- src/DeepSpaceSaga.Motion/ApproachKinematics.cs
- tests/DeepSpaceSaga.Motion.Tests/PoweredApproachTests.cs

## Результат

Поиск сравнивает шесть семейств с учётом насыщения скорости и вырожденных участков. Добавлены проверки коротких кривых.

Проверка выполнена в Release. Протокол — `D:/DeepSpaceSaga/artifacts/validation/solar-navigation/20261221-084853/CheckMotion.trx`.
