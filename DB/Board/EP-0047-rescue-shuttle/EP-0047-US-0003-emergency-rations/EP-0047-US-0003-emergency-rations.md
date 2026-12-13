---
epic: EP-0047-rescue-shuttle
story: EP-0047-US-0003-emergency-rations
title: "Аварийное питание без потери грузового места"
stage: implemented
approval_kind: delegated-planning
dependencies: [EP-0047-US-0002-shuttle-capacity]
created: 2026-12-12T08:41:28Z
source_request: "12 пайков в отдельном аварийном запасе. Оба грузовых контейнера полностью свободны, потребуется новое правило хранения."
current_review: complete
revision: 1
---

# Аварийное питание без потери грузового места

## Входное техническое задание

«12 пайков в отдельном аварийном запасе. Оба грузовых контейнера полностью свободны, потребуется новое правило хранения.» Из [условий пролога](../Documentation.md). Время записи решения в этой редакции UTC 2026-12-12T08:41:28Z.

## User story

При спасении капитан получает отдельный запас еды. В пути он видит, сколько осталось пайков, и понимает, достаточно ли еды для пассажира. Продолжение игры не пополняет запас.

## Grounding

`src/DeepSpaceSaga.Contracts/AuthoritativeSnapshot.cs:11`, `src/DeepSpaceSaga.Engine/Scenario/ScenarioData.cs:352`, `src/DeepSpaceSaga.Engine/SimulationEngine.cs:4190`, `src/DeepSpaceSaga.Engine/SimulationEngine.EconomyTime.cs:141`. Обоснование и ограничения каждого изменения приведены в таблицах Code context.

## Acceptance criteria

- **AC-01.** Старый пакет без данных шаттла читается без дополнительных запасов. Новый пакет передаёт значения за один момент времени, связанные с конкретным кораблём.
- **AC-02.** Выдаётся ровно 12 пайков. Через 12 календарных часов от нулевой отметки у капитана остаётся 11, при наличии пассажира 10. Сохранение у границы и повторный снимок не вызывают второе списание.
- **AC-03.** При двух исправных местах, одном капитане и четырёх пайках питание допускает посадку. При трёх пайках место остаётся свободным с причиной отказа.
- **AC-04.** Экран корабля показывает остаток аварийных пайков отдельно от товаров на обоих языках. После загрузки отображается фактический остаток.

## Completion evidence

Проверить round-trip с 12 пайками и дробными 124,75 кг, 1247,5 км. При отсутствии поля ожидать null. Проверить 43 199 999 и 43 200 000 календарных мс, паузу и Save/Load с обеих сторон. Через 300 000 000 мс от нуля у капитана 6, грузовой лимит 1000 кг. 13 и −1 отклонить до публикации. Проверку посадки завершает следующий тикет. Проверить 4+0, 3+1 и 3+0 аварийных и товарных пайков. Для носителя без укладки сохранить существующее правило. Подать через экран снимки со значениями 12, 11 и 0, другой ShipId и null. Остаток трюмов не меняется.

## Non-goals

Без пополнения аварийной укладки, смерти от голода и изменения тарифов.

## Invariants

Запас нельзя продать, выгрузить или превратить в товар. В расчёте места и питания один человек учитывается один раз.

## Dependencies

[EP-0047-US-0002-shuttle-capacity](../EP-0047-US-0002-shuttle-capacity/EP-0047-US-0002-shuttle-capacity.md) — Одно пассажирское место и два контейнера по 500 кг.

## Approved ticket map

| ID | Результат | Layer | Dependencies | Served criteria |
|---|---|---|---|---|
| [EP-0047-US-0003-TK-0001-supplies](EP-0047-US-0003-TK-0001-supplies/EP-0047-US-0003-TK-0001-supplies.md) | Показатели автономного полёта в снимке | contracts | EP-0047-US-0002-TK-0004-summary | AC-01 |
| [EP-0047-US-0003-TK-0002-reserve](EP-0047-US-0003-TK-0002-reserve/EP-0047-US-0003-TK-0002-reserve.md) | Питание из аварийной укладки | engine | EP-0047-US-0003-TK-0001-supplies | AC-02 |
| [EP-0047-US-0003-TK-0003-readiness](EP-0047-US-0003-TK-0003-readiness/EP-0047-US-0003-TK-0003-readiness.md) | Готовность кресла по запасу провизии | engine | EP-0047-US-0003-TK-0002-reserve | AC-03 |
| [EP-0047-US-0003-TK-0004-reserve-ui](EP-0047-US-0003-TK-0004-reserve-ui/EP-0047-US-0003-TK-0004-reserve-ui.md) | Счётчик аварийного питания | client | EP-0047-US-0003-TK-0003-readiness | AC-04 |

## Gaps and backlog

A-3. Аварийную укладку расходовать до обычных пайков, чтобы не продавать и не оценивать её как торговый груз. Календарная граница 12 часов общая для мира. В рейсе проверять границы интервала (начало, конец].

G-3. Снабжение после стыковки отложено.

## Review log

2026-12-12T08:41:28Z · «сделай все что считаешь правильным по результатам своего анализа - я хочу чтобы эпики были готовы к работе». Карта тикетов принята автоматически в границах делегированного планирования. Человеческая приёмка и реализация не заявлены.

## Проверка истории

AC-01–04. После повторной загрузки на границе списывается одна порция на человека. Контрольные суммы запасов 4+0 и 3+1 разрешают посадку, 3+0 даёт отказ при свободном кресле. Автономный расчёт и StationJobBlocker совпадают. Старый снимок не выдаёт укладку, UI проверяет владельца и не включает запас в массу.

Проверено на `a1a6f6ad4dc16d617e2eceeab6973d889527e36b` в Debug. Игра NOT RUN, оператор. Команды и TRX сохранены в каталогах прогонов.

- us3-Engine — 27/27, ошибок и пропусков 0. `dotnet test D:/DeepSpaceSaga/artifacts/validation/ep-0047/20261212-01a2697f/clean8/bin/DeepSpaceSaga.Engine.Tests/debug/DeepSpaceSaga.Engine.Tests.dll --filter FullyQualifiedName~Ep0047|FullyQualifiedName~Engine.Tests.ApproachCommandTests.|FullyQualifiedName~DemoEp0034Us0001 --results-directory D:\DeepSpaceSaga\artifacts\validation\ep-0047\20261212-01a2697f\us3-Engine --logger trx;LogFileName=us3-Engine.trx`.
- us3-Client — 29/29, ошибок и пропусков 0. `dotnet test D:/DeepSpaceSaga/artifacts/validation/ep-0047/20261212-01a2697f/clean8/bin/DeepSpaceSaga.Client.Tests/debug/DeepSpaceSaga.Client.Tests.dll --filter FullyQualifiedName~Ep0047|FullyQualifiedName~LocalMapScalePolicyTests|FullyQualifiedName~Client.Tests.ShipScreenTests. --results-directory D:\DeepSpaceSaga\artifacts\validation\ep-0047\20261212-01a2697f\us3-Client --logger trx;LogFileName=us3-Client.trx`.
- us3-Contracts — 1/1, ошибок и пропусков 0. `dotnet test D:/DeepSpaceSaga/artifacts/validation/ep-0047/20261212-01a2697f/clean8/bin/DeepSpaceSaga.Contracts.Tests/debug/DeepSpaceSaga.Contracts.Tests.dll --filter FullyQualifiedName~Ep0047 --results-directory D:\DeepSpaceSaga\artifacts\validation\ep-0047\20261212-01a2697f\us3-Contracts --logger trx;LogFileName=us3-Contracts.trx`.
