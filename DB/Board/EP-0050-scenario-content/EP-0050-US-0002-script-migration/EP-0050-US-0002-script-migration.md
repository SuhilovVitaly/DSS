---
epic: EP-0050-scenario-content
story: EP-0050-US-0002-script-migration
title: "Управление прежними сюжетами из каталога сценария"
stage: implemented
approval_kind: delegated-planning
dependencies: [EP-0050-US-0008-demo-package]
created: 2026-12-12T08:22:40Z
source_request: "Перенести условия, переходы, цели и порядок прежних событий."
current_review: complete
revision: 2
---

# Управление прежними сюжетами из каталога сценария

## Входное техническое задание

Перенести условия, переходы, цели и порядок прежних событий. [Решения и фактические ограничения](../Documentation.md).

## User story

Автор меняет порядок реплик и доступность перехода из данных. Игрок проходит старую засаду, допрос, заправку и кампанию. Сохранение в середине разговора продолжает правильную сцену.

## Acceptance criteria

- **AC-01.** Без изменения C# отключить один необязательный вызов и заменить следующий шаг у контрольной сцены. Эти изменения касаются только контрольного мира.
- **AC-02.** В штатном Demo подтвердить победу, резервную капсулу, допрос, заправку, работу, оба варианта вызова и развязку. Сохранение восстанавливает точную реплику и не дублирует эффект.
- **AC-03.** При стыковке и радиоконтакте действуют прежние ограничения. В сценарии без соответствующих узлов старые обработчики не запускают диалоги принудительно.

## Completion evidence

При стыковке и радиоконтакте действуют прежние ограничения. В сценарии без соответствующих узлов старые обработчики не запускают диалоги принудительно. Сохранить свидетельства проверок из карты и отдельно указать, что проверялось только автоматически.

## Non-goals

Изменение правил боя, экономики, общей проверки команд и добавление событий Авроры.

## Dependencies

- [EP-0050-US-0008-demo-package](../EP-0050-US-0008-demo-package/EP-0050-US-0008-demo-package.md) — Полный каталог истории прежнего демо.

## Invariants

Активен ровно один сценарный контекст. Невалидный кандидат не меняет мир, язык, кэши или слоты. Без приватных зависимостей между сценариями. Engine применяет эффекты.

## Decisions and review log

D. «Все диалоги и сценарные скрипты нужно перенести в папку сценария». По уникальным ресурсам — «да переносим. если они уникальные. подумай некоторые возможно можно будет переиспользовать». Время записи см. в [журнале эпика](../Documentation.md).

Запись UTC 2026-12-12T08:43:44Z. «сделай все что считаешь правильным по результатам своего анализа - я хочу чтобы эпики были готовы к работе». Разрешена самостоятельная детализация. План и карта тикетов приняты по процедуре подготовки. Персонального утверждения этой редакции и приёмки реализации нет.

## Approved ticket map

| ID | Результат | Layer | Зависит от | Критерии |
|---|---|---|---|---|
| [EP-0050-US-0002-TK-0001-opening-hooks](EP-0050-US-0002-TK-0001-opening-hooks/EP-0050-US-0002-TK-0001-opening-hooks.md) | События вступления и связи с допросом | engine | EP-0050-US-0008-TK-0005-activate-demo | AC-01, AC-02 |
| [EP-0050-US-0002-TK-0002-campaign-hooks](EP-0050-US-0002-TK-0002-campaign-hooks/EP-0050-US-0002-TK-0002-campaign-hooks.md) | Задания, вызовы и завершение кампании | engine | EP-0050-US-0002-TK-0001-opening-hooks | AC-01, AC-02, AC-03 |
| [EP-0050-US-0002-TK-0003-world-hooks](EP-0050-US-0002-TK-0003-world-hooks/EP-0050-US-0002-TK-0003-world-hooks.md) | Вызов общих сцен из событий мира | engine | EP-0050-US-0002-TK-0002-campaign-hooks | AC-02, AC-03 |
| [EP-0050-US-0002-TK-0004-demo-graph](EP-0050-US-0002-TK-0004-demo-graph/EP-0050-US-0002-TK-0004-demo-graph.md) | Граф исходной кампании | content-data | EP-0050-US-0002-TK-0003-world-hooks | AC-01, AC-02, AC-03 |
| [EP-0050-US-0002-TK-0005-old-story](EP-0050-US-0002-TK-0005-old-story/EP-0050-US-0002-TK-0005-old-story.md) | Прохождение прежнего демо через сессию | local-client | EP-0050-US-0002-TK-0004-demo-graph | AC-01, AC-02, AC-03 |
| [EP-0050-US-0002-TK-0006-fixture](EP-0050-US-0002-TK-0006-fixture/EP-0050-US-0002-TK-0006-fixture.md) | Пути пакета и терминальная реплика контрольной сцены | engine | EP-0050-US-0002-TK-0005-old-story | AC-01, AC-02 |
| [EP-0050-US-0002-TK-0007-opening-cursor](EP-0050-US-0002-TK-0007-opening-cursor/EP-0050-US-0002-TK-0007-opening-cursor.md) | Проверять участника и позицию сохранённой сцены | engine | EP-0050-US-0002-TK-0006-fixture | AC-02 |
| [EP-0050-US-0002-TK-0008-reserved-scenes](EP-0050-US-0002-TK-0008-reserved-scenes/EP-0050-US-0002-TK-0008-reserved-scenes.md) | Изолировать служебные роли от произвольных вызовов | engine | EP-0050-US-0002-TK-0007-opening-cursor | AC-03 |
| [EP-0050-US-0002-TK-0009-outcome-binding](EP-0050-US-0002-TK-0009-outcome-binding/EP-0050-US-0002-TK-0009-outcome-binding.md) | Согласовать проверку исхода с привязкой пакета | engine | EP-0050-US-0002-TK-0008-reserved-scenes | AC-01, AC-02 |

