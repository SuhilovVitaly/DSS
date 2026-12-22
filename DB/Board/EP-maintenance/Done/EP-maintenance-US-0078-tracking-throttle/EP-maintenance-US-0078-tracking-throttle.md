---
story: EP-maintenance-US-0078
epic: EP-maintenance
stage: done
---

# Прогноз сопровождения и ухода при изменении скорости

Как пилот я хочу видеть достижимый маршрут и оставшееся время при изменении тяги, масштаба, скорости симуляции и при загрузке полёта. Сценарий Default_500. Сохраняются управление скоростью у пилота, ограничения двигателя и текущие элементы интерфейса.

Связано с [EP-0055](../../../EP-0055-navigation-commands/Documentation.md) и [проверками манёвров US-0067](../EP-maintenance-US-0067-maneuver-scenario/EP-maintenance-US-0067-maneuver-scenario.md).

## Задачи и критерии

- [EP-maintenance-US-0078-TK-0001](./EP-maintenance-US-0078-TK-0001-forecast/EP-maintenance-US-0078-TK-0001-forecast.md) — Не обрывать линию на нулевой скорости и временных ограничениях
- [EP-maintenance-US-0078-TK-0002](./EP-maintenance-US-0078-TK-0002-escape/EP-maintenance-US-0078-TK-0002-escape.md) — Проверить начало и конец ухода в разных кадрах

## Проверка и повторное ревью

Снимок №25, пять астероидов и три режима тяги. В серии из 105 сценариев (в том числе 60 для Follow, KeepDistance, OrbitObject и Escape) все четыре вида прогноза при разгоне из покоя перестали обрываться на первом отсчёте. Ограничения после достижения заданной скорости по-прежнему отражаются в результате. Верифицированы обратный отсчёт до входа в зону, смена направления орбиты, пауза и окончание ухода с сохранением скорости. Разбиение физики на шаги 17 мс до исправления сдвигало положение при уходе на 1,47 см за минуту.

В `D:/DeepSpaceSaga/artifacts/validation/solar-navigation/20261221-084853/` находятся BurnBefore.csv, Burn.csv, BurnRedClient.trx и BurnRedMotion.trx (шесть исходных отказов), BurnClient.trx, BurnMotion.trx и BurnEngine.trx (49 + 30 + 35 успешных). В Release проверены TrackingBurn, EscapeBurn, ContactThrottleForecast, ApproachToThrottleForecast, TrackingCadence, Ep0055Us0020, PilotSpeed, TrackingTrajectory, TrackingSave. В игре Native5/frames.tsv зарегистрированы Follow, KeepDistance, OrbitObject и Escape, а также отдельная задержка на переходе к Matching, вынесенная в US-0079.
