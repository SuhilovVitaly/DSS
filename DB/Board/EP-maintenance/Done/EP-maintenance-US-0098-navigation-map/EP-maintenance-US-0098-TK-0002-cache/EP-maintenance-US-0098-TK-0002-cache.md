---
epic: EP-maintenance
story: EP-maintenance-US-0098-navigation-map
ticket: EP-maintenance-US-0098-TK-0002-cache
stage: done
layer: Client
depends_on: []
files_touched: 2
---
# Повторно использовать ожидающий прогноз без устаревания при смене курса и условий

## Результат и границы

Повторно использовать ожидающий прогноз без устаревания при смене курса и условий. Проверять на исходных данных ревью [EP-0055](../../../../EP-0055-navigation-commands/Documentation.md). Сохранить управление тягой, совместимость сохранений и состав команд панели.

## Code context

- src/DeepSpaceSaga.Client/UI/Screens/GameSession/NavigationTrajectoryProjector.cs
- tests/DeepSpaceSaga.Client.Tests/NavigationProjectionTests.cs

## Проверка

Автоматическая проверка завершена. Все 1 748 тематических тестов прошли. Материалы прогона — `D:/DeepSpaceSaga/artifacts/validation/nav-fix/20261223-082026/Validation.md`. Оконную проверку после исправления не проводили.
