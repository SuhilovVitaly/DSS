---
epic: EP-0050-scenario-content
story: EP-0050-US-0005-scenario-save
title: "Возврат в исходный сценарий из слота"
stage: implemented
approval_kind: delegated-planning
dependencies: [EP-0050-US-0001-scenario-scope]
created: 2026-12-12T08:22:40Z
source_request: "При продолжении выбранный по умолчанию сценарий мог измениться."
current_review: complete
revision: 1
---

# Возврат в исходный сценарий из слота

## Входное техническое задание

При продолжении выбранный по умолчанию сценарий мог измениться. [Решения и фактические ограничения](../Documentation.md).

## User story

Игрок сохраняется в A и открывает B. Продолжение A возвращает прежнюю реплику и участника, даже если B теперь открывается по умолчанию. Повреждённый слот не заменяет активную игру.

## Acceptance criteria

- **AC-01.** После загрузки A из B совпадают идентификаторы кампании, этап, участник, выбранная реплика, цели и RNG. Повтор команды не применяет эффект дважды.
- **AC-02.** Старый Save22 Demo без контекста открывает пять станций и старую цепочку. Поддерживаемые Save18–21 проходят прежнюю миграцию без записи в исходник. Несюжетный старый мир остаётся без чужого сюжета.
- **AC-03.** Неизвестный, неоднозначный, несовместимый или повреждённый каталог отклоняется до публикации. Продолжить пропускает повреждённый новый слот и открывает предыдущий валидный.

## Completion evidence

Неизвестный, неоднозначный, несовместимый или повреждённый каталог отклоняется до публикации. Продолжить пропускает повреждённый новый слот и открывает предыдущий валидный. Сохранить свидетельства проверок из карты и отдельно указать, что проверялось только автоматически.

## Non-goals

Номер формата сохранения не повышать без доказанного нарушения совместимости. Ветки повтора и отладки подключают EP-0049 и EP-0051.

## Dependencies

- [EP-0050-US-0001-scenario-scope](../EP-0050-US-0001-scenario-scope/EP-0050-US-0001-scenario-scope.md) — Изолированный каталог сценария.

## Invariants

Активен ровно один сценарный контекст. Невалидный кандидат не меняет мир, язык, кэши или слоты. Без приватных зависимостей между сценариями. Engine применяет эффекты.

## Decisions and review log

D. «Все диалоги и сценарные скрипты нужно перенести в папку сценария». По уникальным ресурсам — «да переносим. если они уникальные. подумай некоторые возможно можно будет переиспользовать». Время записи см. в [журнале эпика](../Documentation.md).

Запись UTC 2026-12-12T08:52:16Z. «сделай все что считаешь правильным по результатам своего анализа - я хочу чтобы эпики были готовы к работе». Разрешена самостоятельная детализация. План и карта тикетов приняты по процедуре подготовки. Персонального утверждения этой редакции и приёмки реализации нет.

## Approved ticket map

