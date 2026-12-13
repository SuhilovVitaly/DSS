---
epic: EP-0047-rescue-shuttle
story: EP-0047-US-0004-flight-fuel
title: "Расход топлива в свободном полёте и потеря тяги"
stage: implemented
approval_kind: delegated-planning
dependencies: [EP-0047-US-0003-emergency-rations]
created: 2026-12-12T08:41:28Z
source_request: "По пройденному пути, включая манёвры. Топлива хватает с запасом на прямой маршрут, при долгом отклонении можно остаться без тяги."
current_review: complete
revision: 1
---

# Расход топлива в свободном полёте и потеря тяги

## Входное техническое задание

«По пройденному пути, включая манёвры. Топлива хватает с запасом на прямой маршрут, при долгом отклонении можно остаться без тяги.» Из [условий пролога](../Documentation.md). Время записи решения в этой редакции UTC 2026-12-12T08:41:28Z.

## User story

Капитан видит остаток топлива и дальность полёта. Развороты и отклонения от маршрута уменьшают запас по фактическому пути. Когда бак пуст, капитан видит причину отказа двигателя.

## Grounding

`src/DeepSpaceSaga.Motion/HoldMotion.cs:16`, `src/DeepSpaceSaga.Engine/Scenario/ScenarioData.cs:352`, `src/DeepSpaceSaga.Engine/SimulationEngine.cs:1347`, `src/DeepSpaceSaga.Engine/SimulationEngine.cs:3598`. Обоснование и ограничения каждого изменения приведены в таблицах Code context.

## Acceptance criteria

- **AC-01.** Прямая, дуга и разворот при одинаковой постоянной скорости расходуют одинаковый путь за один интервал. При торможении путь перестаёт расти в момент остановки.
- **AC-02.** После 2,5 км из 125 кг остаётся 124,75 кг и 1247,5 км дальности. После загрузки и ещё 7,5 км остаётся 124 кг.
- **AC-03.** На последнем килограмме за 10 км тяга пропадает один раз. Двигатель отвергает новые тяговые команды. Прямолинейный дрейф продолжается без отрицательного топлива, поворот и разгон прекращаются.
- **AC-04.** Капитан видит подтверждённое количество топлива, доступную дальность и причину потери тяги на двух языках. В полёте исчерпание видно и на карте.

## Completion evidence

Ожидать 30 км за 30 с на 1 км/с по полному кругу 12°/с. Торможение 0,25 км/с² с 1 км/с за 10 с даёт 2 км, разгон от нуля до предела 1 за 10 с даёт 8 км. Разбиение участков даёт тот же результат. Сравнить 10 км одним отрезком и 4×2,5 с записью и чтением между шагами. Проверить дробь 1, дробь при нуле, пропущенный fuelAmountKg шаттла, повтор снимка и обычный межстанционный резерв. Подать 1 кг на 1 км/с и один шаг 12 с либо 9+1+2 с, в том числе в развороте. Сравнить позицию, курс и одно событие, проверить Load после потери тяги. На паузе и при вращении на месте расход ноль. Сравнить 124,75 и 1247,5, положительный остаток 0,001 и пустой бак. После смены мира предупреждение исчезает.

## Non-goals

Свободный полёт шаттла. Межстанционные резервы, автоматическое спасение и сценарный повтор полёта исключены.

## Invariants

Одинаковый путь даёт одинаковый остаток при разных скоростях времени, числе снимков и загрузках. Стоянка не расходует топливо.

## Dependencies

[EP-0047-US-0003-emergency-rations](../EP-0047-US-0003-emergency-rations/EP-0047-US-0003-emergency-rations.md) — Аварийное питание без потери грузового места.

## Approved ticket map

