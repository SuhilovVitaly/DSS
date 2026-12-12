---
epic: EP-0050-scenario-content
story: EP-0050-US-0004-packaged-scenarios
title: "Сценарии в чистой установке"
stage: implemented
approval_kind: delegated-planning
dependencies: [EP-0050-US-0002-script-migration, EP-0050-US-0003-local-assets]
created: 2026-12-12T08:22:40Z
source_request: "Проверить вложенные файлы в фактической поставке без доступа к исходному дереву."
current_review: complete
revision: 2
---

# Сценарии в чистой установке

## Входное техническое задание

Проверить вложенные файлы в фактической поставке без доступа к исходному дереву. [Решения и фактические ограничения](../Documentation.md).

## User story

Автор получает один и тот же сюжет при разработке и из установленного пакета. В публичной поставке остаётся только прежнее Demo с необходимыми зависимостями.

## Acceptance criteria

- **AC-01.** В рабочем выходе Demo и контрольный пакет запускаются без исходных каталогов. Загрузить диалог из слота, переключить язык, перейти дальше и сверить кадр.
- **AC-02.** В публичном выходе нет второго сценария, DebugPoints и приватных тестовых файлов. Старый пользовательский профиль продолжает запускать прежнее Demo.
- **AC-03.** Сравнить манифесты и все транзитивные зависимости в build и publish. Удаление обязательного вложенного файла приводит к диагностируемому отказу проверки.

## Completion evidence

Сравнить манифесты и все транзитивные зависимости в build и publish. Удаление обязательного вложенного файла приводит к диагностируемому отказу проверки. Сохранить свидетельства проверок из карты и отдельно указать, что проверялось только автоматически.

## Non-goals

Фактическая публикация, запуск игры и включение Авроры в публичный профиль.

## Dependencies

- [EP-0050-US-0002-script-migration](../EP-0050-US-0002-script-migration/EP-0050-US-0002-script-migration.md) — Управление прежними сюжетами из каталога сценария.
- [EP-0050-US-0003-local-assets](../EP-0050-US-0003-local-assets/EP-0050-US-0003-local-assets.md) — Локальные иллюстрации и переводы без дублирования общего фонда.

## Invariants

Активен ровно один сценарный контекст. Невалидный кандидат не меняет мир, язык, кэши или слоты. Без приватных зависимостей между сценариями. Engine применяет эффекты.

## Decisions and review log

D. «Все диалоги и сценарные скрипты нужно перенести в папку сценария». По уникальным ресурсам — «да переносим. если они уникальные. подумай некоторые возможно можно будет переиспользовать». Время записи см. в [журнале эпика](../Documentation.md).

Запись UTC 2026-12-12T08:43:45Z. «сделай все что считаешь правильным по результатам своего анализа - я хочу чтобы эпики были готовы к работе». Разрешена самостоятельная детализация. План и карта тикетов приняты по процедуре подготовки. Персонального утверждения этой редакции и приёмки реализации нет.

## Approved ticket map

| ID | Результат | Layer | Зависит от | Критерии |
|---|---|---|---|---|
| [EP-0050-US-0004-TK-0001-publish-content](EP-0050-US-0004-TK-0001-publish-content/EP-0050-US-0004-TK-0001-publish-content.md) | Копирование только разрешённого содержимого | client | EP-0050-US-0002-TK-0005-old-story, EP-0050-US-0003-TK-0005-story-views | AC-01, AC-02, AC-03 |
| [EP-0050-US-0004-TK-0002-check-package](EP-0050-US-0004-TK-0002-check-package/EP-0050-US-0004-TK-0002-check-package.md) | Проверка комплекта без запуска окна | tooling | EP-0050-US-0004-TK-0001-publish-content | AC-01, AC-02, AC-03 |

## Gaps and backlog

A. Рабочий пакет включает весь разрешённый локальный контент. Публичный получает только Demo и необходимые общие данные. Проверки выполняются на чистом выходе отдельно от исходников. Реализация и доказательства проверок запланированы. Приёмка в реальном окне остаётся владельцу.