| ID | Результат | Layer | Зависит от | Критерии |
|---|---|---|---|---|
| [EP-0050-US-0005-TK-0001-scope-view](EP-0050-US-0005-TK-0001-scope-view/EP-0050-US-0005-TK-0001-scope-view.md) | Привязка снимка к принятой сессии | contracts | EP-0050-US-0001-TK-0004-output | AC-01 |
| [EP-0050-US-0005-TK-0002-save-owner](EP-0050-US-0005-TK-0002-save-owner/EP-0050-US-0005-TK-0002-save-owner.md) | Сохранение кампании и курсора | engine | EP-0050-US-0005-TK-0001-scope-view | AC-01, AC-02 |
| [EP-0050-US-0005-TK-0003-resolve-save](EP-0050-US-0005-TK-0003-resolve-save/EP-0050-US-0005-TK-0003-resolve-save.md) | Совместимость сохранения с установленными сценариями | engine | EP-0050-US-0005-TK-0002-save-owner | AC-01, AC-02, AC-03 |
| [EP-0050-US-0005-TK-0004-continue-owner](EP-0050-US-0005-TK-0004-continue-owner/EP-0050-US-0005-TK-0004-continue-owner.md) | Проверка чередования слотов A и B | local-client | EP-0050-US-0005-TK-0003-resolve-save | AC-01, AC-02, AC-03 |
| [EP-0050-US-0005-TK-0005-legacy-market](EP-0050-US-0005-TK-0005-legacy-market/EP-0050-US-0005-TK-0005-legacy-market.md) | Восстановление старых рынков | engine | EP-0050-US-0005-TK-0004-continue-owner | AC-02 |
| [EP-0050-US-0005-TK-0006-legacy-observations](EP-0050-US-0005-TK-0006-legacy-observations/EP-0050-US-0005-TK-0006-legacy-observations.md) | Наблюдения рынка | engine | EP-0050-US-0005-TK-0005-legacy-market | AC-02 |
| [EP-0050-US-0005-TK-0007-legacy-income](EP-0050-US-0005-TK-0007-legacy-income/EP-0050-US-0005-TK-0007-legacy-income.md) | Стабильность сохранения | engine | EP-0050-US-0005-TK-0006-legacy-observations | AC-02 |
| [EP-0050-US-0005-TK-0008-continue-images](EP-0050-US-0005-TK-0008-continue-images/EP-0050-US-0005-TK-0008-continue-images.md) | Проверка доступности изображений при продолжении | engine | EP-0050-US-0005-TK-0007-legacy-income | AC-03 |

Исправление по d8167d79. Дополнительное исправление после 89ff7b05. Исправление добавлено после воспроизведения на 07049104.

## Gaps and backlog

A. Добавочное поле в Save22. Версия сюжета целая положительная. Для прежнего демо без контекста сверять известный отпечаток кластера и прежние признаки, не выбирать сценарий по текущему меню. Реализация и доказательства проверок запланированы. Приёмка в реальном окне остаётся владельцу.

## Проверка истории

AC-01…03. Слот A восстановил исходные run ID, узел, участника и ревизию при выбранном B, повтор не сдвинул диалог. Проверены старое Demo, архивы Save18/19, преобразования 20/21, Save22 и отказ несовместимому B. На тестовой паре нет активных заданий, содержимое реального журнала дополнительно проверяется в US-0002. Самопроверка от 3c2b2f0a выявила три последовательные причины отказа архивной стыковки. В D:/DeepSpaceSaga/artifacts/validation/ep-0050/20261212-01a2697f сохранены прогоны us5-Engine (07049104, 7/8, отпечаток), us5-fix-engine (89ff7b05, 7/13, наблюдения), us5-obs-engine (d8167d79, 12/13, нестабильный GrossMarketSales). На каждой версии Contracts 1/1. После TK-0005…0007 сохранены старые проверки, включая равенство JSON. Исправления не выдают товар или скрытые данные, отрицательные проверки проходят.

Проверено на `27f0f657653d374713f347fd4e1509aedc64b53b` в Debug. Игра NOT RUN, оператор. Команды и TRX сохранены в каталогах прогонов.

- us5-final-engine — 13/13, ошибок и пропусков 0. `dotnet test D:/DeepSpaceSaga/artifacts/validation/ep-0050/20261212-01a2697f/build/bin/DeepSpaceSaga.Engine.Tests/debug/DeepSpaceSaga.Engine.Tests.dll --filter FullyQualifiedName~Ep0050Us0005|FullyQualifiedName~SaveMigration20Tests.MigratedSave19WithStationDialogue|FullyQualifiedName~Ep0050Us0001|FullyQualifiedName~SaveFixturesTests.HistoricalWriterFixtures --results-directory D:\DeepSpaceSaga\artifacts\validation\ep-0050\20261212-01a2697f\us5-final-engine --logger trx;LogFileName=us5-final-engine.trx`.
- us5-final-contracts — 1/1, ошибок и пропусков 0. `dotnet test D:/DeepSpaceSaga/artifacts/validation/ep-0050/20261212-01a2697f/build/bin/DeepSpaceSaga.Contracts.Tests/debug/DeepSpaceSaga.Contracts.Tests.dll --filter FullyQualifiedName~Ep0050Us0005 --results-directory D:\DeepSpaceSaga\artifacts\validation\ep-0050\20261212-01a2697f\us5-final-contracts --logger trx;LogFileName=us5-final-contracts.trx`.

