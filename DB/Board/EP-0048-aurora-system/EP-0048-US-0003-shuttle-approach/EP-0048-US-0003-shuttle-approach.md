---
epic: EP-0048-aurora-system
story: EP-0048-US-0003-shuttle-approach
title: "Сорок секунд до границы зоны Авроры"
stage: implemented
approval_kind: delegated-planning
dependencies: [EP-0048-US-0004-single-station, EP-0047-US-0005-shuttle-controls]
created: 2026-12-12T08:10:55Z
source_request: "Проверить дальность и время из расчётной точки спасения."
current_review: complete
revision: 2
---

# Сорок секунд до границы зоны Авроры

## Входное техническое задание

Проверить дальность и время из расчётной точки спасения. [Решения и фактические ограничения](../Documentation.md).

## User story

Капитан выбирает станцию и включает 100×. До первого входа в зону проходит 40 активных секунд. Из смещённого положения после любого курса носителя станция также достижима.

## Acceptance criteria

- **AC-01.** Старт (10000,19982.5), до неподвижной SPC-0002 1200 км. На паузе линейная скорость 1000 м/с, 125 кг из 150 кг. До входа в радиус 200 км пройдено 1000 км без стыковки.
- **AC-02.** На 100× первый вход через 1 000 000 мс движения или 40 с активного времени с погрешностью до одного шага. Остаток 25 кг. При начальном GameTimeMs=750000 остаётся 6 из 12 пайков.
- **AC-03.** Пауза, мелкие и крупные шаги и загрузка на полпути эквивалентны. Проверить обратный курс носителя, поворот на 90° и предельное удаление за 2,5 с. Топлива хватает в каждом случае, точное время требуется только в эталоне.

## Completion evidence

Пауза, мелкие и крупные шаги и загрузка на полпути эквивалентны. Проверить обратный курс носителя, поворот на 90° и предельное удаление за 2,5 с. Топлива хватает в каждом случае, точное время требуется только в эталоне. Сохранить свидетельства проверок из карты и отдельно указать, что проверялось только автоматически.

## Non-goals

Стыковка, оплата, синхронизация скорости и фактическая передача управления в катастрофе.

## Dependencies

- [EP-0048-US-0004-single-station](../EP-0048-US-0004-single-station/EP-0048-US-0004-single-station.md) — Одностанционный мир с доступной засадой.
- [EP-0047-US-0005-shuttle-controls](../../EP-0047-rescue-shuttle/EP-0047-US-0005-shuttle-controls/EP-0047-US-0005-shuttle-controls.md) — Управление без команд носителя и проверка полного полёта.

## Invariants

Только профиль aurora рабочей сборки использует мир с единственной станцией и вступление без межстанционной экономики. Demo сохраняет прежние правила и пять станций.

## Decisions and review log

D. «Сделать отдельный одностанционный сценарий по умолчанию, прежний оставить доступным для выбора.» Уточнение — «Пока только в рабочей сборке. Публичное демо сохранить без изменений.» Замер — «100×, максимальная скорость времени на карте.» Время записи решений см. в [журнале эпика](../Documentation.md).

Запись UTC 2026-12-12T08:48:32Z. «сделай все что считаешь правильным по результатам своего анализа - я хочу чтобы эпики были готовы к работе». Разрешена самостоятельная детализация. План и карта тикетов приняты по процедуре подготовки. Персонального утверждения этой редакции и приёмки реализации нет.

## Approved ticket map

| ID | Результат | Layer | Зависит от | Критерии |
|---|---|---|---|---|
| [EP-0048-US-0003-TK-0001-rescue-pose](EP-0048-US-0003-TK-0001-rescue-pose/EP-0048-US-0003-TK-0001-rescue-pose.md) | Расчёт старта и доступности базы | engine | EP-0048-US-0004-TK-0005-opening-only, EP-0047-US-0005-TK-0003-shuttle-check | AC-01, AC-03 |
| [EP-0048-US-0003-TK-0002-route-values](EP-0048-US-0003-TK-0002-route-values/EP-0048-US-0003-TK-0002-route-values.md) | Калибровка штатного маршрута | content-data | EP-0048-US-0003-TK-0001-rescue-pose | AC-01, AC-02 |
| [EP-0048-US-0003-TK-0003-flight-clock](EP-0048-US-0003-TK-0003-flight-clock/EP-0048-US-0003-TK-0003-flight-clock.md) | Первое пересечение без стыковки | engine | EP-0048-US-0003-TK-0002-route-values | AC-01, AC-02, AC-03 |
| [EP-0048-US-0003-TK-0004-measure](EP-0048-US-0003-TK-0004-measure/EP-0048-US-0003-TK-0004-measure.md) | Проверка через локальную сессию | local-client | EP-0048-US-0003-TK-0003-flight-clock | AC-01, AC-02, AC-03 |
| [EP-0048-US-0003-TK-0005-market-clock](EP-0048-US-0003-TK-0005-market-clock/EP-0048-US-0003-TK-0005-market-clock.md) | Согласовать момент эвакуации с рынком | engine | EP-0048-US-0003-TK-0004-measure | AC-02 |
| [EP-0048-US-0003-TK-0006-arrival-integrity](EP-0048-US-0003-TK-0006-arrival-integrity/EP-0048-US-0003-TK-0006-arrival-integrity.md) | Отвергнуть недостижимое прибытие и подтвердить Approach | engine | EP-0048-US-0003-TK-0005-market-clock | AC-03 |

