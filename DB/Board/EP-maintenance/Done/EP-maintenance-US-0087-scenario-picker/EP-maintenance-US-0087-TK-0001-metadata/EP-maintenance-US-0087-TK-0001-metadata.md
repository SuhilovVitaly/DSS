---
ticket: EP-maintenance-US-0087-TK-0001
story: EP-maintenance-US-0087
stage: done
---

# Сведения о сценарии без запуска мира

[История](../EP-maintenance-US-0087-scenario-picker.md) · [EP-0048](../../../../EP-0048-aurora-system/Documentation.md)

## Задача и проверка

Использовать проверку версии пакета, видимости, владельца и исходных данных корабля, в том числе манифеста. Проверить экипаж по реальному запуску.

## Code context

- src/DeepSpaceSaga.Engine/Content/EngineContentLoader.cs
- src/DeepSpaceSaga.Engine/Content/ScenarioContent.cs
- src/DeepSpaceSaga.Engine/Scenario/ScenarioLoader.cs
- tests/DeepSpaceSaga.Engine.Tests/Ep0048Us0001Tk0001CatalogTests.cs

## Результат

Количество членов экипажа по порядку списка равно 7, 2 и 7. Подтверждено запуском каждого мира в тесте.

Проверка выполнена в Release. Протокол — `D:/DeepSpaceSaga/artifacts/validation/scenario-menu/20261221-151337/MenuReleaseEngine.trx`.
