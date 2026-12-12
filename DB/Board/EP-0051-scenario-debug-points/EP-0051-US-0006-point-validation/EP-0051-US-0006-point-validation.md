---
epic: EP-0051-scenario-debug-points
story: EP-0051-US-0006-point-validation
title: "Проверка сценарных точек до запуска"
stage: implemented
approval_kind: delegated-planning
dependencies: [EP-0050-US-0006-event-flow]
created: 2026-12-12T08:43:58Z
source_request: "Сценарист хранит точки вместе с выбранным сценарием и понимает причину отказа до переключения мира."
current_review: complete
revision: 1
---

# Проверка сценарных точек до запуска

## Входное техническое задание

Сценарист хранит точки вместе с выбранным сценарием и понимает причину отказа до переключения мира. [Решения и состояния](../Documentation.md).

## User story

Автор добавляет список точек в папку собственного сценария. При ошибке он видит имя файла, номер точки и неверное поле. Исправленный набор открывается без изменений кода и без изменения другой кампании.

## Grounding

Опорные участки текущего кода — `src/DeepSpaceSaga.Engine/Content/EngineContentLoader.cs:27`. Идентичность сценария, режим ветки и новые операции задаются планом. Реализация на этой стадии не подтверждена.

## Acceptance criteria

- **AC-01.** В сценарии без ссылки список пуст. Ссылка на валидный локальный файл открывает только свои точки в порядке 1…N, включая локализованные названия и описания.
- **AC-02.** Дубликат, пропуск, неизвестные узел, рецепт или версия, выход из корня, цикл, отсутствующая локализация либо файл отклоняются с диагностикой пути и поля. Действующая сессия и слоты не заменены.
- **AC-03.** Проверка одинакова при обычном старте, выборе и загрузке. Повтор имени в соседнем сценарии не меняет текущий каталог. Слот несовместимой версии не получает текущие точки по совпадению номера.

## Completion evidence

- `Ep0051Us0006Tk0001Tests.ValidAndMalformedCatalog` — Таблица валидного набора, отсутствующей ссылки, пропущенного номера, двух одинаковых номеров, неизвестного op, цикла, чужого пути и неверной локали. Проверить порядок и точный источник ошибки.
- `Ep0051Us0006Tk0002Tests.RoutesAndReload` — Открыть два набора с одинаковым nodeId разными точками входа. Загрузить первый слот после второго, затем повредить nodeId и версию. Проверить отказ без смены текущего каталога.

## Non-goals

Без редактирования из игры и сохранения произвольного кода в рецептах.

## Dependencies

- EP-0050-US-0006-event-flow

## Invariants

Ошибки каталога обнаруживаются до замены мира. Данные соседа не могут исправить отсутствующую ссылку.

## Approved ticket map

| Тикет | Результат | Слой | Зависимости | Критерии |
|---|---|---|---|---|
| [EP-0051-US-0006-TK-0001-point-schema](EP-0051-US-0006-TK-0001-point-schema/EP-0051-US-0006-TK-0001-point-schema.md) | Чтение и проверка локальных рецептов | engine | EP-0050-US-0006-TK-0003-author-check | AC-01, AC-02 |
| [EP-0051-US-0006-TK-0002-load-points](EP-0051-US-0006-TK-0002-load-points/EP-0051-US-0006-TK-0002-load-points.md) | Загрузка каталога вместе с миром | engine | EP-0051-US-0006-TK-0001-point-schema | AC-01, AC-02, AC-03 |
| [EP-0051-US-0006-TK-0003-action-boundaries](EP-0051-US-0006-TK-0003-action-boundaries/EP-0051-US-0006-TK-0003-action-boundaries.md) | Отклонять невыполнимые рецепты до открытия мира | engine | EP-0051-US-0006-TK-0002-load-points | AC-02 |

## Decisions and review log

- «первый бой. я не хочу каждый раз его проходить. в сценарии должна быть команда некст для консоли которая доводит сценарий до новой точки. в нашем случае первый некст - все дроны врага уничтожены доступен 1 пленный. Эти точки сценария нужно продумать и хранить в сценарии»
- «Все диалоги и сценарные скрипты нужно перенести в папку сценария»

