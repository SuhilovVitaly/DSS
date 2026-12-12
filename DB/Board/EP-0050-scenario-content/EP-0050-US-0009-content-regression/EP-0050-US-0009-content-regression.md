---
epic: EP-0050-scenario-content
story: EP-0050-US-0009-content-regression
title: "Проверка прежних сценариев без привязки к расположению файлов"
stage: implemented
approval_kind: delegated-planning
dependencies: [EP-0050-US-0006-event-flow]
created: 2026-12-12T08:22:40Z
source_request: "Сохранить проверку исходного поведения при переносе контента из Data в каталоги сценариев."
current_review: complete
revision: 1
---

# Проверка прежних сценариев без привязки к расположению файлов

## Входное техническое задание

Сохранить проверку исходного поведения при переносе контента из Data в каталоги сценариев. [Решения и фактические ограничения](../Documentation.md).

## User story

Автор получает точную ошибку при потере реплики, задания, разрешения на стыковку или перевода. Прежние проверки проверяют содержимое по устойчивому ID независимо от группировки JSON.

## Acceptance criteria

- **AC-01.** Сохранить исходные ограничения стыковки, ролей, порядка реплик, действий ареста, выдачи координат и брифинга.
- **AC-02.** Старые проверки заданий, маршрутов, отсутствия прямой выдачи денег, радио и финала по-прежнему обнаруживают потерю любого ожидаемого ID.
- **AC-03.** При сборке без исходных Data/Dialogues и Data/Quests все перенесённые проверки читают активные данные. Пропуск обязательного определения вызывает провал теста.

## Completion evidence

При сборке без исходных Data/Dialogues и Data/Quests все перенесённые проверки читают активные данные. Пропуск обязательного определения вызывает провал теста. Сохранить свидетельства проверок из карты и отдельно указать, что проверялось только автоматически.

## Non-goals

Ослабление утверждений, изменение продуктивных правил и поддержка скрытого резервного каталога в игре.

## Dependencies

- [EP-0050-US-0006-event-flow](../EP-0050-US-0006-event-flow/EP-0050-US-0006-event-flow.md) — Переходы между сценами из данных.

## Invariants

Активен ровно один сценарный контекст. Невалидный кандидат не меняет мир, язык, кэши или слоты. Без приватных зависимостей между сценариями. Engine применяет эффекты.

## Decisions and review log

D. «Все диалоги и сценарные скрипты нужно перенести в папку сценария». По уникальным ресурсам — «да переносим. если они уникальные. подумай некоторые возможно можно будет переиспользовать». Время записи см. в [журнале эпика](../Documentation.md).

Запись UTC 2026-12-12T08:52:17Z. «сделай все что считаешь правильным по результатам своего анализа - я хочу чтобы эпики были готовы к работе». Разрешена самостоятельная детализация. План и карта тикетов приняты по процедуре подготовки. Персонального утверждения этой редакции и приёмки реализации нет.

## Approved ticket map

| ID | Результат | Layer | Зависит от | Критерии |
|---|---|---|---|---|
| [EP-0050-US-0009-TK-0001-dock-fixture](EP-0050-US-0009-TK-0001-dock-fixture/EP-0050-US-0009-TK-0001-dock-fixture.md) | Общий разговор в тестах движка | engine | EP-0050-US-0006-TK-0003-author-check | AC-01, AC-03 |
| [EP-0050-US-0009-TK-0002-opening-fixtures](EP-0050-US-0009-TK-0002-opening-fixtures/EP-0050-US-0009-TK-0002-opening-fixtures.md) | Регрессия вступления по ID | client | EP-0050-US-0009-TK-0001-dock-fixture | AC-01, AC-03 |
| [EP-0050-US-0009-TK-0003-job-fixtures](EP-0050-US-0009-TK-0003-job-fixtures/EP-0050-US-0009-TK-0003-job-fixtures.md) | Регрессия двух заказов и брифинга | client | EP-0050-US-0009-TK-0002-opening-fixtures | AC-02, AC-03 |
| [EP-0050-US-0009-TK-0004-ending-fixtures](EP-0050-US-0009-TK-0004-ending-fixtures/EP-0050-US-0009-TK-0004-ending-fixtures.md) | Регрессия радио и финала | client | EP-0050-US-0009-TK-0003-job-fixtures | AC-02, AC-03 |
| [EP-0050-US-0009-TK-0005-dock-path](EP-0050-US-0009-TK-0005-dock-path/EP-0050-US-0009-TK-0005-dock-path.md) | Канонический путь диалога стыковки | engine | EP-0050-US-0009-TK-0004-ending-fixtures | AC-01, AC-03 |

