---
epic: EP-maintenance
story: EP-maintenance-US-0098-navigation-map
ticket: EP-maintenance-US-0098-TK-0004-arc
stage: done
layer: Contracts
depends_on: []
files_touched: 2
---
# Сохранять вторую дугу траектории с чтением старого формата

## Результат и границы

Сохранять вторую дугу траектории с чтением старого формата. Проверять на исходных данных ревью [EP-0055](../../../../EP-0055-navigation-commands/Documentation.md). Сохранить управление тягой, совместимость сохранений и состав команд панели.

## Code context

- src/DeepSpaceSaga.Contracts/FlightContracts.cs
- tests/DeepSpaceSaga.Contracts.Tests/NavigationArcTests.cs

## Проверка

Автоматическая проверка завершена. Все 1 748 тематических тестов прошли. Материалы прогона — `D:/DeepSpaceSaga/artifacts/validation/nav-fix/20261223-082026/Validation.md`. Оконную проверку после исправления не проводили.
