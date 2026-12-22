---
ticket: EP-maintenance-US-0087-TK-0003
story: EP-maintenance-US-0087
stage: done
---

# Однократная фоновая загрузка при открытии

[История](../EP-maintenance-US-0087-scenario-picker.md) · [EP-0048](../../../../EP-0048-aurora-system/Documentation.md)

## Задача и проверка

Проверить задержку, возврат, активацию и выбор. Сверить проверки видимости Tutorial и прямого старта с действующим профилем EP-0048 и версией Авроры EP-0053. Подготовить каталог в фоне и применять данные на потоке интерфейса.

## Code context

- src/DeepSpaceSaga.Client/Program.cs
- src/DeepSpaceSaga.Client/UI/SkiaWindow.cs
- src/DeepSpaceSaga.Client/UI/Screens/ScenarioSelect/ScenarioSelectScreen.cs
- tests/DeepSpaceSaga.Client.Tests/ScenarioSelectScreenTests.cs
- tests/DeepSpaceSaga.Client.Tests/TutorialScenarioTests.cs

## Результат

Проверены начальная загрузка, отмена и возврат. Старый запрос не подменяет новый список. Результаты замеров приведены в истории.

Проверка выполнена в Release. Протокол — `D:/DeepSpaceSaga/artifacts/validation/scenario-menu/20261221-151337/PickerReleaseClient.trx`.
