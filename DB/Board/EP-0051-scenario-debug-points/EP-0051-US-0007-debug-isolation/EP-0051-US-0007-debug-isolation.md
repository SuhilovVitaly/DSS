---
epic: EP-0051-scenario-debug-points
story: EP-0051-US-0007-debug-isolation
title: "Отдельные слоты отладки и безопасное возвращение в игру"
stage: implemented
approval_kind: delegated-planning
dependencies: [EP-0051-US-0001-point-list, EP-0049-US-0006-rescue-retry, EP-0032-US-0005-autosave-and-continue]
created: 2026-12-12T08:43:58Z
source_request: "Дать продолжить отладочную кампанию отдельно и защитить обычную точку «После спасения»."
current_review: complete
revision: 1
---

# Отдельные слоты отладки и безопасное возвращение в игру

## Входное техническое задание

Дать продолжить отладочную кампанию отдельно и защитить обычную точку «После спасения». [Решения и состояния](../Documentation.md).

## User story

После перезапуска сценарист находит отладочную запись в существующем списке загрузки рабочей сборки. В этой ветке быстрые, ручные и автоматические записи остаются отладочными. Обычное «Продолжить» и обычное повторение полёта по-прежнему работают со своим прохождением.

## Grounding

Опорные участки текущего кода — `src/DeepSpaceSaga.Engine.LocalClient/LocalGameSessionConnection.cs:463`, `src/DeepSpaceSaga.Engine.LocalClient/SaveSlotRepository.cs:13`, `src/DeepSpaceSaga.Engine.LocalClient/SaveSlotNaming.cs:20`, `src/DeepSpaceSaga.Client/IGameSessionFactory.cs:14`, `src/DeepSpaceSaga.Client/Program.cs:89`, `src/DeepSpaceSaga.Client/UI/SkiaWindow.cs:1975`, `src/DeepSpaceSaga.Client/GameSessionHandle.cs:56`. Идентичность сценария, режим ветки и новые операции задаются планом. Реализация на этой стадии не подтверждена.

## Acceptance criteria

- **AC-01.** Тестовая debug-ветка и обычная кампания с одинаковым именем слота хранятся раздельно. F5/F9, ручное сохранение, перезапись, удаление, checkpoint, повтор и аварийная запись обеих веток не меняют соседнюю ветку.
- **AC-02.** После перезапуска в списке загрузки видна явно подписанная отладочная запись. Более свежая debug-запись не участвует в обычном «Продолжить», включая случай отсутствующего или повреждённого обычного слота. В публичной сборке debug-слоты скрыты и не открываются.
- **AC-03.** Повтор полёта проверяет campaignRunId и branchKind. При совпадающем ID запуска нельзя открыть контрольную точку другой ветки. Ошибочно перемещённый файл и подмена ключа отклоняются до передачи управления.

## Completion evidence

- `Ep0051Us0007Tk0001Tests.TwoIndependentRoots` — При одинаковом slotId и campaignRunId в двух ветках записать ручной, быстрый и checkpoint, испортить свежий обычный, подменить branchKind, затем удалить debug-слот. Сверить содержимое и mtime обычного и rescue.
- `Ep0051Us0007Tk0002Tests.ChooseDebugWithoutHijack` — Проверить одноимённые записи в списках, явную загрузку debug после перезапуска, F5/F9, удаление и отказ от подмены ветки. Пустое обычное продолжение остаётся пустым, публичный профиль отвергает debug.

## Non-goals

Без новых экранов, переноса старых слотов или автоматического выбора отладки.

## Dependencies

- EP-0051-US-0001-point-list
- EP-0049-US-0006-rescue-retry
- EP-0032-US-0005-autosave-and-continue

## Invariants

Обычные слоты никогда не используются как резервная цель записи отладки. Повтор полёта остаётся внутри соответствующего запуска и ветки.

## Approved ticket map

