---
ticket: EP-maintenance-US-0086-TK-0004
story: EP-maintenance-US-0086
stage: done
---

# Сохранение и продолжение

[История](../EP-maintenance-US-0086-approach-wake.md) · [EP-0055](../../../../EP-0055-navigation-commands/Documentation.md)

## Задача и проверка

Проверить валидацию границ, загрузку старых маршрутов и продолжение после выравнивания.

## Code context

- src/DeepSpaceSaga.Engine/SimulationEngine.FlightSave.cs
- tests/DeepSpaceSaga.Engine.Tests/ApproachToEngineTests.cs

## Результат

Проверены продолжение догона и отклонение изменённых границ.

Проверка выполнена в Release. Протокол — `D:/DeepSpaceSaga/artifacts/validation/approach-wake/20261221-145631/FinalEngine.trx`.
