---
epic: EP-0050-scenario-content
story: EP-0050-US-0003-local-assets
title: "Локальные иллюстрации и переводы без дублирования общего фонда"
stage: implemented
approval_kind: delegated-planning
dependencies: [EP-0050-US-0008-demo-package, EP-0050-US-0002-script-migration]
created: 2026-12-12T08:22:40Z
source_request: "Отделить уникальные ресурсы от пригодных для нескольких историй."
current_review: complete
revision: 2
---

# Локальные иллюстрации и переводы без дублирования общего фонда

## Входное техническое задание

Отделить уникальные ресурсы от пригодных для нескольких историй. [Решения и фактические ограничения](../Documentation.md).

## User story

Автор заменяет собственный перевод или кадр без последствий для другого мира. Игрок меняет язык между репликами и видит нужный текст и собеседника. Общие портреты остаются в одной библиотеке.

## Acceptance criteria

- **AC-01.** Для одинакового ключа в двух сценариях вывести разные тексты на RU и EN. После переключения слота и языка не остаётся текста старого мира, включая предыдущую реплику.
- **AC-02.** В обоих мирах один общий портрет W10 декодируется из пакета, локальные иллюстрации с одинаковым именем различаются. Повторный запуск освобождает предыдущие ресурсы.
- **AC-03.** Нет пары перевода, несовместимы параметры подстановки или отсутствует кадр — указать владельца и отклонить замену. Подмена приватного ресурса соседним запрещена.

## Completion evidence

Нет пары перевода, несовместимы параметры подстановки или отсутствует кадр — указать владельца и отклонить замену. Подмена приватного ресурса соседним запрещена. Сохранить свидетельства проверок из карты и отдельно указать, что проверялось только автоматически.

## Non-goals

Перерисовка существующих кадров, изменение формата W10 и автогенерация переводов.

## Dependencies

- [EP-0050-US-0008-demo-package](../EP-0050-US-0008-demo-package/EP-0050-US-0008-demo-package.md) — Полный каталог истории прежнего демо.
- [EP-0050-US-0002-script-migration](../EP-0050-US-0002-script-migration/EP-0050-US-0002-script-migration.md) — Управление прежними сюжетами из каталога сценария.

## Invariants

Активен ровно один сценарный контекст. Невалидный кандидат не меняет мир, язык, кэши или слоты. Без приватных зависимостей между сценариями. Engine применяет эффекты.

## Decisions and review log

D. «Все диалоги и сценарные скрипты нужно перенести в папку сценария». По уникальным ресурсам — «да переносим. если они уникальные. подумай некоторые возможно можно будет переиспользовать». Время записи см. в [журнале эпика](../Documentation.md).

Запись UTC 2026-12-12T08:52:18Z. «сделай все что считаешь правильным по результатам своего анализа - я хочу чтобы эпики были готовы к работе». Разрешена самостоятельная детализация. План и карта тикетов приняты по процедуре подготовки. Персонального утверждения этой редакции и приёмки реализации нет.

## Approved ticket map

| ID | Результат | Layer | Зависит от | Критерии |
|---|---|---|---|---|
| [EP-0050-US-0003-TK-0001-locale](EP-0050-US-0003-TK-0001-locale/EP-0050-US-0003-TK-0001-locale.md) | Распределение текстов RU и EN | content-data | EP-0050-US-0008-TK-0005-activate-demo, EP-0050-US-0002-TK-0005-old-story | AC-01, AC-03 |
| [EP-0050-US-0003-TK-0002-asset-map](EP-0050-US-0003-TK-0002-asset-map/EP-0050-US-0003-TK-0002-asset-map.md) | Перечень ссылок на общий фонд и локальные ресурсы | content-data | EP-0050-US-0003-TK-0001-locale | AC-01, AC-02 |
| [EP-0050-US-0003-TK-0003-asset-check](EP-0050-US-0003-TK-0003-asset-check/EP-0050-US-0003-TK-0003-asset-check.md) | Проверка локалей и изображений перед активацией | engine | EP-0050-US-0003-TK-0002-asset-map | AC-02, AC-03 |
| [EP-0050-US-0003-TK-0004-active-art](EP-0050-US-0003-TK-0004-active-art/EP-0050-US-0003-TK-0004-active-art.md) | Изоляция текста и кэша кадров | client | EP-0050-US-0003-TK-0003-asset-check | AC-01, AC-02, AC-03 |
| [EP-0050-US-0003-TK-0005-story-views](EP-0050-US-0003-TK-0005-story-views/EP-0050-US-0003-TK-0005-story-views.md) | Карта и диалоги по привязкам владельца | client | EP-0050-US-0003-TK-0004-active-art | AC-01, AC-02 |
| [EP-0050-US-0003-TK-0006-continue-slot](EP-0050-US-0003-TK-0006-continue-slot/EP-0050-US-0003-TK-0006-continue-slot.md) | Чтение контрольной точки как сохранения | client | EP-0050-US-0003-TK-0005-story-views | AC-01 |
| [EP-0050-US-0003-TK-0007-required-text](EP-0050-US-0003-TK-0007-required-text/EP-0050-US-0003-TK-0007-required-text.md) | Проверять обязательные подписи даже без словарей | engine | EP-0050-US-0003-TK-0006-continue-slot | AC-03 |

