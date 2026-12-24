---
epic: EP-0060-alpha-recovery
story: EP-0060-US-0003-continuity
ticket: EP-0060-US-0003-TK-0004-version
title: "Загрузить выбранную версию слота"
stage: implemented
approval_kind: workflow
layer: client
depends_on: ["EP-0060-US-0003-TK-0003-fallback"]
files_touched: 5
serves: ["AC-03"]
---
# Загрузить выбранную версию слота

[История](../EP-0060-US-0003-continuity.md) · [Эпик](../../Documentation.md)

## Why

В us3Client на f2ec1847f прошли 81/82. FailedContinueDoesNotReplaceMainMenuWithLoadWindow вызывает вход с двумя аргументами через reflection, тогда как и базовый вход имел дополнительный параметр rescue. Отделить общий двухаргументный вход от вариантов восстановления. Ревью выявило риск чтения иного слота того же запуска с прежней датой между выбором и загрузкой.

## Decisions

Исправление после ревью [предыдущей карточки](../EP-0060-US-0003-TK-0003-fallback/EP-0060-US-0003-TK-0003-fallback.md) в рамках AC-03.

## Assumptions

Сохраняем поведение прочих каналов.

## Code context

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Client/UI/SkiaWindow.cs` | Затронутый путь AC-03 | Загрузить выбранную версию слота |
| `src/DeepSpaceSaga.Client/Program.cs` | Затронутый путь AC-03 | Загрузить выбранную версию слота |
| `src/DeepSpaceSaga.Engine.LocalClient/SaveSlotRepository.cs` | Затронутый путь AC-03 | Загрузить выбранную версию слота |
| `src/DeepSpaceSaga.Client/AlphaContinueNotice.cs` | Затронутый путь AC-03 | Загрузить выбранную версию слота |
| `tests/DeepSpaceSaga.Client.Tests/Alpha/Alpha6033.cs` | Затронутый путь AC-03 | Загрузить выбранную версию слота |

## Public API after the change

Новая перегрузка GetLatestOwnedSlot из TK-0003 отдаёт контрольную сумму проверенного файла вместе с признаком пропуска. Исходный API до эпика не меняется.

## Implementation steps

Закрыть найденный путь, добавить регрессионную проверку. Повторить проверки истории и итоговый набор.

## Out of scope

Новые игровые правила.

## Invariants

Не изменять подтверждённое состояние и файлы при отказе.

## Tests

- `DeepSpaceSaga.Client.Tests.Alpha6033.ChangedSlotIsRejected`

## Definition of Done

Release, scoped format, diff, повторная проверка после публикации.

## Self-containment check

Исходная версия f2ec1847f. См. описание воспроизведения выше.

## Исполнение

В альфе версия и дата фиксируются при валидации и проверяются перед созданием соединения под блокировкой файла от замены. Обычная загрузка по ID отделена от дополнительных параметров. Регрессия ShipDestroyedScreenTests включена в повтор. Сборка Release и проверка формата изменённых файлов C# прошли. Журналы в каталоге 34 [реестра](../../Tickets.md). Тесты на этом этапе NOT RUN. Методы из Tests и регрессии запланированы после публикации всех тикетов US-0003.
