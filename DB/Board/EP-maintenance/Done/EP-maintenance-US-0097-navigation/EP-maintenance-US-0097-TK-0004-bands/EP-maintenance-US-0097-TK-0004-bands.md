---
epic: EP-maintenance
story: EP-maintenance-US-0097-navigation
ticket: EP-maintenance-US-0097-TK-0004-bands
stage: done
layer: Motion
depends_on: []
files_touched: 4
---
# Исключить краткий пролёт через полосу из устойчивого удержания и обращения по орбите

## Результат и границы

Исключить краткий пролёт через полосу из устойчивого удержания и обращения по орбите. Проверять на исходных данных ревью [EP-0055](../../../../EP-0055-navigation-commands/Documentation.md). Сохранить управление тягой, совместимость сохранений и состав команд панели.

## Code context

- src/DeepSpaceSaga.Motion/OrbitPlan.cs
- src/DeepSpaceSaga.Motion/RangePlan.cs
- src/DeepSpaceSaga.Motion/FormationPlan.cs
- tests/DeepSpaceSaga.Motion.Tests/NavigationBandTests.cs

## Проверка

Автоматическая проверка завершена. Все 1 748 тематических тестов прошли. Материалы прогона — `D:/DeepSpaceSaga/artifacts/validation/nav-fix/20261223-082026/Validation.md`. Оконную проверку после исправления не проводили.
