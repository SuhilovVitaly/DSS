---
epic: EP-0058-alpha-first-run
story: EP-0058-US-0003-journal
ticket: EP-0058-US-0003-TK-0006-waypoints
title: "Проверить дополнительные точки и сохранить предупреждения"
stage: implemented
approval_kind: workflow
layer: client
depends_on: ["EP-0058-US-0003-TK-0003-course"]
files_touched: 3
serves: ["AC-03"]
---
# Проверить дополнительные точки и сохранить предупреждения

[История](../EP-0058-US-0003-journal.md) · [Эпик](../../Documentation.md)

## Why

Из журнала взять A, добавить на карте B, расторгнуть B. Старт проверял только A. Ошибка отказа сохранялась при замене курса. Подсказка скрывала предупреждение о торможении.

## Decisions

Исправление после ревью [предыдущей карточки](../EP-0058-US-0003-TK-0003-course/EP-0058-US-0003-TK-0003-course.md) в рамках AC-03.

## Assumptions

Сохраняем поведение прочих каналов.

## Code context

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Client/UI/Screens/GameSession/GameSessionScreen.RouteEditor.cs` | Затронутый путь AC-03 | Проверить дополнительные точки и сохранить предупреждения |
| `src/DeepSpaceSaga.Client/UI/Screens/GameSession/GameSessionScreen.FlightOrders.cs` | Затронутый путь AC-03 | Проверить дополнительные точки и сохранить предупреждения |
| `tests/DeepSpaceSaga.Client.Tests/Alpha/Alpha5836.cs` | Затронутый путь AC-03 | Проверить дополнительные точки и сохранить предупреждения |

## Public API after the change

Без изменения внешнего контракта.

## Implementation steps

Закрыть найденный путь, добавить регрессионную проверку. Повторить проверки истории и итоговый набор.

## Out of scope

Новые игровые правила.

## Invariants

Не изменять подтверждённое состояние и файлы при отказе.

## Tests

- `DeepSpaceSaga.Client.Tests.Alpha5836.EditedRoute`

## Definition of Done

Release, scoped format, diff, повторная проверка после публикации.

## Self-containment check

Исходная версия 2ea388c6a. См. описание воспроизведения выше.

## Исполнение

Редактор хранит привязку каждой цели заказа к её договору до удаления точки. Новая подготовка очищает ошибку отправки и заменяет только стандартную подсказку. Сборка Release и scoped format пройдены. Журналы в каталоге 36 [реестра](../../Tickets.md). До публикации истории тесты NOT RUN. Запланированы методы Alpha5836 из раздела Tests и соседние сценарии.