| Тикет | Результат | Слой | Зависимости | Критерии |
|---|---|---|---|---|
| [EP-0051-US-0007-TK-0001-branch-storage](EP-0051-US-0007-TK-0001-branch-storage/EP-0051-US-0007-TK-0001-branch-storage.md) | Разделение корней и проверка владельца слота | local-client | EP-0051-US-0001-TK-0004-console-list, EP-0049-US-0006-TK-0005-retry-menu, EP-0032-US-0005-TK-0003-localized-feedback | AC-01, AC-02, AC-03 |
| [EP-0051-US-0007-TK-0002-branch-picker](EP-0051-US-0007-TK-0002-branch-picker/EP-0051-US-0007-TK-0002-branch-picker.md) | Отдельная загрузка и быстрые действия в отладке | client | EP-0051-US-0007-TK-0001-branch-storage | AC-01, AC-02, AC-03 |
| [EP-0051-US-0007-TK-0003-active-generation](EP-0051-US-0007-TK-0003-active-generation/EP-0051-US-0007-TK-0003-active-generation.md) | Проверять путь активного поколения | engine | EP-0051-US-0007-TK-0002-branch-picker | AC-01 |
| [EP-0051-US-0007-TK-0004-recover-pointer](EP-0051-US-0007-TK-0004-recover-pointer/EP-0051-US-0007-TK-0004-recover-pointer.md) | Восстанавливать ручные записи при повреждении указателя | engine | EP-0051-US-0007-TK-0003-active-generation | AC-02 |

## Decisions and review log

- «При передаче шаттла сохранить отдельную точку «После спасения». По выбору игрока повторить полёт с неё.»
- «Пока только в рабочей сборке. Публичное демо сохранить без изменений.»

Время записи UTC 2026-12-12T08:43:58Z. Запрос «сделай все что считаешь правильным по результатам своего анализа - я хочу чтобы эпики были готовы к работе». Готовность планирования делегирована. Карта тикетов принята процессом epic-writer без отдельного утверждения человеком. Реализация и приёмка не проводились.

## Gaps and backlog

**A-01.** Корень отладки отдельный для каждого scenarioId. Принимается один активный набор автоматических точек на сценарий. Ручные debug-слоты сохраняются до явного удаления.

**G-01.** Доказательства выполнения появятся при реализации и проверке задачи. Без новых экранов, переноса старых слотов или автоматического выбора отладки.

## Проверка истории

AC-01…03. Два корня, проверка владельца, отказ от перенесённого debug-слота, отдельный селектор и защита служебных имён. Проверены адаптер и ключ UI. Нативная проверка действий F5/F9 оставлена оператору. Публикация поколений проверяется с US2 и US5.

Проверено на `660bd1894027897b90ec8b28bed8f4b06d78ea21` в Debug. Игра NOT RUN, оператор. Команды и TRX сохранены в каталогах прогонов.

- us7-Engine — 59/59, ошибок и пропусков 0. `dotnet test D:/DeepSpaceSaga/artifacts/validation/ep-0051/20261212-01a2697f/clean8/bin/DeepSpaceSaga.Engine.Tests/debug/DeepSpaceSaga.Engine.Tests.dll --filter FullyQualifiedName~Ep0051|FullyQualifiedName~Ep0050|FullyQualifiedName~Ep0049|FullyQualifiedName~Ep0048Us0003|FullyQualifiedName~DemoEp0043 --results-directory D:\DeepSpaceSaga\artifacts\validation\ep-0051\20261212-01a2697f\us7-Engine --logger trx;LogFileName=us7-Engine.trx`.
- us7-Client — 40/40, ошибок и пропусков 0. `dotnet test D:/DeepSpaceSaga/artifacts/validation/ep-0051/20261212-01a2697f/clean8/bin/DeepSpaceSaga.Client.Tests/debug/DeepSpaceSaga.Client.Tests.dll --filter FullyQualifiedName~Ep0051|FullyQualifiedName~Ep0049|FullyQualifiedName~DebugCommandCatalog|FullyQualifiedName~DebugConsoleController|FullyQualifiedName~Ep0048Us0001 --results-directory D:\DeepSpaceSaga\artifacts\validation\ep-0051\20261212-01a2697f\us7-Client --logger trx;LogFileName=us7-Client.trx`.
- us7-Contracts — 4/4, ошибок и пропусков 0. `dotnet test D:/DeepSpaceSaga/artifacts/validation/ep-0051/20261212-01a2697f/clean8/bin/DeepSpaceSaga.Contracts.Tests/debug/DeepSpaceSaga.Contracts.Tests.dll --filter FullyQualifiedName~Ep0051|FullyQualifiedName~Ep0049|FullyQualifiedName~Ep0050 --results-directory D:\DeepSpaceSaga\artifacts\validation\ep-0051\20261212-01a2697f\us7-Contracts --logger trx;LogFileName=us7-Contracts.trx`.

Исправление добавлено после e101066f.

## Проверка истории

AC-01…03 повторно после исправления ручного отката. В us5b тест читал старый путь вместо опубликованного поколения, TK3 использует явный селектор без ослабления проверок.

Проверено на `a31ebc5b6780d7b07431cf33d8d1eb64fcd6b619` в Debug. Игра NOT RUN, оператор. Команды и TRX сохранены в каталогах прогонов.

