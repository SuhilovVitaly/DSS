---
story: EP-maintenance-US-0083
epic: EP-maintenance
stage: done
---

# Повторное использование прогноза при преследовании

Как пилот я хочу видеть достижимый маршрут и оставшееся время при изменении тяги, масштаба, скорости симуляции и при загрузке полёта. Сценарий Default_500. Сохраняются управление скоростью у пилота, ограничения двигателя и текущие элементы интерфейса.

Связано с [EP-0055](../../../EP-0055-navigation-commands/Documentation.md) и [проверками манёвров US-0067](../EP-maintenance-US-0067-maneuver-scenario/EP-maintenance-US-0067-maneuver-scenario.md).

## Задачи и критерии

- [EP-maintenance-US-0083-TK-0001](./EP-maintenance-US-0083-TK-0001-timing/EP-maintenance-US-0083-TK-0001-timing.md) — Измерение повторных вычислений
- [EP-maintenance-US-0083-TK-0002](./EP-maintenance-US-0083-TK-0002-reuse/EP-maintenance-US-0083-TK-0002-reuse.md) — Предсказание до очередного решения

## Проверка и повторное ревью

С исходных позиций seq25 проверено 1338 вариантов без изменения тяги (`D:/DeepSpaceSaga/artifacts/validation/solar-navigation/20261221-084853/ApproachCases.csv`), включая 1296 орбитальных на скоростях 55, 906,6 и 6000 м/с. Для 19 случаев карта показывает преследование без времени встречи. Предварительная проверка трёх регрессий — `D:/DeepSpaceSaga/artifacts/validation/solar-navigation/20261221-084853/ReuseRedClient.trx`. Повторно в dotnet test -c Release по NavigationTiming, ApproachTo, Ep0055Us0016, ForecastCache и ManeuverForecast — 54 из 54. Сравнение `D:/DeepSpaceSaga/artifacts/validation/solar-navigation/20261221-084853/PursuitBefore.csv` и `D:/DeepSpaceSaga/artifacts/validation/solar-navigation/20261221-084853/Pursuit.csv` — четыре цели × пять интервалов от 2 до 250 мс, до следующей проверки линии требуется одно построение вместо 4–500. На AST-0016 с интервалом 10 мс суммарное время 51,29 → 4,92 мс, погрешность первых двух узлов после изменения 0. Это отдельный прогон с прогревом. До обновления последняя точка преследования остаётся на прежней границе горизонта, до секунды короче 200 с. Условие переиспользования исключает маршрут со встречей, криволинейную цель, смену скорости или решения.