## Gaps and backlog

A. Правила эффектов остаются у Engine. Условия их вызова, фильтры, связи, цели и выбор следующего этапа принадлежат данным. Возможность отключить событие проверять на отдельной копии пакета. Реализация и доказательства проверок запланированы. Приёмка в реальном окне остаётся владельцу.

Исправление добавлено после b21ebb77.

Исправление добавлено после b2acf495.

## Проверка истории

AC-01 — данные двух миров, смена next и отключение freight при сохранении bounty. AC-02 — DemoEp0043, DemoEp0039 и VerifyOldStory покрывают капсулу, победу, допрос со слотом обоих форматов, невозможность покупки, реальную заправку, оба заказа и решения двух вызовов, победу и утрату носителя. AC-03 — DockCommandTests, DialogueTests и DemoEp0035 проверяют синхронизацию, оплату и защиту контакта. Сверены имена, изменения 38e6b14e..5d106cf1, границы графа, восстановление без повторных эффектов. На b21ebb77 Debug us2-Engine 83/87 (4 ошибки фикстур), us2-Client 23/23. После TK-0006 b2acf495 us2b-Engine 87/87 и us2b-Client 23/23. Пропусков нет, команды и TRX всех попыток в D:/DeepSpaceSaga/artifacts/validation/ep-0050/20261212-01a2697f/<имя прогона>/. Ревью выявило подмену позиции в известном графе, TK-0007 добавил отказ и повторную проверку.

Проверено на `5d106cf1446dd5dd01135189c07406311e893bf9` в Debug. Игра NOT RUN, оператор. Команды и TRX сохранены в каталогах прогонов.

- us2c-Engine — 87/87, ошибок и пропусков 0. `dotnet test D:/DeepSpaceSaga/artifacts/validation/ep-0050/20261212-01a2697f/clean8/bin/DeepSpaceSaga.Engine.Tests/debug/DeepSpaceSaga.Engine.Tests.dll --filter FullyQualifiedName~Ep0050Us0009|FullyQualifiedName~Engine.Tests.DialogueTests.|FullyQualifiedName~Ep0050Us0007|FullyQualifiedName~DemoEp0035Us0010Tk0003Tests|FullyQualifiedName~Ep0050Us0005|FullyQualifiedName~SaveMigration20Tests.MigratedSave19WithStationDialogue|FullyQualifiedName~Ep0050Us0001|FullyQualifiedName~SaveFixturesTests.HistoricalWriterFixtures|FullyQualifiedName~Ep0050Us0006|FullyQualifiedName~Ep0050Us0002|FullyQualifiedName~DemoEp0043|FullyQualifiedName~DemoEp0039|FullyQualifiedName~Engine.Tests.DockCommandTests. --results-directory D:\DeepSpaceSaga\artifacts\validation\ep-0050\20261212-01a2697f\us2c-Engine --logger trx;LogFileName=us2c-Engine.trx`.
- us2c-Client — 23/23, ошибок и пропусков 0. `dotnet test D:/DeepSpaceSaga/artifacts/validation/ep-0050/20261212-01a2697f/clean8/bin/DeepSpaceSaga.Client.Tests/debug/DeepSpaceSaga.Client.Tests.dll --filter FullyQualifiedName~Ep0050Us0009|FullyQualifiedName~DemoEp0043Us0002Tk0002Tests|FullyQualifiedName~DemoEp0043Us0004Tk0001Tests|FullyQualifiedName~DemoEp0043Us0004Tk0003Tests.InterrogationUsesBothLocales|FullyQualifiedName~DemoEp0043Us0005Tk0002Tests|FullyQualifiedName~DemoEp0039Us0001Tk0002Tests|FullyQualifiedName~DemoEp0039Us0002Tk0002Tests|FullyQualifiedName~DemoEp0039Us0003Tk0002Tests|FullyQualifiedName~DemoEp0039Us0004Tk0002Tests|FullyQualifiedName~DemoEp0039Us0005Tk0002Tests|FullyQualifiedName~Ep0050Us0007|FullyQualifiedName~Ep0050Us0001|FullyQualifiedName~Ep0050Us0008|FullyQualifiedName~Ep0050Us0002 --results-directory D:\DeepSpaceSaga\artifacts\validation\ep-0050\20261212-01a2697f\us2c-Client --logger trx;LogFileName=us2c-Client.trx`.