| ID | Результат | Layer | Dependencies | Served criteria |
|---|---|---|---|---|
| [EP-0047-US-0004-TK-0001-distance](EP-0047-US-0004-TK-0001-distance/EP-0047-US-0004-TK-0001-distance.md) | Фактическая длина пути с разгоном и поворотом | motion | EP-0047-US-0003-TK-0004-reserve-ui | AC-01 |
| [EP-0047-US-0004-TK-0002-fuel-ledger](EP-0047-US-0004-TK-0002-fuel-ledger/EP-0047-US-0004-TK-0002-fuel-ledger.md) | Точный остаток горючего после загрузки | engine | EP-0047-US-0004-TK-0001-distance | AC-02 |
| [EP-0047-US-0004-TK-0003-cutoff](EP-0047-US-0004-TK-0003-cutoff/EP-0047-US-0004-TK-0003-cutoff.md) | Остановка тяги на границе расхода | engine | EP-0047-US-0004-TK-0002-fuel-ledger | AC-03 |
| [EP-0047-US-0004-TK-0004-fuel-ui](EP-0047-US-0004-TK-0004-fuel-ui/EP-0047-US-0004-TK-0004-fuel-ui.md) | Остаток и дальность на экране корабля | client | EP-0047-US-0004-TK-0003-cutoff | AC-04 |
| [EP-0047-US-0004-TK-0005-module-order](EP-0047-US-0004-TK-0005-module-order/EP-0047-US-0004-TK-0005-module-order.md) | Сохранить порядок каталога двигателей | engine | EP-0047-US-0004-TK-0004-fuel-ui | AC-02 |
| [EP-0047-US-0004-TK-0006-fresh-market](EP-0047-US-0004-TK-0006-fresh-market/EP-0047-US-0004-TK-0006-fresh-market.md) | Восстановить создание независимого рынка | engine | EP-0047-US-0004-TK-0005-module-order | AC-02 |
| [EP-0047-US-0004-TK-0007-fuel-basis](EP-0047-US-0004-TK-0007-fuel-basis/EP-0047-US-0004-TK-0007-fuel-basis.md) | Стабилизировать стоимость остатка | engine | EP-0047-US-0004-TK-0006-fresh-market | AC-02 |

## Gaps and backlog

A-4. Шаттл с баком 150 кг имеет эффективность 10 км/кг. Отдельно хранится дробная израсходованная часть килограмма. При нулевом остатке корабль продолжает прямолинейный дрейф без тяги. Условие повтора полёта относится к EP-0049.

G-4. Баланс оценивается на реальной геометрии в EP-0048.

## Review log

2026-12-12T08:41:28Z · «сделай все что считаешь правильным по результатам своего анализа - я хочу чтобы эпики были готовы к работе». Карта тикетов принята автоматически в границах делегированного планирования. Человеческая приёмка и реализация не заявлены.

Исправление добавлено после c4ee7870.

Исправление добавлено после 725a8c64.

## Проверка истории

AC-01–04. Интеграл по участкам, дробь в файле, дуга, дрейф при разбиении 9+1+2, отсутствие повторного события и вывод малых значений проверены. В us4-Engine 16 ошибок VoyageFuelAccountingTests. Порядок записей менял цель проверки эффективности, а независимый рынок наследовал контекст из сохранения Demo. TK-0005 и TK-0006 исправили обе причины. Дополнительно повторены все проверки QuotedTradeExecutionTests. Команды применяются после списания за прошедший интервал. Обычное резервирование не менялось.

Проверено на `3156bac8c5a376c67912b3fe0044ad403df234fb` в Debug. Игра NOT RUN, оператор. Команды и TRX сохранены в каталогах прогонов.

- us4b-Engine — 116/116, ошибок и пропусков 0. `dotnet test D:/DeepSpaceSaga/artifacts/validation/ep-0047/20261212-01a2697f/clean8/bin/DeepSpaceSaga.Engine.Tests/debug/DeepSpaceSaga.Engine.Tests.dll --filter FullyQualifiedName~Ep0047|FullyQualifiedName~Engine.Tests.ApproachCommandTests.|FullyQualifiedName~DemoEp0034Us0001|FullyQualifiedName~VoyageFuelAccountingTests|FullyQualifiedName~SpeedHoldEngineTests|FullyQualifiedName~QuotedTradeExecutionTests --results-directory D:\DeepSpaceSaga\artifacts\validation\ep-0047\20261212-01a2697f\us4b-Engine --logger trx;LogFileName=us4b-Engine.trx`.
- us4b-Client — 30/30, ошибок и пропусков 0. `dotnet test D:/DeepSpaceSaga/artifacts/validation/ep-0047/20261212-01a2697f/clean8/bin/DeepSpaceSaga.Client.Tests/debug/DeepSpaceSaga.Client.Tests.dll --filter FullyQualifiedName~Ep0047|FullyQualifiedName~LocalMapScalePolicyTests|FullyQualifiedName~Client.Tests.ShipScreenTests. --results-directory D:\DeepSpaceSaga\artifacts\validation\ep-0047\20261212-01a2697f\us4b-Client --logger trx;LogFileName=us4b-Client.trx`.
- us4b-Contracts — 1/1, ошибок и пропусков 0. `dotnet test D:/DeepSpaceSaga/artifacts/validation/ep-0047/20261212-01a2697f/clean8/bin/DeepSpaceSaga.Contracts.Tests/debug/DeepSpaceSaga.Contracts.Tests.dll --filter FullyQualifiedName~Ep0047 --results-directory D:\DeepSpaceSaga\artifacts\validation\ep-0047\20261212-01a2697f\us4b-Contracts --logger trx;LogFileName=us4b-Contracts.trx`.
- us4b-Motion — 11/11, ошибок и пропусков 0. `dotnet test D:/DeepSpaceSaga/artifacts/validation/ep-0047/20261212-01a2697f/clean8/bin/DeepSpaceSaga.Motion.Tests/debug/DeepSpaceSaga.Motion.Tests.dll --filter FullyQualifiedName~Ep0047|FullyQualifiedName~HoldMotion --results-directory D:\DeepSpaceSaga\artifacts\validation\ep-0047\20261212-01a2697f\us4b-Motion --logger trx;LogFileName=us4b-Motion.trx`.

