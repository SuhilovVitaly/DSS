---
epic: EP-maintenance
story: EP-maintenance-US-0097-navigation
ticket: EP-maintenance-US-0097-TK-0003-bearing
stage: done
layer: Motion
depends_on: []
files_touched: 3
---
# Выбирать достижимую касательную в пределах 1% и проверять пеленг в момент завершения

## Результат и границы

Выбирать достижимую касательную в пределах 1% и проверять пеленг в момент завершения. Проверять на исходных данных ревью [EP-0055](../../../../EP-0055-navigation-commands/Documentation.md). Сохранить управление тягой, совместимость сохранений и состав команд панели.

## Code context

- src/DeepSpaceSaga.Motion/BearingPlan.cs
- src/DeepSpaceSaga.Motion/CoastIntercept.cs
- tests/DeepSpaceSaga.Motion.Tests/NavigationBearingTests.cs

## Проверка

Автоматическая проверка завершена. Все 1 748 тематических тестов прошли. Материалы прогона — `D:/DeepSpaceSaga/artifacts/validation/nav-fix/20261223-082026/Validation.md`. Оконную проверку после исправления не проводили.
