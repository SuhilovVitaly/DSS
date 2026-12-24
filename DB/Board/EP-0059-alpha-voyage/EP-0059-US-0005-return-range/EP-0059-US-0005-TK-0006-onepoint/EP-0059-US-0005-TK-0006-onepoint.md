---
epic: EP-0059-alpha-voyage
story: EP-0059-US-0005-return-range
ticket: EP-0059-US-0005-TK-0006-onepoint
title: "Различить одну точку и полную строку редактора"
stage: implemented
approval_kind: workflow
layer: client
depends_on: ["EP-0059-US-0005-TK-0005-compact"]
files_touched: 1
serves: ["AC-04"]
---
# Различить одну точку и полную строку редактора

[История](../EP-0059-US-0005-return-range.md) · [Эпик](../../Documentation.md)

## Why

На eb8dcf1fc SmallViewport падает при одной точке. Тест ошибочно требует компактной страницы при отсутствии строк списка. Для одной точки 214 + 80 + 74 + 110 = 478, полная подсказка помещается. Проверить границу 478 и 477 отдельно и сохранить проверку 1–16 точек.

## Decisions

Исправление после ревью [предыдущей карточки](../EP-0059-US-0005-TK-0005-compact/EP-0059-US-0005-TK-0005-compact.md) в рамках AC-04.

## Assumptions

Сохраняем поведение прочих каналов.

## Code context

| File | Current state | Allowed change |
|---|---|---|
| `tests/DeepSpaceSaga.Client.Tests/Alpha/Alpha5954.cs` | Затронутый путь AC-04 | Различить одну точку и полную строку редактора |

## Public API after the change

Без изменения внешнего контракта.

## Implementation steps

Закрыть найденный путь, добавить регрессионную проверку. Повторить проверки истории и итоговый набор.

## Out of scope

Новые игровые правила.

## Invariants

Не изменять подтверждённое состояние и файлы при отказе.

## Tests

- `DeepSpaceSaga.Client.Tests.Alpha5954.SinglePointBoundary`

## Definition of Done

Release, scoped format, diff, повторная проверка после публикации.

## Self-containment check

Исходная версия eb8dcf1fc. См. описание воспроизведения выше.

## Исполнение

Уточнён расчёт высоты в SmallViewport. Отдельная проверка SinglePointBoundary проверяет переход на компактную подсказку. Игровой код не менялся. Сборка Release и проверка формата изменённых файлов C# прошли. Журналы в каталоге 56 [реестра](../../Tickets.md). Тесты на этом этапе NOT RUN. Методы из Tests и регрессии запланированы после публикации всех тикетов US-0005.
