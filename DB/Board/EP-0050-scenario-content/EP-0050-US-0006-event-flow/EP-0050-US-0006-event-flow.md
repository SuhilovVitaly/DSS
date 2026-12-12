---
epic: EP-0050-scenario-content
story: EP-0050-US-0006-event-flow
title: "Переходы между сценами из данных"
stage: implemented
approval_kind: delegated-planning
dependencies: [EP-0050-US-0005-scenario-save]
created: 2026-12-12T08:22:40Z
source_request: "Автор меняет порядок и условия истории в своём каталоге."
current_review: complete
revision: 1
---

# Переходы между сценами из данных

## Входное техническое задание

Автор меняет порядок и условия истории в своём каталоге. [Решения и фактические ограничения](../Documentation.md).

## User story

Автор описывает последовательность сцен, действий и условий. После правки перехода без пересборки меняется следующий этап только его сценария. Ошибки обнаруживаются до начала прохождения.

## Acceptance criteria

- **AC-01.** Для A после закрытия сцены открывается доклад, для B карта на паузе. Поменять next в A и повторить без пересборки. Отрицательный guard выбирает указанную альтернативу без частичного эффекта.
- **AC-02.** Отсутствующие ссылки, неизвестный тип, повтор ID, недостижимый обязательный узел и бесконечный автоматический цикл отвергаются с указанием файла и узла.
- **AC-03.** Один и тот же идентификатор события до и после Save/Load меняет состояние один раз. При ошибке второго действия первое не публикуется и курсор не сдвигается.

## Completion evidence

Один и тот же идентификатор события до и после Save/Load меняет состояние один раз. При ошибке второго действия первое не публикуется и курсор не сдвигается. Сохранить свидетельства проверок из карты и отдельно указать, что проверялось только автоматически.

## Non-goals

Произвольное исполнение кода, редактор, изменение общих правил симуляции и конкретные эффекты диверсии.

## Dependencies

- [EP-0050-US-0005-scenario-save](../EP-0050-US-0005-scenario-save/EP-0050-US-0005-scenario-save.md) — Возврат в исходный сценарий из слота.

## Invariants

Активен ровно один сценарный контекст. Невалидный кандидат не меняет мир, язык, кэши или слоты. Без приватных зависимостей между сценариями. Engine применяет эффекты.

## Decisions and review log

D. «Все диалоги и сценарные скрипты нужно перенести в папку сценария». По уникальным ресурсам — «да переносим. если они уникальные. подумай некоторые возможно можно будет переиспользовать». Время записи см. в [журнале эпика](../Documentation.md).

Запись UTC 2026-12-12T08:43:42Z. «сделай все что считаешь правильным по результатам своего анализа - я хочу чтобы эпики были готовы к работе». Разрешена самостоятельная детализация. План и карта тикетов приняты по процедуре подготовки. Персонального утверждения этой редакции и приёмки реализации нет.

## Approved ticket map

| ID | Результат | Layer | Зависит от | Критерии |
|---|---|---|---|---|
| [EP-0050-US-0006-TK-0001-flow-schema](EP-0050-US-0006-TK-0001-flow-schema/EP-0050-US-0006-TK-0001-flow-schema.md) | Схема узлов и статические проверки | engine | EP-0050-US-0005-TK-0004-continue-owner | AC-01, AC-02 |
| [EP-0050-US-0006-TK-0002-dispatch](EP-0050-US-0006-TK-0002-dispatch/EP-0050-US-0006-TK-0002-dispatch.md) | Атомарная обработка событий | engine | EP-0050-US-0006-TK-0001-flow-schema | AC-01, AC-03 |
| [EP-0050-US-0006-TK-0003-author-check](EP-0050-US-0006-TK-0003-author-check/EP-0050-US-0006-TK-0003-author-check.md) | Контроль переходов на реальной регистрации событий | engine | EP-0050-US-0006-TK-0002-dispatch | AC-01, AC-02, AC-03 |
| [EP-0050-US-0006-TK-0004-battle-event](EP-0050-US-0006-TK-0004-battle-event/EP-0050-US-0006-TK-0004-battle-event.md) | Связать событие завершения боя с результатом движка | engine | EP-0050-US-0006-TK-0003-author-check | AC-01, AC-03 |

## Gaps and backlog

A. Граф реагирует на подтверждённые события. Узел с ожиданием допустим в цикле, автоматическая цепочка без ожидания обязана завершаться. Действия выбираются из закрытого реестра. Реализация и доказательства проверок запланированы. Приёмка в реальном окне остаётся владельцу.

## Проверка истории

