---
epic: EP-0051-scenario-debug-points
story: EP-0051-US-0002-debug-continuation
title: "Переход к следующей точке с отдельным автосохранением"
stage: implemented
approval_kind: delegated-planning
dependencies: [EP-0051-US-0001-point-list, EP-0051-US-0007-debug-isolation, EP-0032-US-0005-autosave-and-continue]
created: 2026-12-12T08:22:40Z
source_request: "Перейти к следующему достижимому рубежу и гарантированно продолжить новую ветку после перезапуска."
current_review: complete
revision: 2
---

# Переход к следующей точке с отдельным автосохранением

## Входное техническое задание

Перейти к следующему достижимому рубежу и гарантированно продолжить новую ветку после перезапуска. [Решения и состояния](../Documentation.md).

## User story

Сценарист вводит `next` и продолжает с ближайшего следующего этапа. Уже сделанный выбор и последствия действий остаются в мире, кроме специально заданного пропуска боя. Во время диалога переход отклоняется. При неудаче можно продолжить прежнюю игру.

## Grounding

Опорные участки текущего кода — `src/DeepSpaceSaga.Contracts/IGameSessionConnection.cs:11`, `src/DeepSpaceSaga.Engine/SimulationEngine.cs:234`, `src/DeepSpaceSaga.Engine.LocalClient/LocalGameSessionConnection.cs:481`, `src/DeepSpaceSaga.Engine.LocalClient/LocalGameSessionConnection.Autosave.cs:31`, `src/DeepSpaceSaga.Client/UI/DebugConsole/DebugCommand.cs:27`, `src/DeepSpaceSaga.Client/GameSessionHandle.cs:56`, `src/DeepSpaceSaga.Client/UI/SkiaWindow.cs:2330`. Идентичность сценария, режим ветки и новые операции задаются планом. Реализация на этой стадии не подтверждена.

## Acceptance criteria

- **AC-01.** В контрольном сценарии next до первого рубежа, на нём и между этапами переходит на ближайший строго следующий номер. Учитываются факты исходного мира, без молчаливой подмены несовместимого состояния эталоном.
- **AC-02.** Во время любого диалога, включая диверсию, при занятой сессии, после поражения, без точек либо за последней точкой нет перехода и записи. Повтор commandId не продвигает дважды. Загрузка после успеха возвращает точную фазу и ветку.
- **AC-03.** При сбое построения, записи, проверки, отмене до фиксации или смене исходной сессии сохраняются старый мир и предыдущие слоты. Первый успех создаёт debug-продолжение. Поздняя автоматическая запись, завершение сцены и перезапуск сохраняют изоляцию.

## Completion evidence

- `Ep0051Us0002Tk0001Tests.TransitionContract` — Проверить отсутствие кандидата при отказе, отмену и старую реализацию транспорта. Успех не допускает одновременную ошибку.
- `Ep0051Us0002Tk0002Tests.AdvanceFromFacts` — На тестовой цепочке проверить before → 1, достигнутая 1 → 2, между 1 и 2 → 2. При двух разных персонажах сохранить каждого. Ошибки Dialogue, Terminal, End, Stale и несовместимый префикс оставляют мир неизменным.
- `Ep0051Us0002Tk0003Tests.AtomicPointPublish` — Имитировать занятый checkpoint, отмену, повреждённую запись, недоступный каталог, сбой до замены, повтор commandId и поздний autosave. После перезапуска видна старая либо новая полная пара, обычные файлы и mtime прежние.
- `Ep0051Us0002Tk0004Tests.NextConsoleSession` — Пройти next с карты, проверить подтверждение без сообщения об устаревшем результате. Повтор во время перехода, диалог, ошибка экрана до commit, конец и смена сессии извне оставляют подходящий экран и активную очередь.

## Non-goals

Без синтетического исхода боя, прямого выбора номера и навигации по меню.

## Dependencies

- EP-0051-US-0001-point-list
- EP-0051-US-0007-debug-isolation
- EP-0032-US-0005-autosave-and-continue

## Invariants