## Gaps and backlog

A. Сначала инвентаризация потребителей. Мостик, сканер и используемые обоими вступлениями портреты общие. Уникальные реплики и кадры приватные. Диалоговые ключи могут перекрываться, системные подписи интерфейса зарезервированы. Реализация и доказательства проверок запланированы. Приёмка в реальном окне остаётся владельцу.

Исправление добавлено после aba60f83.

## Проверка истории

AC-01 — две реплики и указатель меняют язык и владельца A → B → A. AC-02 — четыре роли, общий W10 и независимые x.png, освобождение буферов, регрессии DialogueScreenTests и EP-0043 без окна. AC-03 — отказ при несовместимых подстановках, пропуске, выходе за каталог и повреждении картинки до замены. Сверены имена проверок, граница Contracts, новая игра, продолжение и освобождение ресурсов по diff от 4069df14. На aba60f83 Debug us3-Engine 88/88, us3-Client 103/106 (три вызова проверки слота без isSave, пропусков нет, D:/DeepSpaceSaga/artifacts/validation/ep-0050/20261212-01a2697f/us3-Client и us3-Engine). После TK-0006 повторены оба набора.

Проверено на `3558377a528206ea3af4110d6e3b68c1393a2e66` в Debug. Игра NOT RUN, оператор. Команды и TRX сохранены в каталогах прогонов.

- us3b-Engine — 88/88, ошибок и пропусков 0. `dotnet test D:/DeepSpaceSaga/artifacts/validation/ep-0050/20261212-01a2697f/clean8/bin/DeepSpaceSaga.Engine.Tests/debug/DeepSpaceSaga.Engine.Tests.dll --filter FullyQualifiedName~Ep0050Us0009|FullyQualifiedName~Engine.Tests.DialogueTests.|FullyQualifiedName~Ep0050Us0007|FullyQualifiedName~DemoEp0035Us0010Tk0003Tests|FullyQualifiedName~Ep0050Us0005|FullyQualifiedName~SaveMigration20Tests.MigratedSave19WithStationDialogue|FullyQualifiedName~Ep0050Us0001|FullyQualifiedName~SaveFixturesTests.HistoricalWriterFixtures|FullyQualifiedName~Ep0050Us0006|FullyQualifiedName~Ep0050Us0002|FullyQualifiedName~DemoEp0043|FullyQualifiedName~DemoEp0039|FullyQualifiedName~Engine.Tests.DockCommandTests.|FullyQualifiedName~Ep0050Us0003 --results-directory D:\DeepSpaceSaga\artifacts\validation\ep-0050\20261212-01a2697f\us3b-Engine --logger trx;LogFileName=us3b-Engine.trx`.
- us3b-Client — 106/106, ошибок и пропусков 0. `dotnet test D:/DeepSpaceSaga/artifacts/validation/ep-0050/20261212-01a2697f/clean8/bin/DeepSpaceSaga.Client.Tests/debug/DeepSpaceSaga.Client.Tests.dll --filter FullyQualifiedName~Ep0050Us0009|FullyQualifiedName~DemoEp0043Us0002Tk0002Tests|FullyQualifiedName~DemoEp0043Us0004Tk0001Tests|FullyQualifiedName~DemoEp0043Us0004Tk0003Tests.InterrogationUsesBothLocales|FullyQualifiedName~DemoEp0043Us0005Tk0002Tests|FullyQualifiedName~DemoEp0039Us0001Tk0002Tests|FullyQualifiedName~DemoEp0039Us0002Tk0002Tests|FullyQualifiedName~DemoEp0039Us0003Tk0002Tests|FullyQualifiedName~DemoEp0039Us0004Tk0002Tests|FullyQualifiedName~DemoEp0039Us0005Tk0002Tests|FullyQualifiedName~Ep0050Us0007|FullyQualifiedName~Ep0050Us0001|FullyQualifiedName~Ep0050Us0008|FullyQualifiedName~Ep0050Us0002|FullyQualifiedName~Ep0050Us0003|FullyQualifiedName~DemoEp0043|FullyQualifiedName~DemoEp0039|FullyQualifiedName~DemoEp0040Us0003Tk0001Tests|FullyQualifiedName~Client.Tests.DialogueScreenTests.|FullyQualifiedName~Client.Tests.LocalizationTests. --results-directory D:\DeepSpaceSaga\artifacts\validation\ep-0050\20261212-01a2697f\us3b-Client --logger trx;LogFileName=us3b-Client.trx`.

