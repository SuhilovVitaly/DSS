---
epic: EP-0048-aurora-system
story: EP-0048-US-0005-profile-regression
title: "Проверка двух вариантов поставки"
stage: implemented
approval_kind: delegated-planning
dependencies: [EP-0048-US-0002-scenario-continuity, EP-0048-US-0003-shuttle-approach]
created: 2026-12-12T08:10:55Z
source_request: "Проверить границу рабочей и публичной игры с обеих сторон."
current_review: complete
revision: 1
---

# Проверка двух вариантов поставки

## Входное техническое задание

Проверить границу рабочей и публичной игры с обеих сторон. [Решения и фактические ограничения](../Documentation.md).

## User story

Пользователь рабочей сборки получает оба мира с нужными ресурсами. Владелец публичной версии продолжает свой старый слот и не получает неоконченное вступление.

## Acceptance criteria

- **AC-01.** В чистой рабочей поставке от настройки до первого диалога работают default, выбор Demo и продолжение обоих слотов. Проверить RU и EN.
- **AC-02.** В публичной поставке остались прежние старт, меню и продолжение. Нет каталога Aurora, её точек или приватных материалов. Удаление исходных каталогов не влияет на пакет.
- **AC-03.** Повреждение одной локальной сцены в копии рабочей поставки блокирует только её сценарий. Остальной мир, активный слот и ранее настроенный язык сохраняются.

## Completion evidence

Повреждение одной локальной сцены в копии рабочей поставки блокирует только её сценарий. Остальной мир, активный слот и ранее настроенный язык сохраняются. Сохранить свидетельства проверок из карты и отдельно указать, что проверялось только автоматически.

## Non-goals

Публикация игры и включение нового сценария в публичный релиз.

## Dependencies

- [EP-0048-US-0002-scenario-continuity](../EP-0048-US-0002-scenario-continuity/EP-0048-US-0002-scenario-continuity.md) — Свои цели и сохранения для каждого сценария.
- [EP-0048-US-0003-shuttle-approach](../EP-0048-US-0003-shuttle-approach/EP-0048-US-0003-shuttle-approach.md) — Сорок секунд до границы зоны Авроры.

## Invariants

Только профиль aurora рабочей сборки использует мир с единственной станцией и вступление без межстанционной экономики. Demo сохраняет прежние правила и пять станций.

## Decisions and review log

D. «Сделать отдельный одностанционный сценарий по умолчанию, прежний оставить доступным для выбора.» Уточнение — «Пока только в рабочей сборке. Публичное демо сохранить без изменений.» Замер — «100×, максимальная скорость времени на карте.» Время записи решений см. в [журнале эпика](../Documentation.md).

Запись UTC 2026-12-12T08:48:32Z. «сделай все что считаешь правильным по результатам своего анализа - я хочу чтобы эпики были готовы к работе». Разрешена самостоятельная детализация. План и карта тикетов приняты по процедуре подготовки. Персонального утверждения этой редакции и приёмки реализации нет.

## Approved ticket map

| ID | Результат | Layer | Зависит от | Критерии |
|---|---|---|---|---|
| [EP-0048-US-0005-TK-0001-profile-check](EP-0048-US-0005-TK-0001-profile-check/EP-0048-US-0005-TK-0001-profile-check.md) | Сквозная проверка профиля старта | client | EP-0048-US-0002-TK-0003-alternate, EP-0048-US-0003-TK-0004-measure | AC-01, AC-02, AC-03 |
| [EP-0048-US-0005-TK-0002-matrix](EP-0048-US-0005-TK-0002-matrix/EP-0048-US-0005-TK-0002-matrix.md) | Проверка изолированных комплектов | tooling | EP-0048-US-0005-TK-0001-profile-check | AC-01, AC-02, AC-03 |
| [EP-0048-US-0005-TK-0003-installed-assets](EP-0048-US-0005-TK-0003-installed-assets/EP-0048-US-0005-TK-0003-installed-assets.md) | Проверить установленные профили с полным набором ресурсов | client | EP-0048-US-0005-TK-0002-matrix | AC-01 |

## Gaps and backlog

