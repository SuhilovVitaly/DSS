---
epic: EP-maintenance
story: EP-maintenance-US-0097-navigation
ticket: EP-maintenance-US-0097-TK-0001-legs
stage: done
layer: Motion
depends_on: [EP-maintenance-US-0098-TK-0004-arc]
files_touched: 5
---
# Сохранять дугу пролёта и проверять условия ожидания по физическому времени

## Результат и границы

Сохранять дугу пролёта и проверять условия ожидания по физическому времени. Проверять на исходных данных ревью [EP-0055](../../../../EP-0055-navigation-commands/Documentation.md). Сохранить управление тягой, совместимость сохранений и состав команд панели.

## Code context

- src/DeepSpaceSaga.Motion/PilotNavigation.cs
- src/DeepSpaceSaga.Motion/WaypointBrake.cs
- src/DeepSpaceSaga.Motion/CoastIntercept.cs
- tests/DeepSpaceSaga.Motion.Tests/NavigationStepTests.cs
- tests/DeepSpaceSaga.Motion.Tests/WaypointBrakeTests.cs

## Проверка

Автоматическая проверка завершена. Все 1 748 тематических тестов прошли. Материалы прогона — `D:/DeepSpaceSaga/artifacts/validation/nav-fix/20261223-082026/Validation.md`. Оконную проверку после исправления не проводили.