Ни одна неуспешная подготовка не меняет опубликованный мир или сохранения. Обычные и отладочные записи не смешиваются.

## Approved ticket map

| Тикет | Результат | Слой | Зависимости | Критерии |
|---|---|---|---|---|
| [EP-0051-US-0002-TK-0001-transition-protocol](EP-0051-US-0002-TK-0001-transition-protocol/EP-0051-US-0002-TK-0001-transition-protocol.md) | Подготовка и фиксация одного перехода | contracts | EP-0051-US-0001-TK-0004-console-list, EP-0051-US-0007-TK-0002-branch-picker, EP-0032-US-0005-TK-0003-localized-feedback | AC-01, AC-02, AC-03 |
| [EP-0051-US-0002-TK-0002-advance-world](EP-0051-US-0002-TK-0002-advance-world/EP-0051-US-0002-TK-0002-advance-world.md) | Следующий рубеж от фактического состояния | engine | EP-0051-US-0002-TK-0001-transition-protocol | AC-01, AC-02, AC-03 |
| [EP-0051-US-0002-TK-0003-commit-branch](EP-0051-US-0002-TK-0003-commit-branch/EP-0051-US-0002-TK-0003-commit-branch.md) | Атомарная запись отладочного продолжения | local-client | EP-0051-US-0002-TK-0002-advance-world | AC-01, AC-02, AC-03 |
| [EP-0051-US-0002-TK-0004-next-console](EP-0051-US-0002-TK-0004-next-console/EP-0051-US-0002-TK-0004-next-console.md) | Переключение экрана на подтверждённый этап | client | EP-0051-US-0002-TK-0003-commit-branch | AC-01, AC-02, AC-03 |
| [EP-0051-US-0002-TK-0005-source-change](EP-0051-US-0002-TK-0005-source-change/EP-0051-US-0002-TK-0005-source-change.md) | Не терять ввод между подготовкой и публикацией | engine | EP-0051-US-0002-TK-0004-next-console | AC-03 |

## Decisions and review log

- «бой да диалог нет»
- «первый бой. я не хочу каждый раз его проходить. в сценарии должна быть команда некст для консоли которая доводит сценарий до новой точки. в нашем случае первый некст - все дроны врага уничтожены доступен 1 пленный. Эти точки сценария нужно продумать и хранить в сценарии»
- «При передаче шаттла сохранить отдельную точку «После спасения». По выбору игрока повторить полёт с неё.»

Время записи UTC 2026-12-12T08:43:58Z. Запрос «сделай все что считаешь правильным по результатам своего анализа - я хочу чтобы эпики были готовы к работе». Готовность планирования делегирована. Карта тикетов принята процессом epic-writer без отдельного утверждения человеком. Реализация и приёмка не проводились.

## Gaps and backlog

**A-01.** Успех публикуется только после подготовки экрана и атомарной фиксации новой версии слотов. В этом срезе используется тестовый сценарий без боя.

**G-01.** Доказательства выполнения появятся при реализации и проверке задачи. Без синтетического исхода боя, прямого выбора номера и навигации по меню.

## Проверка истории

AC-01…03. Цепочка 1→2 на реальном Engine, сохранение фактов и отказ по ревизии, сбой перед pointer, повтор и конфликт ID после открытия. Восстановление подтверждено через адаптер. Экран проверен статически, нативный прогон оператором.

Проверено на `ddf7ca7a69ab2f302b7b114d7f81a05fd0b356cd` в Debug. Игра NOT RUN, оператор. Команды и TRX сохранены в каталогах прогонов.