## Gaps and backlog

A. До активации пакетов тесты используют объявленные источники текущих настроек. Когда локальный каталог активен, отсутствие файла вызывает отказ. Выбор определения по ID заменяет индекс ноль. Повторять эти проверки после US-0007, US-0008 и US-0003. Реализация и доказательства проверок запланированы. Приёмка в реальном окне остаётся владельцу.

Исправление добавлено после 7fa6728d.

## Проверка истории

AC-01 и AC-02. Стыковка, вступление, допрос, заправка, два заказа, радио и финал проверены с исходными ограничениями. AC-03 — отрицательные случаи отсутствия обязательного ID прошли. Повтор на поставке без Data/Dialogues и Data/Quests зависит от US-0008 и входит в её проверку. Самопроверка от 1eb2729a. Первый прогон на 7fa6728d (D:/DeepSpaceSaga/artifacts/validation/ep-0050/20261212-01a2697f/us9-Engine, us9-Client) дал 12/13 и 14/14. Исправлен разделитель пути через TK-0005. Изменение касается только Engine.Tests, сборка Client.Tests идентична.

Проверено на `b1bb1ba24ae3481a1e81a604e7b44d0a4e39305e` в Debug. Игра NOT RUN, оператор. Команды и TRX сохранены в каталогах прогонов.

- us9-fix-Engine — 13/13, ошибок и пропусков 0. `dotnet test D:/DeepSpaceSaga/artifacts/validation/ep-0050/20261212-01a2697f/build/bin/DeepSpaceSaga.Engine.Tests/debug/DeepSpaceSaga.Engine.Tests.dll --filter FullyQualifiedName~Ep0050Us0009|FullyQualifiedName~Engine.Tests.DialogueTests. --results-directory D:\DeepSpaceSaga\artifacts\validation\ep-0050\20261212-01a2697f\us9-fix-Engine --logger trx;LogFileName=us9-fix-Engine.trx`.
- us9-fix-Client — 14/14, ошибок и пропусков 0. `dotnet test D:/DeepSpaceSaga/artifacts/validation/ep-0050/20261212-01a2697f/build/bin/DeepSpaceSaga.Client.Tests/debug/DeepSpaceSaga.Client.Tests.dll --filter FullyQualifiedName~Ep0050Us0009|FullyQualifiedName~DemoEp0043Us0002Tk0002Tests|FullyQualifiedName~DemoEp0043Us0004Tk0001Tests|FullyQualifiedName~DemoEp0043Us0004Tk0003Tests.InterrogationUsesBothLocales|FullyQualifiedName~DemoEp0043Us0005Tk0002Tests|FullyQualifiedName~DemoEp0039Us0001Tk0002Tests|FullyQualifiedName~DemoEp0039Us0002Tk0002Tests|FullyQualifiedName~DemoEp0039Us0003Tk0002Tests|FullyQualifiedName~DemoEp0039Us0004Tk0002Tests|FullyQualifiedName~DemoEp0039Us0005Tk0002Tests --results-directory D:\DeepSpaceSaga\artifacts\validation\ep-0050\20261212-01a2697f\us9-fix-Client --logger trx;LogFileName=us9-fix-Client.trx`.
