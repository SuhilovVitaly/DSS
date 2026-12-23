---
epic: EP-maintenance
story: EP-maintenance-US-0097-navigation
ticket: EP-maintenance-US-0097-TK-0002-save
stage: done
layer: Engine
depends_on: [EP-maintenance-US-0097-TK-0001-legs]
files_touched: 2
---
# Загружать дугу промежуточной и конечной координаты с проверкой индекса и геометрии

## Результат и границы

Загружать дугу промежуточной и конечной координаты с проверкой индекса и геометрии. Проверять на исходных данных ревью [EP-0055](../../../../EP-0055-navigation-commands/Documentation.md). Сохранить управление тягой, совместимость сохранений и состав команд панели.

## Code context

- src/DeepSpaceSaga.Engine/SimulationEngine.FlightSave.cs
- tests/DeepSpaceSaga.Engine.Tests/WaypointBrakeSaveTests.cs

## Проверка

Автоматическая проверка завершена. Все 1 748 тематических тестов прошли. Материалы прогона — `D:/DeepSpaceSaga/artifacts/validation/nav-fix/20261223-082026/Validation.md`. Оконную проверку после исправления не проводили.
