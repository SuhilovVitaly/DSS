---
epic: EP-maintenance
story: EP-maintenance-US-0088-paused-forecast
ticket: EP-maintenance-US-0088-TK-0001-cache
title: Сохранение прогноза при повторной публикации мира
stage: done
layer: Client
depends_on: []
files_touched: 5
serves: [AC1, AC2, AC3]
created: 2026-12-21T17:31:00Z
revision: 1
---
# Сохранение прогноза при повторной публикации мира

## Why
Сравнение FlightFrame учитывает ссылку на ModuleHealth. Номер публикации также меняет ключ синхронного прогноза при остановленном времени.

## Decisions
Поручение игрока об исправлении мерцания, повторном ревью и проверке всех видов команд по последнему снимку.

## Assumptions
Пауза мира отличается от приостановленного приказа. Видимость и параметры двигателя продолжают поступать из текущего состояния.

## Code context
Пути клиента от src/DeepSpaceSaga.Client/UI/Screens/GameSession/.

| Файл | Участок | Изменение |
|---|---|---|
| NavigationTrajectoryProjector.cs | ForecastCache.Get | Сравнить входы движения и маршрут по значениям |
| ManeuverForecastCache.cs | SameBurn, Get, FirstStep | Сохранить выполняемый расчёт и готовую линию |
| GameSessionScreen.Proposal.cs | Forecast, DrawProposal | Единый результат на кадр, ключ на паузе |
| GameSessionScreen.cs | DrawFutureTrajectories, DrawNavigationTrajectories | Повторное использование проекций покоящегося кадра |
| tests/DeepSpaceSaga.Client.Tests/PausedForecastTests.cs | Новый | Регрессии кеша и панели |

## Public API after the change
Без изменений.

## Implementation steps
Сравнить навигационные данные без оформления и ссылок на массивы. Сохранять согласованные точки и время до изменения входов. Проверить повторные снимки и реальные изменения.

## Out of scope
Изменение движка, расчётных допусков и контрактов.

## Invariants
Смена цели не возвращает старый путь. Публикация прогресса привязана к своей задаче. Карта и прибор используют одну линию.

## Tests
PausedForecastTests, ContactThrottleForecastTests, TrackingBurnTests, ApproachToThrottleForecastTests, NavigationDashboardTests, проверки EP-0055. Запуск через dotnet test с отдельным каталогом результатов и ограничением 300000 мс. Повторить отрисовку seq117 и матрицу команд.

## Definition of Done
Пройдены AC1–AC3, выполнены ревью и git diff --check, результаты зафиксированы в тикете.

## Проверка и повторное ревью 21 декабря 2026

AC1–AC3 выполнены. После первого расчёта AST-0006 на всех 27 кадрах сохранились 419 точек и одна задача расчёта. При достижимой цели время осталось 175775 мс. Повторная публикация состояния сохраняет результат, изменения параметров двигателя, приказа, цели или геометрии окна учитываются. Блокирующих замечаний при повторном ревью нет.

Release собран без предупреждений. Пройден 501 тест, включая 9 новых проверок. На 120 вариантах приказов и предпросмотра и 15 вариантах ручного управления и дрейфа мерцание не воспроизвелось. Применены синтетические обновления снимка и отрисовка Skia в памяти, без запуска игрового окна.

В более широком прогоне 518 из 519. Проверка PhaseOutcomeTests ожидает 21 ход вместо 24. Контроль со старым клиентом воспроизвёл то же расхождение. dotnet format whitespace обнаружил 43 замечания в старых строках, изменённые строки и новый файл тестов без замечаний.

[Команды и проверка](D:/DeepSpaceSaga/artifacts/validation/paused-plot/20261221-192952/Verification.txt), [тесты](D:/DeepSpaceSaga/artifacts/validation/paused-plot/20261221-192952/final.trx), [снимок](D:/DeepSpaceSaga/artifacts/validation/paused-plot/20261221-192952/Replay.txt), [матрица](D:/DeepSpaceSaga/artifacts/validation/paused-plot/20261221-192952/Commands.txt).
