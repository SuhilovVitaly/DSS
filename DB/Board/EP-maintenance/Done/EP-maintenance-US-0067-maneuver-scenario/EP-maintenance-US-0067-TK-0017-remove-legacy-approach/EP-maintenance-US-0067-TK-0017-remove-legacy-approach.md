---
ticket: EP-maintenance-US-0067-TK-0017
story: EP-maintenance-US-0067
stage: done
---

# Удалить navigation.approach и скрыть маркеры ApproachTo

[История](../EP-maintenance-US-0067-maneuver-scenario.md) · [ApproachTo](../EP-maintenance-US-0067-TK-0016-approach-to/EP-maintenance-US-0067-TK-0016-approach-to.md)

По решению игрока отменено требование восстанавливать старую команду из сохранений. Удалены определение, иконки, исполнение, данные цикла и снимка, прогноз погони, диагностика и клиентская карточка. Действующие приказы полёта сохраняют свою геометрию и прогресс.

ApproachTo использует общие расчёты кривых Дубинса и положения на кривой. Манёвр фиксирует позицию и курс цели в момент клика. Линия проходит через эту позицию и продолжается ещё две секунды. Номер, круг, точка назначения и подпись финиша для ApproachTo скрыты. Обычные маршруты по-прежнему размечены. Выделение объекта остаётся видимым.

## Проверка

Прошли все 27 тестов классов ApproachToTests, ApproachToEngineTests и ApproachToViewTests. Проверены отсутствие команды в каталоге, отказ при отправке старого идентификатора и сохранение нумерации обычного пролёта. Прошли 13 проверок SpeedHoldEngineTests.

- [Motion](D:/DeepSpaceSaga/artifacts/validation/remove-legacy-approach/1797536426732/Motion.trx) — 1303 из 1304. Проверка ForbiddenCallsTests обнаруживает запрещённые вызовы в TacticalBattle.
- [Engine](D:/DeepSpaceSaga/artifacts/validation/remove-legacy-approach/1797536426732/Engine.trx) — 89 из 95. Шесть вариантов GeneratedWorldPersistenceTests передают сохранение в LoadFromJson без флага isSave. Проверка scenarioContext отклоняет его до сравнения мира.
- [Client](D:/DeepSpaceSaga/artifacts/validation/remove-legacy-approach/1797536426732/Client.trx) — 216 из 220. Три проверки экономической сессии и одна проверка карты прерываются при загрузке мира с ошибкой Invalid chapter one freeport or world.
- [Performance](D:/DeepSpaceSaga/artifacts/validation/remove-legacy-approach/1797536426732/Performance.trx) — 3 из 3 проверок V2NativeMapEvidenceTests.

Проверки выполнены без запуска игры. Визуальная приёмка игроком открыта.
