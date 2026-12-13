---
epic: EP-0050-scenario-content
story: EP-0050-US-0001-scenario-scope
title: "Изолированный каталог сценария"
stage: implemented
approval_kind: delegated-planning
dependencies: []
created: 2026-12-12T08:22:40Z
source_request: "Автор должен менять реплики и задания одного мира, не затрагивая другой."
current_review: complete
revision: 2
---

# Изолированный каталог сценария

## Входное техническое задание

Автор должен менять реплики и задания одного мира, не затрагивая другой. [Решения и фактические ограничения](../Documentation.md).

## User story

Автор запускает любой из двух сценариев с одинаковыми именами событий. Игрок получает локальные реплики и цели выбранного сценария. При ошибке автор видит файл и поле.

## Acceptance criteria

- **AC-01.** Загрузить A, затем B с одинаковым dialogueId. Видны разные первые реплики и разные корректные переходы, без перезапуска процесса.
- **AC-02.** Пустые списки допустимы. Несовпадение scenarioId, повтор определения, абсолютный путь, выход за корень и отсутствующий файл дают диагностику с владельцем до смены сессии.
- **AC-03.** Сравнить старт через настройки и явный выбор на одной паре каталогов. В обоих случаях работает один выбранный каталог, удаление B не мешает запуску A.

## Completion evidence

Сравнить старт через настройки и явный выбор на одной паре каталогов. В обоих случаях работает один выбранный каталог, удаление B не мешает запуску A. Сохранить свидетельства проверок из карты и отдельно указать, что проверялось только автоматически.

## Non-goals

Перенос готовых файлов и обработка старых сохранений относятся к следующим историям.

## Dependencies

Нет.

## Invariants

Активен ровно один сценарный контекст. Невалидный кандидат не меняет мир, язык, кэши или слоты. Без приватных зависимостей между сценариями. Engine применяет эффекты.

## Decisions and review log

D. «Все диалоги и сценарные скрипты нужно перенести в папку сценария». По уникальным ресурсам — «да переносим. если они уникальные. подумай некоторые возможно можно будет переиспользовать». Время записи см. в [журнале эпика](../Documentation.md).

Запись UTC 2026-12-12T08:52:15Z. «сделай все что считаешь правильным по результатам своего анализа - я хочу чтобы эпики были готовы к работе». Разрешена самостоятельная детализация. План и карта тикетов приняты по процедуре подготовки. Персонального утверждения этой редакции и приёмки реализации нет.

## Approved ticket map

| ID | Результат | Layer | Зависит от | Критерии |
|---|---|---|---|---|
| [EP-0050-US-0001-TK-0001-manifest](EP-0050-US-0001-TK-0001-manifest/EP-0050-US-0001-TK-0001-manifest.md) | Чтение и проверка владельца | engine | — | AC-01, AC-02 |
| [EP-0050-US-0001-TK-0002-load-scope](EP-0050-US-0001-TK-0002-load-scope/EP-0050-US-0001-TK-0002-load-scope.md) | Выбор каталога до публикации мира | engine | EP-0050-US-0001-TK-0001-manifest | AC-01, AC-02, AC-03 |
| [EP-0050-US-0001-TK-0003-switch-worlds](EP-0050-US-0001-TK-0003-switch-worlds/EP-0050-US-0001-TK-0003-switch-worlds.md) | Проверка смены через штатную сессию | local-client | EP-0050-US-0001-TK-0002-load-scope | AC-01, AC-02, AC-03 |
| [EP-0050-US-0001-TK-0004-output](EP-0050-US-0001-TK-0004-output/EP-0050-US-0001-TK-0004-output.md) | Доступ к вложенным файлам из рабочего выхода | client | EP-0050-US-0001-TK-0003-switch-worlds | AC-03 |

## Gaps and backlog

A. Использовать ScenarioContent.json рядом с scenario.json. До переключения поставки отсутствие манифеста в прежних сценариях допускает старый загрузчик. Существующий, но битый манифест всегда отклонять. Реализация и доказательства проверок запланированы. Приёмка в реальном окне остаётся владельцу.

## Проверка истории

AC-01…03 подтверждены. A и B переключают реплики и переходы через фабрики и поток LocalClient. Невалидный B не влияет на A. Самопроверка diff от 3bf98761 — данные локальны, изменяемого глобального реестра нет. Раздельные сборки DssPublicDemo=false и true проверены по спискам и байтам. В исходниках пока восемь scenario.json. Повторить проверку вложенных реплик после US-0007 и US-0008.

Проверено на `8864bf2e730c2f98672b4254593230866b6e4baf` в Debug. Игра NOT RUN, оператор. Команды и TRX сохранены в каталогах прогонов.

- us1-Engine — 3/3, ошибок и пропусков 0. `dotnet test D:/DeepSpaceSaga/artifacts/validation/ep-0050/20261212-01a2697f/build/bin/DeepSpaceSaga.Engine.Tests/debug/DeepSpaceSaga.Engine.Tests.dll --filter FullyQualifiedName~Ep0050Us0001 --results-directory D:\DeepSpaceSaga\artifacts\validation\ep-0050\20261212-01a2697f\us1-Engine --logger trx;LogFileName=us1-Engine.trx`.
- us1-Client — 1/1, ошибок и пропусков 0. `dotnet test D:/DeepSpaceSaga/artifacts/validation/ep-0050/20261212-01a2697f/build/bin/DeepSpaceSaga.Client.Tests/debug/DeepSpaceSaga.Client.Tests.dll --filter FullyQualifiedName~Ep0050Us0001 --results-directory D:\DeepSpaceSaga\artifacts\validation\ep-0050\20261212-01a2697f\us1-Client --logger trx;LogFileName=us1-Client.trx`.
- us1-public — 1/1, ошибок и пропусков 0. `dotnet test D:/DeepSpaceSaga/artifacts/validation/ep-0050/20261212-01a2697f/public/bin/DeepSpaceSaga.Client.Tests/debug/DeepSpaceSaga.Client.Tests.dll --filter FullyQualifiedName~Ep0050Us0001 --results-directory D:\DeepSpaceSaga\artifacts\validation\ep-0050\20261212-01a2697f\us1-public --logger trx;LogFileName=us1-public.trx`.
