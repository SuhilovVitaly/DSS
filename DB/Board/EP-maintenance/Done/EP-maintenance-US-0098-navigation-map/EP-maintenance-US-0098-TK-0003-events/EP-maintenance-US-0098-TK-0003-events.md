---
epic: EP-maintenance
story: EP-maintenance-US-0098-navigation-map
ticket: EP-maintenance-US-0098-TK-0003-events
stage: done
layer: Client
depends_on: [EP-maintenance-US-0097-TK-0004-bands]
files_touched: 3
---
# Проверять переход в удержание и выход на орбиту на физических интервалах

## Результат и границы

Проверять переход в удержание и выход на орбиту на физических интервалах. Проверять на исходных данных ревью [EP-0055](../../../../EP-0055-navigation-commands/Documentation.md). Сохранить управление тягой, совместимость сохранений и состав команд панели.

## Code context

- src/DeepSpaceSaga.Client/UI/Screens/GameSession/NavigationTrajectoryProjector.cs
- src/DeepSpaceSaga.Client/UI/Screens/GameSession/ManeuverThrottleForecast.cs
- tests/DeepSpaceSaga.Client.Tests/NavigationProjectionTests.cs

## Проверка

Автоматическая проверка завершена. Все 1 748 тематических тестов прошли. Материалы прогона — `D:/DeepSpaceSaga/artifacts/validation/nav-fix/20261223-082026/Validation.md`. Оконную проверку после исправления не проводили.
