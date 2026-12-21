---
ticket: EP-maintenance-US-0077-TK-0001
story: EP-maintenance-US-0077
stage: done
---

# Ограничить поиск пересечения достижимой зоной

[История](../EP-maintenance-US-0077-orbital-intercept.md) · [EP-0055](../../../../EP-0055-navigation-commands/Documentation.md)

## Задача и проверка

Использовать скорость вдоль орбиты для раннего отказа и поиска касательной. Сохранить горизонт 600 секунд и проверить границу между нулём и полным оборотом.

## Code context

- src/DeepSpaceSaga.Motion/CoastIntercept.cs
- tests/DeepSpaceSaga.Motion.Tests/OrbitalInterceptTests.cs

## Результат

Для орбитальной цели поиск пропускает интервалы вне зоны досягаемости и сохраняет полный поиск у границ.

Проверка выполнена в Release. Протокол — `D:/DeepSpaceSaga/artifacts/validation/solar-navigation/20261221-084853/OrbitMotion.trx`.
