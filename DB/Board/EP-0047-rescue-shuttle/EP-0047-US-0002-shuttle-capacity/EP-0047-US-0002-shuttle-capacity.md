---
epic: EP-0047-rescue-shuttle
story: EP-0047-US-0002-shuttle-capacity
title: "Одно пассажирское место и два контейнера по 500 кг"
stage: implemented
approval_kind: delegated-planning
dependencies: [EP-0047-US-0001-solo-flight]
created: 2026-12-12T08:10:55Z
source_request: "это все. выполняй. разве что измени грузоподъемность шатла на 1 тонну двумя контейнерами по 500 кг"
current_review: complete
revision: 2
---

# Одно пассажирское место и два контейнера по 500 кг

## Входное техническое задание

«это все. выполняй. разве что измени грузоподъемность шатла на 1 тонну двумя контейнерами по 500 кг» Из [условий пролога](../Documentation.md). Время записи решения в этой редакции UTC 2026-12-12T08:41:28Z.

## User story

Капитан видит своё место и одно свободное кресло. Он проверяет загрузку каждого контейнера и уровень топлива в отдельном баке. После продолжения распределение грузов остаётся прежним.

## Grounding

`src/DeepSpaceSaga.Client/Data/Modules/Container/modules-container.json:4`, `src/DeepSpaceSaga.Engine/SimulationEngine.PassengerCapacity.cs:38`, `src/DeepSpaceSaga.Engine/SimulationEngine.Carrier.cs:122`, `src/DeepSpaceSaga.Engine/SimulationEngine.cs:2838`. Обоснование и ограничения каждого изменения приведены в таблицах Code context.

## Acceptance criteria

- **AC-01.** Штатный каталог даёт контейнер с пределом 500 кг. Прежний контейнер сохраняет 100 000 кг.
- **AC-02.** Пустой шаттл принимает одного пассажира и отклоняет второго. Каждый трюм допускает 500 кг, загрузка 501 кг в один или 1001 кг в сумме отвергается. После выгрузки 100 кг из первого и загрузки слота остаются 400 и 500 кг, свободно 100 кг.
- **AC-03.** В русском и английском интерфейсе есть одинаковые ключи для кресла, контейнеров, топлива, аварийной еды, дальности и отказа тяги.
- **AC-04.** В окне корабля игрок видит капитана, свободное либо занятое место, две строки с занятостью и свободной массой каждого контейнера и отдельный бак. Обновление топлива не меняет грузовой остаток.

## Completion evidence

Разобрать обе записи из сборки, сравнить тип категории, ID и независимые пределы 500 и 100000. В тестовом мире без новых заданий проверить слоты с 0, 1 и 2 пассажирами, пустой и заполненный бак. Для операций с трюмом использовать штатный путь с допустимым грузом известной массы в тестовом порту. Отказы не меняют трюм и деньги. Сравнить наборы и подстановки, проверить непустое значение и отсутствие дубликатов. Сверить представление пустого и загруженного судна при 400/500 и 500/500 кг, при 125 и 25 кг топлива. Проверить переключение на носитель без остаточных строк. Локализация из предыдущего тикета.

## Non-goals

Без новой торговой услуги, пассажирского задания или интерьера. Готовность по питанию уточняет US-0003.

## Invariants

Для груза два независимых лимита по 500 кг. Капитан занимает первое кресло, свободное место одно даже при пустом трюме.

## Dependencies

[EP-0047-US-0001-solo-flight](../EP-0047-US-0001-solo-flight/EP-0047-US-0001-solo-flight.md) — Капитан управляет шаттлом один.

## Approved ticket map

| ID | Результат | Layer | Dependencies | Served criteria |
|---|---|---|---|---|
| [EP-0047-US-0002-TK-0001-holds](EP-0047-US-0002-TK-0001-holds/EP-0047-US-0002-TK-0001-holds.md) | Два малых грузовых контейнера | content-data | EP-0047-US-0001-TK-0003-silhouette | AC-01 |
| [EP-0047-US-0002-TK-0002-capacity](EP-0047-US-0002-TK-0002-capacity/EP-0047-US-0002-TK-0002-capacity.md) | Раздельный учёт массы и двух кресел | engine | EP-0047-US-0002-TK-0001-holds | AC-02 |
| [EP-0047-US-0002-TK-0003-labels](EP-0047-US-0002-TK-0003-labels/EP-0047-US-0002-TK-0003-labels.md) | Названия показателей шаттла на двух языках | content-data | EP-0047-US-0002-TK-0002-capacity | AC-03 |
| [EP-0047-US-0002-TK-0004-summary](EP-0047-US-0002-TK-0004-summary/EP-0047-US-0002-TK-0004-summary.md) | Показ кресел и заполнения трюмов | client | EP-0047-US-0002-TK-0003-labels | AC-04 |
| [EP-0047-US-0002-TK-0005-passenger-fixture](EP-0047-US-0002-TK-0005-passenger-fixture/EP-0047-US-0002-TK-0005-passenger-fixture.md) | Восстановить проверку пассажиров Demo | engine | EP-0047-US-0002-TK-0004-summary | AC-02 |

## Gaps and backlog

A-2. Кресла используют существующий счётчик мест. Готовность к посадке проверяется независимо от физической вместимости. Контейнеры rescue-a и rescue-b имеют свои ID, заправка не занимает их объём.

G-2. Сами заказы и доход от перевозок отложены.

## Review log

2026-12-12T08:41:28Z · «сделай все что считаешь правильным по результатам своего анализа - я хочу чтобы эпики были готовы к работе». Карта тикетов принята автоматически в границах делегированного планирования. Человеческая приёмка и реализация не заявлены.

Исправление добавлено после 837f74c6.

## Проверка истории

AC-01–04. Проверены ограничения загрузки, адресные покупки и продажа 100 кг с сохранением 400 и 500, отдельные вместимости, места и строки RU/EN. В us2-Engine 2/25 отказов в EP-0034 из-за создания копии мира без манифеста. После TK-0005 повторены оба набора с настоящим Demo. Пределы трюмов проверяются до записи и на загрузке. Резерв питания добавляется далее.

Проверено на `a20591bcbd8bc5af60b5044d809faf2383c484d6` в Debug. Игра NOT RUN, оператор. Команды и TRX сохранены в каталогах прогонов.

- us2b-Engine — 25/25, ошибок и пропусков 0. `dotnet test D:/DeepSpaceSaga/artifacts/validation/ep-0047/20261212-01a2697f/clean8/bin/DeepSpaceSaga.Engine.Tests/debug/DeepSpaceSaga.Engine.Tests.dll --filter FullyQualifiedName~Ep0047|FullyQualifiedName~Engine.Tests.ApproachCommandTests.|FullyQualifiedName~DemoEp0034Us0001 --results-directory D:\DeepSpaceSaga\artifacts\validation\ep-0047\20261212-01a2697f\us2b-Engine --logger trx;LogFileName=us2b-Engine.trx`.
- us2b-Client — 28/28, ошибок и пропусков 0. `dotnet test D:/DeepSpaceSaga/artifacts/validation/ep-0047/20261212-01a2697f/clean8/bin/DeepSpaceSaga.Client.Tests/debug/DeepSpaceSaga.Client.Tests.dll --filter FullyQualifiedName~Ep0047|FullyQualifiedName~LocalMapScalePolicyTests|FullyQualifiedName~Client.Tests.ShipScreenTests. --results-directory D:\DeepSpaceSaga\artifacts\validation\ep-0047\20261212-01a2697f\us2b-Client --logger trx;LogFileName=us2b-Client.trx`.
