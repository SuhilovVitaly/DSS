---
epic: EP-0060-alpha-recovery
story: EP-0060-US-0001-harbour
ticket: EP-0060-US-0001-TK-0006-warning
title: "Дождаться отрисовки предупреждения"
stage: implemented
approval_kind: workflow
layer: client
depends_on: ["EP-0060-US-0001-TK-0004-decision"]
files_touched: 2
serves: ["AC-04"]
---
# Дождаться отрисовки предупреждения

[История](../EP-0060-US-0001-harbour.md) · [Эпик](../../Documentation.md)

## Why

При двух нажатиях за один кадр старая кнопка главного меню могла подтвердить ещё не показанный откат.

## Decisions

Исправление после ревью [предыдущей карточки](../EP-0060-US-0001-TK-0004-decision/EP-0060-US-0001-TK-0004-decision.md) в рамках AC-04.

## Assumptions

Сохраняем поведение прочих каналов.

## Code context

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Client/UI/Screens/GameMenu/GameMenuScreen.cs` | Затронутый путь AC-04 | Дождаться отрисовки предупреждения |
| `tests/DeepSpaceSaga.Client.Tests/Alpha/Alpha6014.cs` | Затронутый путь AC-04 | Дождаться отрисовки предупреждения |

## Public API after the change

Без изменения внешнего контракта.

## Implementation steps

Закрыть найденный путь, добавить регрессионную проверку. Повторить проверки истории и итоговый набор.

## Out of scope

Новые игровые правила.

## Invariants

Не изменять подтверждённое состояние и файлы при отказе.

## Tests

- `DeepSpaceSaga.Client.Tests.Alpha6014.CancelKeepsProgress`

## Definition of Done

Release, scoped format, diff, повторная проверка после публикации.

## Self-containment check

Исходная версия 9c2680bfd. См. описание воспроизведения выше.

## Исполнение

До отрисовки нового вопроса подтверждение игнорируется. Тест повторно открывает вопрос после Escape и проверяет оба порядка событий. Сборка Release и проверка формата изменённых файлов C# прошли. Журналы в каталоге 16 [реестра](../../Tickets.md). Тесты на этом этапе NOT RUN. Методы из Tests и регрессии запланированы после публикации всех тикетов US-0001.
