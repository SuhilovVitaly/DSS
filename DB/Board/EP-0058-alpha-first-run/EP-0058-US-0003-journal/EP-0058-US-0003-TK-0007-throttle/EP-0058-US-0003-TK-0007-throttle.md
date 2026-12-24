---
epic: EP-0058-alpha-first-run
story: EP-0058-US-0003-journal
ticket: EP-0058-US-0003-TK-0007-throttle
title: "Задать пилотскую скорость при полёте к пирсу"
stage: implemented
approval_kind: workflow
layer: engine
depends_on: ["EP-0058-US-0003-TK-0004-paid"]
files_touched: 1
serves: ["AC-03"]
---
# Задать пилотскую скорость при полёте к пирсу

[История](../EP-0058-US-0003-journal.md) · [Эпик](../../Documentation.md)

## Why

На e0e48ce8d us3rengine выявил отсутствие контакта в PierAtSpeed. Новый маршрут PilotSpeed сохраняет ручной газ. Проверить корабль без скорости, затем дать штатный SetSpeed и сравнить три режима на 100×.

## Decisions

Исправление после ревью [предыдущей карточки](../EP-0058-US-0003-TK-0004-paid/EP-0058-US-0003-TK-0004-paid.md) в рамках AC-03.

## Assumptions

Сохраняем поведение прочих каналов.

## Code context

| File | Current state | Allowed change |
|---|---|---|
| `tests/DeepSpaceSaga.Engine.Tests/Aurora/Alpha5834.cs` | Затронутый путь AC-03 | Задать пилотскую скорость при полёте к пирсу |

## Public API after the change

Без изменения внешнего контракта.

## Implementation steps

Закрыть найденный путь, добавить регрессионную проверку. Повторить проверки истории и итоговый набор.

## Out of scope

Новые игровые правила.

## Invariants

Не изменять подтверждённое состояние и файлы при отказе.

## Tests

- `DeepSpaceSaga.Engine.Tests.Alpha5834.PierAtSpeed`

## Definition of Done

Release, scoped format, diff, повторная проверка после публикации.

## Self-containment check

Исходная версия e0e48ce8d. См. описание воспроизведения выше.

## Исполнение

Перед SetSpeed проверяем нулевую начальную скорость. Сравниваем тот же снимок с загрузкой и те же условия передачи после явной установки скорости. Сборка Release и scoped format пройдены. Журналы в каталоге 37 [реестра](../../Tickets.md). До публикации истории тесты NOT RUN. Запланированы методы Alpha5834 из раздела Tests и соседние сценарии.
