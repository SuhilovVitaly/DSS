---
ticket: EP-maintenance-US-0073-TK-0003
story: EP-maintenance-US-0073
stage: done
---

# Удерживать достижимую кривую при движении по орбите

[История](../EP-maintenance-US-0073-approach-guidance.md) · [EP-0055](../../../../EP-0055-navigation-commands/Documentation.md)

## Задача и проверка

После TK-0002 использовать аналитическое движение и ожидаемую орбиту. При изменении цели или команды пилота перестроить план. Учитывать проверку раз в секунду и на пересечении, потерю цели, паузу, продолжение тяги. Повторить №245.

## Code context

- src/DeepSpaceSaga.Motion/PilotNavigation.cs
- src/DeepSpaceSaga.Motion/ApproachGuidance.cs
- tests/DeepSpaceSaga.Motion.Tests/ApproachToTests.cs
- tests/DeepSpaceSaga.Motion.Tests/PoweredApproachTests.cs
- tests/DeepSpaceSaga.Motion.Tests/ThrottleCadenceTests.cs

## Результат

Единый план сопровождается от старта и сохраняется после разгона. Проверены смена цели и тяги, потеря контакта и продолжение приказа скорости.

Проверка выполнена в Release. Протокол — `D:/DeepSpaceSaga/artifacts/validation/solar-navigation/20261221-084853/CheckMotion.trx`.
