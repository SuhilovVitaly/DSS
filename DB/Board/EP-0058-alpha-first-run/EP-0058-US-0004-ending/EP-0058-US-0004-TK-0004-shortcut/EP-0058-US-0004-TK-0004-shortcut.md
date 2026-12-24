---
epic: EP-0058-alpha-first-run
story: EP-0058-US-0004-ending
ticket: EP-0058-US-0004-TK-0004-shortcut
title: "Доставить Ctrl+J с клавиатуры на карту"
stage: implemented
approval_kind: workflow
layer: client
depends_on: ["EP-0058-US-0004-TK-0002-closure"]
files_touched: 2
serves: ["AC-02"]
---
# Доставить Ctrl+J с клавиатуры на карту

[История](../EP-0058-US-0004-ending.md) · [Эпик](../../Documentation.md)

## Why

Обработчик карты ожидал J, но стандартный опрос не регистрировал эту клавишу. Кнопка журнала была доступна мышью. Проверить оба Ctrl, одиночную J и удержание комбинации.

## Decisions

Исправление после ревью [предыдущей карточки](../EP-0058-US-0004-TK-0002-closure/EP-0058-US-0004-TK-0002-closure.md) в рамках AC-02.

## Assumptions

Сохраняем поведение прочих каналов.

## Code context

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Client/UI/KeyboardEdgeTracker.cs` | Затронутый путь AC-02 | Доставить Ctrl+J с клавиатуры на карту |
| `tests/DeepSpaceSaga.Client.Tests/Alpha/Alpha5844.cs` | Затронутый путь AC-02 | Доставить Ctrl+J с клавиатуры на карту |

## Public API after the change

Без изменения внешнего контракта.

## Implementation steps

Закрыть найденный путь, добавить регрессионную проверку. Повторить проверки истории и итоговый набор.

## Out of scope

Новые игровые правила.

## Invariants

Не изменять подтверждённое состояние и файлы при отказе.

## Tests

- `DeepSpaceSaga.Client.Tests.Alpha5844.JournalShortcut`

## Definition of Done

Release, scoped format, diff, повторная проверка после публикации.

## Self-containment check

Исходная версия 07f23645d. См. описание воспроизведения выше.

## Исполнение

J включена в стандартный список клавиш. Проверка передаёт результат PollBoth на экран карты с актуальными модификаторами. Сборка Release и scoped format пройдены. Журналы в каталоге 44 [реестра](../../Tickets.md). До публикации истории тесты NOT RUN. Запланированы методы Alpha5844 из раздела Tests и соседние сценарии.
