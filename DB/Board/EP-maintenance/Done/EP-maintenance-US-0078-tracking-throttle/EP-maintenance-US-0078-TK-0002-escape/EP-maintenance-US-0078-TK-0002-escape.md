---
ticket: EP-maintenance-US-0078-TK-0002
story: EP-maintenance-US-0078
stage: done
---

# Проверить начало и конец ухода в разных кадрах

[История](../EP-maintenance-US-0078-tracking-throttle.md) · [EP-0055](../../../../EP-0055-navigation-commands/Documentation.md)

## Задача и проверка

Сравнить шаги при длинном и коротком интервалах, сохранить курс при разгоне, гарантировать отмену старого прогноза при смене режима и параметров.

## Code context

- src/DeepSpaceSaga.Motion/PilotNavigation.cs
- src/DeepSpaceSaga.Motion/GuidanceSampling.cs
- tests/DeepSpaceSaga.Motion.Tests/EscapeBurnTests.cs

## Результат

Сохранён остаток шага управления и таймер ухода, проверены разгон, торможение и передача управления скоростью.

Проверка выполнена в Release. Протокол — `D:/DeepSpaceSaga/artifacts/validation/solar-navigation/20261221-084853/BurnMotion.trx`.
