---
ticket: EP-maintenance-US-0086-TK-0001
story: EP-maintenance-US-0086
stage: done
---

# Граница прямого догона

[История](../EP-maintenance-US-0086-approach-wake.md) · [EP-0055](../../../../EP-0055-navigation-commands/Documentation.md)

## Задача и проверка

Хранить время последнего поворота без потери старых маршрутов.

## Code context

- src/DeepSpaceSaga.Contracts/ApproachRoute.cs

## Результат

Добавлена необязательная граница последнего поворота. Прежние записи без неё читаются.

Проверка выполнена в Release. Протокол — `D:/DeepSpaceSaga/artifacts/validation/approach-wake/20261221-145631/FinalContracts.trx`.
