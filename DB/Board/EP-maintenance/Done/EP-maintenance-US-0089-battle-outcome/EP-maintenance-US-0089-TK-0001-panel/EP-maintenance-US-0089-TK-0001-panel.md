---
epic: EP-maintenance
story: EP-maintenance-US-0089-battle-outcome
ticket: EP-maintenance-US-0089-TK-0001-panel
title: Регрессия панели итогов и перехода к результатам
stage: done
layer: Client.Tests
depends_on: []
files_touched: 1
serves: [AC1, AC2, AC3]
created: 2026-12-21T17:56:04Z
revision: 1
---
# Регрессия панели итогов и перехода к результатам

## Причина и решение
PhaseOutcomeTests ожидает старые показатели и обход обязательного экрана результатов. Использовать текущий результат Engine, независимую сверку с событиями и состоянием дронов, реальную маршрутизацию и отдельный повтор сцены.

## Code context
| Файл | Область | Изменение |
|---|---|---|
| tests/DeepSpaceSaga.Client.Tests/TacticalBattle/PhaseOutcomeTests.cs | Строки 10–26 | Проверки итогов, навигации и детерминированности |

## Инварианты
Сохранить seed, сценарий, проверку победы и причины. Не менять API и игровой код.

## Проверка и готовность
PhaseOutcomeTests, BattleNavigationTests и проверки EP-0042 через dotnet test с ограничением 300000 мс. Повторное ревью и git diff --check.

## Результат 21 декабря 2026

AC1–AC3 выполнены. Outcome_panel_and_navigation_match_reference сверяет ходы, выстрелы, попадания и потери, проверяет подписи со значениями и открытие BattleResultsScreen с исходным BattleId. Seed_one_replays_the_same_shots_and_outcome сверяет два независимых запуска, включая каждую запись о выстреле и число обращений к генератору.

Повторное ревью без замечаний. Сборка Release без предупреждений и ошибок. В первом прогоне прошли 23 проверки. После усиления проверки записей о выстрелах пройдены все 527 проверок расширенного набора, включая оба теста PhaseOutcomeTests. Проверены dotnet format whitespace и git diff --check. Окно игры не запускалось.

[Итоговый протокол](D:/DeepSpaceSaga/artifacts/validation/battle-outcome/20261221-195512/outcome.trx)