A. Эта проверка охватывает готовность профиля до финальной постановки. Полное прохождение с катастрофой повторяет EP-0049. Реализация и доказательства проверок запланированы. Приёмка в реальном окне остаётся владельцу.

Исправление добавлено после db7a0bf1.

## Проверка истории

AC-01…03. dev5/pub5 в отдельных каталогах build и publish, DssPublicDemo=false/true. Для Performance DSS_CLIENT_OUTPUT указывает на bin/DeepSpaceSaga.Client/debug соответствующего корня, DSS_PACKAGE_PUBLISH на dev5-publish или pub5-publish, DSS_PACKAGE_PUBLIC=0/1. В us5-dev старый тест ожидал Demo и отрицательный пример терял общие кадры. TK-0003 устраняет обе причины. us5b подтвердил владельцев, оба языка, сохранение и переход после восстановления, отдельный отказ контента, отсутствие Aurora в public.

Проверено на `c5c2b49e2eca0ce4cc15dd65d40428b545f26b70` в Debug. Игра NOT RUN, оператор. Команды и TRX сохранены в каталогах прогонов.

- us5b-dev-Client — 15/15, ошибок и пропусков 0. `dotnet test D:/DeepSpaceSaga/artifacts/validation/ep-0048/20261212-01a2697f/dev5/bin/DeepSpaceSaga.Client.Tests/debug/DeepSpaceSaga.Client.Tests.dll --filter FullyQualifiedName~Ep0048Us0001|FullyQualifiedName~Ep0048Us0005|FullyQualifiedName~Ep0050Us0004|FullyQualifiedName~Ep0050Us0001Tk0004|FullyQualifiedName~Ep0050Us0003|FullyQualifiedName~Ep0050Us0008 --results-directory D:\DeepSpaceSaga\artifacts\validation\ep-0048\20261212-01a2697f\us5b-dev-Client --logger trx;LogFileName=us5b-dev-Client.trx`.
- us5b-dev-Performance — 4/4, ошибок и пропусков 0. `dotnet test D:/DeepSpaceSaga/artifacts/validation/ep-0048/20261212-01a2697f/clean8/bin/DeepSpaceSaga.Performance.Tests/debug/DeepSpaceSaga.Performance.Tests.dll --filter FullyQualifiedName~Ep0048Us0005|FullyQualifiedName~Ep0050Us0004|FullyQualifiedName~DemoEp0041Us0003Tk0002Tests --results-directory D:\DeepSpaceSaga\artifacts\validation\ep-0048\20261212-01a2697f\us5b-dev-Performance --logger trx;LogFileName=us5b-dev-Performance.trx`.
- us5b-pub-Client — 15/15, ошибок и пропусков 0. `dotnet test D:/DeepSpaceSaga/artifacts/validation/ep-0048/20261212-01a2697f/pub5/bin/DeepSpaceSaga.Client.Tests/debug/DeepSpaceSaga.Client.Tests.dll --filter FullyQualifiedName~Ep0048Us0001|FullyQualifiedName~Ep0048Us0005|FullyQualifiedName~Ep0050Us0004|FullyQualifiedName~Ep0050Us0001Tk0004|FullyQualifiedName~Ep0050Us0003|FullyQualifiedName~Ep0050Us0008 --results-directory D:\DeepSpaceSaga\artifacts\validation\ep-0048\20261212-01a2697f\us5b-pub-Client --logger trx;LogFileName=us5b-pub-Client.trx`.
- us5b-pub-Performance — 4/4, ошибок и пропусков 0. `dotnet test D:/DeepSpaceSaga/artifacts/validation/ep-0048/20261212-01a2697f/clean8/bin/DeepSpaceSaga.Performance.Tests/debug/DeepSpaceSaga.Performance.Tests.dll --filter FullyQualifiedName~Ep0048Us0005|FullyQualifiedName~Ep0050Us0004|FullyQualifiedName~DemoEp0041Us0003Tk0002Tests --results-directory D:\DeepSpaceSaga\artifacts\validation\ep-0048\20261212-01a2697f\us5b-pub-Performance --logger trx;LogFileName=us5b-pub-Performance.trx`.