## Проверка истории

AC-01/02/03 — для каждого режима проверены содержимое сборки и старый профиль, смена локалей, распаковка портрета, совпадение хешей со статикой publish, реальная сессия с двумя восстановлениями и переходом scanner → captain. В dev также PlayerShipOnly между сохранением и загрузкой. Удаление opening.json во временной установке выявлено. Регрессия EP-0041 проверяет запасной слот. Проверены имена тестов и diff от cb191817, без вызова RunPackage или игры. Выходы dev4 и pub4 созданы через dotnet build tests/DeepSpaceSaga.Client.Tests и dotnet publish src/DeepSpaceSaga.Client -c Debug с DssPublicDemo=false/true. В Performance задан DSS_CLIENT_OUTPUT на bin/DeepSpaceSaga.Client/debug соответствующей сборки, DSS_PACKAGE_PUBLISH на соседний каталог с суффиксом -publish, DSS_PACKAGE_PUBLIC 0/1. Код клиента с dd25403a неизменён.

Проверено на `91796b203d9dbe994df907794557118a130e67d8` в Debug. Игра NOT RUN, оператор. Команды и TRX сохранены в каталогах прогонов.

- us4-dev-Client — 11/11, ошибок и пропусков 0. `dotnet test D:/DeepSpaceSaga/artifacts/validation/ep-0050/20261212-01a2697f/dev4/bin/DeepSpaceSaga.Client.Tests/debug/DeepSpaceSaga.Client.Tests.dll --filter FullyQualifiedName~Ep0050Us0004|FullyQualifiedName~Ep0050Us0001Tk0004|FullyQualifiedName~Ep0050Us0003|FullyQualifiedName~Ep0050Us0008 --results-directory D:\DeepSpaceSaga\artifacts\validation\ep-0050\20261212-01a2697f\us4-dev-Client --logger trx;LogFileName=us4-dev-Client.trx`.
- us4-dev-Performance — 3/3, ошибок и пропусков 0. `dotnet test D:/DeepSpaceSaga/artifacts/validation/ep-0050/20261212-01a2697f/clean8/bin/DeepSpaceSaga.Performance.Tests/debug/DeepSpaceSaga.Performance.Tests.dll --filter FullyQualifiedName~Ep0050Us0004|FullyQualifiedName~DemoEp0041Us0003Tk0002Tests --results-directory D:\DeepSpaceSaga\artifacts\validation\ep-0050\20261212-01a2697f\us4-dev-Performance --logger trx;LogFileName=us4-dev-Performance.trx`.
- us4-public-Client — 11/11, ошибок и пропусков 0. `dotnet test D:/DeepSpaceSaga/artifacts/validation/ep-0050/20261212-01a2697f/pub4/bin/DeepSpaceSaga.Client.Tests/debug/DeepSpaceSaga.Client.Tests.dll --filter FullyQualifiedName~Ep0050Us0004|FullyQualifiedName~Ep0050Us0001Tk0004|FullyQualifiedName~Ep0050Us0003|FullyQualifiedName~Ep0050Us0008 --results-directory D:\DeepSpaceSaga\artifacts\validation\ep-0050\20261212-01a2697f\us4-public-Client --logger trx;LogFileName=us4-public-Client.trx`.
- us4-public-Performance — 3/3, ошибок и пропусков 0. `dotnet test D:/DeepSpaceSaga/artifacts/validation/ep-0050/20261212-01a2697f/clean8/bin/DeepSpaceSaga.Performance.Tests/debug/DeepSpaceSaga.Performance.Tests.dll --filter FullyQualifiedName~Ep0050Us0004|FullyQualifiedName~DemoEp0041Us0003Tk0002Tests --results-directory D:\DeepSpaceSaga\artifacts\validation\ep-0050\20261212-01a2697f\us4-public-Performance --logger trx;LogFileName=us4-public-Performance.trx`.
