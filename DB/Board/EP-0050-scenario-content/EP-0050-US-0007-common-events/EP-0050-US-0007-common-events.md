---
epic: EP-0050-scenario-content
story: EP-0050-US-0007-common-events
title: "Стыковка и радиоконтакт в подключивших их мирах"
stage: implemented
approval_kind: delegated-planning
dependencies: [EP-0050-US-0009-content-regression]
created: 2026-12-12T08:22:40Z
source_request: "Диалоги общих механик должны иметь владельца, включая сценарии без кампании."
current_review: complete
revision: 1
---

# Стыковка и радиоконтакт в подключивших их мирах

## Входное техническое задание

Диалоги общих механик должны иметь владельца, включая сценарии без кампании. [Решения и фактические ограничения](../Documentation.md).

## User story

Автор явно подключает общую сцену из каталога сценариев. В мире со стыковкой игрок сохраняет действующий разговор с диспетчером. Сценарий без переговоров не показывает чужие события.

## Acceptance criteria

- **AC-01.** Диспетчер открывается только там, где задано право стыковки. После загрузки видны прежний участник и этап. Радиоконтакт доступен только владельцам соответствующего события.
- **AC-02.** В каталоге без диалогов нет целей демо, _Shared отсутствует в меню. Попытка обратиться к приватному содержимому соседнего мира отклоняется.
- **AC-03.** После удаления прежних общих файлов два поддерживаемых мира используют один оригинал каждого общего диалога, включая связанную цель прибытия.

## Completion evidence

После удаления прежних общих файлов два поддерживаемых мира используют один оригинал каждого общего диалога, включая связанную цель прибытия. Сохранить свидетельства проверок из карты и отдельно указать, что проверялось только автоматически.

## Non-goals

Дублирование общих материалов и публикация библиотеки как игровой карты.

## Dependencies

- [EP-0050-US-0009-content-regression](../EP-0050-US-0009-content-regression/EP-0050-US-0009-content-regression.md) — Проверка прежних сценариев без привязки к расположению файлов.

## Invariants

Активен ровно один сценарный контекст. Невалидный кандидат не меняет мир, язык, кэши или слоты. Без приватных зависимостей между сценариями. Engine применяет эффекты.

## Decisions and review log

D. «Все диалоги и сценарные скрипты нужно перенести в папку сценария». По уникальным ресурсам — «да переносим. если они уникальные. подумай некоторые возможно можно будет переиспользовать». Время записи см. в [журнале эпика](../Documentation.md).

Запись UTC 2026-12-12T08:52:17Z. «сделай все что считаешь правильным по результатам своего анализа - я хочу чтобы эпики были готовы к работе». Разрешена самостоятельная детализация. План и карта тикетов приняты по процедуре подготовки. Персонального утверждения этой редакции и приёмки реализации нет.

## Approved ticket map

| ID | Результат | Layer | Зависит от | Критерии |
|---|---|---|---|---|
| [EP-0050-US-0007-TK-0001-shared-import](EP-0050-US-0007-TK-0001-shared-import/EP-0050-US-0007-TK-0001-shared-import.md) | Проверка явных общих импортов | engine | EP-0050-US-0009-TK-0004-ending-fixtures | AC-01, AC-02 |
| [EP-0050-US-0007-TK-0002-port-dialogue](EP-0050-US-0007-TK-0002-port-dialogue/EP-0050-US-0007-TK-0002-port-dialogue.md) | Перенос пары стыковка и цель | content-data | EP-0050-US-0007-TK-0001-shared-import | AC-01, AC-03 |
| [EP-0050-US-0007-TK-0003-contact-dialogue](EP-0050-US-0007-TK-0003-contact-dialogue/EP-0050-US-0007-TK-0003-contact-dialogue.md) | Радиодоклад без утечек сюжета | content-data | EP-0050-US-0007-TK-0002-port-dialogue | AC-01, AC-02, AC-03 |

## Gaps and backlog

A. Общие определения лежат в Scenarios/_Shared без scenario.json, только через явный импорт shared:. Для сценария без манифеста сохраняется минимальный профиль стыковки при наличии станции с диспетчером. Для явных пустых списков нет импорта. Реализация и доказательства проверок запланированы. Приёмка в реальном окне остаётся владельцу.

## Проверка истории

AC-01…03. Проверены восемь фактических сценариев и наборы явных импортов. Стыковка, оплата и отказы, восстановление радиосводки, очередь диалогов и старые слоты покрыты. Самопроверка от 63da1d66 — общие файлы перемещены без изменения байтов, _Shared не имеет старта. Engine.Tests собран после TK-0001, последующие изменения касаются только данных и Client.Tests. Данные читаются из текущего checkout.

Проверено на `6f29284d24327a09812ae05cbe6dfb8694c4561d` в Debug. Игра NOT RUN, оператор. Команды и TRX сохранены в каталогах прогонов.

- us7-Engine — 31/31, ошибок и пропусков 0. `dotnet test D:/DeepSpaceSaga/artifacts/validation/ep-0050/20261212-01a2697f/build/bin/DeepSpaceSaga.Engine.Tests/debug/DeepSpaceSaga.Engine.Tests.dll --filter FullyQualifiedName~Ep0050Us0009|FullyQualifiedName~Engine.Tests.DialogueTests.|FullyQualifiedName~Ep0050Us0007|FullyQualifiedName~DemoEp0035Us0010Tk0003Tests|FullyQualifiedName~Ep0050Us0005|FullyQualifiedName~SaveMigration20Tests.MigratedSave19WithStationDialogue|FullyQualifiedName~Ep0050Us0001|FullyQualifiedName~SaveFixturesTests.HistoricalWriterFixtures --results-directory D:\DeepSpaceSaga\artifacts\validation\ep-0050\20261212-01a2697f\us7-Engine --logger trx;LogFileName=us7-Engine.trx`.
- us7-Client — 17/17, ошибок и пропусков 0. `dotnet test D:/DeepSpaceSaga/artifacts/validation/ep-0050/20261212-01a2697f/build/bin/DeepSpaceSaga.Client.Tests/debug/DeepSpaceSaga.Client.Tests.dll --filter FullyQualifiedName~Ep0050Us0009|FullyQualifiedName~DemoEp0043Us0002Tk0002Tests|FullyQualifiedName~DemoEp0043Us0004Tk0001Tests|FullyQualifiedName~DemoEp0043Us0004Tk0003Tests.InterrogationUsesBothLocales|FullyQualifiedName~DemoEp0043Us0005Tk0002Tests|FullyQualifiedName~DemoEp0039Us0001Tk0002Tests|FullyQualifiedName~DemoEp0039Us0002Tk0002Tests|FullyQualifiedName~DemoEp0039Us0003Tk0002Tests|FullyQualifiedName~DemoEp0039Us0004Tk0002Tests|FullyQualifiedName~DemoEp0039Us0005Tk0002Tests|FullyQualifiedName~Ep0050Us0007|FullyQualifiedName~Ep0050Us0001 --results-directory D:\DeepSpaceSaga\artifacts\validation\ep-0050\20261212-01a2697f\us7-Client --logger trx;LogFileName=us7-Client.trx`.
