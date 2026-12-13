---
epic: EP-0050-scenario-content
story: EP-0050-US-0008-demo-package
title: "Полный каталог истории прежнего демо"
stage: implemented
approval_kind: delegated-planning
dependencies: [EP-0050-US-0007-common-events]
created: 2026-12-12T08:22:40Z
source_request: "Перенести весь набор повествования Demo с сохранением идентификаторов."
current_review: complete
revision: 1
---

# Полный каталог истории прежнего демо

## Входное техническое задание

Перенести весь набор повествования Demo с сохранением идентификаторов. [Решения и фактические ограничения](../Documentation.md).

## User story

Автор открывает папку Demo и находит вступление, заказы, радиовызовы и финал. Установленная игра проходит их с прежними ключами и сохранёнными этапами.

## Acceptance criteria

- **AC-01.** Все девять исходных приватных диалогов и две цепочки заданий Demo имеют ровно одного владельца. ID, участники, варианты выбора, эффекты и перекрёстные ссылки сохранены.
- **AC-02.** Загрузка старых узлов вступления, заказов, вызовов и финала разрешает прежние ID без зависимости от соседнего сценария.
- **AC-03.** После переноса убрать Data/Dialogues и Data/Quests из источников настройки. В чистом каталоге доступны 11 диалогов и 3 задания Demo с общими импортами.

## Completion evidence

После переноса убрать Data/Dialogues и Data/Quests из источников настройки. В чистом каталоге доступны 11 диалогов и 3 задания Demo с общими импортами. Сохранить свидетельства проверок из карты и отдельно указать, что проверялось только автоматически.

## Non-goals

Изменение состава заказов, баланса, локализации и графики.

## Dependencies

- [EP-0050-US-0007-common-events](../EP-0050-US-0007-common-events/EP-0050-US-0007-common-events.md) — Стыковка и радиоконтакт в подключивших их мирах.

## Invariants

Активен ровно один сценарный контекст. Невалидный кандидат не меняет мир, язык, кэши или слоты. Без приватных зависимостей между сценариями. Engine применяет эффекты.

## Decisions and review log

D. «Все диалоги и сценарные скрипты нужно перенести в папку сценария». По уникальным ресурсам — «да переносим. если они уникальные. подумай некоторые возможно можно будет переиспользовать». Время записи см. в [журнале эпика](../Documentation.md).

Запись UTC 2026-12-12T08:43:43Z. «сделай все что считаешь правильным по результатам своего анализа - я хочу чтобы эпики были готовы к работе». Разрешена самостоятельная детализация. План и карта тикетов приняты по процедуре подготовки. Персонального утверждения этой редакции и приёмки реализации нет.

## Approved ticket map

| ID | Результат | Layer | Зависит от | Критерии |
|---|---|---|---|---|
| [EP-0050-US-0008-TK-0001-move-intro](EP-0050-US-0008-TK-0001-move-intro/EP-0050-US-0008-TK-0001-move-intro.md) | Вступление | content-data | EP-0050-US-0007-TK-0003-contact-dialogue | AC-01, AC-02 |
| [EP-0050-US-0008-TK-0002-move-jobs](EP-0050-US-0008-TK-0002-move-jobs/EP-0050-US-0008-TK-0002-move-jobs.md) | Первая и опасная работа | content-data | EP-0050-US-0008-TK-0001-move-intro | AC-01, AC-02 |
| [EP-0050-US-0008-TK-0003-move-radio](EP-0050-US-0008-TK-0003-move-radio/EP-0050-US-0008-TK-0003-move-radio.md) | Вызовы и финал | content-data | EP-0050-US-0008-TK-0002-move-jobs | AC-01, AC-02 |
| [EP-0050-US-0008-TK-0004-move-quests](EP-0050-US-0008-TK-0004-move-quests/EP-0050-US-0008-TK-0004-move-quests.md) | Цепочки основной и побочной истории | content-data | EP-0050-US-0008-TK-0003-move-radio | AC-01, AC-02 |
| [EP-0050-US-0008-TK-0005-activate-demo](EP-0050-US-0008-TK-0005-activate-demo/EP-0050-US-0008-TK-0005-activate-demo.md) | Активация локальных определений | content-data | EP-0050-US-0008-TK-0004-move-quests | AC-01, AC-02, AC-03 |

