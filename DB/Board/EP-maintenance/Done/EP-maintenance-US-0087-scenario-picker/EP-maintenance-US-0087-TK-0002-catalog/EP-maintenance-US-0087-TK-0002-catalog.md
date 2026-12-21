---
ticket: EP-maintenance-US-0087-TK-0002
story: EP-maintenance-US-0087
stage: done
---

# Переиспользование каталога

[История](../EP-maintenance-US-0087-scenario-picker.md) · [EP-0048](../../../../EP-0048-aurora-system/Documentation.md)

## Задача и проверка

Убрать пробное создание мира. Учитывать настройки, новые и удалённые пакеты, изменения метаданных и манифестов. Сохранить режимы запуска и сортировку.

## Code context

- src/DeepSpaceSaga.Engine.LocalClient/ScenarioRepository.cs
- src/DeepSpaceSaga.Engine.LocalClient/WorkingScenarioCatalog.cs
- tests/DeepSpaceSaga.Engine.Tests/WorkingScenarioCatalogTests.cs

## Результат

Проверены переиспользование строк и независимость возвращаемого массива, смена версии, дубликаты, удаление и восстановление пакета и манифеста.

Проверка выполнена в Release. Протокол — `D:/DeepSpaceSaga/artifacts/validation/scenario-menu/20261221-151337/MenuReleaseEngine.trx`.
