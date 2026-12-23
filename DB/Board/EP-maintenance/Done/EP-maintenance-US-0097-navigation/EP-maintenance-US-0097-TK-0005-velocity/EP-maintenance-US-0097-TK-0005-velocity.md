---
epic: EP-maintenance
story: EP-maintenance-US-0097-navigation
ticket: EP-maintenance-US-0097-TK-0005-velocity
stage: done
layer: Motion
depends_on: []
files_touched: 2
---
# Уточнять момент согласования вектора внутри последнего шага

## Результат и границы

Уточнять момент согласования вектора внутри последнего шага. Проверять на исходных данных ревью [EP-0055](../../../../EP-0055-navigation-commands/Documentation.md). Сохранить управление тягой, совместимость сохранений и состав команд панели.

## Code context

- src/DeepSpaceSaga.Motion/VelocityPlan.cs
- tests/DeepSpaceSaga.Motion.Tests/NavigationVelocityTests.cs

## Проверка

Автоматическая проверка завершена. Все 1 748 тематических тестов прошли. Материалы прогона — `D:/DeepSpaceSaga/artifacts/validation/nav-fix/20261223-082026/Validation.md`. Оконную проверку после исправления не проводили.
