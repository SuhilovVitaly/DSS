---
ticket: EP-maintenance-US-0073-TK-0001
story: EP-maintenance-US-0073
stage: done
---

# Сохранить время участков и профиль тяги в плане пролёта

[История](../EP-maintenance-US-0073-approach-guidance.md) · [EP-0055](../../../../EP-0055-navigation-commands/Documentation.md)

## Задача и проверка

У старых кривых сохраняются JSON и постоянная скорость. Новое необязательное поле должно пережить сериализацию без потери времени и орбиты.

## Code context

- src/DeepSpaceSaga.Contracts/ApproachRoute.cs
- tests/DeepSpaceSaga.Contracts.Tests/ApproachProfileTests.cs

## Результат

Поля времени и орбиты необязательны. Проверена сериализация обоих форматов.

Проверка выполнена в Release. Протокол — `D:/DeepSpaceSaga/artifacts/validation/solar-navigation/20261221-084853/Nav2Contracts.trx`.
