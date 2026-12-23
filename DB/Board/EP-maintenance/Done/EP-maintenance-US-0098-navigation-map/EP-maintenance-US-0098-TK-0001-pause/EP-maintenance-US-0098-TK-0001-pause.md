---
epic: EP-maintenance
story: EP-maintenance-US-0098-navigation-map
ticket: EP-maintenance-US-0098-TK-0001-pause
stage: done
layer: Client
depends_on: []
files_touched: 3
---
# Сохранять подтверждённый прогноз при паузе и ограничить экстраполяцию моментом стыковки

## Результат и границы

Сохранять подтверждённый прогноз при паузе и ограничить экстраполяцию моментом стыковки. Проверять на исходных данных ревью [EP-0055](../../../../EP-0055-navigation-commands/Documentation.md). Сохранить управление тягой, совместимость сохранений и состав команд панели.

## Code context

- src/DeepSpaceSaga.Client/UI/Screens/GameSession/GameSessionScreen.cs
- src/DeepSpaceSaga.Client/UI/Screens/GameSession/ManeuverForecastCache.cs
- tests/DeepSpaceSaga.Client.Tests/NavigationTimingTests.cs

## Проверка

Автоматическая проверка завершена. Все 1 748 тематических тестов прошли. Материалы прогона — `D:/DeepSpaceSaga/artifacts/validation/nav-fix/20261223-082026/Validation.md`. Оконную проверку после исправления не проводили.