## Gaps and backlog

A. Допустима группировка определений в массивы прежней формы. Перенос файлов и подключение манифеста проверяются вместе в конце истории. Временные ссылки в ходе переноса не являются готовой поставкой. Реализация и доказательства проверок запланированы. Приёмка в реальном окне остаётся владельцу.

## Проверка истории

AC-01…03, включая отложенное подтверждение US-0009 AC-03 и копирование из US-0001. Сравнение с 9a5fba89 до удаления исходников сохранило девять приватных диалогов и две цепочки. В совокупности 11 и 3 с общими импортами, включая ссылку encounters. Прогон clean8 без глобальных каталогов, затем повтор в выходе тестов с одними Demo и _Shared. Самопроверка от 1d49873e — переходное чтение удалено, сохранены прежние ID, порядок, условия и действия.

Проверено на `7cd4ffeb2823681ec70c6093e36ff900ba7e240c` в Debug. Игра NOT RUN, оператор. Команды и TRX сохранены в каталогах прогонов.

- us8-Engine — 35/35, ошибок и пропусков 0. `dotnet test D:/DeepSpaceSaga/artifacts/validation/ep-0050/20261212-01a2697f/build/bin/DeepSpaceSaga.Engine.Tests/debug/DeepSpaceSaga.Engine.Tests.dll --filter FullyQualifiedName~Ep0050Us0009|FullyQualifiedName~Engine.Tests.DialogueTests.|FullyQualifiedName~Ep0050Us0007|FullyQualifiedName~DemoEp0035Us0010Tk0003Tests|FullyQualifiedName~Ep0050Us0005|FullyQualifiedName~SaveMigration20Tests.MigratedSave19WithStationDialogue|FullyQualifiedName~Ep0050Us0001|FullyQualifiedName~SaveFixturesTests.HistoricalWriterFixtures|FullyQualifiedName~Ep0050Us0006 --results-directory D:\DeepSpaceSaga\artifacts\validation\ep-0050\20261212-01a2697f\us8-Engine --logger trx;LogFileName=us8-Engine.trx`.
- us8-Client — 22/22, ошибок и пропусков 0. `dotnet test D:/DeepSpaceSaga/artifacts/validation/ep-0050/20261212-01a2697f/clean8/bin/DeepSpaceSaga.Client.Tests/debug/DeepSpaceSaga.Client.Tests.dll --filter FullyQualifiedName~Ep0050Us0009|FullyQualifiedName~DemoEp0043Us0002Tk0002Tests|FullyQualifiedName~DemoEp0043Us0004Tk0001Tests|FullyQualifiedName~DemoEp0043Us0004Tk0003Tests.InterrogationUsesBothLocales|FullyQualifiedName~DemoEp0043Us0005Tk0002Tests|FullyQualifiedName~DemoEp0039Us0001Tk0002Tests|FullyQualifiedName~DemoEp0039Us0002Tk0002Tests|FullyQualifiedName~DemoEp0039Us0003Tk0002Tests|FullyQualifiedName~DemoEp0039Us0004Tk0002Tests|FullyQualifiedName~DemoEp0039Us0005Tk0002Tests|FullyQualifiedName~Ep0050Us0007|FullyQualifiedName~Ep0050Us0001|FullyQualifiedName~Ep0050Us0008 --results-directory D:\DeepSpaceSaga\artifacts\validation\ep-0050\20261212-01a2697f\us8-Client --logger trx;LogFileName=us8-Client.trx`.
- us8-alone — 5/5, ошибок и пропусков 0. `dotnet test D:/DeepSpaceSaga/artifacts/validation/ep-0050/20261212-01a2697f/clean8/bin/DeepSpaceSaga.Client.Tests/debug/DeepSpaceSaga.Client.Tests.dll --filter FullyQualifiedName~Ep0050Us0008 --results-directory D:\DeepSpaceSaga\artifacts\validation\ep-0050\20261212-01a2697f\us8-alone --logger trx;LogFileName=us8-alone.trx`.