Время записи UTC 2026-12-12T08:43:58Z. Запрос «сделай все что считаешь правильным по результатам своего анализа - я хочу чтобы эпики были готовы к работе». Готовность планирования делегирована. Карта тикетов принята процессом epic-writer без отдельного утверждения человеком. Реализация и приёмка не проводились.

## Gaps and backlog

**A-01.** Формат v1 поддерживает линейную последовательность контрольных рубежей. Возврат по номеру является новой командой, не ребром сценарного графа.

**G-01.** Доказательства выполнения появятся при реализации и проверке задачи. Без редактирования из игры и сохранения произвольного кода в рецептах.

## Проверка истории

Проверены чтение с диска, изоляция двух владельцев, отказ конфликтным ключам, пути и версии, все три точки загрузки. До включения настоящих рецептов используется двухузловая проверка локального диалога и конечного перехода.

Проверено на `743f832d2f1aa280fa2ee41d9b0f865f68536de8` в Debug. Игра NOT RUN, оператор. Команды и TRX сохранены в каталогах прогонов.

- us6-Engine — 56/56, ошибок и пропусков 0. `dotnet test D:/DeepSpaceSaga/artifacts/validation/ep-0051/20261212-01a2697f/clean8/bin/DeepSpaceSaga.Engine.Tests/debug/DeepSpaceSaga.Engine.Tests.dll --filter FullyQualifiedName~Ep0051|FullyQualifiedName~Ep0050|FullyQualifiedName~Ep0049|FullyQualifiedName~Ep0048Us0003|FullyQualifiedName~DemoEp0043 --results-directory D:\DeepSpaceSaga\artifacts\validation\ep-0051\20261212-01a2697f\us6-Engine --logger trx;LogFileName=us6-Engine.trx`.

Исправление добавлено после dced0344.

## Проверка истории

AC-02. Проверены параметры победы, условия и существование обязательных операций истории. Дополнительные проверки capture и advanceMotion отвергают отсутствующие обработчики при загрузке.

Проверено на `a2ea04432cdc84e2e724694ff18c844278910c3e` в Debug. Игра NOT RUN, оператор. Команды и TRX сохранены в каталогах прогонов.

- us6b-Engine — 70/70, ошибок и пропусков 0. `dotnet test D:/DeepSpaceSaga/artifacts/validation/ep-0051/20261212-01a2697f/clean8/bin/DeepSpaceSaga.Engine.Tests/debug/DeepSpaceSaga.Engine.Tests.dll --filter FullyQualifiedName~Ep0051|FullyQualifiedName~Ep0050|FullyQualifiedName~Ep0049|FullyQualifiedName~Ep0048Us0003|FullyQualifiedName~DemoEp0043 --results-directory D:\DeepSpaceSaga\artifacts\validation\ep-0051\20261212-01a2697f\us6b-Engine --logger trx;LogFileName=us6b-Engine.trx`.
- us6b-Client — 45/45, ошибок и пропусков 0. `dotnet test D:/DeepSpaceSaga/artifacts/validation/ep-0051/20261212-01a2697f/clean8/bin/DeepSpaceSaga.Client.Tests/debug/DeepSpaceSaga.Client.Tests.dll --filter FullyQualifiedName~Ep0051|FullyQualifiedName~Ep0049|FullyQualifiedName~DebugCommandCatalog|FullyQualifiedName~DebugConsoleController|FullyQualifiedName~Ep0048Us0001 --results-directory D:\DeepSpaceSaga\artifacts\validation\ep-0051\20261212-01a2697f\us6b-Client --logger trx;LogFileName=us6b-Client.trx`.
- us6b-Contracts — 5/5, ошибок и пропусков 0. `dotnet test D:/DeepSpaceSaga/artifacts/validation/ep-0051/20261212-01a2697f/clean8/bin/DeepSpaceSaga.Contracts.Tests/debug/DeepSpaceSaga.Contracts.Tests.dll --filter FullyQualifiedName~Ep0051|FullyQualifiedName~Ep0049|FullyQualifiedName~Ep0050 --results-directory D:\DeepSpaceSaga\artifacts\validation\ep-0051\20261212-01a2697f\us6b-Contracts --logger trx;LogFileName=us6b-Contracts.trx`.