Исправление добавлено после f447aa5d.

Исправление добавлено после 38b3493e.

## Проверка истории

После независимого ревью проверены запреты зарезервированных ролей и смена ID исхода. Подтверждены обычная стыковка, доклад по факту события, обе ветви выбора и финальный расчёт. Изменения в новых тикетах TK-0008/0009 согласованы с графом.

Проверено на `46281cdb7dd9f37c8016c74b2f66db94ce8b5657` в Debug. Игра NOT RUN, оператор. Команды и TRX сохранены в каталогах прогонов.

- review2-Engine — 89/89, ошибок и пропусков 0. `dotnet test D:/DeepSpaceSaga/artifacts/validation/ep-0050/20261212-01a2697f/clean8/bin/DeepSpaceSaga.Engine.Tests/debug/DeepSpaceSaga.Engine.Tests.dll --filter FullyQualifiedName~Ep0050Us0009|FullyQualifiedName~Engine.Tests.DialogueTests.|FullyQualifiedName~Ep0050Us0007|FullyQualifiedName~DemoEp0035Us0010Tk0003Tests|FullyQualifiedName~Ep0050Us0005|FullyQualifiedName~SaveMigration20Tests.MigratedSave19WithStationDialogue|FullyQualifiedName~Ep0050Us0001|FullyQualifiedName~SaveFixturesTests.HistoricalWriterFixtures|FullyQualifiedName~Ep0050Us0006|FullyQualifiedName~Ep0050Us0002|FullyQualifiedName~DemoEp0043|FullyQualifiedName~DemoEp0039|FullyQualifiedName~Engine.Tests.DockCommandTests.|FullyQualifiedName~Ep0050Us0003 --results-directory D:\DeepSpaceSaga\artifacts\validation\ep-0050\20261212-01a2697f\review2-Engine --logger trx;LogFileName=review2-Engine.trx`.
- review2-Client — 106/106, ошибок и пропусков 0. `dotnet test D:/DeepSpaceSaga/artifacts/validation/ep-0050/20261212-01a2697f/clean8/bin/DeepSpaceSaga.Client.Tests/debug/DeepSpaceSaga.Client.Tests.dll --filter FullyQualifiedName~Ep0050Us0009|FullyQualifiedName~DemoEp0043Us0002Tk0002Tests|FullyQualifiedName~DemoEp0043Us0004Tk0001Tests|FullyQualifiedName~DemoEp0043Us0004Tk0003Tests.InterrogationUsesBothLocales|FullyQualifiedName~DemoEp0043Us0005Tk0002Tests|FullyQualifiedName~DemoEp0039Us0001Tk0002Tests|FullyQualifiedName~DemoEp0039Us0002Tk0002Tests|FullyQualifiedName~DemoEp0039Us0003Tk0002Tests|FullyQualifiedName~DemoEp0039Us0004Tk0002Tests|FullyQualifiedName~DemoEp0039Us0005Tk0002Tests|FullyQualifiedName~Ep0050Us0007|FullyQualifiedName~Ep0050Us0001|FullyQualifiedName~Ep0050Us0008|FullyQualifiedName~Ep0050Us0002|FullyQualifiedName~Ep0050Us0003|FullyQualifiedName~DemoEp0043|FullyQualifiedName~DemoEp0039|FullyQualifiedName~DemoEp0040Us0003Tk0001Tests|FullyQualifiedName~Client.Tests.DialogueScreenTests.|FullyQualifiedName~Client.Tests.LocalizationTests. --results-directory D:\DeepSpaceSaga\artifacts\validation\ep-0050\20261212-01a2697f\review2-Client --logger trx;LogFileName=review2-Client.trx`.
