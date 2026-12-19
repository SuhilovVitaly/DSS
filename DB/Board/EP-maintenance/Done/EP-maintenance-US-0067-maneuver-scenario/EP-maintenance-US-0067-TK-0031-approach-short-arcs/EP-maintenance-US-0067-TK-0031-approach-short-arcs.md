---
ticket: EP-maintenance-US-0067-TK-0031
story: EP-maintenance-US-0067
stage: done
---

# Короткая средняя дуга ApproachTo при движении цели

[История](../EP-maintenance-US-0067-maneuver-scenario.md)

На снимке Default_500 №245 корабль догоняет AST-0001 почти 268 секунд, хотя возможен проход за 64 секунды. Для движущейся цели учитывать обе средние дуги в комбинациях LRL и RLR. Сохранить скорость пилота, конечный курс цели, приоритет кратчайшего пути и прежнее правило при равной длине.

Регрессия в Motion должна воспроизводить входные данные снимка без внешнего JSON, проверять прогноз и исполнение для исходной и зеркальной геометрии.

## Проверка

[До исправления](D:/DeepSpaceSaga/artifacts/validation/approach-short-arcs/1797582327146/Before.trx) оба случая воспроизводили дефект. После исправления планировщик на исходных данных снимка №245 сократил оставшееся время с 267,617 до 64,028 с и путь с 262,918 до 62,903 км. При исполнении через 64 028 мс расстояние до AST-0001 составило 0,105 м, курс 46,8848°, скорость 982,44 м/с.

- [Motion](D:/DeepSpaceSaga/artifacts/validation/approach-short-arcs/1797582327146/Motion.trx) — прошли 1328 из 1329, включая обе регрессии. Единственное падение в ProductionTacticalBattleSourceUsesOnlyApprovedOperations относится к неизменённым файлам TacticalBattle.
- [Engine](D:/DeepSpaceSaga/artifacts/validation/approach-short-arcs/1797582327146/Engine.trx) — прошли 14 тестов ApproachTo.
- [Client](D:/DeepSpaceSaga/artifacts/validation/approach-short-arcs/1797582327146/Client.trx) — прошли 20 тестов ApproachTo и панели навигации.

Ручная приёмка в игре остаётся открытой.