## Gaps and backlog

A. На 0° за 2500 мс при 0,7 км/с носитель смещается на 17,5 единицы вверх. Шаттл при передаче ориентирован на центр базы, приказ задаёт игрок. Реализация и доказательства проверок запланированы. Приёмка в реальном окне остаётся владельцу.

Исправление добавлено после bb3df3d8.

## Проверка истории

AC-01…03. Начальная ошибка us3 в ручном переносе календаря устранена в TK-0005. В us3b реальный SimulationClock с управляемым временем, Approach и 200/777/40000 мс за шаг дали 40000 активных мс, движение 1000000, календарь 300000000, остаток 25 кг и 6 пайков. Первое пересечение без стыковки переживает сохранение. Проверены боковые и обратные смещения.

Проверено на `d67f8f5c07f9010f4d07bfe42c8b20230d12fef0` в Debug. Игра NOT RUN, оператор. Команды и TRX сохранены в каталогах прогонов.

- us3b-Engine — 56/56, ошибок и пропусков 0. `dotnet test D:/DeepSpaceSaga/artifacts/validation/ep-0048/20261212-01a2697f/clean8/bin/DeepSpaceSaga.Engine.Tests/debug/DeepSpaceSaga.Engine.Tests.dll --filter FullyQualifiedName~Ep0048|FullyQualifiedName~Ep0050|FullyQualifiedName~DemoEp0043|FullyQualifiedName~Ep0047 --results-directory D:\DeepSpaceSaga\artifacts\validation\ep-0048\20261212-01a2697f\us3b-Engine --logger trx;LogFileName=us3b-Engine.trx`.
- us3b-Client — 14/14, ошибок и пропусков 0. `dotnet test D:/DeepSpaceSaga/artifacts/validation/ep-0048/20261212-01a2697f/clean8/bin/DeepSpaceSaga.Client.Tests/debug/DeepSpaceSaga.Client.Tests.dll --filter FullyQualifiedName~Ep0048|FullyQualifiedName~Ep0050Us0001Tk0004|FullyQualifiedName~Ep0050Us0008 --results-directory D:\DeepSpaceSaga\artifacts\validation\ep-0048\20261212-01a2697f\us3b-Client --logger trx;LogFileName=us3b-Client.trx`.

Исправление добавлено после 5285e10a.

## Проверка истории

Ревью подтвердило недостаточность проверки по курсу. Проверены отправка через LocalGameSessionConnection, авторитетный маршрут, время, ресурс и отказ поддельным отметкам в сериализованных данных.

Проверено на `5c9c10d128cb0cd1de41a50e0c472c953c5c45f1` в Debug. Игра NOT RUN, оператор. Команды и TRX сохранены в каталогах прогонов.

- review3-Engine — 56/56, ошибок и пропусков 0. `dotnet test D:/DeepSpaceSaga/artifacts/validation/ep-0048/20261212-01a2697f/clean8/bin/DeepSpaceSaga.Engine.Tests/debug/DeepSpaceSaga.Engine.Tests.dll --filter FullyQualifiedName~Ep0048|FullyQualifiedName~Ep0050|FullyQualifiedName~DemoEp0043|FullyQualifiedName~Ep0047 --results-directory D:\DeepSpaceSaga\artifacts\validation\ep-0048\20261212-01a2697f\review3-Engine --logger trx;LogFileName=review3-Engine.trx`.
- review3-Client — 15/15, ошибок и пропусков 0. `dotnet test D:/DeepSpaceSaga/artifacts/validation/ep-0048/20261212-01a2697f/clean8/bin/DeepSpaceSaga.Client.Tests/debug/DeepSpaceSaga.Client.Tests.dll --filter FullyQualifiedName~Ep0048|FullyQualifiedName~Ep0050Us0001Tk0004|FullyQualifiedName~Ep0050Us0008 --results-directory D:\DeepSpaceSaga\artifacts\validation\ep-0048\20261212-01a2697f\review3-Client --logger trx;LogFileName=review3-Client.trx`.