Исправление добавлено после 653d085d.

## Проверка истории

После ревью снова проверены все AC ресурсов и их использование в двух мирах, включая импорт. Сверка diff подтверждает проверку подписи даже при удалении обоих переводов. Для ключей вне локального словаря проверяется наличие общего перевода.

Проверено на `6e551a6fd2b53af5bd0c9bd23e5ad0dd681ef6c0` в Debug. Игра NOT RUN, оператор. Команды и TRX сохранены в каталогах прогонов.

- review3-Engine — 89/89, ошибок и пропусков 0. `dotnet test D:/DeepSpaceSaga/artifacts/validation/ep-0050/20261212-01a2697f/clean8/bin/DeepSpaceSaga.Engine.Tests/debug/DeepSpaceSaga.Engine.Tests.dll --filter FullyQualifiedName~Ep0050Us0009|FullyQualifiedName~Engine.Tests.DialogueTests.|FullyQualifiedName~Ep0050Us0007|FullyQualifiedName~DemoEp0035Us0010Tk0003Tests|FullyQualifiedName~Ep0050Us0005|FullyQualifiedName~SaveMigration20Tests.MigratedSave19WithStationDialogue|FullyQualifiedName~Ep0050Us0001|FullyQualifiedName~SaveFixturesTests.HistoricalWriterFixtures|FullyQualifiedName~Ep0050Us0006|FullyQualifiedName~Ep0050Us0002|FullyQualifiedName~DemoEp0043|FullyQualifiedName~DemoEp0039|FullyQualifiedName~Engine.Tests.DockCommandTests.|FullyQualifiedName~Ep0050Us0003 --results-directory D:\DeepSpaceSaga\artifacts\validation\ep-0050\20261212-01a2697f\review3-Engine --logger trx;LogFileName=review3-Engine.trx`.
- review3-Client — 106/106, ошибок и пропусков 0. `dotnet test D:/DeepSpaceSaga/artifacts/validation/ep-0050/20261212-01a2697f/clean8/bin/DeepSpaceSaga.Client.Tests/debug/DeepSpaceSaga.Client.Tests.dll --filter FullyQualifiedName~Ep0050Us0009|FullyQualifiedName~DemoEp0043Us0002Tk0002Tests|FullyQualifiedName~DemoEp0043Us0004Tk0001Tests|FullyQualifiedName~DemoEp0043Us0004Tk0003Tests.InterrogationUsesBothLocales|FullyQualifiedName~DemoEp0043Us0005Tk0002Tests|FullyQualifiedName~DemoEp0039Us0001Tk0002Tests|FullyQualifiedName~DemoEp0039Us0002Tk0002Tests|FullyQualifiedName~DemoEp0039Us0003Tk0002Tests|FullyQualifiedName~DemoEp0039Us0004Tk0002Tests|FullyQualifiedName~DemoEp0039Us0005Tk0002Tests|FullyQualifiedName~Ep0050Us0007|FullyQualifiedName~Ep0050Us0001|FullyQualifiedName~Ep0050Us0008|FullyQualifiedName~Ep0050Us0002|FullyQualifiedName~Ep0050Us0003|FullyQualifiedName~DemoEp0043|FullyQualifiedName~DemoEp0039|FullyQualifiedName~DemoEp0040Us0003Tk0001Tests|FullyQualifiedName~Client.Tests.DialogueScreenTests.|FullyQualifiedName~Client.Tests.LocalizationTests. --results-directory D:\DeepSpaceSaga\artifacts\validation\ep-0050\20261212-01a2697f\review3-Client --logger trx;LogFileName=review3-Client.trx`.