Исправление добавлено после fbf4da41.

## Проверка истории

Проверка картинок для Continue выполняется фабрикой Client. После отказа кандидата получен прежний валидный слот, профиль и исходный файл не изменены. Повторены восстановление, определение владельца и независимые проверки декодера.

Проверено на `a272cb213f29c8c3025ead958a87342f58007f61` в Debug. Игра NOT RUN, оператор. Команды и TRX сохранены в каталогах прогонов.

- review5-Client — 106/106, ошибок и пропусков 0. `dotnet test D:/DeepSpaceSaga/artifacts/validation/ep-0050/20261212-01a2697f/clean8/bin/DeepSpaceSaga.Client.Tests/debug/DeepSpaceSaga.Client.Tests.dll --filter FullyQualifiedName~Ep0050Us0009|FullyQualifiedName~DemoEp0043Us0002Tk0002Tests|FullyQualifiedName~DemoEp0043Us0004Tk0001Tests|FullyQualifiedName~DemoEp0043Us0004Tk0003Tests.InterrogationUsesBothLocales|FullyQualifiedName~DemoEp0043Us0005Tk0002Tests|FullyQualifiedName~DemoEp0039Us0001Tk0002Tests|FullyQualifiedName~DemoEp0039Us0002Tk0002Tests|FullyQualifiedName~DemoEp0039Us0003Tk0002Tests|FullyQualifiedName~DemoEp0039Us0004Tk0002Tests|FullyQualifiedName~DemoEp0039Us0005Tk0002Tests|FullyQualifiedName~Ep0050Us0007|FullyQualifiedName~Ep0050Us0001|FullyQualifiedName~Ep0050Us0008|FullyQualifiedName~Ep0050Us0002|FullyQualifiedName~Ep0050Us0003|FullyQualifiedName~DemoEp0043|FullyQualifiedName~DemoEp0039|FullyQualifiedName~DemoEp0040Us0003Tk0001Tests|FullyQualifiedName~Client.Tests.DialogueScreenTests.|FullyQualifiedName~Client.Tests.LocalizationTests. --results-directory D:\DeepSpaceSaga\artifacts\validation\ep-0050\20261212-01a2697f\review5-Client --logger trx;LogFileName=review5-Client.trx`.
- review5-Engine — 89/89, ошибок и пропусков 0. `dotnet test D:/DeepSpaceSaga/artifacts/validation/ep-0050/20261212-01a2697f/clean8/bin/DeepSpaceSaga.Engine.Tests/debug/DeepSpaceSaga.Engine.Tests.dll --filter FullyQualifiedName~Ep0050Us0009|FullyQualifiedName~Engine.Tests.DialogueTests.|FullyQualifiedName~Ep0050Us0007|FullyQualifiedName~DemoEp0035Us0010Tk0003Tests|FullyQualifiedName~Ep0050Us0005|FullyQualifiedName~SaveMigration20Tests.MigratedSave19WithStationDialogue|FullyQualifiedName~Ep0050Us0001|FullyQualifiedName~SaveFixturesTests.HistoricalWriterFixtures|FullyQualifiedName~Ep0050Us0006|FullyQualifiedName~Ep0050Us0002|FullyQualifiedName~DemoEp0043|FullyQualifiedName~DemoEp0039|FullyQualifiedName~Engine.Tests.DockCommandTests.|FullyQualifiedName~Ep0050Us0003 --results-directory D:\DeepSpaceSaga\artifacts\validation\ep-0050\20261212-01a2697f\review5-Engine --logger trx;LogFileName=review5-Engine.trx`.
- review5-Contracts — 1/1, ошибок и пропусков 0. `dotnet test D:/DeepSpaceSaga/artifacts/validation/ep-0050/20261212-01a2697f/clean8/bin/DeepSpaceSaga.Contracts.Tests/debug/DeepSpaceSaga.Contracts.Tests.dll --filter FullyQualifiedName~Ep0050 --results-directory D:\DeepSpaceSaga\artifacts\validation\ep-0050\20261212-01a2697f\review5-Contracts --logger trx;LogFileName=review5-Contracts.trx`.
