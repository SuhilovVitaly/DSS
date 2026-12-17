---
ticket: EP-maintenance-US-0067-TK-0020
story: EP-maintenance-US-0067
stage: done
---

# Выбирать ранний выход на курс при равной длине ApproachTo

[История](../EP-maintenance-US-0067-maneuver-scenario.md)

Приоритет имеет кратчайший путь. Среди маршрутов одинаковой длины выбирать тот, на котором корабль раньше завершает последний поворот и сохраняет курс цели до прохода. Управление скоростью остаётся у игрока.

## Проверка

Прошли 167 тематических проверок без запуска игры. [Motion](D:/DeepSpaceSaga/artifacts/validation/speed-gap-approach-ties/1797538384865/Motion.trx) — 53, [Engine](D:/DeepSpaceSaga/artifacts/validation/speed-gap-approach-ties/1797538384865/Engine.trx) — 57, [Client](D:/DeepSpaceSaga/artifacts/validation/speed-gap-approach-ties/1797538384865/Client.trx) — 57. Для неподвижной и движущейся цели проверены два равных пути с разным моментом последнего поворота. Отдельный тест сохраняет приоритет более короткого пути с поздним поворотом. Ручная приёмка открыта.