Исправление добавлено после 08bbb283.

## Проверка истории

После ревью повторены AC-01–04. Воспроизведение для дроби 0,9 и стоимости 41 даёт остаток 21 кредит при обоих вариантах шага. Полёт, сохранение и обычные рейсы повторены.

Проверено на `5041e36b40827320e6279ea17e16c05d8cf20232` в Debug. Игра NOT RUN, оператор. Команды и TRX сохранены в каталогах прогонов.

- review4-Engine — 125/125, ошибок и пропусков 0. `dotnet test D:/DeepSpaceSaga/artifacts/validation/ep-0047/20261212-01a2697f/clean8/bin/DeepSpaceSaga.Engine.Tests/debug/DeepSpaceSaga.Engine.Tests.dll --filter FullyQualifiedName~Ep0047|FullyQualifiedName~Engine.Tests.ApproachCommandTests.|FullyQualifiedName~DemoEp0034Us0001|FullyQualifiedName~VoyageFuelAccountingTests|FullyQualifiedName~SpeedHoldEngineTests|FullyQualifiedName~QuotedTradeExecutionTests|FullyQualifiedName~Ep0029Us0005Tk0003Tests --results-directory D:\DeepSpaceSaga\artifacts\validation\ep-0047\20261212-01a2697f\review4-Engine --logger trx;LogFileName=review4-Engine.trx`.
- review4-Client — 38/38, ошибок и пропусков 0. `dotnet test D:/DeepSpaceSaga/artifacts/validation/ep-0047/20261212-01a2697f/clean8/bin/DeepSpaceSaga.Client.Tests/debug/DeepSpaceSaga.Client.Tests.dll --filter FullyQualifiedName~Ep0047|FullyQualifiedName~LocalMapScalePolicyTests|FullyQualifiedName~Client.Tests.ShipScreenTests.|FullyQualifiedName~TacticalBattle.BattleKeyTests. --results-directory D:\DeepSpaceSaga\artifacts\validation\ep-0047\20261212-01a2697f\review4-Client --logger trx;LogFileName=review4-Client.trx`.
- review4-Contracts — 1/1, ошибок и пропусков 0. `dotnet test D:/DeepSpaceSaga/artifacts/validation/ep-0047/20261212-01a2697f/clean8/bin/DeepSpaceSaga.Contracts.Tests/debug/DeepSpaceSaga.Contracts.Tests.dll --filter FullyQualifiedName~Ep0047 --results-directory D:\DeepSpaceSaga\artifacts\validation\ep-0047\20261212-01a2697f\review4-Contracts --logger trx;LogFileName=review4-Contracts.trx`.
- review4-Motion — 11/11, ошибок и пропусков 0. `dotnet test D:/DeepSpaceSaga/artifacts/validation/ep-0047/20261212-01a2697f/clean8/bin/DeepSpaceSaga.Motion.Tests/debug/DeepSpaceSaga.Motion.Tests.dll --filter FullyQualifiedName~Ep0047|FullyQualifiedName~HoldMotion --results-directory D:\DeepSpaceSaga\artifacts\validation\ep-0047\20261212-01a2697f\review4-Motion --logger trx;LogFileName=review4-Motion.trx`.