AC-01…03. Две цепочки, изменение next без пересборки, отрицательный guard, отказ второго действия, проверка повторного события и конфликта после загрузки. Сессионные тесты дополнены проверками схемы и смены скорости. Самопроверка от ae361c29 — проверка перехода идёт до изменения состояния, immediate не требует дополнительного кадра. Привязка событий боя и кампании следует в US-0002.

Проверено на `e83335e9dbce963e3843267ce377774ca243b551` в Debug. Игра NOT RUN, оператор. Команды и TRX сохранены в каталогах прогонов.

- us6-engine — 17/17, ошибок и пропусков 0. `dotnet test D:/DeepSpaceSaga/artifacts/validation/ep-0050/20261212-01a2697f/build/bin/DeepSpaceSaga.Engine.Tests/debug/DeepSpaceSaga.Engine.Tests.dll --filter FullyQualifiedName~Ep0050Us0006|FullyQualifiedName~Ep0050Us0005|FullyQualifiedName~SaveMigration20Tests.MigratedSave19WithStationDialogue|FullyQualifiedName~Ep0050Us0001|FullyQualifiedName~SaveFixturesTests.HistoricalWriterFixtures --results-directory D:\DeepSpaceSaga\artifacts\validation\ep-0050\20261212-01a2697f\us6-engine --logger trx;LogFileName=us6-engine.trx`.

Исправление добавлено после fd5f86d0.

## Проверка истории

После независимого ревью проверен реальный переход settlement → results в Demo. Квитанция battleResolved одна, восстановление её не дублирует. Проверены все прежние случаи графа, Save/Load и экрана.

Проверено на `944e92c0b3387530238d10e96d91df6704764668` в Debug. Игра NOT RUN, оператор. Команды и TRX сохранены в каталогах прогонов.

- review6-Client — 106/106, ошибок и пропусков 0. `dotnet test D:/DeepSpaceSaga/artifacts/validation/ep-0050/20261212-01a2697f/clean8/bin/DeepSpaceSaga.Client.Tests/debug/DeepSpaceSaga.Client.Tests.dll --filter FullyQualifiedName~Ep0050Us0009|FullyQualifiedName~DemoEp0043Us0002Tk0002Tests|FullyQualifiedName~DemoEp0043Us0004Tk0001Tests|FullyQualifiedName~DemoEp0043Us0004Tk0003Tests.InterrogationUsesBothLocales|FullyQualifiedName~DemoEp0043Us0005Tk0002Tests|FullyQualifiedName~DemoEp0039Us0001Tk0002Tests|FullyQualifiedName~DemoEp0039Us0002Tk0002Tests|FullyQualifiedName~DemoEp0039Us0003Tk0002Tests|FullyQualifiedName~DemoEp0039Us0004Tk0002Tests|FullyQualifiedName~DemoEp0039Us0005Tk0002Tests|FullyQualifiedName~Ep0050Us0007|FullyQualifiedName~Ep0050Us0001|FullyQualifiedName~Ep0050Us0008|FullyQualifiedName~Ep0050Us0002|FullyQualifiedName~Ep0050Us0003|FullyQualifiedName~DemoEp0043|FullyQualifiedName~DemoEp0039|FullyQualifiedName~DemoEp0040Us0003Tk0001Tests|FullyQualifiedName~Client.Tests.DialogueScreenTests.|FullyQualifiedName~Client.Tests.LocalizationTests. --results-directory D:\DeepSpaceSaga\artifacts\validation\ep-0050\20261212-01a2697f\review6-Client --logger trx;LogFileName=review6-Client.trx`.
- review6-Engine — 89/89, ошибок и пропусков 0. `dotnet test D:/DeepSpaceSaga/artifacts/validation/ep-0050/20261212-01a2697f/clean8/bin/DeepSpaceSaga.Engine.Tests/debug/DeepSpaceSaga.Engine.Tests.dll --filter FullyQualifiedName~Ep0050Us0009|FullyQualifiedName~Engine.Tests.DialogueTests.|FullyQualifiedName~Ep0050Us0007|FullyQualifiedName~DemoEp0035Us0010Tk0003Tests|FullyQualifiedName~Ep0050Us0005|FullyQualifiedName~SaveMigration20Tests.MigratedSave19WithStationDialogue|FullyQualifiedName~Ep0050Us0001|FullyQualifiedName~SaveFixturesTests.HistoricalWriterFixtures|FullyQualifiedName~Ep0050Us0006|FullyQualifiedName~Ep0050Us0002|FullyQualifiedName~DemoEp0043|FullyQualifiedName~DemoEp0039|FullyQualifiedName~Engine.Tests.DockCommandTests.|FullyQualifiedName~Ep0050Us0003 --results-directory D:\DeepSpaceSaga\artifacts\validation\ep-0050\20261212-01a2697f\review6-Engine --logger trx;LogFileName=review6-Engine.trx`.
