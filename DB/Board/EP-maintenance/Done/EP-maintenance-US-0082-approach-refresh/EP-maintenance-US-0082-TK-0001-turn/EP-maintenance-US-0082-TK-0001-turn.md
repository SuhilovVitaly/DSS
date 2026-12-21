---
ticket: EP-maintenance-US-0082-TK-0001
story: EP-maintenance-US-0082
stage: done
---

# Общая граница смены траектории

[История](../EP-maintenance-US-0082-approach-refresh.md) · [EP-0055](../../../../EP-0055-navigation-commands/Documentation.md)

## Задача и проверка

При смене курса контакта учитывать остаток текущей секунды до решения либо проверять сразу перед пересечением.

## Code context

- src/DeepSpaceSaga.Motion/ApproachGuidance.cs
- tests/DeepSpaceSaga.Motion.Tests/ApproachToTests.cs

## Результат

Время до смены траектории вычисляется общей функцией. Проверены 877, 1 и 0 мс до решения.

Проверка выполнена в Release. Протокол — `D:/DeepSpaceSaga/artifacts/validation/solar-navigation/20261221-084853/TurnMotion.trx`.