- us2-Engine — 61/61, ошибок и пропусков 0. `dotnet test D:/DeepSpaceSaga/artifacts/validation/ep-0051/20261212-01a2697f/clean8/bin/DeepSpaceSaga.Engine.Tests/debug/DeepSpaceSaga.Engine.Tests.dll --filter FullyQualifiedName~Ep0051|FullyQualifiedName~Ep0050|FullyQualifiedName~Ep0049|FullyQualifiedName~Ep0048Us0003|FullyQualifiedName~DemoEp0043 --results-directory D:\DeepSpaceSaga\artifacts\validation\ep-0051\20261212-01a2697f\us2-Engine --logger trx;LogFileName=us2-Engine.trx`.
- us2-Client — 41/41, ошибок и пропусков 0. `dotnet test D:/DeepSpaceSaga/artifacts/validation/ep-0051/20261212-01a2697f/clean8/bin/DeepSpaceSaga.Client.Tests/debug/DeepSpaceSaga.Client.Tests.dll --filter FullyQualifiedName~Ep0051|FullyQualifiedName~Ep0049|FullyQualifiedName~DebugCommandCatalog|FullyQualifiedName~DebugConsoleController|FullyQualifiedName~Ep0048Us0001 --results-directory D:\DeepSpaceSaga\artifacts\validation\ep-0051\20261212-01a2697f\us2-Client --logger trx;LogFileName=us2-Client.trx`.
- us2-Contracts — 5/5, ошибок и пропусков 0. `dotnet test D:/DeepSpaceSaga/artifacts/validation/ep-0051/20261212-01a2697f/clean8/bin/DeepSpaceSaga.Contracts.Tests/debug/DeepSpaceSaga.Contracts.Tests.dll --filter FullyQualifiedName~Ep0051|FullyQualifiedName~Ep0049|FullyQualifiedName~Ep0050 --results-directory D:\DeepSpaceSaga\artifacts\validation\ep-0051\20261212-01a2697f\us2-Contracts --logger trx;LogFileName=us2-Contracts.trx`.

Исправление добавлено после af691d8b.

## Проверка истории

AC-03. Повторная проверка источника учитывает число поступивших команд и скорость. В us2b сборка изменённого Engine выполнена заново. Клиентский код и контракт не изменялись. Общая пересборка включена в финал.

Проверено на `438d5a1d389c460d2e47f8fa25c30007702d797c` в Debug. Игра NOT RUN, оператор. Команды и TRX сохранены в каталогах прогонов.

- us2b-Engine — 69/69, ошибок и пропусков 0. `dotnet test D:/DeepSpaceSaga/artifacts/validation/ep-0051/20261212-01a2697f/clean8/bin/DeepSpaceSaga.Engine.Tests/debug/DeepSpaceSaga.Engine.Tests.dll --filter FullyQualifiedName~Ep0051|FullyQualifiedName~Ep0050|FullyQualifiedName~Ep0049|FullyQualifiedName~Ep0048Us0003|FullyQualifiedName~DemoEp0043 --results-directory D:\DeepSpaceSaga\artifacts\validation\ep-0051\20261212-01a2697f\us2b-Engine --logger trx;LogFileName=us2b-Engine.trx`.
- us2b-Client — 45/45, ошибок и пропусков 0. `dotnet test D:/DeepSpaceSaga/artifacts/validation/ep-0051/20261212-01a2697f/clean8/bin/DeepSpaceSaga.Client.Tests/debug/DeepSpaceSaga.Client.Tests.dll --filter FullyQualifiedName~Ep0051|FullyQualifiedName~Ep0049|FullyQualifiedName~DebugCommandCatalog|FullyQualifiedName~DebugConsoleController|FullyQualifiedName~Ep0048Us0001 --results-directory D:\DeepSpaceSaga\artifacts\validation\ep-0051\20261212-01a2697f\us2b-Client --logger trx;LogFileName=us2b-Client.trx`.
- us2b-Contracts — 5/5, ошибок и пропусков 0. `dotnet test D:/DeepSpaceSaga/artifacts/validation/ep-0051/20261212-01a2697f/clean8/bin/DeepSpaceSaga.Contracts.Tests/debug/DeepSpaceSaga.Contracts.Tests.dll --filter FullyQualifiedName~Ep0051|FullyQualifiedName~Ep0049|FullyQualifiedName~Ep0050 --results-directory D:\DeepSpaceSaga\artifacts\validation\ep-0051\20261212-01a2697f\us2b-Contracts --logger trx;LogFileName=us2b-Contracts.trx`.
