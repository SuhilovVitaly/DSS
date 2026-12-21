---
story: EP-maintenance-US-0079
epic: EP-maintenance
stage: done
---

# Убрать повторный расчёт разгона на смене фазы перехвата

Как пилот я хочу видеть достижимый маршрут и оставшееся время при изменении тяги, масштаба, скорости симуляции и при загрузке полёта. Сценарий Default_500. Сохраняются управление скоростью у пилота, ограничения двигателя и текущие элементы интерфейса.

Связано с [EP-0055](../../../EP-0055-navigation-commands/Documentation.md) и [проверками манёвров US-0067](../EP-maintenance-US-0067-maneuver-scenario/EP-maintenance-US-0067-maneuver-scenario.md).

## Задачи и критерии

- [EP-maintenance-US-0079-TK-0001](./EP-maintenance-US-0079-TK-0001-cursor/EP-maintenance-US-0079-TK-0001-cursor.md) — Сохранить предыдущий прогноз при поступлении снимка
- [EP-maintenance-US-0079-TK-0002](./EP-maintenance-US-0079-TK-0002-runtime/EP-maintenance-US-0079-TK-0002-runtime.md) — Сопоставить время симуляции, фактическую позу и темп рисования

## Проверка и повторное ревью

Протоколы в `D:/DeepSpaceSaga/artifacts/validation/solar-navigation/20261221-084853/`. В Native5/frames.tsv после разгона при переходе к выравниванию скорости кадры 1419–1420 заняли 99,46 и 191,47 мс. В Native6/frames.tsv после переноса курсора оставался кадр 104,65 мс рядом с паузой. В Native7/game.log клавиша отработала за доли миллисекунды после первого нажатия, при переносе паузы остался кадр 106,75 мс в Native7/frames.tsv. У Native8/frames.tsv и Native8/stages.tsv на панели информации ушло 107,271 мс за кадр 1438. При чтении состояния записи RescueStatus ожидал блокировку симуляции.

В Native9/frames.tsv, Native9/stages.tsv, Native9/game.log и Native9/native.json повторено 1819 кадров с 13 нажатиями пробела. После первых 30 кадров медиана 10,21 мс, p95 14,09 мс, максимум 26,13 мс. Отрицательных шагов визуального времени нет, при подтверждении первой паузы ×100 уточнение +5 мс движения. Время счётчика IntegratedMs отражает длину запрошенных интервалов, у аналитического ApproachTo стоимость выборки от этой длины не зависит.

Отдельные проверки Release dotnet test по NavigationTiming, TacticalMapSmoothness, SnapshotBuffer, PauseResume, MapReadConcurrency, Ep0049Us0006, Ep0053Us0009, Ep0051Us0005, AuroraCampaignPath, TrackingBurn и TrackingTrajectory — 47 клиентских и 15 движка. В Native6 у Default_500 обращение к порту через API было отклонено из-за отсутствия модуля. В повторный сценарий с профилированием этот запрос не входил.