- us7b-Engine — 68/68, ошибок и пропусков 0. `dotnet test D:/DeepSpaceSaga/artifacts/validation/ep-0051/20261212-01a2697f/clean8/bin/DeepSpaceSaga.Engine.Tests/debug/DeepSpaceSaga.Engine.Tests.dll --filter FullyQualifiedName~Ep0051|FullyQualifiedName~Ep0050|FullyQualifiedName~Ep0049|FullyQualifiedName~Ep0048Us0003|FullyQualifiedName~DemoEp0043 --results-directory D:\DeepSpaceSaga\artifacts\validation\ep-0051\20261212-01a2697f\us7b-Engine --logger trx;LogFileName=us7b-Engine.trx`.
- us7b-Client — 45/45, ошибок и пропусков 0. `dotnet test D:/DeepSpaceSaga/artifacts/validation/ep-0051/20261212-01a2697f/clean8/bin/DeepSpaceSaga.Client.Tests/debug/DeepSpaceSaga.Client.Tests.dll --filter FullyQualifiedName~Ep0051|FullyQualifiedName~Ep0049|FullyQualifiedName~DebugCommandCatalog|FullyQualifiedName~DebugConsoleController|FullyQualifiedName~Ep0048Us0001 --results-directory D:\DeepSpaceSaga\artifacts\validation\ep-0051\20261212-01a2697f\us7b-Client --logger trx;LogFileName=us7b-Client.trx`.
- us7b-Contracts — 5/5, ошибок и пропусков 0. `dotnet test D:/DeepSpaceSaga/artifacts/validation/ep-0051/20261212-01a2697f/clean8/bin/DeepSpaceSaga.Contracts.Tests/debug/DeepSpaceSaga.Contracts.Tests.dll --filter FullyQualifiedName~Ep0051|FullyQualifiedName~Ep0049|FullyQualifiedName~Ep0050 --results-directory D:\DeepSpaceSaga\artifacts\validation\ep-0051\20261212-01a2697f\us7b-Contracts --logger trx;LogFileName=us7b-Contracts.trx`.

Исправление добавлено после 699bfb9c.

## Проверка истории

AC-02. Явное восстановление ручного и быстрого слотов разрешено при отсутствии и повреждении current. Подмена между открытием и первой записью блокирует публикацию. us7c без отказов.

Проверено на `bebc3b9ab4aa9f57e5d86827e014f988fcdc7cf3` в Debug. Игра NOT RUN, оператор. Команды и TRX сохранены в каталогах прогонов.

- us7c-Engine — 70/70, ошибок и пропусков 0. `dotnet test D:/DeepSpaceSaga/artifacts/validation/ep-0051/20261212-01a2697f/clean8/bin/DeepSpaceSaga.Engine.Tests/debug/DeepSpaceSaga.Engine.Tests.dll --filter FullyQualifiedName~Ep0051|FullyQualifiedName~Ep0050|FullyQualifiedName~Ep0049|FullyQualifiedName~Ep0048Us0003|FullyQualifiedName~DemoEp0043 --results-directory D:\DeepSpaceSaga\artifacts\validation\ep-0051\20261212-01a2697f\us7c-Engine --logger trx;LogFileName=us7c-Engine.trx`.
- us7c-Client — 45/45, ошибок и пропусков 0. `dotnet test D:/DeepSpaceSaga/artifacts/validation/ep-0051/20261212-01a2697f/clean8/bin/DeepSpaceSaga.Client.Tests/debug/DeepSpaceSaga.Client.Tests.dll --filter FullyQualifiedName~Ep0051|FullyQualifiedName~Ep0049|FullyQualifiedName~DebugCommandCatalog|FullyQualifiedName~DebugConsoleController|FullyQualifiedName~Ep0048Us0001 --results-directory D:\DeepSpaceSaga\artifacts\validation\ep-0051\20261212-01a2697f\us7c-Client --logger trx;LogFileName=us7c-Client.trx`.
- us7c-Contracts — 5/5, ошибок и пропусков 0. `dotnet test D:/DeepSpaceSaga/artifacts/validation/ep-0051/20261212-01a2697f/clean8/bin/DeepSpaceSaga.Contracts.Tests/debug/DeepSpaceSaga.Contracts.Tests.dll --filter FullyQualifiedName~Ep0051|FullyQualifiedName~Ep0049|FullyQualifiedName~Ep0050 --results-directory D:\DeepSpaceSaga\artifacts\validation\ep-0051\20261212-01a2697f\us7c-Contracts --logger trx;LogFileName=us7c-Contracts.trx`.
