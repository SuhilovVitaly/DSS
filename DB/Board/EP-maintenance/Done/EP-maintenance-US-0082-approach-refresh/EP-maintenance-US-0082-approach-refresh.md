---
story: EP-maintenance-US-0082
epic: EP-maintenance
stage: done
---

# Прогноз при изменении курса и длинном разгоне

Как пилот я хочу видеть достижимый маршрут и оставшееся время при изменении тяги, масштаба, скорости симуляции и при загрузке полёта. Сценарий Default_500. Сохраняются управление скоростью у пилота, ограничения двигателя и текущие элементы интерфейса.

Связано с [EP-0055](../../../EP-0055-navigation-commands/Documentation.md) и [проверками манёвров US-0067](../EP-maintenance-US-0067-maneuver-scenario/EP-maintenance-US-0067-maneuver-scenario.md).

## Задачи и критерии

- [EP-maintenance-US-0082-TK-0001](./EP-maintenance-US-0082-TK-0001-turn/EP-maintenance-US-0082-TK-0001-turn.md) — Общая граница смены траектории
- [EP-maintenance-US-0082-TK-0002](./EP-maintenance-US-0082-TK-0002-plot/EP-maintenance-US-0082-TK-0002-plot.md) — Построение пути до и после обновления
- [EP-maintenance-US-0082-TK-0003](./EP-maintenance-US-0082-TK-0003-dock/EP-maintenance-US-0082-TK-0003-dock.md) — Проверка кнопки стыковки

## Проверка и повторное ревью

В дополнение к первичной проверке US-0081 выборка клиента обнаружила некорректное исходное состояние компьютера в GameSessionDockingRequestTests (`D:/DeepSpaceSaga/artifacts/validation/solar-navigation/20261221-084853/FinalNavClient.trx`). После разделения условий все пять проверок клика проходят. До изменений в прогнозе два теста воспроизвели ранний поворот и потерю конечной дуги при разгоне дольше горизонта (`D:/DeepSpaceSaga/artifacts/validation/solar-navigation/20261221-084853/TurnRedClient.trx`). После исправлений dotnet test -c Release с фильтром ApproachTo, GameSessionDockingRequestTests, PoweredApproach, ApproachProfile, ManeuverForecast — Motion 30/30, Client 33/33. Сверены расчёт при постоянной скорости и разгоне, длительность перехода, точка пересечения и сохранение кривой на последних 20 секундах. Проверки доступности команды в игре сохранены.
